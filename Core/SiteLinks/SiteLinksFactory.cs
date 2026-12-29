using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ModTether.Core.SiteLinks
{
    /// <summary>The one place that decides how the links from the site get here.</summary>
    public static class SiteLinksFactory
    {
        /// <param name="app">Where this program is, which is what Windows has to start.</param>
        public static ISiteLinks Create(string app)
        {
            return CreateEngine(app);
        }

        /// <summary>For when Windows started the app because of a link: hands it to the ModTether that is open, if there is one. Null if there's no link among what it was started with.</summary>
        public static HandOver? Give(string[] arguments, string app, out string link)
        {
            link = arguments.FirstOrDefault(a => a.StartsWith(SiteLink.Scheme + ":", StringComparison.OrdinalIgnoreCase));
            if (link == null)
                return null;
            // One that is only just starting needs a moment before it listens.
            return CreateEngine(app).Give(link, IsOpen(app) ? TimeSpan.FromSeconds(6) : TimeSpan.Zero);
        }

        private static SiteLinksEngine CreateEngine(string app)
        {
            string user = new string((Environment.UserDomainName + "." + Environment.UserName).Select(c => char.IsLetterOrDigit(c) || c == '.' ? c : '-').ToArray());
            return new SiteLinksEngine(new WindowsRegister(), new LinkPipe("ModTether.Links." + user), app);
        }

        private static bool IsOpen(string app)
        {
            Process[] all = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(app));
            foreach (Process process in all)
                process.Dispose();
            return all.Length > 1; // This one counts too.
        }

        /// <summary>For tests, without Windows.</summary>
        internal static ISiteLinks Create(ILinkRegister register, string pipe, string app)
        {
            return new SiteLinksEngine(register, new LinkPipe(pipe), app);
        }
    }
}
