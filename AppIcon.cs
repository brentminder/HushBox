using System.Drawing;
using System.Reflection;

namespace HushBox
{
    internal static class AppIcon
    {
        public static Icon Get()
        {
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("HushBox.AppIcon.ico")
                ?? throw new InvalidOperationException("The HushBox icon resource was not found.");

            return new Icon(stream);
        }
    }
}
