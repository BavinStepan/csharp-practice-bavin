namespace ElevatorSim.Core;

public sealed record SimulationReport(
    int Delivered,
    int Refused,
    double AverageWait,
    int MaxWait,
    IReadOnlyDictionary<int, int> DistanceByElevator,
    int LastTick);
