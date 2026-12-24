using ElevatorSim.Core.Dispatching;

namespace ElevatorSim.Core;

public static class ScenarioComparison
{
    public static IReadOnlyList<(string Name, SimulationReport Report)> Run(
        Scenario scenario,
        params (string Name, IDispatchStrategy Strategy)[] strategies)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(strategies);

        var results = new List<(string Name, SimulationReport Report)>(strategies.Length);

        foreach (var (name, strategy) in strategies)
        {
            var simulation = scenario.CreateSimulation(strategy);
            simulation.RunUntilIdle();
            results.Add((name, simulation.Report()));
        }

        return results;
    }
}
