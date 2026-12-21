using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Core.Domain;

public sealed class Building
{
    private readonly List<Elevator> _elevators;
    private readonly List<HallCall> _hallCalls = new();

    public Building(int floors, IEnumerable<Elevator> elevators)
    {
        if (floors < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(floors), "В здании должно быть не меньше двух этажей.");
        }

        var list = elevators.ToList();
        if (list.Count == 0)
        {
            throw new SimulationException("В здании должен быть хотя бы один лифт.");
        }

        Floors = floors;
        _elevators = list;
    }

    public int Floors { get; }

    public IReadOnlyList<Elevator> Elevators => _elevators;

    public IReadOnlyList<HallCall> HallCalls => _hallCalls;

    public void AddHallCall(int floor, Direction direction, int tick)
    {
        if (floor < 1 || floor > Floors)
        {
            throw new SimulationException($"Этаж {floor} вне диапазона 1..{Floors}.");
        }

        if (direction == Direction.None)
        {
            throw new SimulationException("Направление вызова должно быть вверх или вниз.");
        }

        _hallCalls.Add(new HallCall(floor, direction, tick));
    }

    public Elevator GetElevator(int id)
    {
        var elevator = _elevators.FirstOrDefault(e => e.Id == id)
            ?? throw new SimulationException($"Лифт с номером {id} не найден.");

        return elevator;
    }
}

