namespace IdlePlanetMiner.Console.Data;

public interface IPlanet : IResearchable, IUnlockable
{
    public IReadOnlyDictionary<string, string> Output { get; }
}
