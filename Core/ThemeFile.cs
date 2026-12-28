using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ModTether.Core
{
    /// <summary>
    /// A theme saved by the theme designer: a .theme.json file with a style for each kind of control. A style only holds what is
    /// different from the one called Default.
    /// </summary>
    public class ThemeFile
    {
        public const string Extension = ".theme.json";
        private const string DefaultStyle = "Default";
        private const int LargestFile = 1024 * 1024;

        // Each value under "Style.key", such as "Button.backColor".
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public string Name { get; internal set; }

        /// <summary>Reads and checks a theme. Throws InvalidDataException, with a message for the user, if it isn't one.</summary>
        public static ThemeFile Load(string path)
        {
            if (new FileInfo(path).Length > LargestFile)
                throw new InvalidDataException("This file is far too big to be a theme.");
            var theme = new ThemeFile();
            try
            {
                theme.Read(File.ReadAllText(path, Encoding.UTF8));
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("This file is damaged, or it isn't a theme.", ex);
            }
            if (theme.Find("backColor", DefaultStyle, "Form") == null || theme.Find("foreColor", DefaultStyle, "Form") == null)
                throw new InvalidDataException("This isn't a theme from the theme designer. It has no text and background colours in it.");

            string fallback = Path.GetFileName(path);
            foreach (string ending in new[] { Extension, ".json" })
            {
                if (fallback.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
                    fallback = fallback.Substring(0, fallback.Length - ending.Length);
            }
            theme.Name = SettingsSetup.CleanName(string.IsNullOrWhiteSpace(theme.Name) ? fallback : theme.Name);
            return theme;
        }

        private void Read(string text)
        {
            var options = new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip };
            using (JsonDocument document = JsonDocument.Parse(text, options))
            {
                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    return;
                foreach (JsonProperty part in document.RootElement.EnumerateObject())
                {
                    if (part.NameEquals("name") && part.Value.ValueKind == JsonValueKind.String)
                        Name = part.Value.GetString();
                    if (!part.NameEquals("styles") || part.Value.ValueKind != JsonValueKind.Object)
                        continue;
                    foreach (JsonProperty style in part.Value.EnumerateObject().Where(s => s.Value.ValueKind == JsonValueKind.Object))
                    {
                        foreach (JsonProperty value in style.Value.EnumerateObject().Where(v => v.Value.ValueKind == JsonValueKind.String))
                            _values[style.Name + "." + value.Name] = value.Value.GetString();
                    }
                }
            }
        }

        /// <summary>A style's colour, or Default's if the style doesn't have its own. Null if neither does.</summary>
        public Color? Get(string style, string key)
        {
            return Find(key, style, DefaultStyle);
        }

        /// <summary>The colour from the first of these styles that has it, or null.</summary>
        public Color? Find(string key, params string[] styles)
        {
            foreach (string style in styles)
            {
                if (_values.TryGetValue(style + "." + key, out string text) && ReadColor(text) is Color color)
                    return color;
            }
            return null;
        }

        /// <summary>Understands #RRGGBB, #RGB, #AARRGGBB and names such as Red. See-through colours are made solid.</summary>
        private static Color? ReadColor(string text)
        {
            text = (text ?? "").Trim();
            if (!text.StartsWith("#", StringComparison.Ordinal))
            {
                Color named = Color.FromName(text);
                return named.IsKnownColor && named.A == 255 ? Color.FromArgb(named.R, named.G, named.B) : (Color?)null;
            }
            string digits = text.Substring(1);
            if (digits.Length == 3)
                digits = string.Concat(digits.Select(c => new string(c, 2)));
            if (digits.Length == 8)
                digits = digits.Substring(2);
            if (digits.Length != 6 || !int.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int value))
                return null;
            return Color.FromArgb((value >> 16) & 255, (value >> 8) & 255, value & 255);
        }
    }

    /// <summary>The themes that have been imported, one file each.</summary>
    public class ThemeLibrary
    {
        private readonly string[] _folders;

        /// <summary>Themes are saved in the first of these folders that Windows allows, and read from all of them.</summary>
        public ThemeLibrary(params string[] folders)
        {
            _folders = folders;
        }

        /// <summary>The Themes folder next to appsettings.json, wherever that is.</summary>
        public static ThemeLibrary Open()
        {
            return new ThemeLibrary(new[] { AppSettings.FilePath(), AppSettings.FallbackPath() }
                .Select(p => Path.Combine(Path.GetDirectoryName(p), "Themes")).ToArray());
        }

        /// <summary>All of them by name. A file that can't be read is left out.</summary>
        public List<ThemeFile> Load()
        {
            var themes = new List<ThemeFile>();
            foreach (string folder in _folders.Where(Directory.Exists))
            {
                foreach (string path in Directory.GetFiles(folder, "*" + ThemeFile.Extension))
                {
                    try
                    {
                        ThemeFile theme = ThemeFile.Load(path);
                        // The file's name decides, as that is what it's found by.
                        theme.Name = Path.GetFileName(path).Substring(0, Path.GetFileName(path).Length - ThemeFile.Extension.Length);
                        if (!themes.Any(t => t.Name.Equals(theme.Name, StringComparison.OrdinalIgnoreCase)))
                            themes.Add(theme);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return themes.OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public bool Has(string name)
        {
            return _folders.Any(f => File.Exists(PathFor(f, name)));
        }

        /// <summary>Keeps a copy of a theme's file under this name, in place of any that is there already.</summary>
        public void Import(string path, string name)
        {
            byte[] content = File.ReadAllBytes(path); // Read before anything is removed, in case it's one of ours.
            for (int i = 0; i < _folders.Length; i++)
            {
                try
                {
                    Directory.CreateDirectory(_folders[i]);
                    // By way of a side file, so that a crash can't leave half a theme behind.
                    string temp = PathFor(_folders[i], name) + ".tmp";
                    File.WriteAllBytes(temp, content);
                    File.Move(temp, PathFor(_folders[i], name), true);
                    return;
                }
                catch (Exception ex) when (i < _folders.Length - 1 && (ex is UnauthorizedAccessException || ex is IOException))
                {
                }
            }
        }

        public void Delete(string name)
        {
            foreach (string path in _folders.Select(f => PathFor(f, name)).Where(File.Exists))
                File.Delete(path);
        }

        private static string PathFor(string folder, string name)
        {
            return Path.Combine(folder, name + ThemeFile.Extension);
        }
    }
}
