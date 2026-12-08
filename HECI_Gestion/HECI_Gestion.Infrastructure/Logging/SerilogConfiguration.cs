using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace HECI_Gestion.Infrastructure.Logging;

public static class SerilogConfiguration
{
    public static IHostBuilder UseHeciSerilog(this IHostBuilder hostBuilder, string dossierJournaux)
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            var cheminJournal = Path.Combine(dossierJournaux, "heci-.log");

            configuration
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "HECI Gestion V3")
                .WriteTo.File(
                    path: cheminJournal,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}");
        });
    }
}
