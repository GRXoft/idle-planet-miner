namespace IdlePlanetMiner.Console.Data.Json;

public class Project : IProject
{
    public Recipe? AlternativeRecipe { get; set; }

    public required string Name { get; set; }

    public required Recipe Recipe { get; set; }

    public List<string> Research { get; set; } = [];

    IRecipe? ICraftable.AlternativeRecipe => AlternativeRecipe;

    IRecipe ICraftable.Recipe => Recipe;

    IReadOnlyCollection<string> IResearchable.Research => Research;
}
