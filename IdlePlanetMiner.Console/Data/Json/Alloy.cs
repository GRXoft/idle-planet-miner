using System.Diagnostics;

namespace IdlePlanetMiner.Console.Data.Json;

[DebuggerDisplay("{Name,nq}")]
public class Alloy : IAlloy
{
    public Recipe? AlternativeRecipe { get; set; }

    public required string Name { get; set; }

    public required Recipe Recipe { get; set; }

    public required string Value { get; set; }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IRecipe? ICraftable.AlternativeRecipe => AlternativeRecipe;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    IRecipe ICraftable.Recipe => Recipe;
}
