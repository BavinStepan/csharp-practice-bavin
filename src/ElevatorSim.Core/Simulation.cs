using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core;

public sealed class Simulation
{
    public Simulation(Building building)
    {
        Building = building;
    }

    public Building Building { get; }

    public int CurrentTick { get; private set; }

    public void Tick() => CurrentTick++;

    public void Run(int ticks)
    {
        if (ticks < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticks), "Число тиков не может быть отрицательным.");
        }

        for (var i = 0; i < ticks; i++)
        {
            Tick();
        }
    }
}

