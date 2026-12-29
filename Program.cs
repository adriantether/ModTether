using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ModTether.Core.SiteLinks;
using ModTether.Forms;

namespace ModTether
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] arguments)
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AllowSetForegroundWindow(AnyProgram); // The browser started this one, so only this one may let the open window come to the front.
            HandOver? given = SiteLinksFactory.Give(arguments, Application.ExecutablePath, out string link);
            if (given == HandOver.Taken || given == HandOver.PassedOn)
                return;
            if (given == HandOver.NotForUs || given == HandOver.NotAllowed)
            {
                MessageBox.Show(given == HandOver.NotForUs ? "This link isn't for a file of a Fallout 4 mod, so ModTether can't do anything with it." + Environment.NewLine + Environment.NewLine + link.Split('?')[0]
                    : "ModTether is open as an administrator, and Windows doesn't let your browser send it anything." + Environment.NewLine + Environment.NewLine
                        + "Close ModTether, start it the normal way, and press the button on the Nexus page again.", "ModTether", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, OnTop);
                return;
            }
            Application.Run(new MainForm(link));
        }

        private const int AnyProgram = -1;
        private const MessageBoxOptions OnTop = (MessageBoxOptions)0x40000; // Or it can end up behind the browser.

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int processId);
    }
}
