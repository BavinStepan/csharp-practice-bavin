using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

public class ElevatorTests
{
    [Fact]
    public void MoveTo_UpdatesFloorAndDistance()
    {
        var elevator = new Elevator(1, 1, 4);

        elevator.MoveTo(4);

        Assert.Equal(4, elevator.CurrentFloor);
        Assert.Equal(3, elevator.Distance);
    }

    [Fact]
    public void MoveTo_LowerFloor_AddsDistance()
    {
        var elevator = new Elevator(1, 7, 4);

        elevator.MoveTo(5);
        elevator.MoveTo(1);

        Assert.Equal(1, elevator.CurrentFloor);
        Assert.Equal(6, elevator.Distance);
    }

    [Fact]
    public void Passenger_BoardThenDeliver_CountsWait()
    {
        var passenger = new Passenger(1, from: 2, to: 7, arrivedAtTick: 5);

        passenger.Board(tick: 9);
        passenger.Deliver(tick: 15);

        Assert.Equal(4, passenger.WaitTicks!.Value);
        Assert.True(passenger.IsDelivered);
    }

    [Fact]
    public void Elevator_WithZeroCapacity_Throws()
    {
        var act = () => new Elevator(1, 1, 0);

        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}

