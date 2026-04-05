using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;
using NLog;

namespace ServerHealthMonitorWinForms.Model
{
    public class HealthMonitorService
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        private readonly AppConfig _config;
        private readonly HttpClient _httpClient;
        private readonly EmailNotifier _emailNotifier;
        private readonly Dictionary<string, bool> _previousState = new(StringComparer.OrdinalIgnoreCase);

        public HealthMonitorService(AppConfig config)
        {
            _config = config;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(Math.Max(5, _config.HealthMonitor.TimeoutSeconds))
            };
            _emailNotifier = new EmailNotifier(_config.Smtp);
        }

        public async Task<List<ServiceHealthStatus>> CheckAllAsync()
        {
            var results = new List<ServiceHealthStatus>();

            Logger.Info("Health check cycle started");

            foreach (var service in _config.HealthMonitor.Services)
            {
                var result = await CheckAsync(service);
                results.Add(result);

                var key = GetKey(service.Name, service.Environment);
                var hasPrevious = _previousState.TryGetValue(key, out var previousHealthy);

                if (!hasPrevious || previousHealthy != result.IsHealthy)
                {
                    var subject = result.IsHealthy
                        ? $"RECOVERED: {result.Name} [{result.Environment}]"
                        : $"DOWN: {result.Name} [{result.Environment}]";

                                var body =
            $@"Service: {result.Name}
            Environment: {result.Environment}
            Health URL: {result.HealthCheckUrl}
            Status: {(result.IsHealthy ? "Healthy" : "Unhealthy")}
            HTTP Code: {result.StatusCode}
            Checked At: {result.CheckedAtLocal:yyyy-MM-dd HH:mm:ss}
            Message: {result.Message}";

                    Logger.Warn("Status changed for {0} [{1}] -> {2}",
                        result.Name,
                        result.Environment,
                        result.IsHealthy ? "Healthy" : "Unhealthy");

                    await _emailNotifier.SendAsync(_config.HealthMonitor.NotificationEmails, subject, body);
                }

                _previousState[key] = result.IsHealthy;
            }

            Logger.Info("Health check cycle completed");
            return results;
        }

        private async Task<ServiceHealthStatus> CheckAsync(MonitoredService service)
        {
            var result = new ServiceHealthStatus
            {
                Name = service.Name,
                Environment = service.Environment,
                HealthCheckUrl = service.HealthCheckUrl,
                CheckedAtLocal = DateTime.Now,
                IsHealthy = false,
                StatusCode = 0,
                Message = "Unknown"
            };

            try
            {
                Logger.Info("Calling service {0} [{1}] - {2}",
                    service.Name,
                    service.Environment,
                    service.HealthCheckUrl);

                using var response = await _httpClient.GetAsync(service.HealthCheckUrl);

                result.StatusCode = (int)response.StatusCode;
                result.IsHealthy = response.IsSuccessStatusCode;

                var content = await response.Content.ReadAsStringAsync();
                result.Message = string.IsNullOrWhiteSpace(content)
                    ? response.ReasonPhrase ?? "No response"
                    : Truncate(content, 250);

                Logger.Info("Service result {0} [{1}] -> {2} HTTP {3}",
                    service.Name,
                    service.Environment,
                    result.IsHealthy ? "Success" : "Failed",
                    result.StatusCode);
            }
            catch (Exception ex)
            {
                result.IsHealthy = false;
                result.StatusCode = 0;
                result.Message = ex.Message;

                Logger.Error(ex, "Service check failed for {0} [{1}]",
                    service.Name,
                    service.Environment);
            }

            return result;
        }

        private static string GetKey(string name, string environment) => $"{name}__{environment}";
        private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }
}