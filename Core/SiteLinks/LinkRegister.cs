using System;
using Microsoft.Win32;

namespace ModTether.Core.SiteLinks
{
    /// <summary>Where Windows keeps which program gets the links.</summary>
    internal interface ILinkRegister
    {
        /// <summary>The command that Windows runs for a link, with %1 for the link itself. Null if there is none.</summary>
        string Command { get; }

        void Set(string command);

        void Remove();

        /// <summary>What the command was before this app came. Null if there was none.</summary>
        string Before { get; set; }
    }

    /// <summary>Only writes in the user's own part of the registry, so it doesn't need an administrator and other users of the PC don't notice.</summary>
    internal class WindowsRegister : ILinkRegister
    {
        private const string Classes = @"Software\Classes\";
        private const string OpenCommand = @"\shell\open\command";
        private const string Choice = @"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\" + SiteLink.Scheme + @"\UserChoice";
        private const string Own = @"Software\ModTether";
        private const string BeforeName = "NexusLinksBefore";

        public string Command
        {
            get
            {
                // If the user chose a program in the settings of Windows, that comes first.
                string chosen = Read(Registry.CurrentUser, Choice, "ProgId");
                return (string.IsNullOrEmpty(chosen) ? null : Read(Registry.ClassesRoot, chosen + OpenCommand, "")) ?? Read(Registry.ClassesRoot, SiteLink.Scheme + OpenCommand, "");
            }
        }

        public string Before
        {
            get { return Read(Registry.CurrentUser, Own, BeforeName); }
            set
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(Own))
                    if (value == null)
                        key.DeleteValue(BeforeName, false);
                    else
                        key.SetValue(BeforeName, value);
            }
        }

        public void Set(string command)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(Classes + SiteLink.Scheme))
            {
                key.SetValue("", "URL:Nexus Mods link");
                key.SetValue("URL Protocol", "");
            }
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(Classes + SiteLink.Scheme + OpenCommand))
                key.SetValue("", command);
        }

        public void Remove()
        {
            Registry.CurrentUser.DeleteSubKeyTree(Classes + SiteLink.Scheme, false);
        }

        private static string Read(RegistryKey root, string path, string name)
        {
            using (RegistryKey key = root.OpenSubKey(path))
                return key?.GetValue(name) as string;
        }
    }
}
