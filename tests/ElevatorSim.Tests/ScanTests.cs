using ElevatorSim.Core;
using ElevatorSim.Core.Dispatching;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

[Trait("Story", "US-05")]
public class ScanTests
{
    [Fact]
    [Trait("TestStory", "TS-10")]
    public void MovingUp_TakesUpCallAbove()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(9);
        elevator.Step();
        elevator.Step();

        var chosen = new ScanStrategy().Choose([elevator], new HallCall(6, Direction.Up, 0));

        Assert.Same(elevator, chosen);
    }

    [Fact]
    [Trait("TestStory", "TS-11")]
    public void MovingUp_IgnoresOppositeDirectionCall()
    {
        var elevator = new Elevator(1, 1, 4);
        elevator.Request(9);
        elevator.Step();
        elevator.Step();

        var chosen = new ScanStrategy().Choose([elevator], new HallCall(5, Direction.Down, 0));

        Assert.Null(chosen);
    }

    [Fact]
    public void MovingUp_TakesCallOnCurrentFloor()
    {
        var elevator = new Elevator(1, 3, 4);
        elevator.Request(9);
        elevator.Step();

        var chosen = new ScanStrategy().Choose([elevator], new HallCall(4, Direction.Up, 0));

        Assert.Same(elevator, chosen);
    }

    [Fact]
    [Trait("TestStory", "TS-10")]
    public void Scenario_ServesCallsInTravelOrder()
    {
        var elevator = new Elevator(1, 1, 4);
        var building = new Building(10, [elevator]);
        building.AddPassenger(new Passenger(1, from: 1, to: 9, arrivedAtTick: 0), tick: 0);
        building.AddHallCall(4, Direction.Up, tick: 0);
        building.AddHallCall(6, Direction.Up, tick: 0);
        var simulation = new Simulation(building, new ScanStrategy());

        var stops = new List<int>();
        for (var i = 0; i < 20; i++)
        {
            simulation.Tick();

            if (elevator.JustOpened)
            {
                stops.Add(elevator.CurrentFloor);
            }
        }

        Assert.Equal([1, 4, 6, 9], stops);
    }
}
