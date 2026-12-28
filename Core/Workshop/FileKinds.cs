using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>A kind of file, and what opens it.</summary>
    internal class FileKind
    {
        public string Name;
        public string[] Endings;
        /// <summary>The ids of tools in ToolCatalog, best first.</summary>
        public string[] Tools = new string[0];
        /// <summary>Opens in Notepad.</summary>
        public bool IsText;
        /// <summary>Windows may open it with whatever program the user has for it. Never set this for anything that can run by itself.</summary>
        public bool IsForWindows;
        /// <summary>Why it can't be opened from here, or null.</summary>
        public string Note;
    }

    /// <summary>The kinds of files in mods. To add one, or to open one in another tool, change it here.</summary>
    internal static class FileKinds
    {
        public static readonly FileKind Other = new FileKind { Name = "Other", Endings = new string[0], Note = "ModTether doesn't know a tool for this one." };

        /// <summary>WorkshopEngine has the rules for these, as they can only be changed while they're in the game.</summary>
        public static readonly FileKind Plugin = new FileKind { Name = "Plugin", Endings = new[] { ".esp", ".esm", ".esl" } };

        public static readonly List<FileKind> All = new List<FileKind>
        {
            Plugin,
            new FileKind { Name = "Texture", Endings = new[] { ".dds" }, Tools = new[] { "paint-net", "gimp" } },
            new FileKind { Name = "Model", Endings = new[] { ".nif", ".btr", ".bto" }, Tools = new[] { "nifskope" } },
            new FileKind { Name = "Material", Endings = new[] { ".bgsm", ".bgem" }, Tools = new[] { "material-editor" } },
            new FileKind { Name = "Animation", Endings = new[] { ".hkx" }, Note = "Changing animations takes special tools that aren't in the Workshop." },
            new FileKind { Name = "Sound", Endings = new[] { ".wav", ".xwm", ".mp3", ".ogg" }, IsForWindows = true },
            new FileKind { Name = "Voice", Endings = new[] { ".fuz", ".lip" }, Note = "This is speech with its lip movements, packed for the game. ModTether doesn't know a tool for it." },
            new FileKind { Name = "Script", Endings = new[] { ".pex" }, Note = "This is made from a script's source, a .psc file, by the Creation Kit. Change that one instead." },
            new FileKind { Name = "Script source", Endings = new[] { ".psc" }, IsText = true },
            new FileKind { Name = "Text", Endings = new[] { ".txt", ".ini", ".json", ".xml", ".csv", ".md", ".log" }, IsText = true },
            new FileKind { Name = "Picture", Endings = new[] { ".png", ".jpg", ".jpeg", ".bmp" }, Tools = new[] { "paint-net", "gimp" }, IsForWindows = true },
            new FileKind { Name = "Picture", Endings = new[] { ".tga" }, Tools = new[] { "paint-net", "gimp" } },
            new FileKind { Name = "GIMP file", Endings = new[] { ".xcf" }, Tools = new[] { "gimp" } },
            new FileKind { Name = "Paint.NET file", Endings = new[] { ".pdn" }, Tools = new[] { "paint-net" } },
            new FileKind { Name = "Blender file", Endings = new[] { ".blend" }, Tools = new[] { "blender" } },
            new FileKind { Name = "Menu", Endings = new[] { ".swf", ".gfx" }, Note = "This is one of the game's screens, made with Flash. ModTether doesn't know a tool for it." },
            new FileKind { Name = "Archive", Endings = new[] { ".ba2" }, Tools = new[] { "archive2" } }
        };

        public static FileKind Of(string path)
        {
            string ending = Path.GetExtension(path);
            return All.FirstOrDefault(k => k.Endings.Contains(ending, StringComparer.OrdinalIgnoreCase)) ?? Other;
        }
    }
}
