namespace ElevatorSim.Core.Domain;

public sealed class Passenger
{
    public Passenger(int id, int from, int to, int arrivedAtTick)
    {
        if (from == to)
        {
            throw new ArgumentException("Этаж назначения совпадает с этажом посадки.");
        }

        Id = id;
        From = from;
        To = to;
        ArrivedAtTick = arrivedAtTick;
    }

    public int Id { get; }

    public int From { get; }

    public int To { get; }

    public int ArrivedAtTick { get; }

    public int? BoardedAtTick { get; private set; }

    public int? DeliveredAtTick { get; private set; }

    public bool IsWaiting => BoardedAtTick is null;

    public bool IsDelivered => DeliveredAtTick is not null;

    public int? WaitTicks => BoardedAtTick - ArrivedAtTick;

    public int? RefusedAtTick { get; private set; }

    public void Refuse(int tick) => RefusedAtTick ??= tick;

    public Direction TravelDirection => To > From ? Direction.Up : Direction.Down;

    public void Board(int tick)
    {
        if (BoardedAtTick is not null)
        {
            throw new InvalidOperationException($"Пассажир {Id} уже в кабине.");
        }

        BoardedAtTick = tick;
    }

    public void Deliver(int tick)
    {
        if (BoardedAtTick is null)
        {
            throw new InvalidOperationException($"Пассажир {Id} ещё не садился в лифт.");
        }

        DeliveredAtTick = tick;
    }
}

