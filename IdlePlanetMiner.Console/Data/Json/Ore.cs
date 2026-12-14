using System.Diagnostics;

namespace IdlePlanetMiner.Console.Data.Json;

[DebuggerDisplay("{Name,nq}")]
public class Ore : IOre
{
    public required string Name { get; set; }

    public required string Value { get; set; }
}
