using Azure.Data.AppConfiguration;
using System.Net.Mime;

namespace SettingsManager.Api.Configurations;

public class AzAppConfigurationProvider(IConfiguration configuration) : IRemoteConfigurationProvider
{
    private ConfigurationClient Connection => new(configuration.GetConnectionString("AzAppConfiguration"));

    public async Task<string> GetSetting(string filter, CancellationToken cancellationToken)
    {
        var response = await Connection
             .GetConfigurationSettingAsync(filter, cancellationToken: cancellationToken);
        return response.Value.Value;
    }

    public async Task<Dictionary<string, string>> GetSettings(string filter, CancellationToken cancellationToken)
    {
        var selector = new SettingSelector { KeyFilter = filter, };
        var content = Connection
             .GetConfigurationSettingsAsync(selector, cancellationToken: cancellationToken)
             .ToBlockingEnumerable(cancellationToken);
        return content.ToDictionary(s => s.Key, s => s.Value);
    }

    public async Task CreateSettings(string filter, Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        foreach (var (Key, Value) in settings)
        {
            var newSetting = new ConfigurationSetting(Key, Value)
            {
                ContentType = MediaTypeNames.Application.Json,
            };
            await Connection.SetConfigurationSettingAsync(newSetting, cancellationToken: cancellationToken);
        }
    }
}

public interface IRemoteConfigurationProvider
{
    Task<string> GetSetting(string filter, CancellationToken cancellationToken);

    Task<Dictionary<string, string>> GetSettings(string filter, CancellationToken cancellationToken);

    Task CreateSettings(string filter, Dictionary<string, string> settings, CancellationToken cancellationToken);
}