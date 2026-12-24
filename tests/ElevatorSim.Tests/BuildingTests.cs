using ElevatorSim.Core.Domain;
using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Tests;

[Trait("Story", "US-01")]
public class BuildingTests
{
    private static Building CreateBuilding() => new(10, [new Elevator(1, 1, 4)]);

    [Fact]
    public void AddHallCall_AddsCallToQueue()
    {
        var building = CreateBuilding();

        building.AddHallCall(5, Direction.Up, tick: 3);

        var call = Assert.Single(building.HallCalls);
        Assert.Equal(5, call.Floor);
        Assert.Equal(Direction.Up, call.Direction);
        Assert.Equal(3, call.CreatedAtTick);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    [Trait("TestStory", "TS-04")]
    public void AddHallCall_OutsideBuilding_Throws(int floor)
    {
        var building = CreateBuilding();

        var act = () => building.AddHallCall(floor, Direction.Up, tick: 0);

        Assert.Throws<SimulationException>(act);
    }

    [Fact]
    public void Building_WithoutElevators_Throws()
    {
        var act = () => new Building(10, []);

        Assert.Throws<SimulationException>(act);
    }
}
