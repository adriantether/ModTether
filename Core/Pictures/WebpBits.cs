namespace ModTether.Core.Pictures
{
    /// <summary>Reads the bits of an exactly stored picture, the lowest one of each byte first.</summary>
    internal class WebpBits
    {
        private readonly byte[] _file;
        private readonly int _end;
        private int _at, _count, _missing;
        private ulong _bits;

        public WebpBits(byte[] file, int from, int to)
        {
            _file = file;
            _at = from;
            _end = to;
        }

        public int Read(int count)
        {
            int value = Peek(count);
            Skip(count);
            return value;
        }

        /// <summary>At most 24 at once.</summary>
        public int Peek(int count)
        {
            while (_count < count)
            {
                if (_at < _end)
                    _bits |= (ulong)_file[_at++] << _count;
                else
                    _missing += 8;
                _count += 8;
            }
            return (int)(_bits & (1UL << count) - 1);
        }

        public void Skip(int count)
        {
            _bits >>= count;
            _count -= count;
            if (_missing > _count) // It used bits that aren't there. Only looking at them is fine.
                throw WebpFile.Damaged();
        }
    }
}
