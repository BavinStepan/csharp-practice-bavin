namespace ElevatorSim.Core.Domain;

public sealed record HallCall(int Floor, Direction Direction, int CreatedAtTick);

