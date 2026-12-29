using System;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Shares out the width of a list. Each column has the least that it needs, and the ones with words get most of what's left.</summary>
    internal static class ColumnWidths
    {
        /// <param name="shares">Out of a hundred.</param>
        public static void Fit(ListView list, int[] least, int[] shares)
        {
            if (list.Columns.Count < least.Length)
                return; // The page is still being made.
            float scale = Math.Max(96, list.DeviceDpi) / 96f;
            int spare = Math.Max(0, list.Width - SystemInformation.VerticalScrollBarWidth - 4 - least.Sum(w => (int)(w * scale)));
            for (int i = 0; i < least.Length; i++)
            {
                int width = (int)(least[i] * scale) + spare * shares[i] / 100;
                if (list.Columns[i].Width != width)
                    list.Columns[i].Width = width;
            }
        }
    }
}
