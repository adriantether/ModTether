using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Gets the names of the materials out of a model (.nif). The start of the file has a list of every text that's in it, so the rest of it
    /// doesn't have to be understood. The layout is from NifTools: https://github.com/niftools/nifxml
    /// </summary>
    internal static class ModelReader
    {
        private const string Start = "Gamebryo File Format";
        private const uint Fallout4 = 130; // The earliest that its models have.

        public static List<string> Materials(byte[] model)
        {
            try
            {
                using (var reader = new BinaryReader(new MemoryStream(model)))
                    return Read(reader, model);
            }
            catch (Exception ex) when (ex is EndOfStreamException || ex is ArgumentException)
            {
                throw new LooksException("One of its models is damaged.", ex);
            }
        }

        private static List<string> Read(BinaryReader reader, byte[] model)
        {
            int end = Array.IndexOf(model, (byte)'\n');
            if (end < Start.Length || end > 100 || Encoding.ASCII.GetString(model, 0, Start.Length) != Start)
                throw new LooksException("One of its models isn't one for Fallout 4.");
            reader.BaseStream.Position = end + 1 + 4 + 1 + 4; // The version, which way round numbers are, and who it's for.
            uint blocks = reader.ReadUInt32();
            uint kind = reader.ReadUInt32();
            if (kind < Fallout4)
                throw new LooksException("One of its models isn't one for Fallout 4.");
            Skip(reader, reader.ReadByte()); // Who made it.
            if (kind > Fallout4)
                reader.ReadUInt32();
            else
                Skip(reader, reader.ReadByte());
            Skip(reader, reader.ReadByte()); // How it was made, and from what.
            Skip(reader, reader.ReadByte());
            int types = reader.ReadUInt16();
            for (int i = 0; i < types; i++)
                Skip(reader, reader.ReadUInt32());
            Skip(reader, blocks * 6L); // The type and size of each block.
            uint texts = reader.ReadUInt32();
            reader.ReadUInt32(); // The longest.
            var materials = new List<string>();
            for (uint i = 0; i < texts; i++)
            {
                uint length = reader.ReadUInt32();
                long at = reader.BaseStream.Position;
                Skip(reader, length);
                string text = Encoding.Latin1.GetString(model, (int)at, (int)length).TrimEnd('\0');
                if (text.EndsWith(".bgsm", StringComparison.OrdinalIgnoreCase))
                    materials.Add(text);
            }
            return materials;
        }

        private static void Skip(BinaryReader reader, long size)
        {
            if (size > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new EndOfStreamException();
            reader.BaseStream.Position += size;
        }
    }
}
