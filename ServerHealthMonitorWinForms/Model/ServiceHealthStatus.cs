using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerHealthMonitorWinForms.Model
{
    public class ServiceHealthStatus
    {
        public string Name { get; set; } = string.Empty;
        public string Environment { get; set; } = string.Empty;
        public string HealthCheckUrl { get; set; } = string.Empty;
        public bool IsHealthy { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CheckedAtLocal { get; set; }
    }
}
