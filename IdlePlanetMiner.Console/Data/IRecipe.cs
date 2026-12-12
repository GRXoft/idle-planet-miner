namespace IdlePlanetMiner.Console.Data;

public interface IRecipe : INamed, IResearchable
{
    public IReadOnlyDictionary<string, string> Ingredients { get; }
}
