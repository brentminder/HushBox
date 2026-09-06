using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HushBox
{
    internal static class HotkeyManager
    {
        private const int WM_HOTKEY = 0x0312;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public static void RegisterHotkeys(Form form)
        {
            var handle = form.Handle;
            // F9 = VK_F9 (0x78), F10 = VK_F10 (0x79)
            RegisterHotKey(handle, 1, 0, 0x78);
            RegisterHotKey(handle, 2, 0, 0x79);
        }

        public static void UnregisterHotkeys(Form form)
        {
            var handle = form.Handle;
            UnregisterHotKey(handle, 1);
            UnregisterHotKey(handle, 2);
        }

        // Helper to be called from form WndProc
        public static bool IsHotkeyMessage(Message m, out int id)
        {
            id = 0;
            if (m.Msg != WM_HOTKEY) return false;
            id = (int)m.WParam;
            return true;
        }
    }
}
