using System.Diagnostics;

namespace IdlePlanetMiner.Console.Data.Json;

public class Data : IData
{
    public List<Alloy> Alloys { get; set; } = [];

    public List<Item> Items { get; set; } = [];

    public List<Ore> Ores { get; set; } = [];

    public List<Planet> Planets { get; set; } = [];

    public List<Project> Projects { get; set; } = [];

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<IAlloy> IData.Alloys => Alloys;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<IItem> IData.Items => Items;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<IOre> IData.Ores => Ores;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<IPlanet> IData.Planets => Planets;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IReadOnlyCollection<IProject> IData.Projects => Projects;
}
