namespace ElevatorSim.Core.Domain;

public sealed class Elevator
{
    private const int DoorsOpenTicks = 2;
    private readonly List<Passenger> _passengers = new();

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

    public bool HasFreeSeat => PassengerCount < Capacity;

    public void Request(int floor)
    {
        if (floor < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "Этаж должен быть положительным.");
        }

        TargetFloor = floor;
    }

    public void Step()
    {
        if (State == ElevatorState.DoorsOpen)
        {
            DoorsTicksLeft--;
            if (DoorsTicksLeft <= 0)
            {
                State = ElevatorState.Idle;
            }

            return;
        }

        if (TargetFloor is not int target)
        {
            return;
        }

        if (target == CurrentFloor)
        {
            OpenDoors();
            return;
        }

        Direction = target > CurrentFloor ? Direction.Up : Direction.Down;
        State = Direction == Direction.Up ? ElevatorState.MovingUp : ElevatorState.MovingDown;
        CurrentFloor += Direction == Direction.Up ? 1 : -1;
        Distance++;
    }

    private void OpenDoors()
    {
        State = ElevatorState.DoorsOpen;
        DoorsTicksLeft = DoorsOpenTicks;
        Direction = Direction.None;
        TargetFloor = null;
    }
}
