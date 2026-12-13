namespace IdlePlanetMiner.Console.Data;

public interface IRecipe : INamed, IResearchable, IUnlockable
{
    public IReadOnlyDictionary<string, string> Ingredients { get; }
}
