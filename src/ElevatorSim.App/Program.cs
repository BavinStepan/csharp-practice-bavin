using ElevatorSim.Core.Domain;

var building = new Building(
    floors: 10,
    elevators:
    [
        new Elevator(id: 1, initialFloor: 1, capacity: 4),
        new Elevator(id: 2, initialFloor: 5, capacity: 4)
    ]);

Console.WriteLine("Симулятор лифтов");
Console.WriteLine($"Этажей: {building.Floors}, лифтов: {building.Elevators.Count}");

foreach (var elevator in building.Elevators)
{
    Console.WriteLine(
        $"  лифт {elevator.Id}: этаж {elevator.CurrentFloor}, " +
        $"пассажиров {elevator.PassengerCount}/{elevator.Capacity}, состояние {elevator.State}");
}

