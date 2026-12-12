namespace IdlePlanetMiner.Console.Data;

public interface IResearchable
{
    public IReadOnlyCollection<string> Requirements { get; }
}
