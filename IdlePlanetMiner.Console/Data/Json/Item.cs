namespace IdlePlanetMiner.Console.Data.Json;

public class Item : IItem
{
    public Recipe? AlternativeRecipe { get; set; }

    public required string Name { get; set; }

    public required Recipe Recipe { get; set; }

    public required string Value { get; set; }

    IRecipe? ICraftable.AlternativeRecipe => AlternativeRecipe;

    IRecipe ICraftable.Recipe => Recipe;
}
