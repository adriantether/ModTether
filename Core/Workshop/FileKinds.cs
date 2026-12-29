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
        /// <summary>For somebody who has never made a mod: what it is.</summary>
        public string About;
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
        public static readonly FileKind Plugin = new FileKind { Name = "Plugin", About = "A plugin tells the game what is new or different, such as an item, its name or how much damage it does.", Endings = new[] { ".esp", ".esm", ".esl" } };

        public static readonly List<FileKind> All = new List<FileKind>
        {
            Plugin,
            new FileKind { Name = "Texture", About = "A texture is a picture that is wrapped around a model.", Endings = new[] { ".dds" }, Tools = new[] { "paint-net", "gimp" } },
            new FileKind { Name = "Model", About = "A model is the shape of something in the game. Its colours come from textures.", Endings = new[] { ".nif", ".btr", ".bto" }, Tools = new[] { "nifskope" } },
            new FileKind { Name = "Material", About = "A material says which textures a model uses, and how shiny or see-through it is.", Endings = new[] { ".bgsm", ".bgem" }, Tools = new[] { "material-editor" } },
            new FileKind { Name = "Animation", About = "An animation is how a model moves.", Endings = new[] { ".hkx" }, Note = "Changing animations takes special tools that aren't in the Workshop." },
            new FileKind { Name = "Sound", About = "This is a sound or a piece of music.", Endings = new[] { ".wav", ".xwm", ".mp3", ".ogg" }, IsForWindows = true },
            new FileKind { Name = "Voice", About = "This is a line that somebody says.", Endings = new[] { ".fuz", ".lip" }, Note = "This is speech with its lip movements, packed for the game. ModTether doesn't know a tool for it." },
            new FileKind { Name = "Script", About = "A script is what makes things happen in the game. This is the version that the game runs.", Endings = new[] { ".pex" }, Note = "This is made from a script's source, a .psc file, by the Creation Kit. Change that one instead." },
            new FileKind { Name = "Script source", About = "This is a script as its author wrote it. The game doesn't read this one, only the .pex file that is made from it.", Endings = new[] { ".psc" }, IsText = true },
            new FileKind { Name = "Text", About = "This is a text file, with settings or notes.", Endings = new[] { ".txt", ".ini", ".json", ".xml", ".csv", ".md", ".log" }, IsText = true },
            new FileKind { Name = "Picture", About = "This is an ordinary picture. The game itself uses .dds ones.", Endings = new[] { ".png", ".jpg", ".jpeg", ".bmp" }, Tools = new[] { "paint-net", "gimp" }, IsForWindows = true },
            new FileKind { Name = "Picture", About = "This is an ordinary picture. The game itself uses .dds ones.", Endings = new[] { ".tga" }, Tools = new[] { "paint-net", "gimp" } },
            new FileKind { Name = "GIMP file", About = "This is a picture as GIMP keeps it, with its layers. The game can't use it, so export it as .dds too.", Endings = new[] { ".xcf" }, Tools = new[] { "gimp" } },
            new FileKind { Name = "Paint.NET file", About = "This is a picture as Paint.NET keeps it, with its layers. The game can't use it, so save it as .dds too.", Endings = new[] { ".pdn" }, Tools = new[] { "paint-net" } },
            new FileKind { Name = "Blender file", About = "This is a Blender model. The game can't use it until it's exported as a .nif.", Endings = new[] { ".blend" }, Tools = new[] { "blender" } },
            new FileKind { Name = "Menu", About = "This is one of the game's screens or menus.", Endings = new[] { ".swf", ".gfx" }, Note = "This is one of the game's screens, made with Flash. ModTether doesn't know a tool for it." },
            new FileKind { Name = "Archive", About = "An archive is one big file with many textures, models or sounds inside. The files in it are in this list too.", Endings = new[] { ".ba2" }, Tools = new[] { "archive2" } }
        };

        // The end of a texture's name says which part of the look it is.
        private static readonly string[][] TextureParts =
        {
            new[] { "_d", "colour", "This one is the colours, so it's the one to paint." },
            new[] { "_n", "bumps", "This one is the bumps and dents, not the colours. It's meant to look strange, mostly a yellowish green." },
            new[] { "_s", "shine", "This one is how shiny each part is, not the colours." },
            new[] { "_g", "glow", "This one is which parts glow in the dark." }
        };

        private static string[] PartOf(string path)
        {
            string stem = Path.GetFileNameWithoutExtension(path);
            return Of(path).Name != "Texture" ? null : TextureParts.FirstOrDefault(p => stem.EndsWith(p[0], StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Its kind for in a list. For a texture that has which part of the look it is, as in "Texture: colour".</summary>
        public static string NameOf(string path)
        {
            string[] part = PartOf(path);
            return Of(path).Name + (part == null ? "" : ": " + part[1]);
        }

        /// <summary>What a file is, in plain words, or null.</summary>
        public static string Explain(string path)
        {
            string[] part = PartOf(path);
            return Of(path).About + (part == null ? "" : " " + part[2]);
        }

        public static FileKind Of(string path)
        {
            string ending = Path.GetExtension(path);
            return All.FirstOrDefault(k => k.Endings.Contains(ending, StringComparer.OrdinalIgnoreCase)) ?? Other;
        }
    }
}
