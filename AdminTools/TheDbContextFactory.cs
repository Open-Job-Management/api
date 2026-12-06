using AuxiliumSoftware.AuxiliumServices.AdministrationTools.Configuration;
using Common.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AuxiliumSoftware.AuxiliumServices.AdministrationTools;

public class TheDbContextFactory : IDesignTimeDbContextFactory<TheDbContext>
{
    public TheDbContext CreateDbContext(string[] args)
    {
        var (configPath, _) = ConfigurationHandler.ExtractConfigPath(args);

        if (configPath is null)
        {
            throw new InvalidOperationException(
                $"The path for the config file must be given via  {ConfigurationHandler.ConfigPathArgument} <path> or the {ConfigurationHandler.ConfigPathEnvironmentVariable} environment variable."
            );
        }

        var (_, configuration) = ConfigurationHandler.Load(configPath);
        var connectionString = ConfigurationHandler.BuildConnectionString(configuration.Databases.MariaDb);

        var optionsBuilder = new DbContextOptionsBuilder<TheDbContext>();
        optionsBuilder.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString),
            b => b.MigrationsAssembly(typeof(TheDbContextFactory).Assembly.GetName().Name)
        );

        return new TheDbContext(optionsBuilder.Options);
    }
}
