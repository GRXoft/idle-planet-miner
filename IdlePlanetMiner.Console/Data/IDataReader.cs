namespace IdlePlanetMiner.Console.Data;

public interface IDataReader
{
    /// <summary>
    /// Reads data asynchronously.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the read operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the read data.</returns>
    public Task<IData> ReadDataAsync(CancellationToken cancellationToken = default);
}
