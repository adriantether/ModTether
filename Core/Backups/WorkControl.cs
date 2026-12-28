using System;
using System.Threading;

namespace ModTether.Core.Backups
{
    /// <summary>Lets the page pause, carry on with, or stop a job that is running in the background.</summary>
    public sealed class WorkControl
    {
        private readonly ManualResetEventSlim _go = new ManualResetEventSlim(true);
        private volatile bool _stopped;

        /// <summary>For tests, to stop or break something at an exact moment.</summary>
        internal Action Checked = null;

        public bool IsStopped
        {
            get { return _stopped; }
        }

        public void Pause()
        {
            _go.Reset();
        }

        public void CarryOn()
        {
            _go.Set();
        }

        /// <summary>The job ends at the next Check, and undoes what it did.</summary>
        public void Stop()
        {
            _stopped = true;
            _go.Set();
        }

        /// <summary>The job calls this often. Waits while paused, and throws OperationCanceledException once stopped.</summary>
        public void Check()
        {
            Checked?.Invoke();
            _go.Wait();
            if (_stopped)
                throw new OperationCanceledException();
        }
    }
}
