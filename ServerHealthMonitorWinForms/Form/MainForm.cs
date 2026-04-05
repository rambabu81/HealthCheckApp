using ServerHealthMonitorWinForms.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerHealthMonitorWinForms.Form
{
    public class MainForm : Form
    {
        private readonly DataGridView _grid;
        private readonly Button _btnCheckNow;
        private readonly Label _lblLastRun;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly HealthMonitorService _monitorService;
        private readonly AppConfig _config;

        public MainForm()
        {
            Text = "Server Health Monitor";
            Width = 1100;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            _config = AppConfigLoader.Load("appsettings.json");

            var serverSettings = AppConfigLoader.LoadServerSettings("serversettings.json");
            _config.HealthMonitor.Services = serverSettings.Services;

            _monitorService = new HealthMonitorService(_config);

            _btnCheckNow = new Button
            {
                Text = "Check Now",
                Width = 120,
                Height = 35,
                Left = 20,
                Top = 15
            };
            _btnCheckNow.Click += async (s, e) => await RunHealthCheckAsync();

            _lblLastRun = new Label
            {
                Text = "Last Run: Not started",
                AutoSize = true,
                Left = 160,
                Top = 24
            };

            _grid = new DataGridView
            {
                Left = 20,
                Top = 60,
                Width = 1040,
                Height = 470,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            _grid.Columns.Add("Name", "Service Name");
            _grid.Columns.Add("Environment", "Environment");
            _grid.Columns.Add("Url", "Health Check URL");
            _grid.Columns.Add("Status", "Status");
            _grid.Columns.Add("StatusCode", "HTTP Code");
            _grid.Columns.Add("Message", "Message");
            _grid.Columns.Add("CheckedAt", "Last Checked");

            Controls.Add(_btnCheckNow);
            Controls.Add(_lblLastRun);
            Controls.Add(_grid);

            _timer = new System.Windows.Forms.Timer
            {
                Interval = Math.Max(1, _config.HealthMonitor.CheckIntervalMinutes) * 60 * 1000
            };
            _timer.Tick += async (s, e) => await RunHealthCheckAsync();

            Load += async (s, e) =>
            {
                SeedGrid();
                _timer.Start();
                await RunHealthCheckAsync();
            };

            FormClosing += (s, e) =>
            {
                _timer.Stop();
                _timer.Dispose();
            };
        }

        private void SeedGrid()
        {
            _grid.Rows.Clear();

            foreach (var service in _config.HealthMonitor.Services)
            {
                _grid.Rows.Add(
                    service.Name,
                    service.Environment,
                    service.HealthCheckUrl,
                    "Pending",
                    "",
                    "",
                    "");
            }
        }

        private async Task RunHealthCheckAsync()
        {
            _btnCheckNow.Enabled = false;

            try
            {
                var results = await _monitorService.CheckAllAsync();
                BindResults(results);
                _lblLastRun.Text = $"Last Run: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error while checking services: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _btnCheckNow.Enabled = true;
            }
        }

        private void BindResults(List<ServiceHealthStatus> results)
        {
            _grid.Rows.Clear();

            var sortedResults = results
                .OrderBy(x => x.IsHealthy ? 1 : 0)          // Failed first
                .ThenByDescending(x => x.CheckedAtLocal)    // Most recent first
                .ThenBy(x => x.Name)
                .ThenBy(x => x.Environment)
                .ToList();

            foreach (var item in sortedResults)
            {
                var statusText = item.IsHealthy ? "Success" : "Failed";

                var rowIndex = _grid.Rows.Add(
                    item.Name,
                    item.Environment,
                    item.HealthCheckUrl,
                    statusText,
                    item.StatusCode,
                    item.Message,
                    item.CheckedAtLocal.ToString("yyyy-MM-dd HH:mm:ss"));

                var row = _grid.Rows[rowIndex];
                row.DefaultCellStyle.BackColor = item.IsHealthy
                    ? Color.LightGreen
                    : Color.LightPink;
            }
        }
    }
}