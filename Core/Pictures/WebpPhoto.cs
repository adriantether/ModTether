using System;

namespace ModTether.Core.Pictures
{
    /// <summary>
    /// The photo kind of WebP (VP8): nearly the same picture, in a much smaller file.
    /// The picture is made of blocks of 16 by 16 dots. Each block is guessed from the ones above and to the left of it, and the file has what to add to that.
    /// Brightness (Y) and the two colours (U and V) are apart, and the colours have half the detail.
    /// Based on golang.org/x/image/vp8, see "WebP licence.txt".
    /// </summary>
    internal class WebpPhoto
    {
        private const int Segments = 4;

        /// <summary>Where the parts are in _work: the block that's being made, with a line of its neighbours above and to the left of each part.</summary>
        private const int WorkWidth = 32, WorkY = WorkWidth + 8, WorkU = 18 * WorkWidth + 8, WorkV = 18 * WorkWidth + 24;

        /// <summary>Where the averages of the 16 parts of Y are in _numbers, after the parts of Y, U and V.</summary>
        private const int NumbersAverage = 24 * 16;

        private enum Guess { Average, Slope, Above, Left, DownRight, SteepRight, DownLeft, SteepLeft, FlatRight, FlatLeft }

        /// <summary>What a block tells the next ones.</summary>
        private class Neighbour
        {
            public readonly int[] Guesses = new int[4];
            /// <summary>1 where there was something to add: 4 for Y, 2 for U and 2 for V.</summary>
            public readonly int[] Added = new int[8];
            public int AddedAverage;
        }

        /// <summary>How much each number in the file is multiplied by: the first one of a part, and the others.</summary>
        private struct Scale
        {
            public int First, Others;
        }

        /// <summary>How much the edges between blocks are smoothed.</summary>
        private struct Smoothing
        {
            public int Level, Inside, Sharp;
            public bool IsInner;
        }

        public readonly int Width, Height;

        private readonly int _blocksWide, _blocksHigh, _strideY, _strideUV;
        private readonly byte[] _y, _u, _v;
        private readonly WebpOdds _head;
        private readonly WebpOdds[] _parts;

        private readonly bool _hasSegmentMap;
        private readonly int[] _segmentOdds = { 255, 255, 255 };
        private readonly Scale[] _scaleY = new Scale[Segments], _scaleAverage = new Scale[Segments], _scaleUV = new Scale[Segments];
        private readonly bool _isSimpleSmoothing, _isSmoothed;
        private readonly Smoothing[] _smoothing = new Smoothing[Segments * 2];
        private readonly Smoothing[] _blockSmoothing;
        private readonly byte[] _odds = (byte[])WebpTables.NumberOdds.Clone();
        private readonly int _skipOdds;

        private readonly byte[] _work = new byte[26 * WorkWidth];
        private readonly short[] _numbers = new short[25 * 16];
        private readonly int[] _firstPass = new int[16], _edge = new int[15];
        private readonly int[] _smallGuesses = new int[16];
        private readonly bool[] _hasMore = new bool[24];
        private readonly Neighbour[] _above;
        private Neighbour _left;
        private int _segment;

        public static WebpPhoto Read(byte[] file, int from, int to)
        {
            var photo = new WebpPhoto(file, from, to);
            photo.ReadBlocks();
            return photo;
        }

        #region The start of the file
        private WebpPhoto(byte[] file, int from, int to)
        {
            const int start = 10;
            if (to - from < start || (file[from] & 1) != 0 || file[from + 3] != 0x9d || file[from + 4] != 0x01 || file[from + 5] != 0x2a)
                throw WebpFile.Damaged();
            Width = file[from + 6] | (file[from + 7] & 63) << 8;
            Height = file[from + 8] | (file[from + 9] & 63) << 8;
            WebpFile.CheckSize(Width, Height);
            int headLength = file[from] >> 5 | file[from + 1] << 3 | file[from + 2] << 11;
            int headAt = from + start, partsAt = headAt + headLength;
            if (partsAt > to)
                throw WebpFile.Damaged();

            _blocksWide = Width + 15 >> 4;
            _blocksHigh = Height + 15 >> 4;
            _strideY = _blocksWide * 16;
            _strideUV = _blocksWide * 8;
            _y = new byte[_strideY * _blocksHigh * 16];
            _u = new byte[_strideUV * _blocksHigh * 8];
            _v = new byte[_u.Length];
            _blockSmoothing = new Smoothing[_blocksWide * _blocksHigh];
            _above = new Neighbour[_blocksWide];
            for (int i = 0; i < _blocksWide; i++)
                _above[i] = new Neighbour();

            _head = new WebpOdds(file, headAt, partsAt);
            _head.ReadNumber(2); // The colour space, and if the numbers can go too high. Neither matters here.

            var segmentScale = new int[Segments];
            var segmentLevel = new int[Segments];
            bool hasSegments = _head.Read(WebpOdds.Even), isChange = !hasSegments;
            if (hasSegments)
            {
                _hasSegmentMap = _head.Read(WebpOdds.Even);
                if (_head.Read(WebpOdds.Even))
                {
                    isChange = !_head.Read(WebpOdds.Even);
                    for (int i = 0; i < Segments; i++)
                        segmentScale[i] = _head.ReadChange(7);
                    for (int i = 0; i < Segments; i++)
                        segmentLevel[i] = _head.ReadChange(6);
                }
                for (int i = 0; _hasSegmentMap && i < _segmentOdds.Length; i++)
                    if (_head.Read(WebpOdds.Even))
                        _segmentOdds[i] = _head.ReadNumber(8);
            }

            _isSimpleSmoothing = _head.Read(WebpOdds.Even);
            int level = _head.ReadNumber(6), sharpness = _head.ReadNumber(3), levelChange = 0, levelChangeSmall = 0;
            _isSmoothed = level != 0;
            if (_head.Read(WebpOdds.Even) && _head.Read(WebpOdds.Even))
                for (int i = 0; i < 8; i++)
                {
                    int change = _head.ReadChange(6); // Most of the 8 are for video.
                    levelChange = i == 0 ? change : levelChange;
                    levelChangeSmall = i == 4 ? change : levelChangeSmall;
                }
            for (int i = 0; i < Segments; i++)
            {
                int own = isChange ? level + segmentLevel[i] : segmentLevel[i];
                _smoothing[i * 2] = SmoothingFor(own + levelChange, sharpness, false);
                _smoothing[i * 2 + 1] = SmoothingFor(own + levelChange + levelChangeSmall, sharpness, true);
            }

            _parts = new WebpOdds[1 << _head.ReadNumber(2)];
            int partAt = partsAt + 3 * (_parts.Length - 1);
            if (partAt > to)
                throw WebpFile.Damaged();
            for (int i = 0; i < _parts.Length; i++)
            {
                int end = to, lengthAt = partsAt + 3 * i;
                if (i < _parts.Length - 1)
                    end = Math.Min(to, partAt + (file[lengthAt] | file[lengthAt + 1] << 8 | file[lengthAt + 2] << 16));
                _parts[i] = new WebpOdds(file, partAt, end);
                partAt = end;
            }

            int scale = _head.ReadNumber(7);
            int firstY = _head.ReadChange(4), firstAverage = _head.ReadChange(4), othersAverage = _head.ReadChange(4), firstUV = _head.ReadChange(4), othersUV = _head.ReadChange(4);
            for (int i = 0; i < Segments; i++)
            {
                int own = isChange ? scale + segmentScale[i] : segmentScale[i];
                _scaleY[i].First = WebpTables.FirstScale[Clamp(own + firstY, 0, 127)];
                _scaleY[i].Others = WebpTables.OthersScale[Clamp(own, 0, 127)];
                _scaleAverage[i].First = WebpTables.FirstScale[Clamp(own + firstAverage, 0, 127)] * 2;
                _scaleAverage[i].Others = Math.Max(8, WebpTables.OthersScale[Clamp(own + othersAverage, 0, 127)] * 155 / 100);
                _scaleUV[i].First = WebpTables.FirstScale[Clamp(own + firstUV, 0, 117)];
                _scaleUV[i].Others = WebpTables.OthersScale[Clamp(own + othersUV, 0, 127)];
            }

            _head.Read(WebpOdds.Even); // Only for video.
            for (int i = 0; i < _odds.Length; i++)
                if (_head.Read(WebpTables.NewOddsOdds[i]))
                    _odds[i] = (byte)_head.ReadNumber(8);
            _skipOdds = _head.Read(WebpOdds.Even) ? _head.ReadNumber(8) : -1;
            if (_head.IsCutOff)
                throw WebpFile.Damaged();
        }

        private static Smoothing SmoothingFor(int level, int sharpness, bool isInner)
        {
            var smoothing = new Smoothing { IsInner = isInner };
            if (level <= 0)
                return smoothing;
            level = Math.Min(level, 63);
            int inside = level;
            if (sharpness > 0)
                inside = Math.Min(inside >> (sharpness > 4 ? 2 : 1), 9 - sharpness);
            smoothing.Inside = Math.Max(1, inside);
            smoothing.Level = 2 * level + smoothing.Inside;
            smoothing.Sharp = level < 15 ? 0 : level < 40 ? 1 : 2;
            return smoothing;
        }
        #endregion

        #region The blocks
        private void ReadBlocks()
        {
            for (int y = 0; y < _blocksHigh; y++)
            {
                _left = new Neighbour();
                for (int x = 0; x < _blocksWide; x++)
                    ReadBlock(x, y);
                if (_head.IsCutOff || _parts[y & _parts.Length - 1].IsCutOff)
                    throw WebpFile.Damaged();
            }
            if (_isSmoothed)
                for (int y = 0; y < _blocksHigh; y++)
                    for (int x = 0; x < _blocksWide; x++)
                        SmoothBlock(x, y);
        }

        private void ReadBlock(int x, int y)
        {
            if (_hasSegmentMap)
                _segment = !_head.Read(_segmentOdds[0]) ? _head.ReadBit(_segmentOdds[1]) : 2 + _head.ReadBit(_segmentOdds[2]);
            bool isSkipped = _skipOdds >= 0 && _head.Read(_skipOdds);
            Array.Clear(_numbers, 0, _numbers.Length);
            Array.Clear(_hasMore, 0, _hasMore.Length);
            PutNeighbours(x, y);

            Neighbour above = _above[x];
            bool isWhole = _head.Read(145);
            Guess guess = Guess.Average;
            if (isWhole)
            {
                guess = !_head.Read(156) ? _head.Read(163) ? Guess.Above : Guess.Average : _head.Read(128) ? Guess.Slope : Guess.Left;
                for (int i = 0; i < 4; i++)
                    above.Guesses[i] = _left.Guesses[i] = (int)guess;
            }
            else
                ReadSmallGuesses(above);
            Guess guessUV = !_head.Read(142) ? Guess.Average : !_head.Read(114) ? Guess.Above : !_head.Read(183) ? Guess.Left : Guess.Slope;

            if (isSkipped)
            {
                Array.Clear(above.Added, 0, above.Added.Length);
                Array.Clear(_left.Added, 0, _left.Added.Length);
                if (isWhole)
                    above.AddedAverage = _left.AddedAverage = 0;
            }
            else
                isSkipped = !ReadNumbers(_parts[y & _parts.Length - 1], above, isWhole);

            if (isWhole)
                FillGuess(guess, WorkY, 16, x > 0, y > 0);
            for (int i = 0; i < 16; i++)
            {
                int at = WorkY + (i >> 2) * 4 * WorkWidth + (i & 3) * 4;
                if (!isWhole)
                    FillSmallGuess((Guess)_smallGuesses[i], at);
                AddNumbers(i, at);
            }
            FillGuess(guessUV, WorkU, 8, x > 0, y > 0);
            FillGuess(guessUV, WorkV, 8, x > 0, y > 0);
            for (int i = 0; i < 4; i++)
            {
                int offset = (i >> 1) * 4 * WorkWidth + (i & 1) * 4;
                AddNumbers(16 + i, WorkU + offset);
                AddNumbers(20 + i, WorkV + offset);
            }

            for (int row = 0; row < 16; row++)
                Buffer.BlockCopy(_work, WorkY + row * WorkWidth, _y, (y * 16 + row) * _strideY + x * 16, 16);
            for (int row = 0; row < 8; row++)
            {
                int to = (y * 8 + row) * _strideUV + x * 8;
                Buffer.BlockCopy(_work, WorkU + row * WorkWidth, _u, to, 8);
                Buffer.BlockCopy(_work, WorkV + row * WorkWidth, _v, to, 8);
            }
            Smoothing smoothing = _smoothing[_segment * 2 + (isWhole ? 0 : 1)];
            smoothing.IsInner |= !isSkipped;
            _blockSmoothing[y * _blocksWide + x] = smoothing;
        }

        /// <summary>The dots above and to the left of the block. Outside the picture, those are 127 and 129.</summary>
        private void PutNeighbours(int x, int y)
        {
            for (int row = -1; row < 16; row++)
                _work[WorkY + row * WorkWidth - 1] = x == 0 ? (byte)129 : _work[WorkY + row * WorkWidth + 15];
            for (int row = -1; row < 8; row++)
            {
                _work[WorkU + row * WorkWidth - 1] = x == 0 ? (byte)129 : _work[WorkU + row * WorkWidth + 7];
                _work[WorkV + row * WorkWidth - 1] = x == 0 ? (byte)129 : _work[WorkV + row * WorkWidth + 7];
            }

            int aboveY = WorkY - WorkWidth, aboveU = WorkU - WorkWidth, aboveV = WorkV - WorkWidth;
            if (y == 0)
            {
                for (int i = -1; i < 20; i++)
                    _work[aboveY + i] = 127;
                for (int i = -1; i < 8; i++)
                    _work[aboveU + i] = _work[aboveV + i] = 127;
            }
            else
            {
                int from = (y * 16 - 1) * _strideY + x * 16, fromUV = (y * 8 - 1) * _strideUV + x * 8;
                Buffer.BlockCopy(_y, from, _work, aboveY, 16);
                for (int i = 16; i < 20; i++)
                    _work[aboveY + i] = _y[from + (x == _blocksWide - 1 ? 15 : i)];
                Buffer.BlockCopy(_u, fromUV, _work, aboveU, 8);
                Buffer.BlockCopy(_v, fromUV, _work, aboveV, 8);
            }
            for (int row = 3; row < 15; row += 4) // The parts on the right use the same ones, whichever row they're in.
                Buffer.BlockCopy(_work, aboveY + 16, _work, WorkY + row * WorkWidth + 16, 4);
        }

        private void ReadSmallGuesses(Neighbour above)
        {
            for (int y = 0; y < 4; y++)
            {
                int guess = _left.Guesses[y];
                for (int x = 0; x < 4; x++)
                {
                    int odds = (above.Guesses[x] * 10 + guess) * 9;
                    guess = (int)ReadSmallGuess(odds);
                    _smallGuesses[y * 4 + x] = above.Guesses[x] = guess;
                }
                _left.Guesses[y] = guess;
            }
        }

        private Guess ReadSmallGuess(int at)
        {
            byte[] odds = WebpTables.GuessOdds;
            if (!_head.Read(odds[at]))
                return Guess.Average;
            if (!_head.Read(odds[at + 1]))
                return Guess.Slope;
            if (!_head.Read(odds[at + 2]))
                return Guess.Above;
            if (!_head.Read(odds[at + 3]))
                return !_head.Read(odds[at + 4]) ? Guess.Left : !_head.Read(odds[at + 5]) ? Guess.DownRight : Guess.SteepRight;
            return !_head.Read(odds[at + 6]) ? Guess.DownLeft : !_head.Read(odds[at + 7]) ? Guess.SteepLeft : !_head.Read(odds[at + 8]) ? Guess.FlatRight : Guess.FlatLeft;
        }
        #endregion

        #region The numbers to add
        /// <summary>True if there's anything to add.</summary>
        private bool ReadNumbers(WebpOdds part, Neighbour above, bool isWhole)
        {
            const int kindWithoutFirst = 0, kindAverage = 1, kindUV = 2, kindAll = 3;
            if (isWhole)
            {
                above.AddedAverage = _left.AddedAverage = ReadPart(part, kindAverage, above.AddedAverage + _left.AddedAverage, _scaleAverage[_segment], NumbersAverage);
                SpreadAverages();
            }
            bool isAny = false;
            for (int i = 0; i < 24; i++)
            {
                bool isY = i < 16;
                int row = isY ? i >> 2 : 4 + (i - 16 >> 1), column = isY ? i & 3 : 4 + (i - 16 >> 2) * 2 + (i & 1);
                int kind = !isY ? kindUV : isWhole ? kindWithoutFirst : kindAll;
                int added = ReadPart(part, kind, _left.Added[row] + above.Added[column], isY ? _scaleY[_segment] : _scaleUV[_segment], i * 16);
                _left.Added[row] = above.Added[column] = added;
                _hasMore[i] = added != 0;
                isAny |= added != 0 || _numbers[i * 16] != 0;
            }
            return isAny;
        }

        /// <summary>Reads the 16 numbers of a part of 4 by 4 dots. Gives 1 if there were any, and 0 if not.</summary>
        private int ReadPart(WebpOdds part, int kind, int around, Scale scale, int to)
        {
            int n = kind == 0 ? 1 : 0;
            int at = OddsAt(kind, n, around);
            if (!part.Read(_odds[at]))
                return 0;
            while (n < 16)
            {
                n++;
                if (!part.Read(_odds[at + 1]))
                {
                    at = OddsAt(kind, n, 0);
                    continue;
                }
                int number = ReadSize(part, at);
                at = OddsAt(kind, n, number == 1 ? 1 : 2);
                int place = WebpTables.Zigzag[n - 1];
                number *= place == 0 ? scale.First : scale.Others;
                _numbers[to + place] = (short)(part.Read(WebpOdds.Even) ? -number : number);
                if (n == 16 || !part.Read(_odds[at]))
                    break;
            }
            return 1;
        }

        private static int OddsAt(int kind, int n, int around)
        {
            return ((kind * 8 + WebpTables.Bands[n]) * 3 + around) * 11;
        }

        private int ReadSize(WebpOdds part, int at)
        {
            if (!part.Read(_odds[at + 2]))
                return 1;
            if (!part.Read(_odds[at + 3]))
                return !part.Read(_odds[at + 4]) ? 2 : 3 + part.ReadBit(_odds[at + 5]);
            if (!part.Read(_odds[at + 6]))
            {
                if (!part.Read(_odds[at + 7]))
                    return 5 + part.ReadBit(159);
                int high = part.ReadBit(165);
                return 7 + 2 * high + part.ReadBit(145);
            }
            int size = part.ReadBit(_odds[at + 8]);
            size = size * 2 + part.ReadBit(_odds[at + 9 + size]);
            int extra = 0;
            foreach (byte odds in WebpTables.BigNumberOdds[size])
                extra = extra * 2 + part.ReadBit(odds);
            return extra + 3 + (8 << size);
        }

        /// <summary>A block that's guessed as a whole has the averages of its 16 parts together, packed the same way once more.</summary>
        private void SpreadAverages()
        {
            const int from = NumbersAverage;
            int[] pass = _firstPass;
            for (int i = 0; i < 4; i++)
            {
                int a0 = _numbers[from + i] + _numbers[from + 12 + i], a1 = _numbers[from + 4 + i] + _numbers[from + 8 + i];
                int a2 = _numbers[from + 4 + i] - _numbers[from + 8 + i], a3 = _numbers[from + i] - _numbers[from + 12 + i];
                pass[i] = a0 + a1;
                pass[8 + i] = a0 - a1;
                pass[4 + i] = a3 + a2;
                pass[12 + i] = a3 - a2;
            }
            for (int i = 0; i < 4; i++)
            {
                int row = i * 4, to = i * 64, first = pass[row] + 3;
                int a0 = first + pass[row + 3], a1 = pass[row + 1] + pass[row + 2], a2 = pass[row + 1] - pass[row + 2], a3 = first - pass[row + 3];
                _numbers[to] = (short)(a0 + a1 >> 3);
                _numbers[to + 16] = (short)(a3 + a2 >> 3);
                _numbers[to + 32] = (short)(a0 - a1 >> 3);
                _numbers[to + 48] = (short)(a3 - a2 >> 3);
            }
        }

        /// <summary>The 16 numbers are waves, from coarse to fine. This adds them up to dots (the inverse DCT), on top of the guess.</summary>
        private void AddNumbers(int part, int to)
        {
            int from = part * 16;
            if (!_hasMore[part])
            {
                if (_numbers[from] == 0)
                    return;
                int same = _numbers[from] + 4 >> 3;
                for (int y = 0; y < 4; y++)
                    for (int x = 0; x < 4; x++)
                        AddTo(to + y * WorkWidth + x, same);
                return;
            }
            const int c1 = 85627, c2 = 35468; // The square root of 2 times the cosine and the sine of 22.5 degrees, times 65536.
            int[] pass = _firstPass;
            for (int i = 0; i < 4; i++, from++)
            {
                int n0 = _numbers[from], n1 = _numbers[from + 4], n2 = _numbers[from + 8], n3 = _numbers[from + 12];
                int a = n0 + n2, b = n0 - n2, c = (n1 * c2 >> 16) - (n3 * c1 >> 16), d = (n1 * c1 >> 16) + (n3 * c2 >> 16);
                pass[i * 4] = a + d;
                pass[i * 4 + 1] = b + c;
                pass[i * 4 + 2] = b - c;
                pass[i * 4 + 3] = a - d;
            }
            for (int i = 0; i < 4; i++, to += WorkWidth)
            {
                int first = pass[i] + 4, a = first + pass[8 + i], b = first - pass[8 + i];
                int c = (pass[4 + i] * c2 >> 16) - (pass[12 + i] * c1 >> 16), d = (pass[4 + i] * c1 >> 16) + (pass[12 + i] * c2 >> 16);
                AddTo(to, a + d >> 3);
                AddTo(to + 1, b + c >> 3);
                AddTo(to + 2, b - c >> 3);
                AddTo(to + 3, a - d >> 3);
            }
        }

        private void AddTo(int at, int change)
        {
            _work[at] = ToByte(_work[at] + change);
        }
        #endregion

        #region Guessing
        private void FillGuess(Guess guess, int at, int size, bool hasLeft, bool hasAbove)
        {
            int above = at - WorkWidth, average = 128;
            if (guess == Guess.Average && (hasLeft || hasAbove))
            {
                int sum = 0, count = 0;
                for (int i = 0; i < size; i++)
                {
                    sum += (hasAbove ? _work[above + i] : 0) + (hasLeft ? _work[at + i * WorkWidth - 1] : 0);
                    count += (hasAbove ? 1 : 0) + (hasLeft ? 1 : 0);
                }
                average = (sum + count / 2) / count;
            }
            for (int y = 0; y < size; y++)
            {
                int row = at + y * WorkWidth, left = _work[row - 1], slope = left - _work[above - 1];
                for (int x = 0; x < size; x++)
                    _work[row + x] = guess == Guess.Average ? (byte)average : guess == Guess.Above ? _work[above + x] : guess == Guess.Left ? (byte)left : ToByte(_work[above + x] + slope);
            }
        }

        /// <summary>For a part of 4 by 4, which can also carry on lines at a slant.</summary>
        private void FillSmallGuess(Guess guess, int at)
        {
            if (guess == Guess.Slope)
            {
                FillGuess(guess, at, 4, true, true);
                return;
            }

            // The dots around it in one row: up along the left side, the corner (5), and then right along the top. The first and last are there twice.
            int[] edge = _edge;
            const int corner = 5;
            for (int i = 0; i < 4; i++)
                edge[4 - i] = _work[at + i * WorkWidth - 1];
            for (int i = 0; i < 9; i++)
                edge[corner + i] = _work[at - WorkWidth - 1 + i];
            edge[0] = edge[1];
            edge[14] = edge[13];
            int average = 4;
            for (int i = 1; i <= 4; i++)
                average += edge[i] + edge[corner + i];

            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 4; x++)
                {
                    int value;
                    switch (guess)
                    {
                        case Guess.Above:
                            value = Three(corner + 1 + x);
                            break;
                        case Guess.Left:
                            value = Three(4 - y);
                            break;
                        case Guess.DownRight:
                            value = Three(corner + x - y);
                            break;
                        case Guess.SteepRight:
                            int right = 2 * x - y;
                            value = right < -1 ? Three(corner + 1 + right) : (y & 1) == 0 ? Two(corner + (right >> 1)) : Three(corner + (right + 1 >> 1));
                            break;
                        case Guess.DownLeft:
                            value = Three(7 + x + y);
                            break;
                        case Guess.SteepLeft:
                            value = x == 3 && y > 1 ? Three(9 + y) : (y & 1) == 0 ? Two(6 + x + (y >> 1)) : Three(7 + x + (y >> 1));
                            break;
                        case Guess.FlatRight:
                            int down = 2 * y - x;
                            value = down < -1 ? Three(4 - down) : (down & 1) == 0 ? Two(4 - (down >> 1)) : Three(4 - (down >> 1));
                            break;
                        case Guess.FlatLeft:
                            int along = x + 2 * y;
                            value = along > 5 ? edge[1] : (along & 1) == 0 ? Two(3 - (along >> 1)) : Three(3 - (along >> 1));
                            break;
                        default:
                            value = average >> 3;
                            break;
                    }
                    _work[at + y * WorkWidth + x] = (byte)value;
                }
        }

        /// <summary>The average of this dot of the edge and the next.</summary>
        private int Two(int at)
        {
            return _edge[at] + _edge[at + 1] + 1 >> 1;
        }

        /// <summary>The average of this dot of the edge, which counts double, and the ones on both sides.</summary>
        private int Three(int at)
        {
            return _edge[at - 1] + 2 * _edge[at] + _edge[at + 1] + 2 >> 2;
        }
        #endregion

        #region Smoothing
        /// <summary>Hides the edges between the blocks, and between the parts in them.</summary>
        private void SmoothBlock(int x, int y)
        {
            Smoothing how = _blockSmoothing[y * _blocksWide + x];
            if (how.Level == 0)
                return;
            int atY = (y * _strideY + x) * 16, atUV = (y * _strideUV + x) * 8;
            for (int pass = 0; pass < 2; pass++) // The upright edges first, and then the others.
            {
                bool isUpright = pass == 0;
                int across = isUpright ? 1 : _strideY, along = isUpright ? _strideY : 1;
                int acrossUV = isUpright ? 1 : _strideUV, alongUV = isUpright ? _strideUV : 1;
                if ((isUpright ? x : y) > 0)
                {
                    SmoothEdge(_y, atY, 16, along, across, how, how.Level + 4, true);
                    if (!_isSimpleSmoothing)
                    {
                        SmoothEdge(_u, atUV, 8, alongUV, acrossUV, how, how.Level + 4, true);
                        SmoothEdge(_v, atUV, 8, alongUV, acrossUV, how, how.Level + 4, true);
                    }
                }
                if (!how.IsInner)
                    continue;
                for (int i = 4; i < 16; i += 4)
                    SmoothEdge(_y, atY + i * across, 16, along, across, how, how.Level, false);
                if (!_isSimpleSmoothing)
                {
                    SmoothEdge(_u, atUV + 4 * acrossUV, 8, alongUV, acrossUV, how, how.Level, false);
                    SmoothEdge(_v, atUV + 4 * acrossUV, 8, alongUV, acrossUV, how, how.Level, false);
                }
            }
        }

        private void SmoothEdge(byte[] dots, int at, int length, int along, int across, Smoothing how, int level, bool isBlockEdge)
        {
            for (; length > 0; length--, at += along)
            {
                int p1 = dots[at - 2 * across], p0 = dots[at - across], q0 = dots[at], q1 = dots[at + across];
                if (Math.Abs(p0 - q0) * 2 + (Math.Abs(p1 - q1) >> 1) > level)
                    continue; // This is an edge in the picture itself.
                bool isSharp = true;
                if (!_isSimpleSmoothing)
                {
                    int p3 = dots[at - 4 * across], p2 = dots[at - 3 * across], q2 = dots[at + 2 * across], q3 = dots[at + 3 * across], most = how.Inside;
                    int stepP = Math.Abs(p1 - p0), stepQ = Math.Abs(q1 - q0);
                    if (Math.Abs(p3 - p2) > most || Math.Abs(p2 - p1) > most || stepP > most || stepQ > most || Math.Abs(q2 - q1) > most || Math.Abs(q3 - q2) > most)
                        continue;
                    isSharp = stepP > how.Sharp || stepQ > how.Sharp;
                    if (!isSharp && isBlockEdge)
                    {
                        int wide = Clamp(3 * (q0 - p0) + Clamp(p1 - q1, -128, 127), -128, 127);
                        int a1 = 27 * wide + 63 >> 7, a2 = 18 * wide + 63 >> 7, a3 = 9 * wide + 63 >> 7;
                        dots[at - 3 * across] = ToByte(p2 + a3);
                        dots[at - 2 * across] = ToByte(p1 + a2);
                        dots[at - across] = ToByte(p0 + a1);
                        dots[at] = ToByte(q0 - a1);
                        dots[at + across] = ToByte(q1 - a2);
                        dots[at + 2 * across] = ToByte(q2 - a3);
                        continue;
                    }
                }
                int change = 3 * (q0 - p0) + (isSharp ? Clamp(p1 - q1, -128, 127) : 0);
                int changeQ = Clamp(change + 4 >> 3, -16, 15), changeP = Clamp(change + 3 >> 3, -16, 15);
                dots[at - across] = ToByte(p0 + changeP);
                dots[at] = ToByte(q0 - changeQ);
                if (isSharp)
                    continue;
                int outer = changeQ + 1 >> 1;
                dots[at - 2 * across] = ToByte(p1 + outer);
                dots[at + across] = ToByte(q1 - outer);
            }
        }
        #endregion

        #region To ordinary colours
        /// <param name="alpha">How see-through each dot is, or null if none is.</param>
        public Pixels ToPixels(byte[] alpha)
        {
            var argb = new int[Width * Height];
            int lastColumn = (Width + 1 >> 1) - 1, lastRow = (Height + 1 >> 1) - 1;
            for (int y = 0, at = 0; y < Height; y++)
            {
                int near = (y >> 1) * _strideUV, far = Clamp((y >> 1) + ((y & 1) == 0 ? -1 : 1), 0, lastRow) * _strideUV;
                for (int x = 0; x < Width; x++, at++)
                {
                    int column = x >> 1, other = Clamp(column + ((x & 1) == 0 ? -1 : 1), 0, lastColumn);
                    int light = _y[y * _strideY + x] * 19077 >> 8, u = Blend(_u, near, far, column, other), v = Blend(_v, near, far, column, other);
                    int red = ToColour(light + (v * 26149 >> 8) - 14234);
                    int green = ToColour(light - (u * 6419 >> 8) - (v * 13320 >> 8) + 8708);
                    int blue = ToColour(light + (u * 33050 >> 8) - 17685);
                    argb[at] = (alpha == null ? 255 : alpha[at]) << 24 | red << 16 | green << 8 | blue;
                }
            }
            return new Pixels(Width, Height, argb);
        }

        /// <summary>The colours have one dot for every four, so in between they're a mix of the nearest four: 9, 3, 3 and 1 parts.</summary>
        private static int Blend(byte[] dots, int near, int far, int column, int other)
        {
            int a = dots[near + column], c = dots[far + column];
            if (other == column)
                return 3 * a + c + 2 >> 2;
            int b = dots[near + other], d = dots[far + other];
            return (a + 3 * b + 3 * c + d + 8 >> 3) + a >> 1;
        }

        private static int ToColour(int value)
        {
            return Clamp(value >> 6, 0, 255);
        }
        #endregion

        private static byte ToByte(int value)
        {
            return (byte)(value < 0 ? 0 : value > 255 ? 255 : value);
        }

        private static int Clamp(int value, int least, int most)
        {
            return value < least ? least : value > most ? most : value;
        }
    }
}
