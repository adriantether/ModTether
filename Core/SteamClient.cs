using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace ModTether.Core
{
    /// <summary>Checks on the Steam program, which has to be running and signed in before the game is started.</summary>
    public static class SteamClient
    {
        private const string ActiveKey = @"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess";

        /// <summary>False for a copy of the game from somewhere else, such as GOG, which doesn't use Steam.</summary>
        public static bool IsNeededFor(string gameFolder)
        {
            return gameFolder.Split('\\', '/').Contains("steamapps", StringComparer.OrdinalIgnoreCase);
        }

        public static bool IsRunning()
        {
            return Process.GetProcessesByName("steam").Length > 0;
        }

        /// <summary>
        /// True once someone is signed in. Steam notes its own process number and the user in the registry. The number is
        /// compared as well, because a note left from last time would otherwise look like a sign-in.
        /// </summary>
        public static bool IsSignedIn()
        {
            try
            {
                object process = Registry.GetValue(ActiveKey, "pid", 0);
                object user = Registry.GetValue(ActiveKey, "ActiveUser", 0);
                return process is int id && user is int account && account != 0
                    && Process.GetProcessesByName("steam").Any(p => p.Id == id);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>The full path of steam.exe, or null.</summary>
        public static string FindExe()
        {
            string folder = GameLocator.FindSteam();
            string exe = folder == null ? null : Path.Combine(folder, "steam.exe");
            return exe != null && File.Exists(exe) ? exe : null;
        }

        public static void Start(string exe)
        {
            Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe), UseShellExecute = true });
        }
    }
}
