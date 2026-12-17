using System.Text.Json;

namespace IdlePlanetMiner.Console.Data.Json;

public class JsonDataReader : IDataReader
{
    private const string AlloysFilePath = Root + "alloys.json";
    private const string ItemsFilePath = Root + "items.json";
    private const string OresFilePath = Root + "ores.json";
    private const string PlanetsFilePath = Root + "planets.json";
    private const string ProjectsFilePath = Root + "projects.json";
    private const string Root = "./Data/Json/";

    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = false,
    };

    public async Task<IData> ReadDataAsync(CancellationToken cancellationToken = default)
    {
        return new Data
        {
            Alloys = await ReadAsync<List<Alloy>>(AlloysFilePath, cancellationToken),
            Items = await ReadAsync<List<Item>>(ItemsFilePath, cancellationToken),
            Ores = await ReadAsync<List<Ore>>(OresFilePath, cancellationToken),
            Planets = await ReadAsync<List<Planet>>(PlanetsFilePath, cancellationToken),
            Projects = await ReadAsync<List<Project>>(ProjectsFilePath, cancellationToken)
        };
    }

    private static async Task<T> ReadAsync<T>(string filePath, CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead(filePath);
        var data = await JsonSerializer.DeserializeAsync<T>(stream, _serializerOptions, cancellationToken);
        return data ?? throw new InvalidOperationException($"Data in '{filePath}' is corrupted.");
    }
}
