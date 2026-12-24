using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Core.Domain;

public sealed class Building
{
    private readonly List<Elevator> _elevators;
    private readonly List<HallCall> _hallCalls = new();
    private readonly List<Passenger> _waiting = new();
    private readonly List<Passenger> _passengers = new();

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

    public IReadOnlyList<Passenger> Waiting => _waiting;

    public IReadOnlyList<Passenger> Passengers => _passengers;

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

        if (_hallCalls.Any(call => call.Floor == floor && call.Direction == direction))
        {
            return;
        }

        _hallCalls.Add(new HallCall(floor, direction, tick));
    }

    public void AddPassenger(Passenger passenger, int tick)
    {
        ArgumentNullException.ThrowIfNull(passenger);

        if (passenger.From < 1 || passenger.From > Floors || passenger.To < 1 || passenger.To > Floors)
        {
            throw new SimulationException($"Пассажир {passenger.Id} едет вне диапазона 1..{Floors}.");
        }

        _waiting.Add(passenger);
        _passengers.Add(passenger);
        AddHallCall(passenger.From, passenger.TravelDirection, tick);
    }

    public IReadOnlyList<Passenger> WaitingAt(int floor) =>
        _waiting.Where(passenger => passenger.From == floor).ToList();

    public void RemoveWaiting(Passenger passenger) => _waiting.Remove(passenger);

    public void RemoveHallCallsAt(int floor) => _hallCalls.RemoveAll(call => call.Floor == floor);

    public void RemoveHallCall(HallCall call) => _hallCalls.Remove(call);

    public Elevator GetElevator(int id)
    {
        var elevator = _elevators.FirstOrDefault(e => e.Id == id)
            ?? throw new SimulationException($"Лифт с номером {id} не найден.");

        return elevator;
    }

    public void EnterMaintenance(int elevatorId)
    {
        var elevator = GetElevator(elevatorId);

        if (elevator.State == ElevatorState.Maintenance)
        {
            return;
        }

        if (elevator.PassengerCount > 0)
        {
            throw new SimulationException($"Лифт {elevatorId} не может уйти в сервис с пассажирами.");
        }

        if (elevator.State == ElevatorState.DoorsOpen)
        {
            throw new SimulationException($"Лифт {elevatorId} должен закрыть двери перед сервисом.");
        }

        if (_elevators.Count(other => other.State != ElevatorState.Maintenance) <= 1)
        {
            throw new SimulationException("Нельзя вывести в сервис все лифты: должен остаться хотя бы один рабочий.");
        }

        foreach (var floor in elevator.TakeCabinCalls())
        {
            var direction = floor > elevator.CurrentFloor ? Direction.Up : Direction.Down;
            AddHallCall(floor, direction, tick: 0);
        }

        elevator.EnterMaintenance();
    }

    public void ExitMaintenance(int elevatorId) => GetElevator(elevatorId).ExitMaintenance();

    public void RestorePassenger(Passenger passenger, bool waiting)
    {
        ArgumentNullException.ThrowIfNull(passenger);

        _passengers.Add(passenger);

        if (waiting)
        {
            _waiting.Add(passenger);
        }
    }

    public void RestoreHallCall(HallCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        _hallCalls.Add(call);
    }
}
