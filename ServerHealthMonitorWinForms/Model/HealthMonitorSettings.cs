using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerHealthMonitorWinForms.Model
{
    public class HealthMonitorSettings
    {
        public int CheckIntervalMinutes { get; set; } = 5;
        public int TimeoutSeconds { get; set; } = 15;
        public List<string> NotificationEmails { get; set; } = new List<string>();
        public List<MonitoredService> Services { get; set; } = new List<MonitoredService>();
    }
}
