using ElevatorSim.Core;
using ElevatorSim.Core.Exceptions;
using ElevatorSim.Core.Storage;

namespace ElevatorSim.Tests;

[Trait("Story", "US-08")]
public class PersistenceTests
{
    private static Scenario CreateScenario() => new(
        floors: 10,
        capacity: 4,
        elevators: 2,
        passengers: Enumerable
            .Range(0, 15)
            .Select(index => new ScenarioPassenger(index + 1, From: 2 + index % 5, To: 8 + index % 3, ArrivedAtTick: index)));

    [Fact]
    [Trait("TestStory", "TS-15")]
    public void Ts15_SaveAndRestore_ContinuesLikeContinuousRun()
    {
        var continuous = CreateScenario().CreateSimulation();
        continuous.RunUntilIdle();
        var expected = continuous.Report();

        var first = CreateScenario().CreateSimulation();
        first.Run(20);

        var json = SimulationSnapshotJson.Save(first.Capture());
        var restored = Simulation.Restore(SimulationSnapshotJson.Load(json));
        restored.RunUntilIdle();
        var actual = restored.Report();

        Assert.Equal(expected.Delivered, actual.Delivered);
        Assert.Equal(expected.Refused, actual.Refused);
        Assert.Equal(expected.AverageWait, actual.AverageWait);
        Assert.Equal(expected.MaxWait, actual.MaxWait);
        Assert.Equal(expected.LastTick, actual.LastTick);
        Assert.Equal(expected.DistanceByElevator, actual.DistanceByElevator);
    }

    [Fact]
    public void Restore_KeepsTickAndPassengerStates()
    {
        var simulation = CreateScenario().CreateSimulation();
        simulation.Run(20);
        var snapshot = simulation.Capture();

        var restored = Simulation.Restore(snapshot);

        Assert.Equal(snapshot.CurrentTick, restored.CurrentTick);
        Assert.Equal(snapshot.Passengers.Count, restored.Building.Passengers.Count);
    }

    [Fact]
    public void Load_CorruptedJson_Throws()
    {
        Assert.Throws<SimulationException>(() => SimulationSnapshotJson.Load("{ not valid json"));
    }

    [Fact]
    public void Load_EmptyFile_Throws()
    {
        Assert.Throws<SimulationException>(() => SimulationSnapshotJson.Load("   "));
    }
}
