using System.Diagnostics;
using System.Text.Json;
using System.Windows.Forms;


namespace LogSyncAgent
{

    public partial class FormLogSyncAgent : Form
    {
        int remainingSeconds = 0;
        bool isFirstSync = true;

        public FormLogSyncAgent()
        {
            InitializeComponent();


        }

        private void btnChoseLogLocal_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục Log";
                fbd.ShowNewFolderButton = true;

                if (Directory.Exists(txtSource.Text))
                {
                    fbd.SelectedPath = txtSource.Text;
                }

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = fbd.SelectedPath;

                    SaveConfig(); // ✅ LƯU NGAY KHI CHỌN
                }
            }
        }

        private void FormLogSyncAgent_Load(object sender, EventArgs e)
        {
            string pcName = Environment.MachineName;
            lblPCName.Text = pcName;

            btnStop.Enabled = false;
            string configFile = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "config.json"
    );

            if (!File.Exists(configFile))
            {
                MessageBox.Show("Không tìm thấy config.json");
                return;
            }

            string json = File.ReadAllText(configFile);
            AppConfig config = JsonSerializer.Deserialize<AppConfig>(json);

            txtSource.Text = config.SourcePath;
            txtServer.Text = config.ServerPath;
            // ✅ LOAD SỐ PHÚT
            numMinute.Value = config.SyncMinutes;
        }
        private async void btnSync_Click(object sender, EventArgs e)
        {
            btnSync.Enabled = false;
            await DoSyncAsync();
            btnSync.Enabled = true;
        }




        private void btnStart_Click(object sender, EventArgs e)
        {
            int minutes = (int)numMinute.Value;
            btnStop.Enabled = true;
            btnStart.Enabled = false;
            this.BackColor = Color.LightGreen;
            remainingSeconds = minutes * 60;
            lblCountDown.Text = FormatTime(remainingSeconds);

            this.btnSync_Click(this, EventArgs.Empty); // ⏯ BẮT ĐẦU SYNC NGAY
            timerSync.Interval = 1000; // 1 giây
            timerSync.Start();
            lblStatus.Text = $"▶ Auto Sync  mỗi {minutes} phút";

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            btnStop.Enabled = false;
            btnStart.Enabled = true;
            this.BackColor = Color.LightGray;
            timerSync.Stop();
            lblCountDown.Text = "--:--";
            lblStatus.Text = "⏹ Đã dừng Auto Sync";
            lblStatus.ForeColor = Color.Red;


        }

        private async void timerSync_Tick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                lblCountDown.Text = FormatTime(remainingSeconds);
                return;
            }

            timerSync.Stop();

            await DoSyncAsync();

            int minutes = (int)numMinute.Value;
            remainingSeconds = minutes * 60;
            lblCountDown.Text = FormatTime(remainingSeconds);

            timerSync.Start();
        }





        private void FormLogSyncAgent_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveConfig();

        }


        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>
        private void SaveConfig()
        {
            AppConfig config = new AppConfig
            {
                SourcePath = txtSource.Text,
                ServerPath = txtServer.Text,
                SyncMinutes = (int)numMinute.Value   // ✅ LƯU
            };

            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText("config.json", json);
        }
        bool CheckServer(string path)
        {
            try
            {
                return Directory.Exists(path);
            }
            catch
            {
                return false;
            }
        }

        string FormatTime(int totalSeconds)
        {
            int min = totalSeconds / 60;
            int sec = totalSeconds % 60;
            return $"{min:D2}:{sec:D2}";
        }
        void WriteSyncLog(string message)
        {
            try
            {
                string logDir = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "AppLog"
                );

                Directory.CreateDirectory(logDir);

                string logFile = Path.Combine(logDir, "sync.log");

                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
                File.AppendAllText(logFile, line + Environment.NewLine);
            }
            catch { }
        }
        void SyncAppLogToServer()
        {
            try
            {
                string localLogDir = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "AppLog"
                );

                string serverLogDir = Path.Combine(
                    txtServer.Text,
                    "AppLog",
                    Environment.MachineName
                );

                Directory.CreateDirectory(serverLogDir);

                string args =
                    $"\"{localLogDir}\" \"{serverLogDir}\" " +
                    "sync.log /R:1 /W:1 /NFL /NDL";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "robocopy",
                    Arguments = args,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };

                Process p = Process.Start(psi);
                p.WaitForExit();
            }
            catch { }
        }
        bool RunRobocopySafe(out int copiedFiles)
        {
            copiedFiles = 0;

            try
            {
                string dest = Path.Combine(
                    txtServer.Text,
                    Environment.MachineName
                );

                Directory.CreateDirectory(dest);

                string roboLog = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "AppLog",
                    "robocopy.log"
                );

                string args =
                    $"\"{txtSource.Text}\" \"{dest}\" " +
                    "/E /XO /R:1 /W:1 /NFL /NDL " +
                    $"/LOG:\"{roboLog}\"";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "robocopy",
                    Arguments = args,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };

                Process p = Process.Start(psi);
                p.WaitForExit();

                copiedFiles = ParseRobocopyLog(roboLog);

                WriteSyncLog($"END | ExitCode={p.ExitCode} | Files={copiedFiles}");

                return p.ExitCode < 8;
            }
            catch (Exception ex)
            {
                WriteSyncLog("ERROR | " + ex.Message);
                return false;
            }
        }


        static int ParseRobocopyLog(string logFile)
        {
            if (!File.Exists(logFile))
                return 0;

            foreach (string line in File.ReadLines(logFile))
            {
                string s = line.Trim();

                // Bắt dòng Files :
                if (s.StartsWith("Files :") || s.StartsWith("Files:"))
                {
                    // Tách theo khoảng trắng
                    string[] parts = s.Split(
                        new[] { ' ' },
                        StringSplitOptions.RemoveEmptyEntries
                    );

                    // Format chuẩn:
                    // Files : Total Copied Skipped Mismatch Failed Extras
                    if (parts.Length >= 4)
                    {
                        if (int.TryParse(
                                parts[2].Replace(",", ""),
                                out int copied))
                        {
                            return copied;
                        }
                    }
                }
            }
            return 0;
        }

        private async Task DoSyncAsync()
        {
            lblStatus.Text = "Đang đồng bộ...";

            WriteSyncLog("START | Sync");

            int fileCount = 0;
            bool ok = await Task.Run(() => RunRobocopySafe(out fileCount));

            SyncAppLogToServer();

            if (ok)
            {
                string time = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                lblStatus.Text = $"✓ Sync OK {time}";
                lblStatus.ForeColor = Color.Green;

                WriteSyncLog($"OK | Sync | Time={time}");
                lblFileCount.Text = $"Files Copied: {fileCount}";
            }
            else
            {
                lblStatus.Text = "✗ Sync ERROR ";
                WriteSyncLog("ERROR | Sync");
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void lblPCName_Click(object sender, EventArgs e)
        {

        }
    }
}
