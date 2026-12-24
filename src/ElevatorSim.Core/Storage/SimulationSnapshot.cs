namespace ElevatorSim.Core.Storage;

public sealed record PassengerSnapshot(
    int Id,
    int From,
    int To,
    int ArrivedAtTick,
    int? BoardedAtTick,
    int? DeliveredAtTick,
    int? RefusedAtTick);

public sealed record ElevatorSnapshot(
    int Id,
    int Capacity,
    int CurrentFloor,
    int Distance,
    string State,
    string Direction,
    int DoorsTicksLeft,
    IReadOnlyList<int> CabinCalls,
    IReadOnlyList<int> PassengerIds);

public sealed record HallCallSnapshot(int Floor, string Direction, int CreatedAtTick);

public sealed record SimulationSnapshot(
    int Floors,
    int CurrentTick,
    IReadOnlyList<ElevatorSnapshot> Elevators,
    IReadOnlyList<PassengerSnapshot> Passengers,
    IReadOnlyList<int> WaitingIds,
    IReadOnlyList<int> PendingIds,
    IReadOnlyList<HallCallSnapshot> HallCalls);
