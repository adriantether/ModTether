namespace ModTether.Core.Pictures
{
    /// <summary>Reads the bits of a photo (VP8). Each is read with the odds, out of 256, that it's a 0, so that a likely bit takes less than a bit in the file.</summary>
    internal class WebpOdds
    {
        public const int Even = 128;

        private readonly byte[] _file;
        private readonly int _end;
        private int _at, _count, _missing;
        private uint _range = 254, _bits;

        public WebpOdds(byte[] file, int from, int to)
        {
            _file = file;
            _at = from;
            _end = to;
        }

        /// <summary>True if the file stopped too soon. A byte or two is normal, since zeros at the end are left out.</summary>
        public bool IsCutOff
        {
            get { return _missing > 2; }
        }

        public bool Read(int odds)
        {
            if (_count < 8)
            {
                if (_at < _end)
                    _bits |= (uint)_file[_at++] << 8 - _count;
                else
                    _missing++;
                _count += 8;
            }
            uint split = (_range * (uint)odds >> 8) + 1;
            bool isOne = _bits >= split << 8;
            if (isOne)
            {
                _range -= split;
                _bits -= split << 8;
            }
            else
                _range = split - 1;
            while (_range < 127)
            {
                _range = _range * 2 + 1;
                _bits <<= 1;
                _count--;
            }
            return isOne;
        }

        public int ReadBit(int odds)
        {
            return Read(odds) ? 1 : 0;
        }

        public int ReadNumber(int bits)
        {
            int number = 0;
            for (; bits > 0; bits--)
                number = number * 2 + ReadBit(Even);
            return number;
        }

        /// <summary>With a plus or minus, or 0 if it was left out.</summary>
        public int ReadChange(int bits)
        {
            if (!Read(Even))
                return 0;
            int number = ReadNumber(bits);
            return Read(Even) ? -number : number;
        }
    }
}
