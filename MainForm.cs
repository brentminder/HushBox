using System;
using System.Drawing;
using System.Windows.Forms;

using Timer = System.Windows.Forms.Timer;

namespace HushBox
{
    public class MainForm : Form
    {
        private readonly ContextMenuStrip _trayMenu;
        private readonly Button _btn30;
        private readonly Button _btn60;
        private readonly Button _btn90;
        private readonly Button _btn120;
        private readonly Button _btnPlus30;
        private readonly Button _btnMuteToggle;
        private readonly Label _lblCountdown;
        private readonly Timer _timer;
        private DateTime? _expiresAt;
        private bool _sessionActive;
        private float _previousVolume = 1f;
        private bool _previousMute = false;
        private readonly NotifyIcon _trayIcon;

        public MainForm() {
            InitializeComponent();

            Text = "HushBox";
            ClientSize = new Size(420, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Font = new Font("Segoe UI Variable", 10f, FontStyle.Regular, GraphicsUnit.Point);

            // Docking is processed in reverse z-order (last added docks first),
            // so the Fill-docked panel must be added before the Top-docked label
            // to prevent the label from overlapping the button grid.
            var panel = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            _btn30 = MakeButton("30s", Btn30_Click);
            _btn60 = MakeButton("60s", Btn60_Click);
            _btn90 = MakeButton("90s", Btn90_Click);
            _btn120 = MakeButton("120s", Btn120_Click);
            _btnPlus30 = MakeButton("+30s", BtnPlus30_Click);
            _btnMuteToggle = MakeButton("Mute Toggle", BtnMuteToggle_Click);

            panel.Controls.Add(_btn30, 0, 0);
            panel.Controls.Add(_btn60, 1, 0);
            panel.Controls.Add(_btn90, 2, 0);
            panel.Controls.Add(_btn120, 0, 1);
            panel.Controls.Add(_btnPlus30, 1, 1);
            panel.Controls.Add(_btnMuteToggle, 2, 1);

            Controls.Add(panel);

            _lblCountdown = new Label {
                Text = "Ready",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font.FontFamily, 18f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 72
            };

            Controls.Add(_lblCountdown);

            _timer = new Timer { Interval = 500 };
            _timer.Tick += Timer_Tick;

            // Tray icon
            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = SystemIcons.Application;
            _trayIcon.Text = "HushBox";
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Mute 30s", null, (s, e) => StartSession(TimeSpan.FromSeconds(30)));
            _trayMenu.Items.Add("Mute 60s", null, (s, e) => StartSession(TimeSpan.FromSeconds(60)));
            _trayMenu.Items.Add("Mute 90s", null, (s, e) => StartSession(TimeSpan.FromSeconds(90)));
            _trayMenu.Items.Add("Mute 120s", null, (s, e) => StartSession(TimeSpan.FromSeconds(120)));
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add("+30s", null, (s, e) => ExtendSession(TimeSpan.FromSeconds(30)));
            _trayMenu.Items.Add("Cancel", null, (s, e) => CancelSession());
            _trayMenu.Items.Add(new ToolStripSeparator());

            // Theme submenu
            var themeMenu = new ToolStripMenuItem("Theme");
            var darkItem = new ToolStripMenuItem("Dark") { Tag = ThemeManager.ThemeMode.Dark };
            var lightItem = new ToolStripMenuItem("Light") { Tag = ThemeManager.ThemeMode.Light };
            var blueItem = new ToolStripMenuItem("Blue") { Tag = ThemeManager.ThemeMode.Blue };
            var solarizedItem = new ToolStripMenuItem("Solarized") { Tag = ThemeManager.ThemeMode.Solarized };
            darkItem.Click += ThemeMenuItem_Click;
            lightItem.Click += ThemeMenuItem_Click;
            blueItem.Click += ThemeMenuItem_Click;
            solarizedItem.Click += ThemeMenuItem_Click;
            themeMenu.DropDownItems.Add(darkItem);
            themeMenu.DropDownItems.Add(lightItem);
            themeMenu.DropDownItems.Add(blueItem);
            themeMenu.DropDownItems.Add(solarizedItem);
            _trayMenu.Items.Add(themeMenu);

            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add("Open HushBox", null, (s, e) => ShowWindow());
            _trayMenu.Items.Add("Quit", null, (s, e) => ExitApplication());

            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += (s, e) => ShowWindow();

            // Load and apply theme (defaults to Dark)
            ThemeManager.Load();
            ThemeManager.ApplyTheme(this);
            UpdateThemeMenuChecks();

            FormClosing += MainForm_FormClosing;
            Shown += MainForm_Shown;
        }

        private Button MakeButton(string text, EventHandler onClick) {
            var b = new Button {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                Font = new Font(Font.FontFamily, 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat
            };
            b.FlatAppearance.BorderColor = SystemColors.ControlDark;
            b.Click += onClick;
            return b;
        }

        private void MainForm_Shown(object? sender, EventArgs e) {
            HotkeyManager.RegisterHotkeys(this);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) {
            // minimize to tray instead of closing
            if (e.CloseReason == CloseReason.UserClosing) {
                e.Cancel = true;
                Hide();
                _trayIcon.ShowBalloonTip(1000, "HushBox", "HushBox is running in the tray. F9 toggles mute. F10 cancels timer.", ToolTipIcon.Info);
            }
            else {
                HotkeyManager.UnregisterHotkeys(this);
                _trayIcon.Dispose();
            }
        }

        private void ShowWindow() {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void ExitApplication() {
            HotkeyManager.UnregisterHotkeys(this);
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            Application.Exit();
        }

        private void Btn30_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(30));
        private void Btn60_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(60));
        private void Btn90_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(90));
        private void Btn120_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(120));
        private void BtnPlus30_Click(object? sender, EventArgs e) => ExtendSession(TimeSpan.FromSeconds(30));
        private void BtnMuteToggle_Click(object? sender, EventArgs e) => ToggleImmediateMute();

        private void ThemeMenuItem_Click(object? sender, EventArgs e) {
            if (sender is ToolStripMenuItem item && item.Tag is ThemeManager.ThemeMode mode) {
                ThemeManager.SetTheme(mode);
                ThemeManager.ApplyTheme(this);
                UpdateThemeMenuChecks();
            }
        }

        private void UpdateThemeMenuChecks() {
            if (_trayMenu == null)
                return;
            foreach (ToolStripItem it in _trayMenu.Items) {
                if (it is ToolStripMenuItem menu && menu.Text == "Theme") {
                    foreach (ToolStripItem sub in menu.DropDownItems) {
                        if (sub is ToolStripMenuItem mi && mi.Tag is ThemeManager.ThemeMode m) {
                            mi.Checked = m == ThemeManager.CurrentTheme;
                        }
                    }
                    break;
                }
            }
        }

        private void ToggleImmediateMute() {
            var isMuted = AudioService.GetMute();
            if (isMuted) {
                AudioService.SetMute(false);
                _lblCountdown.Text = "Unmuted";
                CancelSession();
            }
            else {
                // store snapshot and mute
                _previousMute = isMuted;
                _previousVolume = AudioService.GetMasterVolume();
                AudioService.SetMute(true);
                _lblCountdown.Text = "Muted (manual)";
            }
        }

        private void StartSession(TimeSpan duration) {
            // snapshot
            _previousMute = AudioService.GetMute();
            _previousVolume = AudioService.GetMasterVolume();
            AudioService.SetMute(true);
            _expiresAt = DateTime.Now.Add(duration);
            _sessionActive = true;
            _timer.Start();
            UpdateLabel();
        }

        private void ExtendSession(TimeSpan add) {
            if (_sessionActive && _expiresAt.HasValue) {
                _expiresAt = _expiresAt.Value.Add(add);
            }
            else {
                StartSession(add);
            }
            UpdateLabel();
        }

        private void CancelSession() {
            if (!_sessionActive)
                return;
            _sessionActive = false;
            _timer.Stop();
            // restore
            AudioService.SetMasterVolume(_previousVolume);
            AudioService.SetMute(_previousMute);
            _lblCountdown.Text = "Cancelled - restored";
            _expiresAt = null;
        }

        private void UpdateLabel() {
            if (_sessionActive && _expiresAt.HasValue) {
                var left = _expiresAt.Value - DateTime.Now;
                _lblCountdown.Text = $"Muted — {Math.Ceiling(left.TotalSeconds)}s";
            }
        }

        private void Timer_Tick(object? sender, EventArgs e) {
            if (!_sessionActive || !_expiresAt.HasValue) {
                return;
            }

            var left = _expiresAt.Value - DateTime.Now;
            if (left <= TimeSpan.Zero) {
                // restore
                _sessionActive = false;
                _timer.Stop();
                AudioService.SetMasterVolume(_previousVolume);
                AudioService.SetMute(_previousMute);
                _lblCountdown.Text = "Restored";
                _expiresAt = null;
                return;
            }

            _lblCountdown.Text = $"Muted — {Math.Ceiling(left.TotalSeconds)}s";
        }

        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            SuspendLayout();
            // 
            // MainForm
            // 
            ClientSize = new Size(284, 261);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "MainForm";
            ResumeLayout(false);

        }

        protected override void WndProc(ref Message m) {
            base.WndProc(ref m);
            if (HotkeyManager.IsHotkeyMessage(m, out var id)) {
                if (id == 1) // F9
                {
                    // Toggle: if muted currently due to session, unmute and cancel
                    if (_sessionActive) {
                        CancelSession();
                    }
                    else {
                        ToggleImmediateMute();
                    }
                }
                else if (id == 2) // F10
                {
                    CancelSession();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == Keys.Escape) {
                ExitApplication();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
