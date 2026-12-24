using ElevatorSim.Core;
using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

[Trait("Story", "US-04")]
public class DispatchTests
{
    [Fact]
    [Trait("TestStory", "TS-08")]
    public void Ts08_TwoElevators_ChoosesClosest()
    {
        var near = new Elevator(1, 1, 4);
        var far = new Elevator(2, 8, 4);
        var strategy = new NearestIdleStrategy();

        var chosen = strategy.Choose([near, far], new HallCall(6, Direction.Up, 0));

        Assert.Same(far, chosen);
    }

    [Fact]
    [Trait("TestStory", "TS-09")]
    public void Ts09_EqualDistance_ChoosesLowerId()
    {
        var first = new Elevator(1, 4, 4);
        var second = new Elevator(2, 6, 4);
        var strategy = new NearestIdleStrategy();

        var chosen = strategy.Choose([first, second], new HallCall(5, Direction.Up, 0));

        Assert.Same(first, chosen);
    }

    [Fact]
    public void BusyElevator_IsNotChosen()
    {
        var busy = new Elevator(1, 1, 4);
        busy.Request(5);
        var free = new Elevator(2, 9, 4);
        var strategy = new NearestIdleStrategy();

        var chosen = strategy.Choose([busy, free], new HallCall(2, Direction.Up, 0));

        Assert.Same(free, chosen);
    }

    [Fact]
    public void NoFreeElevators_ReturnsNull()
    {
        var busy = new Elevator(1, 1, 4);
        busy.Request(5);

        var chosen = new NearestIdleStrategy().Choose([busy], new HallCall(2, Direction.Up, 0));

        Assert.Null(chosen);
    }

    [Fact]
    public void Simulation_AssignsCallToClosestAndClearsQueue()
    {
        var first = new Elevator(1, 1, 4);
        var second = new Elevator(2, 8, 4);
        var building = new Building(10, [first, second]);
        building.AddHallCall(6, Direction.Up, tick: 0);
        var simulation = new Simulation(building);

        simulation.Tick();

        Assert.Null(first.TargetFloor);
        Assert.Equal(6, second.TargetFloor);
        Assert.Empty(building.HallCalls);
    }

    [Fact]
    public void Simulation_NoFreeElevator_KeepsCallInQueue()
    {
        var only = new Elevator(1, 1, 4);
        only.Request(9);
        var building = new Building(10, [only]);
        building.AddHallCall(4, Direction.Up, tick: 0);
        var simulation = new Simulation(building);

        simulation.Tick();

        Assert.Single(building.HallCalls);
    }
}
