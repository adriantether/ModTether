using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace ModTether.Core
{
    /// <summary>
    /// Finds a mod's readme, for its description, author and version, and its help file.
    /// </summary>
    public static class ReadmeReader
    {
        public const long LargestFile = 1024 * 1024;
        private const int LongestDescription = 30000;

        private static readonly string[] TextTypes = { ".txt", ".md", ".html", ".htm", "" };

        // Best first.
        private static readonly string[] GoodNames =
        {
            @"read[ _-]*me", @"descri", @"about|info"
        };

        private const string HelpNames = @"instruct|install|manual|guide|help";

        private const string OtherPapers = @"change[ _-]*log|changes|what'?s?[ _-]*new|history|licen[cs]e|credits|permission|copying";

        private static readonly Regex AuthorLabel = new Regex(
            @"^\W*(?:mod\s+)?(?:authors?|created\s+by|made\s+by|written\s+by)\s*[:=\-]+\s*(?<who>\S.*)$", RegexOptions.IgnoreCase);
        private static readonly Regex AuthorLine = new Regex(
            @"^\W*(?:(?:created|made|written)\s+)?by:?\s+(?<who>\S.*)$", RegexOptions.IgnoreCase);
        private static readonly Regex VersionLabel = new Regex(
            @"^\W*(?:mod\s+|current\s+|file\s+)?version\s*(?:[:=\-]+\s*v?(?<ver>\d+(?:\.\d+)*[a-z]?)\b|v?(?<ver>\d+(?:\.\d+)*[a-z]?)\W*$)", RegexOptions.IgnoreCase);
        private static readonly Regex VersionInTitle = new Regex(
            @"\b(?:v|version\s*)(?<ver>\d+(?:\.\d+)+[a-z]?)\b", RegexOptions.IgnoreCase);

        /// <summary>The file most likely to describe the mod, or null.</summary>
        public static string PickReadme(IEnumerable<string> files)
        {
            return Best(files, ReadmeRank);
        }

        /// <summary>The mod's help or instructions file, or null.</summary>
        public static string PickHelp(IEnumerable<string> files)
        {
            return Best(files, path => IsHelp(path) ? 0 : -1);
        }

        private static string Best(IEnumerable<string> files, Func<string, int> rank)
        {
            return files
                .Where(IsText)
                .Select(f => new { Path = f, Rank = rank(f), Depth = f.Count(c => c == '/') })
                .Where(f => f.Rank >= 0)
                .OrderBy(f => f.Rank).ThenBy(f => f.Depth).ThenBy(f => f.Path.Length)
                .Select(f => f.Path)
                .FirstOrDefault();
        }

        private static bool IsText(string path)
        {
            return TextTypes.Contains(Path.GetExtension(path).ToLowerInvariant())
                && !Regex.IsMatch(Path.GetFileNameWithoutExtension(path), OtherPapers, RegexOptions.IgnoreCase);
        }

        /// <summary>A "readme" is a readme even if the rest of its name mentions installing or help.</summary>
        private static bool IsHelp(string path)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            return Regex.IsMatch(name, HelpNames, RegexOptions.IgnoreCase)
                && !Regex.IsMatch(name, GoodNames[0], RegexOptions.IgnoreCase);
        }

        private static int ReadmeRank(string path)
        {
            if (IsHelp(path))
                return -1;
            string name = Path.GetFileNameWithoutExtension(path);
            for (int i = 0; i < GoodNames.Length; i++)
            {
                if (Regex.IsMatch(name, GoodNames[i], RegexOptions.IgnoreCase))
                    return i;
            }
            // Any other text file only counts if it is at the top of the archive.
            return path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) && path.IndexOf('/') < 0 ? GoodNames.Length : -1;
        }

        /// <summary>Fills in what the mod's details don't have yet.</summary>
        public static void ReadReadme(string file, ModEntry info)
        {
            string text = ReadText(file);
            if (text == "")
                return;

            // Details are near the top; further down, "version" and "by" are usually about something else.
            List<string> top = text.Split('\n').Select(l => l.Trim()).Where(l => l != "").Take(40).ToList();
            if (string.IsNullOrEmpty(info.Author))
            {
                info.Author = FirstMatch(top, AuthorLabel, "who") ?? FirstMatch(top.Take(5), AuthorLine, "who");
                if (info.Author != null)
                    info.Author = info.Author.Trim(' ', '*', '_', '=', '-', '#', '.');
            }
            if (string.IsNullOrEmpty(info.Version))
                info.Version = FirstMatch(top.Take(3), VersionInTitle, "ver") ?? FirstMatch(top, VersionLabel, "ver");

            info.Description = (string.IsNullOrEmpty(info.Description) ? "" : info.Description + "\n\n") + WithHeading(file, text);
        }

        public static void ReadHelp(string file, ModEntry info)
        {
            string text = ReadText(file);
            if (text != "")
                info.Help = WithHeading(file, text);
        }

        private static string WithHeading(string file, string text)
        {
            if (text.Length > LongestDescription)
                text = text.Substring(0, LongestDescription) + "\n\n(The rest is in the file itself.)";
            return "From " + Path.GetFileName(file) + ":\n\n" + text;
        }

        private static string ReadText(string file)
        {
            if (new FileInfo(file).Length > LargestFile)
                return "";
            string text = Decode(File.ReadAllBytes(file));
            string type = Path.GetExtension(file).ToLowerInvariant();
            if (type == ".html" || type == ".htm")
                text = FromHtml(text);
            return text.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        }

        private static string FirstMatch(IEnumerable<string> lines, Regex pattern, string group)
        {
            return lines.Where(l => l.Length <= 160).Select(l => pattern.Match(l)).Where(m => m.Success)
                .Select(m => m.Groups[group].Value.Trim()).FirstOrDefault(v => v != "");
        }

        /// <summary>Old readmes come in all sorts of encodings.</summary>
        private static string Decode(byte[] bytes)
        {
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            try
            {
                return new UTF8Encoding(false, true).GetString(bytes).TrimStart('\uFEFF').Replace("\0", "");
            }
            catch (ArgumentException)
            {
                return Encoding.GetEncoding(28591).GetString(bytes).Replace("\0", "");
            }
        }

        private static string FromHtml(string html)
        {
            string text = Regex.Replace(html, @"<(script|style|head)\b.*?</\1>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            text = Regex.Replace(text, @"\s+", " ");
            text = Regex.Replace(text, @"<br\s*/?>|</(p|div|h\d|li|tr)>", "\n", RegexOptions.IgnoreCase);
            text = WebUtility.HtmlDecode(Regex.Replace(text, "<[^>]+>", ""));
            return Regex.Replace(text, @"\n[ \n]*\n", "\n\n");
        }

        /// <summary>Removes the [b]forum codes[/b] that descriptions copied from Nexus are full of.</summary>
        public static string RemoveForumCodes(string text)
        {
            text = Regex.Replace(text ?? "", @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            return Regex.Replace(text, @"\[/?(b|i|u|s|url|img|size|color|center|left|right|font|list|quote|spoiler|heading|line|youtube|\*)(=[^\]]*)?\]",
                "", RegexOptions.IgnoreCase).Trim();
        }
    }
}
