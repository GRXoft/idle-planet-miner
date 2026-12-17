using System.Diagnostics;

namespace IdlePlanetMiner.Console.Data.Json;

[DebuggerDisplay("{string.Join(\"; \", Ingredients.Keys),nq}")]
public class Recipe : IRecipe
{
    public required string Cost { get; set; }

    public Dictionary<string, string> Ingredients { get; set; } = [];

    public string? Predecessor { get; set; }

    public List<string> Research { get; set; } = [];

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyDictionary<string, string> IRecipe.Ingredients => Ingredients;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<string> IResearchable.Research => Research;
}
