namespace IdlePlanetMiner.Console.Data.Json;

public class Planet : IPlanet, IUnlockable
{
    public required string Cost { get; set; }

    public Dictionary<string, string> Output { get; set; } = [];

    public List<string> Research { get; set; } = [];

    IReadOnlyDictionary<string, string> IPlanet.Output => Output;

    string? IUnlockable.Predecessor => null;

    IReadOnlyCollection<string> IResearchable.Research => Research;
}
