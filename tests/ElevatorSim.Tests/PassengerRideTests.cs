using ElevatorSim.Core;
using ElevatorSim.Core.Domain;
using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Tests;

public class PassengerRideTests
{
    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-01")]
    public void Ts01_OneCallOneRide_PassesThroughExpectedTicks()
    {
        var elevator = new Elevator(1, 1, 4);
        var building = new Building(10, [elevator]);
        var passenger = new Passenger(1, from: 3, to: 7, arrivedAtTick: 0);
        building.AddPassenger(passenger, tick: 0);
        var simulation = new Simulation(building);

        simulation.Tick();
        Assert.Equal(2, elevator.CurrentFloor);

        simulation.Tick();
        Assert.Equal(3, elevator.CurrentFloor);

        simulation.Tick();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(1, elevator.PassengerCount);
        Assert.Equal(2, passenger.BoardedAtTick);

        simulation.Tick();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(1, elevator.DoorsTicksLeft);

        simulation.Tick();
        Assert.Equal(ElevatorState.Idle, elevator.State);
        Assert.Equal(3, elevator.CurrentFloor);

        simulation.Tick();
        Assert.Equal(4, elevator.CurrentFloor);
        simulation.Tick();
        Assert.Equal(5, elevator.CurrentFloor);
        simulation.Tick();
        Assert.Equal(6, elevator.CurrentFloor);
        simulation.Tick();
        Assert.Equal(7, elevator.CurrentFloor);

        simulation.Tick();
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        Assert.Equal(0, elevator.PassengerCount);
        Assert.Equal(9, passenger.DeliveredAtTick);
        Assert.Equal(2, passenger.WaitTicks);
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void Passenger_BoardsOnlyWhenDoorsOpenAtHisFloor()
    {
        var elevator = new Elevator(1, 1, 4);
        var building = new Building(10, [elevator]);
        building.AddPassenger(new Passenger(1, from: 5, to: 2, arrivedAtTick: 0), tick: 0);
        var simulation = new Simulation(building);

        simulation.Run(3);

        Assert.Equal(4, elevator.CurrentFloor);
        Assert.Equal(0, elevator.PassengerCount);
        Assert.Single(building.Waiting);
    }

    [Fact]
    [Trait("Story", "US-02")]
    public void CabinCall_AppearsAfterBoarding()
    {
        var elevator = new Elevator(1, 1, 4);
        var building = new Building(10, [elevator]);
        building.AddPassenger(new Passenger(1, from: 2, to: 6, arrivedAtTick: 0), tick: 0);
        var simulation = new Simulation(building);

        simulation.Run(4);

        Assert.Contains(6, elevator.CabinCalls);
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-04")]
    public void Passenger_OutsideBuilding_Throws()
    {
        var building = new Building(10, [new Elevator(1, 1, 4)]);
        var passenger = new Passenger(1, from: 3, to: 12, arrivedAtTick: 0);

        var act = () => building.AddPassenger(passenger, tick: 0);

        Assert.Throws<SimulationException>(act);
    }
}
