using ElevatorSim.Core;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

[Trait("Story", "US-03")]
public class CapacityTests
{
    [Fact]
    [Trait("TestStory", "TS-05")]
    public void Ts05_FullCabin_PassengerWaitsAndElevatorKeepsMoving()
    {
        var elevator = new Elevator(1, 1, capacity: 1);
        var building = new Building(10, [elevator]);
        var first = new Passenger(1, from: 1, to: 5, arrivedAtTick: 0);
        var second = new Passenger(2, from: 1, to: 7, arrivedAtTick: 0);
        building.AddPassenger(first, tick: 0);
        building.AddPassenger(second, tick: 0);
        var simulation = new Simulation(building);

        simulation.Tick();

        Assert.Equal(1, elevator.PassengerCount);
        Assert.Equal(1, elevator.Refused);
        Assert.Equal(0, second.RefusedAtTick);
        Assert.Null(second.BoardedAtTick);
        Assert.Contains(second, building.Waiting);

        simulation.Run(3);

        Assert.Equal(2, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.MovingUp, elevator.State);
        Assert.Equal(1, elevator.PassengerCount);
    }

    [Fact]
    [Trait("TestStory", "TS-06")]
    public void Ts06_SeatFreed_NextPassengerBoards()
    {
        var elevator = new Elevator(1, 1, capacity: 2);
        var building = new Building(10, [elevator]);
        var rider = new Passenger(1, from: 1, to: 3, arrivedAtTick: 0);
        var leaving = new Passenger(2, from: 1, to: 2, arrivedAtTick: 0);
        var waitingOnSecond = new Passenger(3, from: 2, to: 4, arrivedAtTick: 0);
        building.AddPassenger(rider, tick: 0);
        building.AddPassenger(leaving, tick: 0);
        building.AddPassenger(waitingOnSecond, tick: 0);
        var simulation = new Simulation(building);

        simulation.Run(5);

        Assert.True(leaving.IsDelivered);
        Assert.Equal(4, waitingOnSecond.BoardedAtTick);
        Assert.Equal(2, elevator.PassengerCount);
        Assert.Empty(building.WaitingAt(elevator.CurrentFloor));
    }

    [Fact]
    public void TryBoard_WhenFull_CountsRefusalOnce()
    {
        var elevator = new Elevator(1, 1, capacity: 1);
        var inside = new Passenger(1, from: 1, to: 4, arrivedAtTick: 0);
        var outside = new Passenger(2, from: 1, to: 6, arrivedAtTick: 0);

        Assert.True(elevator.TryBoard(inside, tick: 0));
        Assert.False(elevator.TryBoard(outside, tick: 1));
        Assert.False(elevator.TryBoard(outside, tick: 2));

        Assert.Equal(1, elevator.Refused);
        Assert.Equal(1, outside.RefusedAtTick);
        Assert.Equal(1, elevator.PassengerCount);
    }
}
