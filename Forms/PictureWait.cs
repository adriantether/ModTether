using System;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Shows in the place of a picture that it's on its way, and how far it is, so that a slow connection doesn't look like something broken. Make it and use it on the window's own thread.</summary>
    internal class PictureWait : IProgress<int>, IDisposable
    {
        private const int SlowAfter = 3000;

        private readonly Label _label;
        private readonly Progress<int> _progress;
        private readonly Timer _slow = new Timer { Interval = SlowAfter };
        private int? _percent;
        private bool _isSlow, _isOver;

        public PictureWait(Label label)
        {
            _label = label;
            _progress = new Progress<int>(percent => { _percent = percent; Show(); });
            _slow.Tick += (sender, e) => { _slow.Stop(); _isSlow = true; Show(); };
            _slow.Start();
            Show();
        }

        void IProgress<int>.Report(int percent)
        {
            ((IProgress<int>)_progress).Report(percent); // That gets it to the right thread.
        }

        /// <summary>There's no picture after all, and this is why.</summary>
        public void Finish(string text)
        {
            Dispose();
            _label.Text = text;
        }

        public void Dispose()
        {
            _isOver = true; // A report can still be on its way.
            _slow.Dispose();
        }

        private void Show()
        {
            if (_isOver || _label.IsDisposed)
                return;
            _label.Text = "Getting the picture..." + (_percent == null ? "" : " " + _percent + "%") + (_isSlow ? Environment.NewLine + "It's still coming. This can take a bit on a slow connection." : "");
        }
    }
}
