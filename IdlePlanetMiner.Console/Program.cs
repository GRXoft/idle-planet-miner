using IdlePlanetMiner.Console.Data;
using IdlePlanetMiner.Console.Data.Json;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<IDataReader, JsonDataReader>();

var provider = services.BuildServiceProvider();

var dataReader = provider.GetRequiredService<IDataReader>();

var data = await dataReader.ReadDataAsync();

;