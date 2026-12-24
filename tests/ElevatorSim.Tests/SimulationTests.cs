using ElevatorSim.Core;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

[Trait("Story", "US-01")]
public class SimulationTests
{
    [Fact]
    public void Run_IncrementsCurrentTick()
    {
        var simulation = new Simulation(new Building(10, [new Elevator(1, 1, 4)]));

        simulation.Run(3);

        Assert.Equal(3, simulation.CurrentTick);
    }

    [Fact]
    public void Tick_StepsEveryElevator()
    {
        var first = new Elevator(1, 1, 4);
        var second = new Elevator(2, 10, 4);
        first.Request(5);
        second.Request(6);
        var simulation = new Simulation(new Building(10, [first, second]));

        simulation.Tick();

        Assert.Equal(2, first.CurrentFloor);
        Assert.Equal(9, second.CurrentFloor);
    }

    [Fact]
    public void Run_NegativeTicks_Throws()
    {
        var simulation = new Simulation(new Building(10, [new Elevator(1, 1, 4)]));

        Assert.Throws<ArgumentOutOfRangeException>(() => simulation.Run(-1));
    }
}
