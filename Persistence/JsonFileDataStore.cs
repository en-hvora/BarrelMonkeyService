using System.Text.Json;

namespace BarrelMonkey.Api.Persistence;

public sealed class JsonFileDataStore(IWebHostEnvironment environment, ILogger<JsonFileDataStore> logger) : IDataStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _dataFilePath = Path.Combine(environment.ContentRootPath, "data", "barrel-monkey-data.json");

    public async Task<AppData> ReadAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadUnlockedAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAsync(AppData data, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_dataFilePath)!);

            var tempPath = $"{_dataFilePath}.tmp";
            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, data, SerializerOptions, cancellationToken);
            }

            File.Copy(tempPath, _dataFilePath, overwrite: true);
            File.Delete(tempPath);
            logger.LogInformation("Persisted {BarrelCount} barrels and {MonkeyCount} monkeys to {DataFilePath}",
                data.Barrels.Count,
                data.Monkeys.Count,
                _dataFilePath);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<AppData> ReadUnlockedAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_dataFilePath))
        {
            logger.LogInformation("Data file not found at {DataFilePath}; starting with empty store", _dataFilePath);
            return new AppData();
        }

        await using var stream = File.OpenRead(_dataFilePath);
        var data = await JsonSerializer.DeserializeAsync<AppData>(stream, SerializerOptions, cancellationToken);
        return data ?? new AppData();
    }
}
