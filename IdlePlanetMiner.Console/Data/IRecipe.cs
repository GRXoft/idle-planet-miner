namespace IdlePlanetMiner.Console.Data;

public interface IRecipe : IResearchable, IUnlockable
{
    public IReadOnlyDictionary<string, string> Ingredients { get; }
}
