namespace IdlePlanetMiner.Console.Data.Json;

public class Recipe : IRecipe
{
    public required string Cost { get; set; }

    public Dictionary<string, string> Ingredients { get; set; } = [];

    public required string Name { get; set; }

    public string? Predecessor { get; set; }

    public List<string> Research { get; set; } = [];

    IReadOnlyDictionary<string, string> IRecipe.Ingredients => Ingredients;

    IReadOnlyCollection<string> IResearchable.Research => Research;
}
