using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace ModTether.Core.SiteLinks
{
    /// <summary>A command as Windows keeps it, such as "C:\Vortex\Vortex.exe" "-d" "%1".</summary>
    internal static class LinkCommand
    {
        private static readonly Regex Parts = new Regex("^\\s*(?:\"(?<app>[^\"]+)\"|(?<app>.+?\\.exe|[^\\s]+))(?<rest>\\s.*)?$", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        private static string AppOf(string command)
        {
            Match match = Parts.Match(command ?? "");
            return match.Success ? Environment.ExpandEnvironmentVariables(match.Groups["app"].Value) : null;
        }

        /// <summary>What the user knows the program as. Null if there is none.</summary>
        public static string NameOf(string command)
        {
            string app = AppOf(command);
            if (app == null)
                return null;
            string file = app.Substring(app.LastIndexOfAny(new[] { '\\', '/' }) + 1);
            string name = file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? file.Substring(0, file.Length - 4) : file;
            switch (name.ToLowerInvariant())
            {
                case "vortex": return "Vortex";
                case "nxmhandler":
                case "modorganizer": return "Mod Organizer";
                case "nexusclient": return "Nexus Mod Manager";
                case "modtether": return "another copy of ModTether";
                default: return name;
            }
        }

        public static bool IsModTether(string command)
        {
            return NameOf(command) == "another copy of ModTether";
        }

        public static bool Exists(string command)
        {
            string app = AppOf(command);
            return app != null && File.Exists(app);
        }

        /// <summary>Runs it for a link, which has been checked not to have spaces or quotes in it. False if the program isn't there.</summary>
        public static bool Run(string command, string link)
        {
            if (!Exists(command) || IsModTether(command))
                return false;
            string rest = Parts.Match(command).Groups["rest"].Value.Trim();
            string app = AppOf(command);
            var start = new ProcessStartInfo(app, rest.Contains("%1") ? rest.Replace("%1", link) : (rest + " \"" + link + "\"").Trim()) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(app) };
            using (Process.Start(start))
                return true;
        }
    }
}
