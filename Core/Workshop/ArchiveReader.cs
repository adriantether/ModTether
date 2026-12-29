using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace ModTether.Core.Workshop
{
    /// <summary>One file in a .ba2 archive.</summary>
    internal class ArchivedFile
    {
        /// <summary>Its place in the Data folder, with forward slashes.</summary>
        public string Name;
        /// <summary>What it takes up once it's out.</summary>
        public long Size;
        public List<ArchivedPart> Parts = new List<ArchivedPart>();
        /// <summary>For a texture, the start of the .dds file, which the archive leaves out. Null for anything else.</summary>
        public byte[] Header;
    }

    internal struct ArchivedPart
    {
        public long Offset;
        /// <summary>0 if it isn't compressed.</summary>
        public uint PackedSize;
        public uint Size;
    }

    /// <summary>
    /// Reads Fallout 4's .ba2 archives: the general kind (GNRL) and the one for textures (DX10), in version 1 and in versions 7 and 8 from the
    /// newer game. It never changes an archive.
    /// </summary>
    internal static class ArchiveReader
    {
        private const int HeaderSize = 24;
        private const int GeneralSize = 36;
        private const int TextureSize = 24;
        private const int PartSize = 24;

        public static List<ArchivedFile> List(string path)
        {
            using (FileStream stream = Open(path))
            using (var reader = new BinaryReader(stream, Encoding.UTF8))
            {
                try
                {
                    return Read(stream, reader);
                }
                catch (EndOfStreamException)
                {
                    throw Damaged();
                }
            }
        }

        private static FileStream Open(string path)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        private static WorkshopException Damaged()
        {
            return new WorkshopException("The archive is damaged, or isn't finished.");
        }

        private static List<ArchivedFile> Read(FileStream stream, BinaryReader reader)
        {
            if (stream.Length < HeaderSize || Tag(reader) != "BTDX")
                throw new WorkshopException("It isn't a Fallout 4 archive.");
            uint version = reader.ReadUInt32();
            string kind = Tag(reader);
            uint count = reader.ReadUInt32();
            long names = reader.ReadInt64();
            if ((version != 1 && version != 7 && version != 8) || (kind != "GNRL" && kind != "DX10"))
                throw new WorkshopException("It's a kind of archive that ModTether can't read (" + kind + ", version " + version + ").");
            if (count > stream.Length / TextureSize || names < 0 || names > stream.Length)
                throw Damaged();
            if (names == 0 && count > 0)
                throw new WorkshopException("The names of the files were left out of this archive, so they can't be listed.");

            var files = new List<ArchivedFile>();
            for (uint i = 0; i < count; i++)
                files.Add(kind == "GNRL" ? ReadGeneral(reader) : ReadTexture(reader));
            foreach (ArchivedFile file in files)
            {
                foreach (ArchivedPart part in file.Parts)
                {
                    if (part.Offset < 0 || part.Offset + (part.PackedSize == 0 ? part.Size : part.PackedSize) > stream.Length)
                        throw Damaged();
                }
            }

            stream.Position = names;
            foreach (ArchivedFile file in files)
            {
                int length = reader.ReadUInt16();
                byte[] name = reader.ReadBytes(length);
                if (name.Length < length)
                    throw Damaged();
                file.Name = Encoding.UTF8.GetString(name).Replace('\\', '/').TrimStart('/');
            }
            return files;
        }

        private static string Tag(BinaryReader reader)
        {
            return Encoding.ASCII.GetString(reader.ReadBytes(4));
        }

        private static ArchivedFile ReadGeneral(BinaryReader reader)
        {
            reader.ReadBytes(GeneralSize - 20); // Fingerprints of the name, and flags.
            var part = new ArchivedPart { Offset = reader.ReadInt64(), PackedSize = reader.ReadUInt32(), Size = reader.ReadUInt32() };
            reader.ReadUInt32();
            return new ArchivedFile { Size = part.Size, Parts = { part } };
        }

        private static ArchivedFile ReadTexture(BinaryReader reader)
        {
            reader.ReadBytes(13); // Fingerprints of the name, and an unused byte.
            int parts = reader.ReadByte();
            reader.ReadUInt16();
            int height = reader.ReadUInt16();
            int width = reader.ReadUInt16();
            int mips = reader.ReadByte();
            int format = reader.ReadByte();
            bool isCube = (reader.ReadUInt16() & 1) != 0;
            var file = new ArchivedFile { Header = TextureHeader.Make(width, height, mips, format, isCube) };
            file.Size = file.Header.Length;
            for (int i = 0; i < parts; i++)
            {
                var part = new ArchivedPart { Offset = reader.ReadInt64(), PackedSize = reader.ReadUInt32(), Size = reader.ReadUInt32() };
                reader.ReadBytes(PartSize - 16); // Which sizes of the picture are in it.
                file.Parts.Add(part);
                file.Size += part.Size;
            }
            return file;
        }

        /// <summary>What is in one file, or null if the archive doesn't have it.</summary>
        /// <param name="name">Its place in the Data folder, with forward slashes. Capitals don't matter.</param>
        public static byte[] Read(string archive, string name)
        {
            ArchivedFile file = List(archive).Find(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return file == null ? null : Read(archive, file);
        }

        /// <summary>What is in one file. For a texture, that's the whole .dds file.</summary>
        public static byte[] Read(string archive, ArchivedFile file)
        {
            using (FileStream source = Open(archive))
            using (var output = new MemoryStream())
            {
                if (file.Header != null)
                    output.Write(file.Header, 0, file.Header.Length);
                foreach (ArchivedPart part in file.Parts)
                    Unpack(source, part, output);
                return output.ToArray();
            }
        }

        /// <summary>Takes one file out. Nothing is left behind if it goes wrong, and a file that is already there is never replaced.</summary>
        public static void Extract(string archive, ArchivedFile file, string target)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            string unfinished = target + ".unfinished";
            try
            {
                using (FileStream source = Open(archive))
                using (var output = new FileStream(unfinished, FileMode.Create, FileAccess.Write))
                {
                    if (file.Header != null)
                        output.Write(file.Header, 0, file.Header.Length);
                    foreach (ArchivedPart part in file.Parts)
                        Unpack(source, part, output);
                }
                File.Move(unfinished, target);
            }
            catch (InvalidDataException)
            {
                throw Damaged();
            }
            finally
            {
                File.Delete(unfinished);
            }
        }

        private static void Unpack(FileStream source, ArchivedPart part, Stream output)
        {
            source.Position = part.Offset;
            if (part.PackedSize == 0)
            {
                Copy(source, part.Size, output);
                return;
            }
            source.Position += 2; // The two bytes in front that say how it was compressed.
            using (var unpacked = new DeflateStream(source, CompressionMode.Decompress, true))
                Copy(unpacked, part.Size, output);
        }

        private static void Copy(Stream from, long size, Stream to)
        {
            var buffer = new byte[81920];
            while (size > 0)
            {
                int read = from.Read(buffer, 0, (int)Math.Min(buffer.Length, size));
                if (read == 0)
                    throw Damaged();
                to.Write(buffer, 0, read);
                size -= read;
            }
        }
    }
}
