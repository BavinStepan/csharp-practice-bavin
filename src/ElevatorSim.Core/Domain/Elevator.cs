using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Core.Domain;

public sealed class Elevator
{
    public const int DoorsOpenTicks = 2;

    private readonly List<Passenger> _passengers = new();
    private readonly SortedSet<int> _cabinCalls = new();

    public Elevator(int id, int initialFloor, int capacity)
    {
        if (initialFloor < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(initialFloor), "Этаж должен быть положительным.");
        }

        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Вместимость должна быть не меньше одного места.");
        }

        Id = id;
        CurrentFloor = initialFloor;
        Capacity = capacity;
    }

    public int Id { get; }

    public int Capacity { get; }

    public int CurrentFloor { get; private set; }

    public int? TargetFloor { get; private set; }

    public ElevatorState State { get; private set; } = ElevatorState.Idle;

    public Direction Direction { get; private set; } = Direction.None;

    public int DoorsTicksLeft { get; private set; }

    public int Distance { get; private set; }

    public int PassengerCount => _passengers.Count;

    public IReadOnlyList<Passenger> Passengers => _passengers;

    public IReadOnlyCollection<int> CabinCalls => _cabinCalls;

    public bool HasFreeSeat => PassengerCount < Capacity;

    public int Refused { get; private set; }

    public bool JustOpened => State == ElevatorState.DoorsOpen && DoorsTicksLeft == DoorsOpenTicks;

    public void Request(int floor)
    {
        if (floor < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "Этаж должен быть положительным.");
        }

        if (State == ElevatorState.Maintenance)
        {
            throw new SimulationException($"Лифт {Id} в сервисе и не принимает вызовы.");
        }

        _cabinCalls.Add(floor);
    }

    public void EnterMaintenance() => State = ElevatorState.Maintenance;

    public void ExitMaintenance() => State = ElevatorState.Idle;

    public void RestoreState(ElevatorState state, Direction direction, int doorsTicksLeft, int distance)
    {
        State = state;
        Direction = direction;
        DoorsTicksLeft = doorsTicksLeft;
        Distance = distance;
    }

    public void AttachPassenger(Passenger passenger)
    {
        ArgumentNullException.ThrowIfNull(passenger);
        _passengers.Add(passenger);
    }

    public IReadOnlyList<int> TakeCabinCalls()
    {
        var calls = _cabinCalls.ToList();
        _cabinCalls.Clear();
        return calls;
    }

    public bool TryBoard(Passenger passenger, int tick)
    {
        ArgumentNullException.ThrowIfNull(passenger);

        if (!HasFreeSeat)
        {
            if (passenger.RefusedAtTick is null)
            {
                passenger.Refuse(tick);
                Refused++;
            }

            return false;
        }

        passenger.Board(tick);
        _passengers.Add(passenger);
        _cabinCalls.Add(passenger.To);
        return true;
    }

    public int Unload(int tick)
    {
        var leaving = _passengers.Where(passenger => passenger.To == CurrentFloor).ToList();

        foreach (var passenger in leaving)
        {
            passenger.Deliver(tick);
            _passengers.Remove(passenger);
        }

        return leaving.Count;
    }

    public void Step()
    {
        if (State == ElevatorState.Maintenance)
        {
            return;
        }

        if (State == ElevatorState.DoorsOpen)
        {
            DoorsTicksLeft--;
            if (DoorsTicksLeft <= 0)
            {
                State = ElevatorState.Idle;
            }

            return;
        }

        TargetFloor = NextTarget();
        if (TargetFloor is not int target)
        {
            State = ElevatorState.Idle;
            Direction = Direction.None;
            return;
        }

        if (target == CurrentFloor)
        {
            _cabinCalls.Remove(target);
            State = ElevatorState.DoorsOpen;
            DoorsTicksLeft = DoorsOpenTicks;
            return;
        }

        Direction = target > CurrentFloor ? Direction.Up : Direction.Down;
        State = Direction == Direction.Up ? ElevatorState.MovingUp : ElevatorState.MovingDown;
        CurrentFloor += Direction == Direction.Up ? 1 : -1;
        Distance++;
    }

    private int? NextTarget()
    {
        if (_cabinCalls.Count == 0)
        {
            return null;
        }

        if (Direction == Direction.Up)
        {
            var above = _cabinCalls
                .Where(floor => floor >= CurrentFloor)
                .OrderBy(floor => floor)
                .Cast<int?>()
                .FirstOrDefault();

            if (above is not null)
            {
                return above;
            }
        }

        if (Direction == Direction.Down)
        {
            var below = _cabinCalls
                .Where(floor => floor <= CurrentFloor)
                .OrderByDescending(floor => floor)
                .Cast<int?>()
                .FirstOrDefault();

            if (below is not null)
            {
                return below;
            }
        }

        return _cabinCalls
            .OrderBy(floor => Math.Abs(floor - CurrentFloor))
            .ThenBy(floor => floor)
            .First();
    }
}
