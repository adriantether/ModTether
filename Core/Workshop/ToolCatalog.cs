using System.Collections.Generic;

namespace ModTether.Core.Workshop
{
    /// <summary>How to recognise a tool, and where it is usually put.</summary>
    internal class ToolInfo
    {
        public string Id;
        public string Name;
        public string Purpose;
        public string Group;
        public string Link;
        /// <summary>The names its program goes by, best first.</summary>
        public string[] Files;
        /// <summary>Folders to look in. {game} is the game's folder, {programs} each of Windows' folders for programs, {roaming} the
        /// user's application data. A * stands for any one folder.</summary>
        public string[] Places;
        /// <summary>True for something that is added to another tool.</summary>
        public bool IsAddOn;
    }

    /// <summary>The tools that the Workshop knows. To add one, add it here, and the page does the rest.</summary>
    internal static class ToolCatalog
    {
        public const string CreationKit = "creation-kit";
        public const string CreationKitFixes = "ckpe";
        public const string PluginEditor = "fo4edit";

        private const string First = "The basics";
        private const string Looks = "Looks";
        private const string Finish = "Packing";

        public static readonly List<ToolInfo> All = new List<ToolInfo>
        {
            new ToolInfo
            {
                Id = CreationKit, Name = "Creation Kit", Group = First, Purpose = "Quests, places, people and items. Bethesda's own tool",
                Link = "https://store.steampowered.com/app/1946160/", Files = new[] { "CreationKit.exe" }, Places = new[] { "{game}" }
            },
            new ToolInfo
            {
                Id = CreationKitFixes, Name = "Creation Kit Platform Extended", Group = First, Purpose = "Fixes for the Creation Kit. It opens together with it",
                Link = "https://www.nexusmods.com/fallout4/mods/51165", Files = new[] { "ckpe_loader.exe", "CreationKitPlatformExtended.toml", "CreationKitPlatformExtended.ini" },
                Places = new[] { "{game}" }, IsAddOn = true
            },
            new ToolInfo
            {
                Id = PluginEditor, Name = "FO4Edit", Group = First, Purpose = "Quick changes to plugins, and seeing what clashes",
                Link = "https://www.nexusmods.com/fallout4/mods/2737", Files = new[] { "FO4Edit64.exe", "FO4Edit.exe" },
                Places = new[] { "{game}", @"{game}\FO4Edit", @"{game}\Tools\FO4Edit", @"{programs}\FO4Edit" }
            },
            new ToolInfo
            {
                Id = "nifskope", Name = "NifSkope", Group = Looks, Purpose = "Looking at 3D models, and small changes to them",
                Link = "https://github.com/niftools/nifskope/releases", Files = new[] { "NifSkope.exe" },
                Places = new[] { @"{game}\NifSkope", @"{game}\Tools\NifSkope", @"{programs}\NifSkope", @"{programs}\NifTools\NifSkope" }
            },
            new ToolInfo
            {
                Id = "outfit-studio", Name = "Outfit Studio", Group = Looks, Purpose = "Clothes, armour and bodies. It comes with BodySlide",
                Link = "https://www.nexusmods.com/fallout4/mods/25", Files = new[] { "OutfitStudio x64.exe", "OutfitStudio.exe" },
                Places = new[] { @"{game}\Data\Tools\BodySlide", @"{game}\Data\CalienteTools\BodySlide", @"{game}\Tools\BodySlide" }
            },
            new ToolInfo
            {
                Id = "material-editor", Name = "Material Editor", Group = Looks, Purpose = "How a surface looks: shiny, dull, see-through or glowing",
                Link = "https://www.nexusmods.com/fallout4/mods/3635", Files = new[] { "Material Editor.exe", "MaterialEditor.exe" },
                Places = new[] { @"{game}\Tools\*", @"{programs}\Material Editor" }
            },
            new ToolInfo
            {
                Id = "blender", Name = "Blender", Group = Looks, Purpose = "Making your own 3D models",
                Link = "https://www.blender.org/download/", Files = new[] { "blender-launcher.exe", "blender.exe" },
                Places = new[] { @"{programs}\Blender Foundation\*", @"{programs}\Steam\steamapps\common\Blender", @"{game}\..\Blender" }
            },
            new ToolInfo
            {
                Id = "pynifly", Name = "PyNifly", Group = Looks, Purpose = "Lets Blender open and save the game's models",
                Link = "https://github.com/BadDogSkyrim/PyNifly/releases", Files = new[] { "__init__.py" },
                Places = new[] { @"{roaming}\Blender Foundation\Blender\*\scripts\addons\io_scene_nifly", @"{roaming}\Blender Foundation\Blender\*\extensions\user_default\io_scene_nifly" }, IsAddOn = true
            },
            new ToolInfo
            {
                Id = "gimp", Name = "GIMP", Group = Looks, Purpose = "Painting textures",
                Link = "https://www.gimp.org/downloads/", Files = new[] { "gimp-3.exe", "gimp-3.2.exe", "gimp-3.0.exe", "gimp-2.10.exe" },
                Places = new[] { @"{programs}\GIMP 3\bin", @"{programs}\GIMP 2\bin", @"{local}\Programs\GIMP 3\bin", @"{local}\Programs\GIMP 2\bin" }
            },
            new ToolInfo
            {
                Id = "paint-net", Name = "Paint.NET", Group = Looks, Purpose = "Painting textures. Simpler than GIMP, and opens .dds files by itself",
                Link = "https://www.getpaint.net/", Files = new[] { "PaintDotNet.exe", "paintdotnet.exe" }, Places = new[] { @"{programs}\paint.net" }
            },
            new ToolInfo
            {
                Id = "archive2", Name = "Archive2", Group = Finish, Purpose = "Opens and makes .ba2 archives. It comes with the Creation Kit",
                Link = "https://store.steampowered.com/app/1946160/", Files = new[] { "Archive2.exe" }, Places = new[] { @"{game}\Tools\Archive2" }
            }
        };
    }
}
