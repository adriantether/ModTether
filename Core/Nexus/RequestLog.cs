using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ModTether.Core.Nexus
{
    /// <summary>
    /// Counts the requests this app sent in the last 24 hours, in a small text file with a line for each minute that had any.
    /// It's only for showing, so a problem with the file never gets in the way of a request.
    /// </summary>
    internal class RequestLog
    {
        private const string TimeFormat = "yyyy-MM-ddTHH:mm";
        private readonly string _path;
        private SortedDictionary<DateTime, int> _minutes;

        public RequestLog(string path)
        {
            _path = path;
        }

        public int CountLastDay(DateTime utcNow)
        {
            Load();
            return _minutes.Where(m => IsLastDay(m.Key, utcNow)).Sum(m => m.Value);
        }

        public void Add(DateTime utcNow)
        {
            Load();
            foreach (DateTime old in _minutes.Keys.Where(m => !IsLastDay(m, utcNow)).ToList())
                _minutes.Remove(old);
            var minute = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, 0, DateTimeKind.Utc);
            _minutes.TryGetValue(minute, out int count);
            _minutes[minute] = count + 1;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));
                File.WriteAllLines(_path, _minutes.Select(m => m.Key.ToString(TimeFormat, CultureInfo.InvariantCulture) + " " + m.Value.ToString(CultureInfo.InvariantCulture)));
            }
            catch (IOException) { } // The count still goes on until the app is closed.
            catch (UnauthorizedAccessException) { }
        }

        private static bool IsLastDay(DateTime minute, DateTime utcNow)
        {
            return minute > utcNow.AddDays(-1) && minute <= utcNow.AddMinutes(1);
        }

        private void Load()
        {
            if (_minutes != null)
                return;
            _minutes = new SortedDictionary<DateTime, int>();
            try
            {
                if (!File.Exists(_path))
                    return;
                foreach (string[] parts in File.ReadAllLines(_path).Select(line => line.Split(' ')))
                {
                    if (parts.Length == 2 && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int count)
                        && DateTime.TryParseExact(parts[0], TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime minute))
                        _minutes[minute] = count;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
