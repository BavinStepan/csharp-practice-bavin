using ElevatorSim.Core;
using ElevatorSim.Core.Domain;
using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Tests;

[Trait("Story", "US-07")]
public class ServiceModeTests
{
    [Fact]
    [Trait("TestStory", "TS-14")]
    public void Ts14_ServiceMode_ReturnsPendingCallToQueueAndReassigns()
    {
        var first = new Elevator(1, 1, 4);
        var second = new Elevator(2, 8, 4);
        var building = new Building(10, [first, second]);
        first.Request(6);
        var simulation = new Simulation(building);

        building.EnterMaintenance(1);

        Assert.Equal(ElevatorState.Maintenance, first.State);
        Assert.Single(building.HallCalls);

        simulation.Tick();

        Assert.Equal(6, second.TargetFloor);
        Assert.Empty(building.HallCalls);
    }

    [Fact]
    [Trait("TestStory", "TS-16")]
    public void Ts16_ServiceWithPassengers_Throws()
    {
        var elevator = new Elevator(1, 1, 4);
        var other = new Elevator(2, 5, 4);
        var building = new Building(10, [elevator, other]);
        elevator.TryBoard(new Passenger(1, from: 1, to: 5, arrivedAtTick: 0), tick: 0);

        var act = () => building.EnterMaintenance(1);

        Assert.Throws<SimulationException>(act);
        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    [Trait("TestStory", "TS-17")]
    public void Ts17_ServiceForLastWorkingElevator_Throws()
    {
        var first = new Elevator(1, 1, 4);
        var second = new Elevator(2, 5, 4);
        var building = new Building(10, [first, second]);
        building.EnterMaintenance(1);

        var act = () => building.EnterMaintenance(2);

        Assert.Throws<SimulationException>(act);
        Assert.Equal(ElevatorState.Idle, second.State);
    }

    [Fact]
    public void ServiceElevator_DoesNotMoveAndDoesNotTakeCalls()
    {
        var elevator = new Elevator(1, 1, 4);
        var other = new Elevator(2, 5, 4);
        var building = new Building(10, [elevator, other]);
        building.EnterMaintenance(1);
        var simulation = new Simulation(building);
        building.AddHallCall(9, Direction.Up, tick: 0);

        simulation.Tick();

        Assert.Equal(1, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.Maintenance, elevator.State);
        Assert.Equal(9, other.TargetFloor);
    }

    [Fact]
    public void ExitMaintenance_ReturnsElevatorToWork()
    {
        var first = new Elevator(1, 1, 4);
        var second = new Elevator(2, 5, 4);
        var building = new Building(10, [first, second]);
        building.EnterMaintenance(1);

        building.ExitMaintenance(1);

        Assert.Equal(ElevatorState.Idle, first.State);
    }
}
