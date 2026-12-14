using System.Text.Json;

namespace IdlePlanetMiner.Console.Data.Json;

public class JsonDataReader : IDataReader
{
    private const string AlloysFilePath = FilePathRoot + "alloys.json";
    private const string FilePathRoot = "./Data/Json/";
    private const string ItemsFilePath = FilePathRoot + "items.json";
    private const string OresFilePath = FilePathRoot + "ores.json";
    private const string PlanetsFilePath = FilePathRoot + "planets.json";
    private const string ProjectsFilePath = FilePathRoot + "projects.json";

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
            Alloys = await ReadAsync<Alloy>(AlloysFilePath, cancellationToken),
            Items = await ReadAsync<Item>(ItemsFilePath, cancellationToken),
            Ores = await ReadAsync<Ore>(OresFilePath, cancellationToken),
            Planets = await ReadAsync<Planet>(PlanetsFilePath, cancellationToken),
            Projects = await ReadAsync<Project>(ProjectsFilePath, cancellationToken)
        };
    }

    private static async Task<List<T>> ReadAsync<T>(string filePath, CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead(filePath);
        var collection = await JsonSerializer.DeserializeAsync<List<T>>(stream, _serializerOptions, cancellationToken);
        return collection ?? throw new InvalidOperationException($"Data in '{filePath}' is corrupted.");
    }
}
