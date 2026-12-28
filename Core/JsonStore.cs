using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ModTether.Core
{
    /// <summary>Reads and writes objects as readable JSON files.</summary>
    public static class JsonStore
    {
        private static readonly JsonSerializerOptions Options = CreateOptions();

        private static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }

        public static string ToText<T>(T value)
        {
            return JsonSerializer.Serialize(value, Options);
        }

        public static T FromText<T>(string text)
        {
            return JsonSerializer.Deserialize<T>(text, Options);
        }

        public static T Load<T>(string path)
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path, Encoding.UTF8), Options);
        }

        /// <summary>Writes to a side file first, so a crash can't leave half a config file behind.</summary>
        public static void Save<T>(string path, T value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(value, Options), new UTF8Encoding(false));
            File.Move(temp, path, true);
        }
    }
}
