using ElevatorSim.Core;
using ElevatorSim.Core.Domain;

namespace ElevatorSim.Tests;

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
    public void Run_NegativeTicks_Throws()
    {
        var simulation = new Simulation(new Building(10, [new Elevator(1, 1, 4)]));

        Assert.Throws<ArgumentOutOfRangeException>(() => simulation.Run(-1));
    }
}

