namespace ModTether.Core.Pictures
{
    /// <summary>A Huffman code: which row of bits stands for which number. Numbers that are used a lot have short ones.</summary>
    internal class WebpCodes
    {
        private const int MostBits = 15, FastBits = 8;

        /// <summary>For the next 8 bits: the number times 16, plus how many bits it took. 0 if it takes more than 8.</summary>
        private readonly int[] _fast = new int[1 << FastBits];
        private readonly int[] _perLength = new int[MostBits + 1];
        private readonly int[] _sorted;
        private readonly bool _isOnlyOne;

        /// <param name="lengths">How many bits each number takes, 0 if it isn't used.</param>
        public WebpCodes(int[] lengths)
        {
            foreach (int length in lengths)
                _perLength[length]++;
            int used = lengths.Length - _perLength[0];
            _perLength[0] = 0;
            if (used == 0)
                throw WebpFile.Damaged();

            _sorted = new int[used];
            var next = new int[MostBits + 2];
            int space = 1;
            for (int length = 1; length <= MostBits; length++)
            {
                next[length + 1] = next[length] + _perLength[length];
                space = space * 2 - _perLength[length];
                if (space < 0)
                    throw WebpFile.Damaged();
            }
            for (int number = 0; number < lengths.Length; number++)
                if (lengths[number] != 0)
                    _sorted[next[lengths[number]]++] = number;
            _isOnlyOne = used == 1;
            if (!_isOnlyOne)
                FillFast();
        }

        public int Next(WebpBits bits)
        {
            if (_isOnlyOne)
                return _sorted[0];
            int ahead = bits.Peek(MostBits), fast = _fast[ahead & (1 << FastBits) - 1];
            if (fast != 0)
            {
                bits.Skip(fast & 15);
                return fast >> 4;
            }
            int code = 0, first = 0, index = 0;
            for (int length = 1; length <= MostBits; length++)
            {
                code |= ahead & 1;
                ahead >>= 1;
                int count = _perLength[length];
                if (code - first < count)
                {
                    bits.Skip(length);
                    return _sorted[index + code - first];
                }
                index += count;
                first = first + count << 1;
                code <<= 1;
            }
            throw WebpFile.Damaged();
        }

        private void FillFast()
        {
            int code = 0, index = 0;
            for (int length = 1; length <= FastBits; length++, code <<= 1)
                for (int i = 0; i < _perLength[length]; i++, code++, index++)
                {
                    int turned = 0;
                    for (int bit = 0; bit < length; bit++)
                        turned |= (code >> bit & 1) << length - 1 - bit;
                    for (int at = turned; at < _fast.Length; at += 1 << length)
                        _fast[at] = _sorted[index] << 4 | length;
                }
        }
    }
}
