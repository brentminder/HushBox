using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;

namespace HushBox
{
    public static class ThemeManager
    {
        public enum ThemeMode
        {
            Dark,
            Light,
            Blue,
            Solarized
        }

        private class Settings
        {
            public ThemeMode Theme { get; set; } = ThemeMode.Dark;
        }

        private static readonly string _settingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HushBox");

        private static Settings _settings = new Settings();

        public static ThemeMode CurrentTheme => _settings.Theme;

        public static void Load()
        {
            try
            {
                var file = Path.Combine(_settingsPath, "settings.json");
                if (!File.Exists(file))
                {
                    _settings = new Settings();
                    return;
                }
                var json = File.ReadAllText(file);
                _settings = JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
            }
            catch
            {
                _settings = new Settings();
            }
        }

        public static void SetTheme(ThemeMode mode)
        {
            _settings.Theme = mode;
            Save();
        }

        private static void Save()
        {
            try
            {
                Directory.CreateDirectory(_settingsPath);
                var file = Path.Combine(_settingsPath, "settings.json");
                var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(file, json);
            }
            catch
            {
                // ignore
            }
        }

        public static void ApplyTheme(Control root)
        {
            if (root == null) return;

            Color back, fore, buttonBack, buttonFore, border;

            switch (CurrentTheme)
            {
                case ThemeMode.Light:
                    back = Color.White;
                    fore = Color.Black;
                    buttonBack = Color.FromArgb(240, 240, 240);
                    buttonFore = Color.Black;
                    border = Color.FromArgb(200, 200, 200);
                    break;
                case ThemeMode.Blue:
                    back = Color.FromArgb(235, 245, 255);
                    fore = Color.FromArgb(10, 25, 45);
                    buttonBack = Color.FromArgb(200, 225, 255);
                    buttonFore = Color.FromArgb(10, 25, 45);
                    border = Color.FromArgb(120, 170, 210);
                    break;
                case ThemeMode.Solarized:
                    back = Color.FromArgb(0xFDF6E3);
                    fore = Color.FromArgb(0x657B83);
                    buttonBack = Color.FromArgb(0xEEE8D5);
                    buttonFore = Color.FromArgb(0x657B83);
                    border = Color.FromArgb(0x93A1A1);
                    break;
                case ThemeMode.Dark:
                default:
                    back = Color.FromArgb(30, 30, 30);
                    fore = Color.White;
                    buttonBack = Color.FromArgb(50, 50, 50);
                    buttonFore = Color.White;
                    border = Color.FromArgb(80, 80, 80);
                    break;
            }

            void ApplyTo(Control c)
            {
                try
                {
                    c.BackColor = back;
                    c.ForeColor = fore;

                    if (c is Button btn)
                    {
                        btn.BackColor = buttonBack;
                        btn.ForeColor = buttonFore;
                        try { btn.FlatAppearance.BorderColor = border; } catch { }
                    }

                    if (c is Label lbl)
                    {
                        lbl.BackColor = back;
                        lbl.ForeColor = fore;
                    }

                    if (c is TableLayoutPanel tl)
                    {
                        tl.BackColor = back;
                    }

                    if (c is ContextMenuStrip cms)
                    {
                        cms.BackColor = back;
                        cms.ForeColor = fore;
                        foreach (ToolStripItem it in cms.Items)
                        {
                            it.BackColor = back;
                            it.ForeColor = fore;
                            if (it is ToolStripMenuItem m)
                            {
                                foreach (ToolStripItem sub in m.DropDownItems)
                                {
                                    sub.BackColor = back;
                                    sub.ForeColor = fore;
                                }
                            }
                        }
                    }

                    // propagate to child controls
                    foreach (Control child in c.Controls)
                    {
                        ApplyTo(child);
                    }
                }
                catch
                {
                    // ignore individual control failures
                }
            }

            // If root is a Form, also apply to MainMenu/Context menus if present
            ApplyTo(root);

            if (root is Form f && f.ContextMenuStrip != null)
            {
                try
                {
                    f.ContextMenuStrip.BackColor = back;
                    f.ContextMenuStrip.ForeColor = fore;
                }
                catch { }
            }
        }
    }
}
