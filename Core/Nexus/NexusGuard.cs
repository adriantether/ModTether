using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Nexus
{
    /// <summary>
    /// Stands between the account and the rest of the app. Any error in there comes out as a NexusException with a message for the
    /// user, so a fault in the Nexus code can't stop the app from starting or upset anything else in it.
    /// </summary>
    internal class NexusGuard : INexusAccount
    {
        private readonly Func<INexusAccount> _make;
        private INexusAccount _account;

        public NexusGuard(Func<INexusAccount> make)
        {
            _make = make;
        }

        private INexusAccount Account
        {
            get { return _account ?? (_account = _make()); }
        }

        public NexusUser User
        {
            get { return Ask(a => a.User); }
        }

        public bool HasSavedKey
        {
            get { return Ask(a => a.HasSavedKey); }
        }

        public bool CanResume
        {
            get { return Ask(a => a.CanResume); }
        }

        public NexusAllowance Allowance
        {
            get { return Ask(a => a.Allowance); }
        }

        public int UsedLastDay
        {
            get { return Ask(a => a.UsedLastDay); }
        }

        public Task<NexusUser> SignInAsync(string key, bool remember, CancellationToken stop)
        {
            return RunAsync(a => a.SignInAsync(key, remember, stop));
        }

        public Task<NexusUser> ResumeAsync(CancellationToken stop)
        {
            return RunAsync(a => a.ResumeAsync(stop));
        }

        public void SignOut()
        {
            Run(a => a.SignOut());
        }

        public void ForgetKey()
        {
            Run(a => a.ForgetKey());
        }

        public void Sign(HttpRequestMessage request)
        {
            Run(a => a.Sign(request));
        }

        public void Count(HttpRequestMessage request, HttpResponseMessage reply)
        {
            Run(a => a.Count(request, reply));
        }

        public Task<NexusUpdatedList> GetUpdatedAsync(NexusPeriod period, CancellationToken stop)
        {
            return RunAsync(a => a.GetUpdatedAsync(period, stop));
        }

        public Task<NexusModInfo> GetModAsync(int modId, CancellationToken stop)
        {
            return RunAsync(a => a.GetModAsync(modId, stop));
        }

        public Task<NexusModFiles> GetFilesAsync(int modId, CancellationToken stop)
        {
            return RunAsync(a => a.GetFilesAsync(modId, stop));
        }

        public Task<Uri> GetDownloadAddressAsync(int modId, long fileId, NexusTicket ticket, CancellationToken stop)
        {
            return RunAsync(a => a.GetDownloadAddressAsync(modId, fileId, ticket, stop));
        }

        /// <summary>If it can't be read, the answer is the same as for someone who never signed in.</summary>
        private T Ask<T>(Func<INexusAccount, T> question)
        {
            try
            {
                return question(Account);
            }
            catch (Exception)
            {
                return default(T);
            }
        }

        private void Run(Action<INexusAccount> job)
        {
            try
            {
                job(Account);
            }
            catch (Exception ex) when (!(ex is NexusException))
            {
                throw Wrap(ex);
            }
        }

        private async Task<T> RunAsync<T>(Func<INexusAccount, Task<T>> job)
        {
            try
            {
                return await job(Account);
            }
            catch (Exception ex) when (!(ex is NexusException) && !(ex is OperationCanceledException))
            {
                throw Wrap(ex);
            }
        }

        private static NexusException Wrap(Exception ex)
        {
            return new NexusException("Something went wrong with the Nexus Mods account. The rest of the app isn't affected." + Environment.NewLine + ex.Message, ex);
        }
    }
}
