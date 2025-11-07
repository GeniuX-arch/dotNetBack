using Microsoft.Extensions.Options;
using App.Configuration;

namespace App.Persistence;

public class AppDbContextFactory
{
    private readonly DbSettings _dbSettings;

    public AppDbContextFactory(IOptions<DbSettings> options)
    {
        _dbSettings = options.Value;
    }

    public string BuildConnectionString()
    {
        return $"Server={_dbSettings.Host};Port={_dbSettings.Port};Database={_dbSettings.Name};User={_dbSettings.User};Password={_dbSettings.Password};";
    }
}
