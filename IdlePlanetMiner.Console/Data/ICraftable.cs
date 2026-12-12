namespace IdlePlanetMiner.Console.Data;

public interface ICraftable
{
    public IReadOnlyCollection<IRecipe> Recipes { get; }
}
