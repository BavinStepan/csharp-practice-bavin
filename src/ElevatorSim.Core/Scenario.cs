using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core;

public sealed record ScenarioPassenger(int Id, int From, int To, int ArrivedAtTick);

public sealed class Scenario
{
    private readonly List<ScenarioPassenger> _passengers;

    public Scenario(int floors, int capacity, int elevators, IEnumerable<ScenarioPassenger> passengers, int startFloor = 1)
    {
        ArgumentNullException.ThrowIfNull(passengers);

        if (elevators < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(elevators), "В здании должен быть хотя бы один лифт.");
        }

        Floors = floors;
        Capacity = capacity;
        ElevatorCount = elevators;
        StartFloor = startFloor;
        _passengers = passengers.ToList();
    }

    public int Floors { get; }

    public int Capacity { get; }

    public int ElevatorCount { get; }

    public int StartFloor { get; }

    public IReadOnlyList<ScenarioPassenger> Passengers => _passengers;

    public Simulation CreateSimulation(IDispatchStrategy? strategy = null)
    {
        var elevators = Enumerable
            .Range(1, ElevatorCount)
            .Select(id => new Elevator(id, StartFloor, Capacity))
            .ToList();

        var building = new Building(Floors, elevators);
        var simulation = new Simulation(building, strategy);

        foreach (var plan in _passengers)
        {
            simulation.Schedule(new Passenger(plan.Id, plan.From, plan.To, plan.ArrivedAtTick));
        }

        return simulation;
    }
}
