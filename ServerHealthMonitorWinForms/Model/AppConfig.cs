using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerHealthMonitorWinForms.Model
{
    public class AppConfig
    {
        public HealthMonitorSettings HealthMonitor { get; set; } = new HealthMonitorSettings();
        public SmtpSettings Smtp { get; set; } = new SmtpSettings();

    }
}
