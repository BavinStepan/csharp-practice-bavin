using ElevatorSim.Core;
using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

[Trait("Story", "US-06")]
public class StatisticsTests
{
    [Fact]
    [Trait("TestStory", "TS-13")]
    public void Ts13_PeakProfile_MatchesDocumentedNumbers()
    {
        var scenario = new Scenario(
            floors: 4,
            capacity: 2,
            elevators: 1,
            passengers:
            [
                new ScenarioPassenger(1, From: 1, To: 4, ArrivedAtTick: 0),
                new ScenarioPassenger(2, From: 1, To: 4, ArrivedAtTick: 1),
                new ScenarioPassenger(3, From: 1, To: 4, ArrivedAtTick: 2)
            ]);

        var simulation = scenario.CreateSimulation();
        simulation.RunUntilIdle();

        var report = simulation.Report();
        var waits = simulation.Building.Passengers.Select(passenger => passenger.WaitTicks).ToList();

        Assert.Equal(3, report.Delivered);
        Assert.Equal(1, report.Refused);
        Assert.Equal([0, 0, 10], waits);
        Assert.Equal(3.33, report.AverageWait);
        Assert.Equal(10, report.MaxWait);
        Assert.Equal(18, report.LastTick);
    }

    [Fact]
    [Trait("TestStory", "TS-12")]
    public void Ts12_BothStrategies_DeliverEveryone()
    {
        var passengers = Enumerable
            .Range(0, 20)
            .Select(index => new ScenarioPassenger(index + 1, From: 1, To: 5 + index % 5, ArrivedAtTick: index))
            .ToList();
        var scenario = new Scenario(floors: 10, capacity: 4, elevators: 2, passengers: passengers);

        var results = ScenarioComparison.Run(
            scenario,
            ("nearest", new NearestIdleStrategy()),
            ("scan", new ScanStrategy()));

        Assert.Equal(2, results.Count);

        foreach (var (_, report) in results)
        {
            Assert.Equal(20, report.Delivered);
            Assert.True(report.AverageWait > 0);
            Assert.Equal(2, report.DistanceByElevator.Count);
        }
    }

    [Fact]
    public void ScheduledPassenger_AppearsOnlyAtHisTick()
    {
        var building = new Building(10, [new Elevator(1, 1, 4)]);
        var simulation = new Simulation(building);
        simulation.Schedule(new Passenger(1, from: 5, to: 8, arrivedAtTick: 5));

        simulation.Run(4);

        Assert.Empty(building.Waiting);

        simulation.Run(2);

        Assert.Single(building.Waiting);
    }
}
