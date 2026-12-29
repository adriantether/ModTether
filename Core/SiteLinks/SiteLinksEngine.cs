using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.SiteLinks
{
    internal class SiteLinksEngine : ISiteLinks
    {
        private readonly ILinkRegister _register;
        private readonly LinkPipe _pipe;
        private readonly string _app;
        private readonly CancellationTokenSource _stop = new CancellationTokenSource();

        /// <param name="app">Where this program is.</param>
        public SiteLinksEngine(ILinkRegister register, LinkPipe pipe, string app)
        {
            _register = register;
            _pipe = pipe;
            _app = app;
        }

        public event EventHandler<SiteLinkEventArgs> Arrived;
        public event EventHandler Tested;

        private string OwnCommand
        {
            get { return "\"" + _app + "\" \"%1\""; }
        }

        public LinkOwner Owner
        {
            get
            {
                string command = Current();
                return string.IsNullOrWhiteSpace(command) ? LinkOwner.Nobody : IsOwn(command) ? LinkOwner.ThisApp : LinkOwner.OtherProgram;
            }
        }

        public string OwnerName
        {
            get { return LinkCommand.NameOf(Current()); }
        }

        /// <summary>What can't be read is as good as not there.</summary>
        private string Current()
        {
            try
            {
                return _register.Command;
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                return null;
            }
        }

        private bool IsOwn(string command)
        {
            return string.Equals(command?.Trim(), OwnCommand, StringComparison.OrdinalIgnoreCase);
        }

        public void TurnOn()
        {
            try
            {
                string now = _register.Command;
                if (IsOwn(now))
                    return;
                if (!string.IsNullOrWhiteSpace(now) && !LinkCommand.IsModTether(now)) // Another copy of this app isn't a program to give them back to.
                    _register.Before = now;
                _register.Set(OwnCommand);
                now = _register.Command;
                if (!IsOwn(now))
                    throw new SiteLinksException("Windows still gives these links to " + (LinkCommand.NameOf(now) ?? "another program") + ", as you chose that in the settings of Windows. To change it, open Settings > Apps > Default apps in Windows, look for NXM, and choose ModTether.");
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                throw new SiteLinksException("Windows didn't allow the change. " + ex.Message, ex);
            }
        }

        public void TurnOff()
        {
            try
            {
                if (!IsOwn(_register.Command))
                    return; // They're somebody else's by now.
                string before = _register.Before;
                if (LinkCommand.Exists(before))
                    _register.Set(before);
                else
                    _register.Remove();
                _register.Before = null;
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                throw new SiteLinksException("Windows didn't allow the change. " + ex.Message, ex);
            }
        }

        public void Listen()
        {
            SynchronizationContext home = SynchronizationContext.Current ?? new SynchronizationContext();
            Task.Run(async () =>
            {
                try
                {
                    await _pipe.ListenAsync(text =>
                    {
                        SiteLink link = SiteLink.Read(text);
                        if (link != null || SiteLink.IsTest(text))
                            home.Post(s =>
                            {
                                if (_stop.IsCancellationRequested)
                                    return;
                                if (link == null)
                                    Tested?.Invoke(this, EventArgs.Empty);
                                else
                                    Arrived?.Invoke(this, new SiteLinkEventArgs(link));
                            }, null);
                    }, _stop.Token);
                }
                catch (Exception)
                {
                    // Then a link opens a ModTether of its own, and still works.
                }
            });
        }

        public void Test()
        {
            try
            {
                using (Process.Start(new ProcessStartInfo(SiteLink.Test) { UseShellExecute = true })) { }
            }
            catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException || IsExpected(ex))
            {
                throw new SiteLinksException("Windows couldn't open the link. " + ex.Message, ex);
            }
        }

        /// <summary>For a link that this app was started with.</summary>
        public HandOver Give(string text, TimeSpan wait)
        {
            if (SiteLink.Read(text) == null && !SiteLink.IsTest(text))
                try
                {
                    return SiteLink.IsLink(text) && !SiteLink.IsForMod(text) && LinkCommand.Run(_register.Before, text) ? HandOver.PassedOn : HandOver.NotForUs;
                }
                catch (Exception)
                {
                    return HandOver.NotForUs;
                }
            try
            {
                return _pipe.Send(text, wait) ? HandOver.Taken : HandOver.NobodyThere;
            }
            catch (UnauthorizedAccessException)
            {
                return HandOver.NotAllowed;
            }
            catch (Exception)
            {
                return HandOver.NobodyThere;
            }
        }

        public void Dispose()
        {
            _stop.Cancel();
        }

        private static bool IsExpected(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException || ex is PlatformNotSupportedException || ex is ArgumentException;
        }
    }
}
