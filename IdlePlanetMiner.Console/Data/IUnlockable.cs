namespace IdlePlanetMiner.Console.Data;

public interface IUnlockable
{
    public string Cost { get; }

    public string? Predecessor { get; }
}

