using ElevatorSim.Core.Domain;
using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Tests;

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

    [Fact]
    public void AddHallCall_FloorAboveBuilding_Throws()
    {
        var building = CreateBuilding();

        var act = () => building.AddHallCall(11, Direction.Up, tick: 0);

        var error = Assert.Throws<SimulationException>(act);
        Assert.Contains("11", error.Message);
    }

    [Fact]
    public void AddHallCall_FloorBelowBuilding_Throws()
    {
        var building = CreateBuilding();

        var act = () => building.AddHallCall(0, Direction.Down, tick: 0);

        Assert.Throws<SimulationException>(act);
    }

    [Fact]
    public void Building_WithoutElevators_Throws()
    {
        var act = () => new Building(10, []);

        Assert.Throws<SimulationException>(act);
    }
}

