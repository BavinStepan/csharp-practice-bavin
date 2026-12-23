using ElevatorSim.Core.Domain;

namespace ElevatorSim.Core.Dispatching;

public interface IDispatchStrategy
{
    Elevator? Choose(IReadOnlyList<Elevator> elevators, HallCall call);
}
