using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ModTether.Core
{
    /// <summary>Unpacks archives with the 7-Zip program, .7z, .zip and .rar alike, and makes new .7z ones.</summary>
    public class SevenZip
    {
        private readonly string _exe;

        public SevenZip(string exe)
        {
            _exe = exe;
        }

        /// <param name="only">Unpack just these files, or null for everything.</param>
        public void Extract(string archive, string destination, Action<int> percent, IEnumerable<string> only = null)
        {
            Directory.CreateDirectory(destination);
            var arguments = new List<string> { "x", "-y", "-bsp1", "-spd", "-o" + destination, "--", archive };
            if (only != null)
                arguments.AddRange(only);

            Run(arguments, line => ReadPercent(line, percent));
        }

        /// <summary>Reads what is in an archive without unpacking it.</summary>
        public List<ArchiveItem> List(string archive)
        {
            var items = new List<ArchiveItem>();
            ArchiveItem current = null;
            bool inFiles = false;
            Run(new List<string> { "l", "-slt", "-sccUTF-8", "--", archive }, line =>
            {
                if (line.StartsWith("----------"))
                    inFiles = true;
                if (!inFiles)
                    return;
                if (line.StartsWith("Path = "))
                {
                    current = new ArchiveItem { RawPath = line.Substring(7), Path = line.Substring(7).Replace('\\', '/') };
                    items.Add(current);
                }
                else if (current == null)
                    return;
                else if (line.StartsWith("Size = "))
                {
                    long size;
                    long.TryParse(line.Substring(7), out size);
                    current.Size = size;
                }
                else if (line.StartsWith("CRC = "))
                    current.Crc = line.Substring(6).Trim();
                else if (line.StartsWith("Attributes = D") || line == "Folder = +")
                    current.IsFolder = true;
            });
            items.RemoveAll(i => i.IsFolder);
            return items;
        }

        /// <summary>Adds files to a .7z archive, and makes it if it isn't there.</summary>
        /// <param name="files">Their places in the folder, with forward slashes. They keep those in the archive.</param>
        public void Add(string archive, string folder, IEnumerable<string> files, Action<int> percent)
        {
            string list = Path.GetTempFileName(); // There can be too many for a command line.
            try
            {
                File.WriteAllLines(list, files.Select(f => f.Replace('/', Path.DirectorySeparatorChar)), new UTF8Encoding(false));
                Run(new List<string> { "a", "-t7z", "-y", "-bsp1", "-spd", "-scsUTF-8", archive, "@" + list }, line => ReadPercent(line, percent),
                    folder, "7-Zip could not pack these files. One may be open in another program, or the drive may be full.");
            }
            finally
            {
                File.Delete(list);
            }
        }

        private static void ReadPercent(string line, Action<int> percent)
        {
            Match match = Regex.Match(line, @"^\s*(\d{1,3})%");
            if (match.Success && percent != null)
                percent(Math.Min(100, int.Parse(match.Groups[1].Value)));
        }

        private void Run(List<string> arguments, Action<string> onLine, string workingFolder = null,
            string problem = "7-Zip could not read this file. The download may be damaged, incomplete or password protected.")
        {
            var start = new ProcessStartInfo(_exe)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workingFolder ?? "",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8
            };
            foreach (string argument in arguments)
                start.ArgumentList.Add(argument);

            var errors = new StringBuilder();
            using (var process = new Process { StartInfo = start })
            {
                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        onLine(e.Data);
                };
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data))
                        errors.AppendLine(e.Data);
                };

                try
                {
                    process.Start();
                }
                catch (Exception ex)
                {
                    throw new ModException("7-Zip could not be started. Check Settings > 7-Zip program.", ex);
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.StandardInput.Close(); // A password prompt then fails instead of waiting for ever.
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new ModException(problem
                        + Environment.NewLine + Environment.NewLine + errors.ToString().Trim());
                }
            }
        }
    }

    public class ArchiveItem
    {
        /// <summary>With forward slashes.</summary>
        public string Path { get; set; }
        /// <summary>Exactly as 7-Zip wrote it, to ask for this file again.</summary>
        public string RawPath { get; set; }
        public long Size { get; set; }
        public string Crc { get; set; }
        public bool IsFolder { get; set; }
    }
}
