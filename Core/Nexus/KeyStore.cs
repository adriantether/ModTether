using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ModTether.Core.Nexus
{
    internal interface IProtector
    {
        byte[] Protect(byte[] plain);
        byte[] Unprotect(byte[] secret);
    }

    /// <summary>Keeps the key in a file that only this Windows user, on this PC, can read.</summary>
    internal class KeyStore
    {
        private readonly string _path;
        private readonly IProtector _protector;

        public KeyStore(string path, IProtector protector)
        {
            _path = path;
            _protector = protector;
        }

        public bool Exists
        {
            get { return File.Exists(_path); }
        }

        /// <summary>The user signed out, so the key is only used when they ask. An empty file next to the key says so.</summary>
        public bool IsSignedOut
        {
            get { return File.Exists(SignedOutPath); }
            set
            {
                if (value)
                    File.WriteAllBytes(SignedOutPath, new byte[0]);
                else if (File.Exists(SignedOutPath))
                    File.Delete(SignedOutPath);
            }
        }

        private string SignedOutPath
        {
            get { return _path + ".signed-out"; }
        }

        public void Save(string key)
        {
            byte[] plain = Encoding.UTF8.GetBytes(key);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));
                File.WriteAllBytes(_path, _protector.Protect(plain));
                IsSignedOut = false;
            }
            finally
            {
                Array.Clear(plain, 0, plain.Length);
            }
        }

        /// <summary>Null if there is none, or it was made by another user or on another PC.</summary>
        public string Load()
        {
            if (!File.Exists(_path))
                return null;
            byte[] plain = null;
            try
            {
                plain = _protector.Unprotect(File.ReadAllBytes(_path));
                return Encoding.UTF8.GetString(plain);
            }
            catch (Win32Exception)
            {
                return null;
            }
            finally
            {
                if (plain != null)
                    Array.Clear(plain, 0, plain.Length);
            }
        }

        public void Delete()
        {
            if (File.Exists(_path))
                File.Delete(_path);
            IsSignedOut = false;
        }
    }

    /// <summary>Windows' own encryption for the user who is logged in (DPAPI). There is no password to look after.</summary>
    internal class WindowsProtector : IProtector
    {
        private const int NoQuestions = 1; // CRYPTPROTECT_UI_FORBIDDEN
        // Mixed in, so that another program can't open the file without knowing that it is ours.
        private static readonly byte[] Extra = Encoding.UTF8.GetBytes("ModTether Nexus key");

        public byte[] Protect(byte[] plain)
        {
            return Run(plain, true);
        }

        public byte[] Unprotect(byte[] secret)
        {
            return Run(secret, false);
        }

        private static byte[] Run(byte[] input, bool protect)
        {
            GCHandle data = GCHandle.Alloc(input, GCHandleType.Pinned);
            GCHandle extra = GCHandle.Alloc(Extra, GCHandleType.Pinned);
            var output = new Blob();
            try
            {
                var from = new Blob { Size = input.Length, Data = data.AddrOfPinnedObject() };
                var with = new Blob { Size = Extra.Length, Data = extra.AddrOfPinnedObject() };
                bool worked = protect
                    ? CryptProtectData(ref from, null, ref with, IntPtr.Zero, IntPtr.Zero, NoQuestions, ref output)
                    : CryptUnprotectData(ref from, IntPtr.Zero, ref with, IntPtr.Zero, IntPtr.Zero, NoQuestions, ref output);
                if (!worked)
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                var result = new byte[output.Size];
                Marshal.Copy(output.Data, result, 0, output.Size);
                Marshal.Copy(new byte[output.Size], 0, output.Data, output.Size); // Don't leave it lying about in memory.
                return result;
            }
            finally
            {
                if (output.Data != IntPtr.Zero)
                    LocalFree(output.Data);
                data.Free();
                extra.Free();
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Blob
        {
            public int Size;
            public IntPtr Data;
        }

        [DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CryptProtectData(ref Blob input, string description, ref Blob extra, IntPtr reserved, IntPtr prompt, int flags, ref Blob output);

        [DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, ref Blob extra, IntPtr reserved, IntPtr prompt, int flags, ref Blob output);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr memory);
    }
}
