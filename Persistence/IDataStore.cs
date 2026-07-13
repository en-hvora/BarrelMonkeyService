using BarrelMonkey.Api.Models;

namespace BarrelMonkey.Api.Persistence;

public interface IDataStore
{
    Task<AppData> ReadAsync(CancellationToken cancellationToken);
    Task SaveAsync(AppData data, CancellationToken cancellationToken);
}
