using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using ServerHealthMonitorWinForms.Form;

namespace ServerHealthMonitorWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();

            services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.SetMinimumLevel(LogLevel.Information);
                logging.AddNLog();
            });

            services.AddSingleton<MainForm>();

            var serviceProvider = services.BuildServiceProvider();

            try
            {
                var logger = serviceProvider
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("Startup");

                logger.LogInformation("Application starting");

                Application.Run(serviceProvider.GetRequiredService<MainForm>());
            }
            catch (Exception ex)
            {
                var logger = serviceProvider
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("Startup");

                logger.LogError(ex, "Application stopped because of an unhandled exception");
                throw;
            }
            finally
            {
                NLog.LogManager.Shutdown();
            }
        }
    }
}