using System;
using System.Threading;
using System.Windows.Forms;

namespace HushBox
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            bool created;
            using (var mutex = new Mutex(true, "HushBox_SingleInstance_Mutex", out created))
            {
                if (!created)
                {
                    // Another instance is running
                    MessageBox.Show("HushBox is already running.", "HushBox", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.SetHighDpiMode(HighDpiMode.SystemAware);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}
