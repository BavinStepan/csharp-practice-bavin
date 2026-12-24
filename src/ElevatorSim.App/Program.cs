using ElevatorSim.Core;
using ElevatorSim.Core.Dispatching;

var scenario = new Scenario(
    floors: 10,
    capacity: 4,
    elevators: 2,
    passengers: Enumerable
        .Range(0, 20)
        .Select(index => new ScenarioPassenger(index + 1, From: 2 + index % 5, To: 8 + index % 3, ArrivedAtTick: index)));

var results = ScenarioComparison.Run(
    scenario,
    ("ближайший свободный", new NearestIdleStrategy()),
    ("SCAN", new ScanStrategy()));

Console.WriteLine("Сценарий «утренний час пик»: 20 пассажиров, 10 этажей, 2 лифта");
Console.WriteLine();
Console.WriteLine($"{"Стратегия",-20}{"Доставлено",12}{"Отказов",9}{"Среднее",9}{"Максимум",10}{"Пробег",8}");

foreach (var (name, report) in results)
{
    var distance = report.DistanceByElevator.Values.Sum();
    Console.WriteLine($"{name,-20}{report.Delivered,12}{report.Refused,9}{report.AverageWait,9:0.00}{report.MaxWait,10}{distance,8}");
}
