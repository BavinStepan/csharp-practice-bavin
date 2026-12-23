using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core;

public sealed class Simulation
{
    public Simulation(Building building)
    {
        Building = building;
    }

    public Building Building { get; }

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
        foreach (var elevator in Building.Elevators.Where(e => e.State == ElevatorState.Idle))
        {
            var call = Building.HallCalls
                .OrderBy(hallCall => Math.Abs(hallCall.Floor - elevator.CurrentFloor))
                .ThenBy(hallCall => hallCall.Floor)
                .FirstOrDefault();

            if (call is not null)
            {
                elevator.Request(call.Floor);
            }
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

        Building.RemoveHallCallsAt(elevator.CurrentFloor);
    }
}
