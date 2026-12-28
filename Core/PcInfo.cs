using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ModTether.Core
{
    public enum PartMaker { Unknown, Nvidia, Amd, Intel }

    /// <summary>What this PC has in it. Anything that can't be read is left empty or 0.</summary>
    public class PcInfo
    {
        public string Graphics = "";
        public double GraphicsMemory; // In GB, as is Memory.
        public double Memory;
        /// <summary>How many sticks the memory is on, and for instance "DDR4 3200".</summary>
        public int MemorySticks;
        public string MemoryType = "";
        public string Processor = "";
        public int Cores;
        public int ScreenWidth, ScreenHeight;

        public static PcInfo Read()
        {
            var info = new PcInfo();
            Try(info.ReadGraphics);
            Try(info.ReadMemory);
            Try(info.ReadScreen);
            Try(info.ReadFirmware);
            Try(() => info.Processor = Tidy(Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", null) as string));
            return info;
        }

        public string ScreenText()
        {
            if (ScreenWidth == 0)
                return "";
            string name = GameSettings.NameOfSize(ScreenWidth, ScreenHeight);
            return ScreenWidth + " x " + ScreenHeight + (name == "" ? "" : " (" + name + ")");
        }

        /// <summary>For instance "NVIDIA GeForce RTX 4060 Ti, 8 GB".</summary>
        public string GraphicsText()
        {
            string name = Tidy(Regex.Replace(Graphics, @"\((TM|R)\)", " "));
            return name + (name != "" && GraphicsMemory >= 1 ? ", " + Math.Round(GraphicsMemory) + " GB" : "");
        }

        /// <summary>
        /// Which quality set suits this PC, 0 for Low to 3 for Ultra, or -1 if there isn't enough to go on. The game's own
        /// launcher does this with a long list of cards. Graphics memory is a simple stand-in that also works for cards newer
        /// than the game.
        /// </summary>
        public int SuggestQuality(int width, int height)
        {
            if (Graphics == "" || (GraphicsMemory <= 0 && !IsBuiltIn))
                return -1;
            int level = IsBuiltIn || GraphicsMemory < 1.9 ? 0 : GraphicsMemory < 3.8 ? 1 : GraphicsMemory < 5.8 ? 2 : 3;
            long dots = (long)width * height;
            if ((dots > 5000000 && GraphicsMemory < 11) || (dots > 3000000 && GraphicsMemory < 5.8))
                level--; // 4K is four times the work of 1080p.
            if (Memory > 0 && Memory < 7.5)
                level = Math.Min(level, 1);
            return Math.Max(0, level);
        }

        /// <summary>Graphics that are part of the processor, and borrow the PC's own memory.</summary>
        public bool IsBuiltIn
        {
            get
            {
                return (MakerOf(Graphics) == PartMaker.Intel && !Graphics.Contains("Arc"))
                    || Regex.IsMatch(Graphics, @"^AMD Radeon(\(TM\))?( Vega \d+| \d+M)?( Graphics)?$");
            }
        }

        public static PartMaker MakerOf(string part)
        {
            return Regex.IsMatch(part, "NVIDIA|GeForce|Quadro", RegexOptions.IgnoreCase) ? PartMaker.Nvidia
                : Regex.IsMatch(part, @"\bAMD\b|\bATI\b|Radeon|Ryzen", RegexOptions.IgnoreCase) ? PartMaker.Amd
                : Regex.IsMatch(part, "Intel", RegexOptions.IgnoreCase) ? PartMaker.Intel : PartMaker.Unknown;
        }

        /// <summary>For instance "AMD Ryzen 7 5800X", without the extra words the makers add.</summary>
        public string PlainProcessorName
        {
            get
            {
                string name = Regex.Replace(Processor, @"\((TM|R)\)|\bCPU\b|@.*$|\b\d+th Gen\b|\b(\d+|Six|Eight|Quad|Twelve|Sixteen)-Cores?\b|\bProcessor\b|\bwith Radeon.*$", " ", RegexOptions.IgnoreCase);
                return Tidy(name);
            }
        }

        /// <summary>Just the model, for instance "Ryzen 7 5800X".</summary>
        public string ShortProcessorName
        {
            get { return Tidy(Regex.Replace(PlainProcessorName, @"\b(AMD|Intel)\b", " ", RegexOptions.IgnoreCase)); }
        }

        /// <summary>Just the model, for instance "RTX 4060 Ti".</summary>
        public string ShortGraphicsName
        {
            get
            {
                string name = Tidy(Regex.Replace(Graphics, @"\((TM|R)\)|\b(NVIDIA|GeForce|AMD|ATI|Radeon|Intel|Graphics)\b", " ", RegexOptions.IgnoreCase));
                return name != "" ? name : Tidy(Regex.Replace(Graphics, @"\((TM|R)\)|\b(NVIDIA|AMD|Intel)\b", " ", RegexOptions.IgnoreCase));
            }
        }

        private void ReadGraphics()
        {
            var cards = new List<KeyValuePair<string, double>>();
            using (RegistryKey all = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
            {
                foreach (string name in (all?.GetSubKeyNames() ?? new string[0]).Where(n => Regex.IsMatch(n, @"^\d{4}$")))
                {
                    try
                    {
                        using (RegistryKey card = all.OpenSubKey(name))
                        {
                            if (card?.GetValue("DriverDesc") is string text)
                                cards.Add(new KeyValuePair<string, double>(Tidy(text), MemoryOf(card)));
                        }
                    }
                    catch (Exception)
                    {
                        // One that can't be opened doesn't matter if another can.
                    }
                }
            }

            // Windows remembers cards that have been taken out, so only count those it is using.
            List<string> inUse = CardsInUse();
            List<KeyValuePair<string, double>> present = cards.Where(c => inUse.Contains(c.Key)).ToList();
            if (present.Count == 0)
                present = cards;
            // Laptops often have two. The game normally runs on the one with memory of its own.
            KeyValuePair<string, double> best = present.OrderByDescending(c => c.Value).FirstOrDefault();
            Graphics = best.Key ?? inUse.FirstOrDefault() ?? "";
            GraphicsMemory = best.Value;
        }

        private static double MemoryOf(RegistryKey card)
        {
            const double gigabyte = 1024.0 * 1024 * 1024;
            object size = card.GetValue("HardwareInformation.qwMemorySize") ?? card.GetValue("HardwareInformation.MemorySize");
            if (size is long big)
                return big / gigabyte;
            if (size is int small)
                return unchecked((uint)small) / gigabyte;
            if (size is byte[] bytes && bytes.Length >= 8)
                return BitConverter.ToInt64(bytes, 0) / gigabyte;
            return size is byte[] few && few.Length >= 4 ? BitConverter.ToUInt32(few, 0) / gigabyte : 0;
        }

        private static List<string> CardsInUse()
        {
            var names = new List<string>();
            var device = new DisplayDevice { Size = Marshal.SizeOf(typeof(DisplayDevice)) };
            for (uint i = 0; EnumDisplayDevices(null, i, ref device, 0); i++)
            {
                names.Add(Tidy(device.Description));
                device.Size = Marshal.SizeOf(typeof(DisplayDevice));
            }
            return names.Distinct().ToList();
        }

        private void ReadMemory()
        {
            // What is fitted, rather than what is left after Windows and the graphics have taken their share.
            if (GetPhysicallyInstalledSystemMemory(out long kilobytes))
                Memory = kilobytes / 1024.0 / 1024.0;
        }

        private void ReadScreen()
        {
            var mode = new DisplayMode { Size = (short)Marshal.SizeOf(typeof(DisplayMode)) };
            if (!EnumDisplaySettings(null, -1, ref mode)) // The main screen, as it is set now.
                return;
            ScreenWidth = mode.Width;
            ScreenHeight = mode.Height;
        }

        /// <summary>The PC's own list of what is fitted (SMBIOS), which has the sticks of memory and the processor's cores.</summary>
        private void ReadFirmware()
        {
            const uint provider = 0x52534D42; // "RSMB"
            uint size = GetSystemFirmwareTable(provider, 0, null, 0);
            if (size < 8 || size > 4 * 1024 * 1024)
                return;
            var data = new byte[size];
            if (GetSystemFirmwareTable(provider, 0, data, size) == size)
                ReadParts(data);
        }

        public void ReadParts(byte[] data)
        {
            int sticks = 0, cores = 0, speed = 0;
            string type = "";
            int at = 8; // Past the header Windows adds.
            while (at + 4 <= data.Length)
            {
                int kind = data[at], length = data[at + 1];
                if (length < 4 || at + length > data.Length || kind == 127)
                    break;
                if (kind == 17 && length > 0x16)
                {
                    int amount = BitConverter.ToUInt16(data, at + 0x0C);
                    if (amount != 0 && amount != 0xFFFF) // An empty slot has 0.
                    {
                        sticks++;
                        type = MemoryName(data[at + 0x12]);
                        speed = BitConverter.ToUInt16(data, at + 0x15);
                        if (length > 0x21 && BitConverter.ToUInt16(data, at + 0x20) > 0)
                            speed = BitConverter.ToUInt16(data, at + 0x20); // What it's set to, rather than what it could do.
                    }
                }
                else if (kind == 4 && length > 0x23 && data[at + 0x23] != 0xFF)
                    cores += data[at + 0x23];
                // Each entry is followed by its texts, which end with two zeros.
                at += length;
                while (at + 1 < data.Length && (data[at] != 0 || data[at + 1] != 0))
                    at++;
                at += 2;
            }
            MemorySticks = sticks;
            Cores = cores;
            MemoryType = type + (type != "" && speed > 0 && speed < 20000 ? " " + speed : "");
        }

        private static string MemoryName(int code)
        {
            switch (code)
            {
                case 0x18: return "DDR3";
                case 0x1A: return "DDR4";
                case 0x1D: return "LPDDR3";
                case 0x1E: return "LPDDR4";
                case 0x22: return "DDR5";
                case 0x23: return "LPDDR5";
                default: return "";
            }
        }

        private static string Tidy(string text)
        {
            return Regex.Replace(text ?? "", @"\s+", " ").Trim();
        }

        private static void Try(Action read)
        {
            try
            {
                read();
            }
            catch (Exception)
            {
                // It's only information. The settings work without it.
            }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayDevice
        {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
            public int State;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayMode
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
            public short SpecVersion, DriverVersion, Size, DriverExtra;
            public int Fields, PositionX, PositionY, Orientation, FixedOutput;
            public short Color, Duplex, YResolution, TrueType, Collate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string FormName;
            public short LogPixels;
            public int BitsPerPixel, Width, Height, Flags, Frequency;
            public int IcmMethod, IcmIntent, MediaType, DitherType, Reserved1, Reserved2, PanningWidth, PanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplayDevicesW")]
        private static extern bool EnumDisplayDevices(string device, uint index, ref DisplayDevice info, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplaySettingsW")]
        private static extern bool EnumDisplaySettings(string device, int mode, ref DisplayMode info);

        [DllImport("kernel32.dll")]
        private static extern uint GetSystemFirmwareTable(uint provider, uint table, [Out] byte[] buffer, uint size);

        [DllImport("kernel32.dll")]
        private static extern bool GetPhysicallyInstalledSystemMemory(out long kilobytes);
    }
}
