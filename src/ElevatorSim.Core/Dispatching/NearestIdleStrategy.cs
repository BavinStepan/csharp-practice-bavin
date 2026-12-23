using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core.Dispatching;

public sealed class NearestIdleStrategy : IDispatchStrategy
{
    public Elevator? Choose(IReadOnlyList<Elevator> elevators, HallCall call)
    {
        ArgumentNullException.ThrowIfNull(elevators);
        ArgumentNullException.ThrowIfNull(call);

        return elevators
            .Where(IsFree)
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - call.Floor))
            .ThenBy(elevator => elevator.Id)
            .FirstOrDefault();
    }

    private static bool IsFree(Elevator elevator) =>
        elevator.State == ElevatorState.Idle && elevator.CabinCalls.Count == 0;
}
