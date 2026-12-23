using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core.Dispatching;

public sealed class ScanStrategy : IDispatchStrategy
{
    public Elevator? Choose(IReadOnlyList<Elevator> elevators, HallCall call)
    {
        ArgumentNullException.ThrowIfNull(elevators);
        ArgumentNullException.ThrowIfNull(call);

        var along = elevators
            .Where(elevator => MovesToward(elevator, call))
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - call.Floor))
            .ThenBy(elevator => elevator.Id)
            .FirstOrDefault();

        if (along is not null)
        {
            return along;
        }

        return elevators
            .Where(IsFree)
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - call.Floor))
            .ThenBy(elevator => elevator.Id)
            .FirstOrDefault();
    }

    private static bool MovesToward(Elevator elevator, HallCall call) => elevator.State switch
    {
        ElevatorState.MovingUp => call.Direction == Direction.Up && call.Floor >= elevator.CurrentFloor,
        ElevatorState.MovingDown => call.Direction == Direction.Down && call.Floor <= elevator.CurrentFloor,
        _ => false
    };

    private static bool IsFree(Elevator elevator) =>
        elevator.State == ElevatorState.Idle && elevator.CabinCalls.Count == 0;
}
