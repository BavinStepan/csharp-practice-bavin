using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

public class ElevatorTests
{
    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void Step_MovesOneFloorPerTick()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(4);

        elevator.Step();
        Assert.Equal(2, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.MovingUp, elevator.State);
        Assert.Equal(Direction.Up, elevator.Direction);

        elevator.Step();
        Assert.Equal(3, elevator.CurrentFloor);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void Step_ArrivesAndKeepsDoorsOpenTwoTicks()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(3);

        elevator.Step();
        elevator.Step();
        Assert.Equal(3, elevator.CurrentFloor);

        elevator.Step();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(2, elevator.DoorsTicksLeft);

        elevator.Step();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(1, elevator.DoorsTicksLeft);

        elevator.Step();
        Assert.Equal(ElevatorState.Idle, elevator.State);
        Assert.Equal(0, elevator.DoorsTicksLeft);
        Assert.Equal(3, elevator.CurrentFloor);
        Assert.Equal(2, elevator.Distance);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void Step_AfterDoorsClose_MovesOnlyOnNextTick()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(2);

        elevator.Step();
        elevator.Step();
        elevator.Step();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

        elevator.Request(4);
        elevator.Step();

        Assert.Equal(2, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.Idle, elevator.State);

        elevator.Step();

        Assert.Equal(3, elevator.CurrentFloor);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-02")]
    public void Request_CurrentFloor_OpensDoorsWithoutMoving()
    {
        var elevator = new Elevator(1, 5, 4);

        elevator.Request(5);
        elevator.Step();

        Assert.Equal(5, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(0, elevator.Distance);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-03")]
    public void Step_ReachesTopFloor()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(10);

        for (var i = 0; i < 9; i++)
        {
            elevator.Step();
        }

        Assert.Equal(10, elevator.CurrentFloor);

        elevator.Step();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    [Trait("Story", "US-01")]
    public void Step_MovesDownAndCountsDistance()
    {
        var elevator = new Elevator(1, 7, 4);
        elevator.Request(5);

        elevator.Step();

        Assert.Equal(6, elevator.CurrentFloor);
        Assert.Equal(Direction.Down, elevator.Direction);
        Assert.Equal(ElevatorState.MovingDown, elevator.State);
        Assert.Equal(1, elevator.Distance);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-07")]
    public void Step_NoCalls_KeepsElevatorStill()
    {
        var elevator = new Elevator(1, 5, 4);

        for (var i = 0; i < 10; i++)
        {
            elevator.Step();
        }

        Assert.Equal(5, elevator.CurrentFloor);
        Assert.Equal(0, elevator.Distance);
        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void Passenger_BoardThenDeliver_CountsWait()
    {
        var passenger = new Passenger(1, from: 2, to: 7, arrivedAtTick: 5);

        passenger.Board(tick: 9);
        passenger.Deliver(tick: 15);

        Assert.Equal(4, passenger.WaitTicks!.Value);
        Assert.True(passenger.IsDelivered);
    }

    [Fact]
    [Trait("Story", "US-03")]
    public void Elevator_WithZeroCapacity_Throws()
    {
        var act = () => new Elevator(1, 1, 0);

        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
