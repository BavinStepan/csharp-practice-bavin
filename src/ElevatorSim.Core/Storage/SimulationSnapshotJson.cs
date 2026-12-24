using System.Text.Json;
using ElevatorSim.Core.Exceptions;

namespace ElevatorSim.Core.Storage;

public static class SimulationSnapshotJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public static string Save(SimulationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return JsonSerializer.Serialize(snapshot, Options);
    }

    public static SimulationSnapshot Load(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new SimulationException("Пустой файл состояния.");
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<SimulationSnapshot>(json, Options);
            return snapshot ?? throw new SimulationException("Не удалось прочитать состояние.");
        }
        catch (JsonException exception)
        {
            throw new SimulationException("Файл состояния повреждён.", exception);
        }
    }
}
