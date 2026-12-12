namespace IdlePlanetMiner.Console.Data;

public interface IData
{
    public IReadOnlyCollection<IAlloy> Alloys { get; }

    public IReadOnlyCollection<IItem> Items { get; }

    public IReadOnlyCollection<IOre> Ores { get; }

    public IReadOnlyCollection<IPlanet> Planets { get; }

    public IReadOnlyCollection<IProject> Projects { get; }
}
