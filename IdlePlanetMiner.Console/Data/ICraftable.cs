namespace IdlePlanetMiner.Console.Data;

public interface ICraftable
{
    public IRecipe? AlternativeRecipe { get; }

    public IRecipe Recipe { get; }
}
