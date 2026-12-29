using System;
using System.Text;

namespace ModTether.Core.EasyEdits
{
    /// <summary>Text as it is in plugins. English is in the old Western letters, and some languages are in Unicode. Plain letters are the same in both.</summary>
    internal static class PluginText
    {
        private static readonly Encoding Western = Encoding.GetEncoding(28591);
        private static readonly Encoding Unicode = new UTF8Encoding(false, true);

        public static string Decode(byte[] data)
        {
            int length = Array.IndexOf(data, (byte)0);
            if (length < 0)
                length = data.Length;
            try
            {
                return Unicode.GetString(data, 0, length);
            }
            catch (ArgumentException)
            {
                return Western.GetString(data, 0, length);
            }
        }

        public static byte[] Encode(string text, string language = "en")
        {
            byte[] letters = (language == "en" ? Western : Unicode).GetBytes(text);
            Array.Resize(ref letters, letters.Length + 1); // It ends with a zero.
            return letters;
        }

        public static bool CanEncode(string text, string language)
        {
            return language != "en" || Western.GetString(Western.GetBytes(text)) == text;
        }
    }
}
