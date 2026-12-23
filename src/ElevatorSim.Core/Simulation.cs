using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core;

public sealed class Simulation
{
    public Simulation(Building building, IDispatchStrategy? dispatch = null)
    {
        Building = building;
        Dispatch = dispatch ?? new NearestIdleStrategy();
    }

    public Building Building { get; }

    public IDispatchStrategy Dispatch { get; }

    public int CurrentTick { get; private set; }

    public void Tick()
    {
        AssignCalls();

        foreach (var elevator in Building.Elevators)
        {
            elevator.Step();

            if (elevator.JustOpened)
            {
                ServeFloor(elevator);
            }
        }

        CurrentTick++;
    }

    public void Run(int ticks)
    {
        if (ticks < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticks), "Число тиков не может быть отрицательным.");
        }

        for (var i = 0; i < ticks; i++)
        {
            Tick();
        }
    }

    private void AssignCalls()
    {
        foreach (var call in Building.HallCalls.ToList())
        {
            var elevator = Dispatch.Choose(Building.Elevators, call);

            if (elevator is null)
            {
                continue;
            }

            elevator.Request(call.Floor);
            Building.RemoveHallCall(call);
        }
    }

    private void ServeFloor(Elevator elevator)
    {
        elevator.Unload(CurrentTick);

        foreach (var passenger in Building.WaitingAt(elevator.CurrentFloor))
        {
            if (elevator.TryBoard(passenger, CurrentTick))
            {
                Building.RemoveWaiting(passenger);
            }
        }
    }
}
