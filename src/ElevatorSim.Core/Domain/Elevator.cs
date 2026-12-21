namespace ElevatorSim.Core.Domain;

public sealed class Elevator
{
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

    public ElevatorState State { get; private set; } = ElevatorState.Idle;

    public Direction Direction { get; private set; } = Direction.None;

    public int Distance { get; private set; }

    public int PassengerCount => _passengers.Count;

    public IReadOnlyList<Passenger> Passengers => _passengers;

    public bool HasFreeSeat => PassengerCount < Capacity;

    public void MoveTo(int floor)
    {
        if (floor < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "Этаж должен быть положительным.");
        }

        Distance += Math.Abs(floor - CurrentFloor);
        CurrentFloor = floor;
    }
}

