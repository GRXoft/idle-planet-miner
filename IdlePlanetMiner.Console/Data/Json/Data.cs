namespace IdlePlanetMiner.Console.Data.Json;

public class Data : IData
{
    public List<Alloy> Alloys { get; set; } = [];

    public List<Item> Items { get; set; } = [];

    public List<Ore> Ores { get; set; } = [];

    public List<Planet> Planets { get; set; } = [];

    public List<Project> Projects { get; set; } = [];

    IReadOnlyCollection<IAlloy> IData.Alloys => Alloys;

    IReadOnlyCollection<IItem> IData.Items => Items;

    IReadOnlyCollection<IOre> IData.Ores => Ores;

    IReadOnlyCollection<IPlanet> IData.Planets => Planets;

    IReadOnlyCollection<IProject> IData.Projects => Projects;
}
