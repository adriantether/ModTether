using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ModTether.Core
{
    public enum SettingKind { Tick, Choice, Slider, Colour }

    public class SettingChoice
    {
        public SettingChoice(string text, params string[] values)
        {
            Text = text;
            Values = values;
        }

        public string Text { get; private set; }
        /// <summary>One for each of the setting's keys.</summary>
        public string[] Values { get; private set; }

        public override string ToString()
        {
            return Text;
        }
    }

    /// <summary>One line in the Tinker window. It can stand for several values in the ini files that belong together.</summary>
    public class GameSetting
    {
        public string Page, Group, Title, Help;
        public SettingKind Kind;
        public IniKey[] Keys;
        public List<SettingChoice> Choices = new List<SettingChoice>();
        /// <summary>For ticks: the values for off and on.</summary>
        public string Off = "0", On = "1";
        /// <summary>For sliders, as shown on screen: the ends of the slider and the size of a step.</summary>
        public double Least, Most, Step = 1;
        /// <summary>What the value in the file is multiplied by for the screen, for instance to show 0.03 as 30.</summary>
        public double Scale = 1;
        /// <summary>For the quality sets Low, Medium, High and Ultra: a choice's text, or a number. Null if they leave it alone.</summary>
        public string[] Quality;

        public bool IsResolution
        {
            get { return Keys[0].Name == "iSize W"; }
        }

        /// <summary>The choice that is in use, or null if the files have some other combination.</summary>
        public SettingChoice ChoiceFor(Func<IniKey, string> read)
        {
            return Choices.FirstOrDefault(c => Matches(c.Values, read));
        }

        public bool Matches(string[] values, Func<IniKey, string> read)
        {
            return values != null && !values.Where((v, i) => !GameConfig.SameValue(v, read(Keys[i]))).Any();
        }

        /// <summary>What a quality set, 0 for Low to 3 for Ultra, wants in the files. Null if it leaves this setting alone.</summary>
        public string[] ValuesFor(int level)
        {
            if (Quality == null)
                return null;
            return Kind == SettingKind.Choice
                ? Choices.First(c => c.Text == Quality[level]).Values
                : new[] { Quality[level] };
        }

        /// <summary>Values from the files the way they look on screen, such as High, On or 85.</summary>
        public string Describe(string[] values)
        {
            if (IsResolution)
                return values[0] + " x " + values[1];
            if (Kind == SettingKind.Tick)
                return GameConfig.SameValue(values[0], Off) ? "Off" : "On";
            if (Kind == SettingKind.Choice)
                return Choices.FirstOrDefault(c => !c.Values.Where((v, i) => !GameConfig.SameValue(v, values[i])).Any())?.Text ?? "Your own";
            double[] numbers = values.Select(v => GameConfig.TryNumber(v, out double number) ? number : 0).ToArray();
            if (Kind == SettingKind.Slider)
                return Math.Round(numbers[0] * Scale, 2).ToString("0.##", CultureInfo.CurrentCulture);
            // A colour. Some go from 0 to 255 in the files, others from 0 to 1.
            return string.Join(", ", numbers.Select((n, i) => Math.Round(Keys[i].Name.StartsWith("f", StringComparison.Ordinal) ? n * 255 : n)));
        }

        /// <summary>A slider's position as the text for the file, written the way the game does it.</summary>
        public string ToFile(double shown)
        {
            double value = shown / Scale;
            return Keys[0].Name.StartsWith("f", StringComparison.Ordinal)
                ? value.ToString("0.0000", CultureInfo.InvariantCulture)
                : Math.Round(value).ToString("0", CultureInfo.InvariantCulture);
        }

        /// <summary>True if the text is something the game could use for this key. Used on files from other people.</summary>
        public bool Accepts(IniKey key, string value)
        {
            if (value == null || value.Length > 60 || value.Any(char.IsControl))
                return false;
            if (Kind == SettingKind.Tick)
                return GameConfig.SameValue(value, On) || GameConfig.SameValue(value, Off);
            if (key.Name.StartsWith("s", StringComparison.Ordinal))
                return Choices.Any(c => c.Values[Array.IndexOf(Keys, key)] == value);
            return GameConfig.TryNumber(value, out double number) && number >= -1 && number <= 1000000;
        }
    }

    /// <summary>
    /// Everything the Tinker window shows, in order. To add a setting, add a line here: the window makes the control for it.
    /// </summary>
    public static class GameSettings
    {
        public static readonly string[] QualityNames = { "Low", "Medium", "High", "Ultra" };

        public static readonly List<GameSetting> All = Create();

        /// <summary>Which quality set the values match, 0 for Low to 3 for Ultra, or -1.</summary>
        public static int QualityOf(Func<IniKey, string> read)
        {
            for (int level = 0; level < QualityNames.Length; level++)
            {
                if (All.Where(s => s.Quality != null).All(s => s.Matches(s.ValuesFor(level), read)))
                    return level;
            }
            return -1;
        }

        public static IEnumerable<IniKey> AllKeys
        {
            get { return All.SelectMany(s => s.Keys); }
        }

        private static List<GameSetting> Create()
        {
            var list = new List<GameSetting>();
            string page = "Screen", group = "Window";
            GameSetting Add(SettingKind kind, string title, string help, params IniKey[] keys)
            {
                var setting = new GameSetting { Page = page, Group = group, Kind = kind, Title = title, Help = help, Keys = keys };
                list.Add(setting);
                return setting;
            }
            void Tick(string title, string help, IniKey key, params string[] quality)
            {
                Add(SettingKind.Tick, title, help, key).Quality = quality.Length == 0 ? null : quality;
            }
            void Slide(string title, string help, IniKey key, double least, double most, double step, double scale, params string[] quality)
            {
                GameSetting setting = Add(SettingKind.Slider, title, help, key);
                setting.Least = least;
                setting.Most = most;
                setting.Step = step;
                setting.Scale = scale;
                setting.Quality = quality.Length == 0 ? null : quality;
            }
            GameSetting Choose(string title, string help, IniKey[] keys, string[] quality, params SettingChoice[] choices)
            {
                GameSetting setting = Add(SettingKind.Choice, title, help, keys);
                setting.Choices.AddRange(choices);
                setting.Quality = quality;
                return setting;
            }
            SettingChoice C(string text, params string[] values) { return new SettingChoice(text, values); }

            // ---------------------------------------------------------------- Screen
            Choose("Resolution", "How many dots the game draws. More is sharper, and more work for the graphics card.",
                new[] { P("Display", "iSize W", "1280"), P("Display", "iSize H", "720") }, null,
                C("1280 x 720", "1280", "720"), C("1920 x 1080", "1920", "1080"), C("2560 x 1080", "2560", "1080"), C("2560 x 1440", "2560", "1440"),
                C("3440 x 1440", "3440", "1440"), C("3840 x 2160", "3840", "2160"));
            Choose("Window", "Borderless makes it easy to switch to other programs. To fill the screen it needs the same resolution as Windows.",
                new[] { P("Display", "bFull Screen", "0"), P("Display", "bBorderless", "0") }, null,
                C("Full screen", "1", "0"), C("Borderless", "0", "1"), C("In a window", "0", "0"));
            Tick("VSync", "Stops the picture tearing. Fallout 4's physics are made for 60 frames a second, and turning this off can let it run faster and act oddly.",
                P("Display", "iPresentInterval", "1"));
            Tick("Keep running in the background", "The game carries on when you switch to another program.", M("General", "bAlwaysActive", "0"));
            group = "Field of view";
            Slide("Field of view", "How much you see at once. The game's own is 70. 80 to 95 suits most screens.", M("Display", "fDefaultWorldFOV", "70"), 60, 120, 1, 1);
            Slide("Hands and weapons", "The field of view for what you hold in first person. The game's own is 80.", M("Display", "fDefault1stPersonFOV", "80"), 60, 120, 1, 1);

            // ---------------------------------------------------------------- Quality
            page = "Quality";
            group = "Picture";
            Choose("Smooth edges", "TAA is the smoothest. FXAA is lighter on the graphics card.", new[] { P("Display", "sAntiAliasing", "TAA") },
                new[] { "FXAA", "TAA", "TAA", "TAA" }, C("Off", ""), C("FXAA", "FXAA"), C("TAA", "TAA"));
            Choose("Sharp ground textures", "Keeps roads and floors sharp into the distance. Costs very little.", new[] { P("Display", "iMaxAnisotropy", "16") },
                new[] { "Off", "16x", "16x", "16x" }, C("Off", "0"), C("2x", "2"), C("4x", "4"), C("8x", "8"), C("16x", "16"));
            Choose("Texture size", "Use a smaller size if the graphics card runs out of memory.", new[] { P("Display", "iTexMipMapSkip", "0") },
                null, C("Full", "0"), C("Half", "1"), C("Quarter", "2"));
            group = "Shadows";
            Choose("Shadow sharpness", "4096 needs a strong graphics card.", new[] { P("Display", "iShadowMapResolution", "2048") },
                new[] { "1024", "2048", "2048", "4096" }, C("1024", "1024"), C("2048", "2048"), C("4096", "4096"));
            Slide("Shadow distance", "How far away things have shadows. One of the biggest causes of slow-down in the city: try 8000 if it struggles.",
                P("Display", "fDirShadowDistance", "3000"), 1000, 20000, 500, 1, "3000", "3000", "14000", "20000");
            Choose("Shadow edges", "How softly shadows fade at their edges.", new[] { P("Display", "uiShadowFilter", "3"), P("Display", "uiOrthoShadowFilter", "3") },
                new[] { "Low", "Medium", "High", "High" }, C("Low", "1", "1"), C("Medium", "2", "2"), C("High", "3", "3"));
            Choose("Far shadow detail", "Better keeps shadows sharper further out.", new[] { P("Display", "iDirShadowSplits", "2") },
                new[] { "Normal", "Normal", "Better", "Better" }, C("Normal", "2"), C("Better", "3"));
            group = "Light";
            Choose("God rays", "Beams of light through trees and windows. Heavy work, above all on Ultra.",
                new[] { P("Display", "bVolumetricLightingEnable", "1"), P("Display", "iVolumetricLightingQuality", "0") },
                new[] { "Low", "Medium", "High", "Ultra" },
                C("Off", "0", "0"), C("Low", "1", "0"), C("Medium", "1", "1"), C("High", "1", "2"), C("Ultra", "1", "3"));
            Choose("Corner shading", "Darkens corners and creases so things look solid. HBAO+ looks best and costs a little more.",
                new[] { P("Display", "bSAOEnable", "1"), P("NVHBAO", "bEnable", "0") }, null, C("Off", "0", "0"), C("SSAO", "1", "0"), C("HBAO+", "1", "1"));
            Tick("Reflections", "Reflections on wet and shiny surfaces.", P("LightingShader", "bScreenSpaceReflections", "1"), "0", "1", "1", "1");
            Tick("Wet surfaces in the rain", "", P("Display", "bEnableWetnessMaterials", "1"), "0", "1", "1", "1");
            group = "Effects";
            Choose("Bullet holes and blood", "How many marks stay on walls, floors and people.",
                new[] { P("Decals", "uMaxDecals", "100"), P("Display", "iMaxDecalsPerFrame", "40"), P("Display", "iMaxSkinDecalsPerFrame", "8") },
                new[] { "None", "Medium", "High", "Ultra" },
                C("None", "0", "0", "0"), C("Medium", "100", "10", "3"), C("High", "250", "100", "25"), C("Ultra", "1000", "100", "25"));
            Tick("Weapon debris", "Bits that fly off walls when shot. Known to crash the game on newer NVIDIA cards unless you have a mod that fixes it.",
                P("NVFlex", "bNVFlexEnable", "0"));
            Tick("Motion blur", "", P("Imagespace", "bMBEnable", "1"));
            Tick("Depth of field", "Blurs what you aren't looking at.", P("Imagespace", "bDoDepthOfField", "1"));
            Tick("Better depth of field", "Also called bokeh. Only does anything while depth of field is on.", P("Imagespace", "bScreenSpaceBokeh", "1"));
            Tick("Lens flare", "", P("Imagespace", "bLensFlare", "1"));
            Tick("Blur when hit", "", M("ImageSpace", "bDoRadialBlur", "1"));

            // ---------------------------------------------------------------- Distance
            page = "Distance";
            group = "How far away you can see";
            Slide("Objects", "", P("LOD", "fLODFadeOutMultObjects", "4.5"), 1, 30, 0.5, 1, "5", "5", "9", "30");
            Slide("Items", "Things you can pick up.", P("LOD", "fLODFadeOutMultItems", "2.5"), 1, 30, 0.5, 1, "1.5", "3", "6", "10");
            Slide("People and creatures", "", P("LOD", "fLODFadeOutMultActors", "6"), 1, 30, 0.5, 1, "5", "5", "9", "15");
            Choose("Detailed models", "How far away things keep their full shape.",
                new[] { P("Display", "fMeshLODLevel1FadeDist", "3500"), P("Display", "fMeshLODLevel2FadeDist", "2000") },
                new[] { "Low", "Medium", "High", "Ultra" },
                C("Low", "4000.0000", "1600.0000"), C("Medium", "4000.0000", "3000.0000"), C("High", "6000.0000", "4000.0000"), C("Ultra", "999999.0000", "999999.0000"));
            Choose("Distant land and buildings", "How much detail there is on the horizon.",
                new[]
                {
                    P("TerrainManager", "fBlockLevel0Distance", "14336"), P("TerrainManager", "fBlockLevel1Distance", "27876"),
                    P("TerrainManager", "fBlockLevel2Distance", "83232"), P("TerrainManager", "fBlockMaximumDistance", "161232"),
                    P("TerrainManager", "fSplitDistanceMult", "0.75"), P("TerrainManager", "fTreeLoadDistance", "25000")
                },
                new[] { "Low", "Medium", "High", "Ultra" },
                C("Low", "15000.0000", "25000.0000", "75000.0000", "100000.0000", "0.5000", "25000.0000"),
                C("Medium", "20000.0000", "32000.0000", "80000.0000", "100000.0000", "1.1000", "75000.0000"),
                C("High", "30000.0000", "60000.0000", "110000.0000", "180000.0000", "1.1000", "75000.0000"),
                C("Ultra", "60000.0000", "90000.0000", "110000.0000", "250000.0000", "1.5000", "75000.0000"));
            group = "Grass";
            Tick("Grass", "", M("Grass", "bAllowCreateGrass", "1"));
            Slide("Grass distance", "", P("Grass", "fGrassStartFadeDistance", "3500"), 0, 7000, 250, 1, "1000", "2000", "4000", "7000");
            Slide("Space between grass", "A higher number means less grass and a faster game. The game's own is 20.", M("Grass", "iMinGrassSize", "20"), 10, 120, 5, 1);

            // ---------------------------------------------------------------- Game
            page = "Game";
            group = "On the screen";
            Add(SettingKind.Colour, "HUD colour", "The colour of the health bar, compass and messages.",
                P("Interface", "iHUDColorR", "18"), P("Interface", "iHUDColorG", "255"), P("Interface", "iHUDColorB", "21"));
            Add(SettingKind.Colour, "Pip-Boy colour", "The colour of the Pip-Boy's screen.",
                P("Pipboy", "fPipboyEffectColorR", "0.08"), P("Pipboy", "fPipboyEffectColorG", "1"), P("Pipboy", "fPipboyEffectColorB", "0.09"));
            Slide("HUD strength (%)", "", P("MAIN", "fHUDOpacity", "1"), 0, 100, 5, 100);
            Tick("Crosshair", "", P("MAIN", "bCrosshairEnabled", "1"));
            Tick("Compass", "", P("Interface", "bShowCompass", "1"));
            Tick("Quest markers", "", P("GamePlay", "bShowQuestMarkers", "1"));
            Tick("Floating quest markers", "", P("GamePlay", "bShowFloatingQuestMarkers", "1"));
            Tick("Subtitles in conversations", "", P("Interface", "bDialogueSubtitles", "0"));
            Tick("Subtitles for everyone else", "", P("Interface", "bGeneralSubtitles", "0"));
            Tick("Conversation camera", "Changes the view when you talk to someone.", P("Interface", "bDialogueCameraEnable", "1"));
            Tick("Intro video", "Untick to get to the main menu sooner.", M("General", "sIntroSequence", "GameIntro_V3_B.bk2"));
            list.Last().Off = "";
            list.Last().On = "GameIntro_V3_B.bk2";
            group = "Automatic saves";
            Tick("Save when travelling", "", P("MAIN", "bSaveOnTravel", "1"));
            Tick("Save when waiting", "", P("MAIN", "bSaveOnWait", "1"));
            Tick("Save when sleeping", "", P("MAIN", "bSaveOnRest", "1"));
            Tick("Save when opening the Pip-Boy", "", P("MAIN", "bSaveOnPause", "1"));
            Slide("Minutes between Pip-Boy saves", "", P("SaveGame", "fAutosaveEveryXMins", "10"), 1, 60, 1, 1);
            group = "Controls";
            Slide("Mouse speed", "The game's own is 30.", P("Controls", "fMouseHeadingSensitivity", "0.03"), 5, 100, 1, 1000);
            Tick("Turn up and down around", "Moving the mouse up looks down.", P("Controls", "bInvertYValues", "0"));
            Tick("Always run", "", P("Controls", "bAlwaysRunByDefault", "1"));
            Tick("Controller", "", P("General", "bGamepadEnable", "1"));
            Slide("Controller speed", "The game's own is 67.", P("Controls", "fGamepadHeadingSensitivity", "0.6667"), 25, 175, 1, 100);
            Tick("Controller rumble", "", P("Controls", "bGamePadRumble", "1"));
            group = "For finding problems";
            Tick("Script log", "Writes what mod scripts are doing to Logs\\Script. Leave it off unless you are looking for a problem.", M("Papyrus", "bEnableLogging", "0"));
            return list;
        }

        private static IniKey P(string section, string name, string standard)
        {
            return new IniKey(true, section, name, standard);
        }

        private static IniKey M(string section, string name, string standard)
        {
            return new IniKey(false, section, name, standard);
        }

        /// <summary>"4K", "1080p" and so on, or an empty string for sizes without a common name.</summary>
        public static string NameOfSize(int width, int height)
        {
            if (height == 2160 && width == 3840) return "4K";
            if (height == 1440 && width == 2560) return "1440p";
            if (height == 1080 && width == 1920) return "1080p";
            if (height == 720 && width == 1280) return "720p";
            if (height == 4320 && width == 7680) return "8K";
            if (height == 2880 && width == 5120) return "5K";
            return height > 0 && width * 10 >= height * 21 ? "ultrawide" : "";
        }
    }
}
