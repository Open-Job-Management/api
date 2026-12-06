using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Common.ConfigurationStructures;
using Common.ConfigurationStructures.SubStructures;

namespace AuxiliumSoftware.AuxiliumServices.AdministrationTools.Configuration;

internal static class ConfigurationHandler
{
    public const string ConfigPathArgument = "--config";
    public const string ConfigPathEnvironmentVariable = "OJM_CONFIG_FILE_PATH";

    public static (string? ConfigPath, string[] RemainingArgs) ExtractConfigPath(string[] args)
    {
        var argList = args.ToList();
        var index = argList.IndexOf(ConfigPathArgument);

        if (index != -1 && index + 1 < argList.Count)
        {
            var configPath = argList[index + 1];
            argList.RemoveRange(index, 2);
            return (configPath, argList.ToArray());
        }

        return (Environment.GetEnvironmentVariable(ConfigPathEnvironmentVariable), args);
    }

    public static (IConfiguration Raw, RootConfigurationStructure Typed) Load(string configPath)
    {
        if (!File.Exists(configPath))
            throw new FileNotFoundException($"Config file '{configPath}' does not exist.", configPath);

        var raw = new ConfigurationBuilder()
            .AddYamlFile(configPath, optional: false, reloadOnChange: false)
            .Build();

        var typed = raw.Get<RootConfigurationStructure>()
            ?? throw new InvalidOperationException($"Config file '{configPath}' is empty.");

        typed.Validate();

        return (raw, typed);
    }

    public static string BuildConnectionString(DatabasesMariaDbSubStructure mariaDb) =>
        new MySqlConnectionStringBuilder
        {
            Server = mariaDb.Host,
            Port = (uint)mariaDb.Port,
            Database = mariaDb.Database,
            UserID = mariaDb.Username,
            Password = mariaDb.Password,
            CharacterSet = "utf8mb4",
            Pooling = false,
        }.ConnectionString;
}
