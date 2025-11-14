using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MacroApp
{
    public partial class MainForm : Form
    {
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private const uint KEYEVENTF_KEYDOWN = 0x0000;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        private class KeyConfig
        {
            public string Name { get; set; } = "";
            public byte VirtualKey { get; set; }
            public CheckBox CheckBox { get; set; } = null!;
            public NumericUpDown TimingControl { get; set; } = null!;
        }

        private List<KeyConfig> keyConfigs = new List<KeyConfig>();
        private bool isRunning = false;
        private CancellationTokenSource? cancellationTokenSource;
        private Button startStopButton = null!;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Macro App";
            this.Size = new Size(500, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title Label
            Label titleLabel = new Label
            {
                Text = "Macro Key Presser",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(460, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            // Start/Stop Button
            startStopButton = new Button
            {
                Text = "START",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(150, 70),
                Size = new Size(200, 50),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat
            };
            startStopButton.Click += StartStopButton_Click;
            this.Controls.Add(startStopButton);

            // Keys Panel
            Panel keysPanel = new Panel
            {
                Location = new Point(20, 140),
                Size = new Size(460, 410),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };
            this.Controls.Add(keysPanel);

            // Header
            Label headerLabel = new Label
            {
                Text = "Key                    Enabled          Interval (ms)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(420, 25)
            };
            keysPanel.Controls.Add(headerLabel);

            // Define keys
            var keys = new[]
            {
                new { Name = "A", VK = 0x41 },
                new { Name = "B", VK = 0x42 },
                new { Name = "C", VK = 0x43 },
                new { Name = "D", VK = 0x44 },
                new { Name = "E", VK = 0x45 },
                new { Name = "F", VK = 0x46 },
                new { Name = "G", VK = 0x47 },
                new { Name = "H", VK = 0x48 },
                new { Name = "I", VK = 0x49 },
                new { Name = "J", VK = 0x4A },
                new { Name = "K", VK = 0x4B },
                new { Name = "L", VK = 0x4C },
                new { Name = "M", VK = 0x4D },
                new { Name = "N", VK = 0x4E },
                new { Name = "O", VK = 0x4F },
                new { Name = "P", VK = 0x50 },
                new { Name = "Q", VK = 0x51 },
                new { Name = "R", VK = 0x52 },
                new { Name = "S", VK = 0x53 },
                new { Name = "T", VK = 0x54 },
                new { Name = "U", VK = 0x55 },
                new { Name = "V", VK = 0x56 },
                new { Name = "W", VK = 0x57 },
                new { Name = "X", VK = 0x58 },
                new { Name = "Y", VK = 0x59 },
                new { Name = "Z", VK = 0x5A },
                new { Name = "Space", VK = 0x20 },
                new { Name = "Enter", VK = 0x0D },
                new { Name = "Shift", VK = 0x10 },
                new { Name = "Ctrl", VK = 0x11 },
                new { Name = "Alt", VK = 0x12 },
                new { Name = "Tab", VK = 0x09 },
                new { Name = "Escape", VK = 0x1B },
                new { Name = "F1", VK = 0x70 },
                new { Name = "F2", VK = 0x71 },
                new { Name = "F3", VK = 0x72 },
                new { Name = "F4", VK = 0x73 },
                new { Name = "F5", VK = 0x74 },
                new { Name = "F6", VK = 0x75 },
                new { Name = "F7", VK = 0x76 },
                new { Name = "F8", VK = 0x77 },
                new { Name = "F9", VK = 0x78 },
                new { Name = "F10", VK = 0x79 },
                new { Name = "F11", VK = 0x7A },
                new { Name = "F12", VK = 0x7B },
                new { Name = "0", VK = 0x30 },
                new { Name = "1", VK = 0x31 },
                new { Name = "2", VK = 0x32 },
                new { Name = "3", VK = 0x33 },
                new { Name = "4", VK = 0x34 },
                new { Name = "5", VK = 0x35 },
                new { Name = "6", VK = 0x36 },
                new { Name = "7", VK = 0x37 },
                new { Name = "8", VK = 0x38 },
                new { Name = "9", VK = 0x39 }
            };

            int yPos = 45;
            foreach (var key in keys)
            {
                // Key label
                Label keyLabel = new Label
                {
                    Text = key.Name,
                    Location = new Point(10, yPos + 2),
                    Size = new Size(100, 20),
                    Font = new Font("Segoe UI", 9)
                };
                keysPanel.Controls.Add(keyLabel);

                // Checkbox
                CheckBox checkBox = new CheckBox
                {
                    Location = new Point(160, yPos),
                    Size = new Size(20, 20)
                };
                keysPanel.Controls.Add(checkBox);

                // Timing control
                NumericUpDown timingControl = new NumericUpDown
                {
                    Location = new Point(250, yPos),
                    Size = new Size(120, 20),
                    Minimum = 10,
                    Maximum = 999999,
                    Value = 1000,
                    DecimalPlaces = 0,
                    Font = new Font("Segoe UI", 9)
                };
                keysPanel.Controls.Add(timingControl);

                keyConfigs.Add(new KeyConfig
                {
                    Name = key.Name,
                    VirtualKey = (byte)key.VK,
                    CheckBox = checkBox,
                    TimingControl = timingControl
                });

                yPos += 30;
            }
        }

        private bool IsAppWindowActive()
        {
            IntPtr activeWindow = GetForegroundWindow();
            return activeWindow == this.Handle;
        }

        private void StartStopButton_Click(object? sender, EventArgs e)
        {
            if (!isRunning)
            {
                StartMacro();
            }
            else
            {
                StopMacro();
            }
        }

        private void StartMacro()
        {
            var enabledKeys = keyConfigs.FindAll(k => k.CheckBox.Checked);
            
            if (enabledKeys.Count == 0)
            {
                MessageBox.Show("Please select at least one key to press!", "No Keys Selected", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isRunning = true;
            startStopButton.Text = "STOP";
            startStopButton.BackColor = Color.LightCoral;

            cancellationTokenSource = new CancellationTokenSource();
            var token = cancellationTokenSource.Token;

            // Start a task for each enabled key
            foreach (var keyConfig in enabledKeys)
            {
                Task.Run(async () =>
                {
                    while (!token.IsCancellationRequested)
                    {
                        try
                        {
                            // Only press keys if the app window is NOT active (in background)
                            if (!IsAppWindowActive())
                            {
                                // Press key
                                keybd_event(keyConfig.VirtualKey, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
                                await Task.Delay(50, token);
                                keybd_event(keyConfig.VirtualKey, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
                            }

                            // Wait for the specified interval
                            int interval = (int)keyConfig.TimingControl.Value;
                            await Task.Delay(interval, token);
                        }
                        catch (TaskCanceledException)
                        {
                            break;
                        }
                    }
                }, token);
            }
        }

        private void StopMacro()
        {
            isRunning = false;
            cancellationTokenSource?.Cancel();
            cancellationTokenSource?.Dispose();
            cancellationTokenSource = null;

            startStopButton.Text = "START";
            startStopButton.BackColor = Color.LightGreen;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopMacro();
            base.OnFormClosing(e);
        }
    }
}
