using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;
using ElevatorSim.Core.Storage;

namespace ElevatorSim.Core;

public sealed class Simulation
{
    private readonly List<Passenger> _pending = new();

    public Simulation(Building building, IDispatchStrategy? dispatch = null)
    {
        Building = building;
        Dispatch = dispatch ?? new NearestIdleStrategy();
    }

    public Building Building { get; }

    public IDispatchStrategy Dispatch { get; }

    public int CurrentTick { get; private set; }

    public void Schedule(Passenger passenger)
    {
        ArgumentNullException.ThrowIfNull(passenger);
        _pending.Add(passenger);
    }

    public void Tick()
    {
        ReleaseArrivals();
        AssignCalls();

        foreach (var elevator in Building.Elevators)
        {
            if (elevator.State == ElevatorState.DoorsOpen)
            {
                ServeFloor(elevator);
            }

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

    public int RunUntilIdle(int maxTicks = 1000)
    {
        if (maxTicks < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxTicks), "Предел тиков не может быть отрицательным.");
        }

        var start = CurrentTick;
        var left = maxTicks;

        while (left-- > 0 && !IsIdle)
        {
            Tick();
        }

        return CurrentTick - start;
    }

    public SimulationReport Report()
    {
        var passengers = Building.Passengers.Concat(_pending).ToList();
        var delivered = passengers.Where(passenger => passenger.IsDelivered).ToList();
        var waits = delivered.Select(passenger => passenger.WaitTicks ?? 0).ToList();

        return new SimulationReport(
            Delivered: delivered.Count,
            Refused: passengers.Count(passenger => passenger.RefusedAtTick is not null),
            AverageWait: waits.Count == 0 ? 0 : Math.Round(waits.Average(), 2),
            MaxWait: waits.Count == 0 ? 0 : waits.Max(),
            DistanceByElevator: Building.Elevators.ToDictionary(elevator => elevator.Id, elevator => elevator.Distance),
            LastTick: Math.Max(0, CurrentTick - 1));
    }

    public SimulationSnapshot Capture()
    {
        var elevators = Building.Elevators
            .Select(elevator => new ElevatorSnapshot(
                elevator.Id,
                elevator.Capacity,
                elevator.CurrentFloor,
                elevator.Distance,
                elevator.State.ToString(),
                elevator.Direction.ToString(),
                elevator.DoorsTicksLeft,
                elevator.CabinCalls.ToList(),
                elevator.Passengers.Select(passenger => passenger.Id).ToList()))
            .ToList();

        var passengers = Building.Passengers
            .Concat(_pending)
            .Select(passenger => new PassengerSnapshot(
                passenger.Id,
                passenger.From,
                passenger.To,
                passenger.ArrivedAtTick,
                passenger.BoardedAtTick,
                passenger.DeliveredAtTick,
                passenger.RefusedAtTick))
            .ToList();

        var hallCalls = Building.HallCalls
            .Select(call => new HallCallSnapshot(call.Floor, call.Direction.ToString(), call.CreatedAtTick))
            .ToList();

        return new SimulationSnapshot(
            Building.Floors,
            CurrentTick,
            elevators,
            passengers,
            Building.Waiting.Select(passenger => passenger.Id).ToList(),
            _pending.Select(passenger => passenger.Id).ToList(),
            hallCalls);
    }

    public static Simulation Restore(SimulationSnapshot snapshot, IDispatchStrategy? strategy = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var elevators = snapshot.Elevators
            .Select(source =>
            {
                var elevator = new Elevator(source.Id, source.CurrentFloor, source.Capacity);

                foreach (var floor in source.CabinCalls)
                {
                    elevator.Request(floor);
                }

                elevator.RestoreState(
                    Enum.Parse<ElevatorState>(source.State),
                    Enum.Parse<Direction>(source.Direction),
                    source.DoorsTicksLeft,
                    source.Distance);

                return elevator;
            })
            .ToList();

        var building = new Building(snapshot.Floors, elevators);

        foreach (var call in snapshot.HallCalls)
        {
            building.RestoreHallCall(new HallCall(call.Floor, Enum.Parse<Direction>(call.Direction), call.CreatedAtTick));
        }

        var byId = new Dictionary<int, Passenger>();

        foreach (var source in snapshot.Passengers)
        {
            var passenger = new Passenger(source.Id, source.From, source.To, source.ArrivedAtTick);

            if (source.BoardedAtTick is int boarded)
            {
                passenger.Board(boarded);
            }

            if (source.DeliveredAtTick is int delivered)
            {
                passenger.Deliver(delivered);
            }

            if (source.RefusedAtTick is int refused)
            {
                passenger.Refuse(refused);
            }

            byId[passenger.Id] = passenger;
            building.RestorePassenger(passenger, snapshot.WaitingIds.Contains(passenger.Id));
        }

        foreach (var source in snapshot.Elevators)
        {
            var elevator = building.GetElevator(source.Id);

            foreach (var id in source.PassengerIds)
            {
                elevator.AttachPassenger(byId[id]);
            }
        }

        var simulation = new Simulation(building, strategy)
        {
            CurrentTick = snapshot.CurrentTick
        };

        foreach (var id in snapshot.PendingIds)
        {
            simulation._pending.Add(byId[id]);
        }

        return simulation;
    }

    private bool IsIdle =>
        _pending.Count == 0
        && Building.HallCalls.Count == 0
        && Building.Waiting.Count == 0
        && Building.Elevators.All(elevator => elevator.PassengerCount == 0 && elevator.CabinCalls.Count == 0);

    private void ReleaseArrivals()
    {
        var due = _pending.Where(passenger => passenger.ArrivedAtTick <= CurrentTick).ToList();

        foreach (var passenger in due)
        {
            Building.AddPassenger(passenger, CurrentTick);
            _pending.Remove(passenger);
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

        var remaining = Building.WaitingAt(elevator.CurrentFloor);
        if (remaining.Count > 0)
        {
            Building.AddHallCall(elevator.CurrentFloor, remaining[0].TravelDirection, CurrentTick);
        }
    }
}
