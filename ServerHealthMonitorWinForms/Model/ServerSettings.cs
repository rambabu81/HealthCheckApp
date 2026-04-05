using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerHealthMonitorWinForms.Model
{
    public class ServerSettings
    {
        public List<MonitoredService> Services { get; set; } = new List<MonitoredService>();
    }
}
