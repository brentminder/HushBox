using System;
using System.Drawing;
using System.Windows.Forms;

using Timer = System.Windows.Forms.Timer;

namespace HushBox
{
    public class MainForm : Form
    {
        private readonly ToolStripMenuItem _themeMenu;
        private readonly Button _btn30;
        private readonly Button _btn60;
        private readonly Button _btn90;
        private readonly Button _btn120;
        private readonly Button _btnPlus1;
        private readonly Button _btnPlus5;
        private readonly Button _btnPlus30;
        private readonly Button _btnMuteToggle;
        private readonly Label _lblCountdown;
        private readonly Timer _timer;
        private DateTime? _expiresAt;
        private bool _sessionActive;
        private float _previousVolume = 1f;
        private bool _previousMute = false;

        public MainForm() {
            InitializeComponent();

            Text = "HushBox";
            ClientSize = new Size(560, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Font = new Font("Segoe UI Variable", 10f, FontStyle.Regular, GraphicsUnit.Point);

            // Docking is processed in reverse z-order (last added docks first),
            // so the Fill-docked panel must be added before the Top-docked label
            // to prevent the label from overlapping the button grid.
            var panel = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            _btn30 = MakeButton("0:30", Btn30_Click);
            _btn60 = MakeButton("1:00", Btn60_Click);
            _btn90 = MakeButton("1:30", Btn90_Click);
            _btn120 = MakeButton("2:00", Btn120_Click);
            _btnPlus1 = MakeButton("+0:01", BtnPlus1_Click);
            _btnPlus5 = MakeButton("+0:05", BtnPlus5_Click);
            _btnPlus30 = MakeButton("+0:30", BtnPlus30_Click);
            _btnMuteToggle = MakeButton("Mute Toggle", BtnMuteToggle_Click);

            panel.Controls.Add(_btn30, 0, 0);
            panel.Controls.Add(_btn60, 1, 0);
            panel.Controls.Add(_btn90, 2, 0);
            panel.Controls.Add(_btn120, 3, 0);
            panel.Controls.Add(_btnPlus1, 0, 1);
            panel.Controls.Add(_btnPlus5, 1, 1);
            panel.Controls.Add(_btnPlus30, 2, 1);
            panel.Controls.Add(_btnMuteToggle, 3, 1);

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

            var menuStrip = new MenuStrip();
            _themeMenu = new ToolStripMenuItem("Theme");
            var darkItem = new ToolStripMenuItem("Dark") { Tag = ThemeManager.ThemeMode.Dark };
            var lightItem = new ToolStripMenuItem("Light") { Tag = ThemeManager.ThemeMode.Light };
            var blueItem = new ToolStripMenuItem("Blue") { Tag = ThemeManager.ThemeMode.Blue };
            var solarizedItem = new ToolStripMenuItem("Solarized") { Tag = ThemeManager.ThemeMode.Solarized };
            darkItem.Click += ThemeMenuItem_Click;
            lightItem.Click += ThemeMenuItem_Click;
            blueItem.Click += ThemeMenuItem_Click;
            solarizedItem.Click += ThemeMenuItem_Click;
            _themeMenu.DropDownItems.Add(darkItem);
            _themeMenu.DropDownItems.Add(lightItem);
            _themeMenu.DropDownItems.Add(blueItem);
            _themeMenu.DropDownItems.Add(solarizedItem);
            menuStrip.Items.Add(_themeMenu);
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);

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
            HotkeyManager.UnregisterHotkeys(this);
        }

        private void ExitApplication() {
            Close();
        }

        private void Btn30_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(30));
        private void Btn60_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(60));
        private void Btn90_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(90));
        private void Btn120_Click(object? sender, EventArgs e) => StartSession(TimeSpan.FromSeconds(120));
        private void BtnPlus1_Click(object? sender, EventArgs e) => ExtendSession(TimeSpan.FromSeconds(1));
        private void BtnPlus5_Click(object? sender, EventArgs e) => ExtendSession(TimeSpan.FromSeconds(5));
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
            foreach (ToolStripItem sub in _themeMenu.DropDownItems) {
                if (sub is ToolStripMenuItem item && item.Tag is ThemeManager.ThemeMode mode) {
                    item.Checked = mode == ThemeManager.CurrentTheme;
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
            // Only snapshot when no session is active; while one is running, audio is already
            // muted by us, so re-snapshotting would overwrite the original state to "muted".
            if (!_sessionActive) {
                _previousMute = AudioService.GetMute();
                _previousVolume = AudioService.GetMasterVolume();
            }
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

        private static string FormatCountdown(TimeSpan left) {
            var totalSeconds = (int)Math.Ceiling(left.TotalSeconds);
            return $"{totalSeconds / 60}:{totalSeconds % 60:00}";
        }

        private void UpdateLabel() {
            if (_sessionActive && _expiresAt.HasValue) {
                var left = _expiresAt.Value - DateTime.Now;
                _lblCountdown.Text = $"Muted — {FormatCountdown(left)}";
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
                WindowState = FormWindowState.Minimized;
                return;
            }

            _lblCountdown.Text = $"Muted — {FormatCountdown(left)}";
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
