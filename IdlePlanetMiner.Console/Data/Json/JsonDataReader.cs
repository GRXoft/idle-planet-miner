using System.Text.Json;

namespace IdlePlanetMiner.Console.Data.Json;

public class JsonDataReader : IDataReader
{
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = false,
    };

    public async Task<IData> ReadDataAsync(CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead("./Data/Json/data.json");
        var data = await JsonSerializer.DeserializeAsync<Data>(stream, _serializerOptions, cancellationToken);
        return data ?? throw new InvalidOperationException("Data is corrupted.");
    }
}
