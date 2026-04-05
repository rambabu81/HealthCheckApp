using System;
using System.IO;
using System.Text.Json;

namespace ServerHealthMonitorWinForms.Model
{
    public static class AppConfigLoader
    {
        public static AppConfig Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Configuration file not found: {filePath}");
            }

            var json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var config = JsonSerializer.Deserialize<AppConfig>(json, options);

            if (config == null)
            {
                throw new InvalidOperationException("Unable to read appsettings.json.");
            }

            return config;
        }

        public static ServerSettings LoadServerSettings(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Configuration file not found: {filePath}");
            }

            var json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var config = JsonSerializer.Deserialize<ServerSettings>(json, options);

            if (config == null)
            {
                throw new InvalidOperationException("Unable to read serversettings.json.");
            }

            return config;
        }
    }
}