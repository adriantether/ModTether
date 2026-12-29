using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.SiteLinks
{
    /// <summary>How one ModTether hands a link to another that is open already. Only programs of the same Windows user can use it.</summary>
    internal class LinkPipe
    {
        private const int Longest = 2000;
        private const byte End = 10; // After the link, and it's also the answer that says it has arrived.
        private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);
        private readonly string _name;

        public LinkPipe(string name)
        {
            _name = name;
        }

        /// <summary>False if nobody is listening. Throws an UnauthorizedAccessException if there is somebody, but Windows is in the way.</summary>
        public bool Send(string text, TimeSpan wait)
        {
            var clock = Stopwatch.StartNew();
            do
            {
                if (SendOnce(text, wait - clock.Elapsed))
                    return true;
                if (clock.Elapsed < wait)
                    Thread.Sleep(50); // The other one may be busy with a link from just before.
            }
            while (clock.Elapsed < wait);
            return false;
        }

        private bool SendOnce(string text, TimeSpan wait)
        {
            try
            {
                using (var pipe = new NamedPipeClientStream(".", _name, PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly))
                {
                    pipe.Connect(Math.Max(0, (int)wait.TotalMilliseconds));
                    byte[] bytes = Encoding.UTF8.GetBytes(text + (char)End);
                    pipe.Write(bytes, 0, bytes.Length);
                    pipe.Flush();
                    var answer = new byte[1];
                    using (var limit = new CancellationTokenSource(Patience))
                        return pipe.ReadAsync(answer, 0, 1, limit.Token).GetAwaiter().GetResult() == 1 && answer[0] == End;
                }
            }
            catch (Exception ex) when (ex is TimeoutException || ex is IOException || ex is OperationCanceledException)
            {
                return false;
            }
        }

        /// <summary>Until it's stopped. If another ModTether is listening already, this one takes over when that closes.</summary>
        public async Task ListenAsync(Action<string> take, CancellationToken stop)
        {
            while (!stop.IsCancellationRequested)
            {
                bool isBusy = false;
                try
                {
                    using (var pipe = new NamedPipeServerStream(_name, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly))
                    {
                        await pipe.WaitForConnectionAsync(stop).ConfigureAwait(false);
                        string text = await ReadAsync(pipe, stop).ConfigureAwait(false);
                        if (text != null)
                        {
                            take(text);
                            await pipe.WriteAsync(new[] { End }, 0, 1, stop).ConfigureAwait(false);
                            await ReadAsync(pipe, stop).ConfigureAwait(false); // Until the other has closed, so that it has read the answer.
                        }
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    isBusy = true;
                }
                if (isBusy)
                    await Task.Delay(1000, stop).ContinueWith(t => { }, TaskScheduler.Default).ConfigureAwait(false);
            }
        }

        /// <summary>Null if it's too long, isn't finished, or takes too long to come.</summary>
        private static async Task<string> ReadAsync(Stream pipe, CancellationToken stop)
        {
            using (var limit = CancellationTokenSource.CreateLinkedTokenSource(stop))
            {
                limit.CancelAfter(Patience);
                var bytes = new byte[Longest + 1];
                int count = 0, read;
                while (count < bytes.Length && (count == 0 || bytes[count - 1] != End) && (read = await pipe.ReadAsync(bytes, count, bytes.Length - count, limit.Token).ConfigureAwait(false)) > 0)
                    count += read;
                return count == 0 || bytes[count - 1] != End ? null : Encoding.UTF8.GetString(bytes, 0, count - 1);
            }
        }
    }
}
