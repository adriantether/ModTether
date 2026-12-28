using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace ModTether.Core
{
    /// <summary>An archive unpacked to the temporary folder, waiting to be installed.</summary>
    public class StagedMod
    {
        public string Folder;
        public List<string> Files;
        /// <summary>Set when the user has to choose something first.</summary>
        public FomodConfig Menu;
        /// <summary>Path in the game folder to path in the unpack folder. Set when there is nothing to ask.</summary>
        public Dictionary<string, string> Map;
        public ModEntry Info = new ModEntry();
    }

    public class Conflict
    {
        public string Path;
        public string Winner;
        public string Loser;
    }

    /// <summary>
    /// Installs, removes and keeps track of mods. All its records live in &lt;game&gt;\FO4ModManager:
    ///   Mods\*.json   one file per mod: details, every file it installed, and a log
    ///   Modpacks\*.json  one file per modpack
    ///   Backups\      files that a mod replaced, so they can be put back
    ///   Removed\      files taken out for mods that have no archive to reinstall from
    ///   Temp\         where archives are unpacked
    /// </summary>
    public class ModEngine
    {
        /// <summary>From before the app was called ModTether. It stays, as it holds the records and backups of everyone's mods.</summary>
        public const string WorkFolderName = "FO4ModManager";
        private const string OriginalOwner = "_original";
        private const long LargestKeptIni = 1024 * 1024;

        private readonly string _game;
        private readonly string _work;
        private readonly SevenZip _sevenZip;
        private readonly PluginList _plugins;
        private readonly IPluginPlacer _placer;

        public ModEngine(string gameFolder, SevenZip sevenZip, PluginList plugins, IPluginPlacer placer = null)
        {
            _game = Path.GetFullPath(gameFolder).TrimEnd('\\', '/');
            _work = Path.Combine(_game, WorkFolderName);
            _sevenZip = sevenZip;
            _plugins = plugins;
            _placer = placer;
        }

        public List<ModEntry> Mods { get; private set; } = new List<ModEntry>();

        public List<Modpack> Packs { get; private set; } = new List<Modpack>();

        public string GameFolder
        {
            get { return _game; }
        }

        private string ModsFolder
        {
            get { return Path.Combine(_work, "Mods"); }
        }

        public bool HasRecords()
        {
            return Directory.Exists(ModsFolder);
        }

        public string ConfigPath(ModEntry mod)
        {
            return Path.Combine(ModsFolder, mod.Id + ".json");
        }

        // ---------------------------------------------------------------- records

        /// <summary>
        /// Reads the mod records and finishes undoing anything that was cut off by a crash.
        /// Returns messages worth showing the user.
        /// </summary>
        public List<string> Load()
        {
            var messages = new List<string>();
            Mods = new List<ModEntry>();
            LoadPacks(messages);
            if (!Directory.Exists(ModsFolder))
                return messages;

            foreach (string file in Directory.GetFiles(ModsFolder, "*.json"))
            {
                try
                {
                    ModEntry mod = JsonStore.Load<ModEntry>(file);
                    mod.Id = Path.GetFileNameWithoutExtension(file);
                    Mods.Add(mod);
                }
                catch (Exception ex)
                {
                    messages.Add("The record " + Path.GetFileName(file) + " could not be read, so that mod is not listed. ("
                        + ex.Message + ")");
                }
            }

            foreach (ModEntry mod in Mods.Where(m => m.State == ModState.Installing || m.State == ModState.Removing)
                .OrderByDescending(m => m.InstallOrder).ToList())
            {
                TakeOut(mod, false);
                mod.AddLog("The last install or uninstall was interrupted; its files have been taken out.");
                Save(mod);
                messages.Add(mod.Name + " was interrupted last time, so it has been taken out. You can install it again.");
            }
            TryDeleteFolder(Path.Combine(_work, "Temp"));
            return messages;
        }

        public void Save(ModEntry mod)
        {
            JsonStore.Save(ConfigPath(mod), mod);
        }

        /// <summary>
        /// Adds entries for new archives in the mod folder. Returns the mods to list: everything installed,
        /// plus everything whose archive is there now.
        /// </summary>
        public List<ModEntry> Refresh(string modFolder)
        {
            var present = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrEmpty(modFolder) && Directory.Exists(modFolder))
            {
                foreach (string file in Directory.GetFiles(modFolder).Where(f => IsArchive(f) && !PackFile.IsPackFile(f)))
                    present.Add(Path.GetFileName(file));
            }

            foreach (string archive in present)
            {
                ModEntry known = Mods.FirstOrDefault(m => archive.Equals(m.ArchiveFile, StringComparison.OrdinalIgnoreCase));
                if (known != null && !known.Wanted)
                    continue;
                var mod = new ModEntry { ArchiveFile = archive };
                ModNaming.FillFromFileName(mod);

                // A download that an imported modpack was waiting for. The end of its file name may differ.
                known = known ?? Mods.FirstOrDefault(m => m.Wanted && IsSameMod(m, mod) && ModNaming.CompareVersions(m.Version, mod.Version) == 0);
                if (known != null)
                {
                    known.ArchiveFile = archive;
                    known.Wanted = false;
                    Save(known);
                    continue;
                }
                mod.Id = NewId(mod.Name);
                Mods.Add(mod);
                Save(mod);
            }
            return Mods.Where(m => m.IsInstalled() || (m.ArchiveFile != null && present.Contains(m.ArchiveFile))).ToList();
        }

        public static bool IsArchive(string file)
        {
            string type = Path.GetExtension(file).ToLowerInvariant();
            return type == ".7z" || type == ".zip" || type == ".rar";
        }

        private string NewId(string name)
        {
            string stem = new string(name.Select(c => char.IsLetterOrDigit(c) && c < 128 ? c : '-').ToArray()).Trim('-');
            while (stem.Contains("--"))
                stem = stem.Replace("--", "-");
            if (stem.Length > 60)
                stem = stem.Substring(0, 60).Trim('-');
            // The prefix keeps clear of names Windows reserves (CON, NUL...) and of the _original backup folder.
            stem = "mod-" + stem;
            string id = stem;
            for (int i = 2; Mods.Any(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase)); i++)
                id = stem + "-" + i;
            return id;
        }

        // ---------------------------------------------------------------- install

        /// <summary>Step 1: unpack to the temporary folder and work out what goes where.</summary>
        public StagedMod Unpack(ModEntry mod, string archivePath, Action<int> percent)
        {
            if (!File.Exists(archivePath))
                throw new ModException("The archive is no longer in the mod folder:" + Environment.NewLine + archivePath);

            // On the same drive as the game, so installing is a quick move rather than a second copy.
            var staged = new StagedMod { Folder = Path.Combine(_work, "Temp", Guid.NewGuid().ToString("N").Substring(0, 8)) };
            try
            {
                _sevenZip.Extract(archivePath, staged.Folder, percent);
                staged.Files = ListFiles(staged.Folder);

                string fomod = ArchiveLayout.FindFomodBase(staged.Files);
                string info = staged.Files.FirstOrDefault(f => f.EndsWith("fomod/info.xml", StringComparison.OrdinalIgnoreCase));
                if (info != null)
                    FomodConfig.ReadInfo(Path.Combine(staged.Folder, info), staged.Info);
                string readme = ReadmeReader.PickReadme(staged.Files);
                if (readme != null)
                    ReadmeReader.ReadReadme(Path.Combine(staged.Folder, ToLocal(readme)), staged.Info);
                string help = ReadmeReader.PickHelp(staged.Files);
                if (help != null)
                    ReadmeReader.ReadHelp(Path.Combine(staged.Folder, ToLocal(help)), staged.Info);

                if (fomod != null)
                {
                    string config = staged.Files.First(f => f.Equals(fomod + "fomod/ModuleConfig.xml", StringComparison.OrdinalIgnoreCase));
                    staged.Menu = FomodConfig.Load(Path.Combine(staged.Folder, config), fomod);
                    return staged;
                }

                ArchiveLayout layout = ArchiveLayout.Analyse(staged.Files);
                if (layout == null)
                {
                    throw new ModException("Nothing in this archive looks like Fallout 4 mod files, so nothing was installed. "
                        + "It may be a tool or a guide to unpack by hand.");
                }
                if (layout.Choices.Count > 0)
                    staged.Menu = FomodSession.FromFolders(staged.Files, layout.Choices);
                else
                    staged.Map = Flip(layout.Map);
                return staged;
            }
            catch
            {
                Discard(staged);
                throw;
            }
        }

        /// <summary>The same for files that aren't in an archive. Install moves files, so it gets copies.</summary>
        /// <param name="files">From each file's place in the game folder to where it is now.</param>
        public StagedMod Stage(Dictionary<string, string> files, Action<int> percent)
        {
            var staged = new StagedMod { Folder = Path.Combine(_work, "Temp", Guid.NewGuid().ToString("N").Substring(0, 8)) };
            try
            {
                int done = 0;
                foreach (KeyValuePair<string, string> file in files)
                {
                    GamePath(file.Key); // Refuses a place outside the game.
                    string copy = InsideFolder(staged.Folder, file.Key);
                    Directory.CreateDirectory(Path.GetDirectoryName(copy));
                    File.Copy(file.Value, copy);
                    File.SetAttributes(copy, FileAttributes.Normal);
                    percent(++done * 100 / files.Count);
                }
                staged.Files = files.Keys.ToList();
                staged.Map = files.Keys.ToDictionary(f => f, f => f);
                return staged;
            }
            catch
            {
                Discard(staged);
                throw;
            }
        }

        /// <summary>The record of a project of the user's own, new or from an earlier test.</summary>
        public ModEntry EntryForProject(string folder, string name)
        {
            ModEntry mod = Mods.FirstOrDefault(m => folder.Equals(m.Project, StringComparison.OrdinalIgnoreCase));
            if (mod == null)
            {
                mod = new ModEntry { Id = NewId(name), Project = folder, Category = CategoryList.Uncategorised, Placed = true };
                Mods.Add(mod);
            }
            mod.Name = name;
            return mod;
        }

        /// <summary>Which of these plugins are in the game already, but switched off.</summary>
        public List<string> PluginsOff(IEnumerable<string> files)
        {
            return PluginsIn(files.Select(f => new InstalledFile { Path = f })).Where(p => File.Exists(GamePath("Data/" + p)) && !IsOfficialPlugin(p) && !_plugins.IsActive(p)).ToList();
        }

        /// <summary>Takes a project out after a test, and leaves the plugins as they were before it.</summary>
        public void UninstallProject(ModEntry mod)
        {
            Uninstall(mod);
            if (mod.WereOff != null && mod.WereOff.Count > 0)
                _plugins.Remove(mod.WereOff);
            mod.WereOff = null;
            Save(mod);
        }

        /// <summary>Files in the game that belong to mods installed after this one.</summary>
        public HashSet<string> FilesOnTopOf(ModEntry mod)
        {
            return new HashSet<string>(Mods.Where(m => m != mod && m.IsInstalled() && m.InstallOrder > mod.InstallOrder).SelectMany(m => m.Files).Select(f => f.Path), StringComparer.OrdinalIgnoreCase);
        }

        public void Discard(StagedMod staged)
        {
            TryDeleteFolder(staged.Folder);
        }

        /// <summary>
        /// Step 2: put the files in place. Any version of the mod that is being reinstalled or upgraded is
        /// taken out first, keeping .ini files the user has edited.
        /// </summary>
        /// <param name="replaces">The older version being upgraded, or null.</param>
        public void Install(ModEntry mod, StagedMod staged, Dictionary<string, string> map, ModEntry replaces, List<string> picked)
        {
            if (map.Count == 0)
                throw new ModException("Those choices don't install any files, so nothing was changed.");

            // Check the whole plan before touching anything.
            var plan = map.Select(p => new PlannedFile
            {
                Source = InsideFolder(staged.Folder, p.Value),
                Target = p.Key
            }).ToList();
            foreach (PlannedFile file in plan)
                GamePath(file.Target);

            ModEntry old = replaces ?? (mod.IsInstalled() ? mod : null);
            _placer?.Remember(); // Taking out the old version loses its place in the load order.
            Dictionary<string, byte[]> edited = old == null ? new Dictionary<string, byte[]>() : ReadEditedInis(old);
            if (old != null)
            {
                Uninstall(old);
                if (old != mod)
                    old.AddLog("Replaced by " + mod.Name + " " + mod.Version);
                Save(old);
            }

            mod.Files = plan.Select(p => new InstalledFile
            {
                Path = p.Target,
                Size = new FileInfo(p.Source).Length,
                Hash = HashOfIni(p.Source),
                Replaced = File.Exists(GamePath(p.Target))
            }).ToList();
            mod.Needs = ReadNeeds(staged, map);
            mod.InstallOrder = NextOrder();
            mod.State = ModState.Installing;
            mod.AddLog("Installing " + (mod.ArchiveFile ?? mod.Name) + " (" + plan.Count + " files)");
            foreach (string choice in picked ?? new List<string>())
                mod.AddLog("Chosen: " + choice);
            Save(mod);

            try
            {
                Dictionary<string, List<ModEntry>> owners = OwnersByPath(mod);
                foreach (PlannedFile file in plan)
                {
                    string target = GamePath(file.Target);
                    if (File.Exists(target))
                    {
                        ModEntry below = owners.ContainsKey(file.Target) ? owners[file.Target].Last() : null;
                        MoveFile(target, BackupPath(below == null ? OriginalOwner : below.Id, file.Target));
                        mod.AddLog("Replaced  " + file.Target + "  (was from " + (below == null ? "the game or a manual install" : below.Name) + ")");
                    }
                    else
                        mod.AddLog("Added     " + file.Target);
                    MoveFile(file.Source, target);
                }

                foreach (KeyValuePair<string, byte[]> ini in edited)
                {
                    if (!map.ContainsKey(ini.Key))
                        continue;
                    File.WriteAllBytes(GamePath(ini.Key), ini.Value);
                    mod.AddLog("Kept your edited settings in  " + ini.Key);
                }

                mod.Plugins = PluginsIn(mod.Files);
                _plugins.Activate(mod.Plugins);
                _placer?.Place(mod.Plugins, old != null && old != mod);
                foreach (string plugin in mod.Plugins)
                    mod.AddLog((_plugins.IsActive(plugin) ? "Plugin switched on: " : "Plugin left switched off, as before: ") + plugin);
            }
            catch (Exception ex)
            {
                TakeOut(mod, false);
                mod.AddLog("Install failed and was undone: " + ex.Message);
                Save(mod);
                if (old == null)
                    throw;
                throw new ModException("The install failed and was undone, but the earlier version had already been taken out. "
                    + "Install it again from its archive to get it back." + Environment.NewLine + Environment.NewLine + ex.Message, ex);
            }

            CopyInfo(staged.Info, mod);
            mod.Checked = ModEntry.CurrentCheck;
            mod.State = ModState.Installed;
            mod.InstalledOn = DateTime.Now;
            mod.AddLog("Installed");
            Save(mod);
            if (old != null && old != mod)
                SwapInPacks(old, mod);
        }

        /// <summary>Takes over what was read from the mod's own files. The file name's version is kept if it has one.</summary>
        public static void CopyInfo(ModEntry from, ModEntry to)
        {
            if (!string.IsNullOrEmpty(from.Name)) to.Name = from.Name;
            if (!string.IsNullOrEmpty(from.Author)) to.Author = from.Author;
            if (!string.IsNullOrEmpty(from.Description)) to.Description = from.Description;
            else if (!string.IsNullOrEmpty(from.Help) && to.Description == from.Help)
                to.Description = null; // An earlier version of the app put help files in the description.
            if (!string.IsNullOrEmpty(from.Help)) to.Help = from.Help;
            if (string.IsNullOrEmpty(to.Version)) to.Version = from.Version;
            if (to.NexusId == 0) to.NexusId = from.NexusId;
        }

        /// <summary>Another installed archive from the same Nexus page, if any: probably an older version.</summary>
        public ModEntry FindOtherVersion(ModEntry mod)
        {
            if (mod.NexusId == 0)
                return null;
            return Mods.Where(m => m != mod && m.IsInstalled() && m.NexusId == mod.NexusId)
                .OrderByDescending(m => m.InstallOrder)
                .FirstOrDefault();
        }

        /// <summary>
        /// The newest archive of this same mod that is waiting in the mod folder, or null. Other files from
        /// its Nexus page (patches, add-ons, builds for another game version) don't count.
        /// </summary>
        public ModEntry FindUpdate(ModEntry mod, IEnumerable<ModEntry> listed)
        {
            if (!mod.IsInstalled() || mod.NexusId == 0)
                return null;
            string game = GameLocator.GameVersion(_game);
            string ownName = NameInArchive(mod);
            ModEntry best = null;
            foreach (ModEntry other in listed.Where(m => !m.IsInstalled() && m.NexusId == mod.NexusId))
            {
                string name = NameInArchive(other);
                string target = ModNaming.TargetGameVersion(name);
                if (ModNaming.Letters(name) != ModNaming.Letters(ownName)
                    || (game != null && target != null && target != game)
                    || ModNaming.CompareVersions(other.Version, (best ?? mod).Version) <= 0)
                    continue;
                best = other;
            }
            return best;
        }

        // An installed mod may have taken a different name from its own info file, so go by the archive.
        private static string NameInArchive(ModEntry mod)
        {
            var plain = new ModEntry { ArchiveFile = mod.ArchiveFile ?? mod.Name };
            ModNaming.FillFromFileName(plain);
            return plain.Name;
        }

        // ---------------------------------------------------------------- uninstall

        /// <summary>Takes a mod's files out and puts back whatever they had replaced.</summary>
        /// <param name="keepCopies">Keep its files in the Removed folder, as there is no archive to get them from again.</param>
        public void Uninstall(ModEntry mod, bool keepCopies = false)
        {
            Dictionary<string, List<ModEntry>> owners = OwnersByPath(mod);
            foreach (InstalledFile file in mod.Files)
            {
                bool sharedBelow = owners.ContainsKey(file.Path) && owners[file.Path].Any(o => o.InstallOrder < mod.InstallOrder);
                file.Replaced = sharedBelow || File.Exists(BackupPath(OriginalOwner, file.Path));
            }
            mod.State = ModState.Removing;
            mod.AddLog("Uninstalling (" + mod.Files.Count + " files)");
            Save(mod);

            TakeOut(mod, keepCopies || mod.ArchiveFile == null);
            mod.AddLog("Uninstalled");
            Save(mod);
        }

        /// <summary>
        /// Safe to run again after being cut off half way: every file is judged by what is on disk.
        /// </summary>
        /// <param name="keepCopies">Move the files to the Removed folder instead of deleting them.</param>
        private void TakeOut(ModEntry mod, bool keepCopies)
        {
            Dictionary<string, List<ModEntry>> owners = OwnersByPath(mod);
            foreach (InstalledFile file in mod.Files)
            {
                List<ModEntry> others;
                if (!owners.TryGetValue(file.Path, out others))
                    others = new List<ModEntry>();

                if (others.Any(o => o.InstallOrder > mod.InstallOrder))
                {
                    // A later mod's version is in the game; only our stored copy has to go.
                    DeleteFile(BackupPath(mod.Id, file.Path));
                    continue;
                }

                // Only the version directly underneath will do. If there is no stored copy of it, it was never
                // moved out, and anything older must stay in storage.
                string backup = BackupPath(others.Count > 0 ? others.Last().Id : OriginalOwner, file.Path);
                if (!File.Exists(backup))
                    backup = null;
                string target = GamePath(file.Path);
                if (backup == null && file.Replaced)
                    continue; // Whatever was there before is there now.

                if (keepCopies && File.Exists(target))
                    MoveFile(target, Path.Combine(_work, "Removed", mod.Id, ToLocal(file.Path)));
                else
                    DeleteFile(target);
                if (backup != null)
                {
                    MoveFile(backup, target);
                    mod.AddLog("Put back  " + file.Path);
                }
                else
                    DeleteEmptyFolders(Path.GetDirectoryName(target));
            }

            _plugins.Remove(PluginsIn(mod.Files).Where(p => !File.Exists(GamePath("Data/" + p))));
            TryDeleteFolder(Path.Combine(_work, "Backups", mod.Id));
            mod.Files = new List<InstalledFile>();
            mod.Plugins = new List<string>();
            mod.InstalledOn = null;
            mod.InstallOrder = 0;
            mod.State = ModState.NotInstalled;
        }

        // ---------------------------------------------------------------- modpacks

        private string PackPath(Modpack pack)
        {
            return Path.Combine(_work, "Modpacks", pack.Id + ".json");
        }

        private void LoadPacks(List<string> messages)
        {
            Packs = new List<Modpack>();
            string folder = Path.Combine(_work, "Modpacks");
            if (!Directory.Exists(folder))
                return;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try
                {
                    Modpack pack = JsonStore.Load<Modpack>(file);
                    pack.Id = Path.GetFileNameWithoutExtension(file);
                    pack.Mods = pack.Mods.Distinct().ToList();
                    Packs.Add(pack);
                }
                catch (Exception ex)
                {
                    messages.Add("The modpack " + Path.GetFileName(file) + " could not be read, so it is not listed. (" + ex.Message + ")");
                }
            }
        }

        public Modpack CreatePack(string name, string description, IEnumerable<ModEntry> mods)
        {
            var pack = new Modpack
            {
                Id = "pack-" + Guid.NewGuid().ToString("N").Substring(0, 12),
                Name = name,
                Description = description
            };
            pack.Add(OrderByNeeds(mods));
            pack.Note(new[] { "Created with " + pack.Mods.Count + (pack.Mods.Count == 1 ? " mod" : " mods") });
            SavePack(pack);
            Packs.Add(pack);
            return pack;
        }

        public void SavePack(Modpack pack)
        {
            JsonStore.Save(PackPath(pack), pack);
        }

        // ---------------------------------------------------------------- exporting and importing modpacks

        public PackFileContents DescribePack(Modpack pack)
        {
            return PackFile.Describe(pack, ModsIn(pack), GameLocator.GameVersion(_game));
        }

        /// <summary>
        /// Finds the user's own copy of each mod in an imported pack: the same file if there is one, then the same
        /// version, then any version. Null where there is none.
        /// </summary>
        /// <param name="has">Whether a mod's archive is in the mod folder.</param>
        public List<KeyValuePair<PackFileMod, ModEntry>> MatchPack(PackFileContents contents, Func<ModEntry, bool> has)
        {
            List<ModEntry> mine = Mods.Where(m => m.IsInstalled() || has(m))
                .OrderByDescending(m => m.IsInstalled()).ToList();
            return contents.Mods.Select(wanted =>
            {
                ModEntry like = Describe(wanted);
                List<ModEntry> same = mine.Where(m => IsSameMod(m, like))
                    .OrderByDescending(m => m.Version, Comparer<string>.Create(ModNaming.CompareVersions)).ToList();
                ModEntry match = wanted.ArchiveFile != null
                    ? mine.FirstOrDefault(m => wanted.ArchiveFile.Equals(m.ArchiveFile, StringComparison.OrdinalIgnoreCase))
                    : mine.FirstOrDefault(m => m.ArchiveFile == null && m.Name == wanted.Name);
                match = match ?? same.FirstOrDefault(m => ModNaming.CompareVersions(m.Version, wanted.Version) == 0) ?? same.FirstOrDefault();
                return new KeyValuePair<PackFileMod, ModEntry>(wanted, match);
            }).ToList();
        }

        private static ModEntry Describe(PackFileMod mod)
        {
            return new ModEntry
            {
                Name = mod.Name,
                Version = mod.Version,
                Author = mod.Author,
                NexusId = mod.NexusId,
                ArchiveFile = mod.ArchiveFile
            };
        }

        /// <summary>
        /// Adds an imported pack. Nothing is installed. Mods the user doesn't have are noted, and take their place in
        /// the pack by themselves once they are downloaded.
        /// </summary>
        /// <param name="replaces">A pack to update with this one, or null for a new pack.</param>
        /// <param name="category">Picks a category for a mod the user doesn't have.</param>
        public Modpack ImportPack(PackFileContents contents, List<KeyValuePair<PackFileMod, ModEntry>> matches, string name, Modpack replaces,
            Func<PackFileMod, string> category)
        {
            var ids = new List<string>();
            foreach (KeyValuePair<PackFileMod, ModEntry> match in matches)
            {
                ModEntry mod = match.Value;
                if (mod == null)
                {
                    // Perhaps another imported pack is waiting for it as well, or it was here once and was deleted.
                    ModEntry like = Describe(match.Key);
                    mod = Mods.FirstOrDefault(m => !m.IsInstalled() && m.ArchiveFile != null
                        && m.ArchiveFile.Equals(like.ArchiveFile, StringComparison.OrdinalIgnoreCase));
                    if (mod == null)
                    {
                        mod = like;
                        mod.Id = NewId(mod.Name);
                        mod.Category = category(match.Key);
                        Mods.Add(mod);
                    }
                    mod.Wanted = true;
                    Save(mod);
                }
                if (!ids.Contains(mod.Id))
                    ids.Add(mod.Id);
            }

            Modpack pack = replaces ?? new Modpack { Id = "pack-" + Guid.NewGuid().ToString("N").Substring(0, 12) };
            pack.Name = name;
            pack.Version = contents.Version;
            pack.Description = contents.Description;
            pack.Mods = ids;
            pack.History = new List<string>(contents.History);
            pack.Note(new[] { "Imported" });
            SavePack(pack);
            if (replaces == null)
                Packs.Add(pack);
            return pack;
        }

        /// <summary>Removes the group only. The mods in it are left alone.</summary>
        public void DeletePack(Modpack pack)
        {
            File.Delete(PackPath(pack));
            Packs.Remove(pack);
        }

        /// <summary>Takes mods out of every pack that has them, and saves those packs. Returns the packs that changed.</summary>
        public List<Modpack> RemoveFromAllPacks(IList<ModEntry> mods)
        {
            var changed = new List<Modpack>();
            foreach (Modpack pack in Packs)
            {
                List<ModEntry> removed = pack.Remove(mods);
                if (removed.Count == 0)
                    continue;
                pack.Changed(removed.Select(m => "Removed " + m.Name + " " + m.Version + " (deleted from the mod folder)"));
                SavePack(pack);
                changed.Add(pack);
            }
            return changed;
        }

        /// <summary>The pack's mods, in its order. Any whose record has gone are left out.</summary>
        public List<ModEntry> ModsIn(Modpack pack)
        {
            return pack.Mods.Select(id => Mods.FirstOrDefault(m => m.Id == id)).Where(m => m != null).ToList();
        }

        /// <summary>True for two versions of one mod, going by Nexus page and name.</summary>
        public static bool IsSameMod(ModEntry a, ModEntry b)
        {
            return a != b && a.NexusId > 0 && a.NexusId == b.NexusId
                && ModNaming.Letters(NameInArchive(a)) == ModNaming.Letters(NameInArchive(b));
        }

        private void SwapInPacks(ModEntry old, ModEntry replacement)
        {
            foreach (Modpack pack in Packs.Where(p => p.Contains(old)))
            {
                pack.Swap(old, replacement);
                pack.Changed(new[] { "Updated " + replacement.Name + " from " + (old.Version ?? "?") + " to " + (replacement.Version ?? "?") });
                SavePack(pack);
            }
        }

        /// <summary>Pairs where a mod is installed before another one here that it needs: the mod, then what it needs.</summary>
        public static List<KeyValuePair<ModEntry, ModEntry>> FindOrderProblems(IList<ModEntry> mods)
        {
            var problems = new List<KeyValuePair<ModEntry, ModEntry>>();
            for (int i = 0; i < mods.Count; i++)
            {
                foreach (ModEntry later in mods.Skip(i + 1))
                {
                    if (mods[i].Needs != null && later.Needs != null
                        && later.Needs.Provides.Intersect(mods[i].Needs.Masters, StringComparer.OrdinalIgnoreCase).Any())
                        problems.Add(new KeyValuePair<ModEntry, ModEntry>(mods[i], later));
                }
            }
            return problems;
        }

        /// <summary>Keeps the order given, except that a mod comes after any others here that it needs.</summary>
        public static List<ModEntry> OrderByNeeds(IEnumerable<ModEntry> mods)
        {
            List<ModEntry> all = mods.ToList();
            var ordered = new List<ModEntry>();
            var visited = new HashSet<ModEntry>();
            Action<ModEntry> place = null;
            place = mod =>
            {
                if (!visited.Add(mod))
                    return;
                if (mod.Needs != null)
                {
                    foreach (ModEntry other in all.Where(o => o != mod && o.Needs != null
                        && o.Needs.Provides.Intersect(mod.Needs.Masters, StringComparer.OrdinalIgnoreCase).Any()))
                        place(other);
                }
                ordered.Add(mod);
            };
            all.ForEach(place);
            return ordered;
        }

        // ---------------------------------------------------------------- finding what is already installed

        // The game's own plugins, and Creation Club content (ccXXXfo4001-name.esl).
        private static bool IsOfficialPlugin(string name)
        {
            string[] official =
            {
                "Fallout4.esm", "DLCRobot.esm", "DLCworkshop01.esm", "DLCworkshop02.esm", "DLCworkshop03.esm",
                "DLCCoast.esm", "DLCNukaWorld.esm", "DLCUltraHighResolution.esm"
            };
            return official.Contains(name, StringComparer.OrdinalIgnoreCase)
                || System.Text.RegularExpressions.Regex.IsMatch(name, @"^cc[a-z]{3}fo4\d+",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Works out which mods were installed before this app, by comparing each archive with the game folder.
        /// Then lists plugins found in the game that no archive accounts for. Returns the mods it added.
        /// </summary>
        public List<ModEntry> FindInstalled(string modFolder, Action<string> progress, List<string> problems)
        {
            var found = new List<ModEntry>();
            foreach (ModEntry mod in Refresh(modFolder).Where(m => !m.IsInstalled() && m.ArchiveFile != null))
            {
                string archive = Path.Combine(modFolder, mod.ArchiveFile);
                if (progress != null)
                    progress("Checking " + mod.Name + "...");
                try
                {
                    List<InstalledFile> present = CompareWithGame(archive);
                    if (present != null)
                    {
                        MarkFound(mod, present, "Found already installed: " + present.Count + " of its files match the game folder.");
                        found.Add(mod);
                    }
                }
                catch (ModException ex)
                {
                    problems.Add(mod.ArchiveFile + ": " + ex.Message);
                }
            }

            if (progress != null)
                progress("Looking for mods without an archive...");
            found.AddRange(FindWithoutArchive());
            return found;
        }

        /// <summary>The archive's files that are in the game, or null if the mod isn't installed.</summary>
        private List<InstalledFile> CompareWithGame(string archive)
        {
            List<ArchiveItem> items = _sevenZip.List(archive);
            var byPath = new Dictionary<string, ArchiveItem>();
            foreach (ArchiveItem item in items)
                byPath[item.Path] = item;
            List<string> files = byPath.Keys.ToList();

            string fomod = ArchiveLayout.FindFomodBase(files);
            if (fomod != null)
                return CompareMenuMod(archive, byPath, files, fomod);

            ArchiveLayout layout = ArchiveLayout.Analyse(files);
            if (layout == null)
                return null;
            if (layout.Choices.Count == 0)
                return MatchAll(Flip(layout.Map), byPath);

            var together = new List<InstalledFile>();
            foreach (string folder in layout.Choices)
            {
                ArchiveLayout inner = ArchiveLayout.Analyse(files, folder, folder.TrimEnd('/'));
                if (inner.Choices.Count == 0)
                    Merge(together, MatchAll(Flip(inner.Map), byPath));
            }
            return together.Count > 0 ? together : null;
        }

        /// <summary>
        /// What was picked in an installer menu isn't recorded anywhere, so each option is tested by itself.
        /// </summary>
        private List<InstalledFile> CompareMenuMod(string archive, Dictionary<string, ArchiveItem> byPath, List<string> files, string fomod)
        {
            string temp = Path.Combine(_work, "Temp", Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                string configPath = files.First(f => f.Equals(fomod + "fomod/ModuleConfig.xml", StringComparison.OrdinalIgnoreCase));
                _sevenZip.Extract(archive, temp, null, new[] { byPath[configPath].RawPath });
                FomodConfig config = FomodConfig.Load(Path.Combine(temp, ToLocal(configPath)), fomod);

                var together = new List<InstalledFile>();
                if (config.RequiredItems.Count > 0)
                {
                    List<InstalledFile> required = MatchAll(FomodSession.Expand(config.RequiredItems, fomod, files), byPath);
                    if (required == null)
                        return null;
                    Merge(together, required);
                }
                IEnumerable<List<FomodItem>> parts = config.Steps.SelectMany(s => s.Groups).SelectMany(g => g.Options).Select(o => o.Items)
                    .Concat(config.ConditionalItems.Select(c => c.Value));
                foreach (List<FomodItem> part in parts.Where(p => p.Count > 0))
                    Merge(together, MatchAll(FomodSession.Expand(part, fomod, files), byPath));
                return together.Count > 0 ? together : null;
            }
            finally
            {
                TryDeleteFolder(temp);
            }
        }

        private static void Merge(List<InstalledFile> all, List<InstalledFile> more)
        {
            foreach (InstalledFile file in more ?? new List<InstalledFile>())
            {
                if (!all.Any(a => a.Path.Equals(file.Path, StringComparison.OrdinalIgnoreCase)))
                    all.Add(file);
            }
        }

        /// <summary>
        /// Every file must be in the game, and at least 80% of them (not counting text and settings files,
        /// which people edit) must be identical. The rest may have been replaced by another mod, so those are
        /// not claimed for this one.
        /// </summary>
        private List<InstalledFile> MatchAll(Dictionary<string, string> map, Dictionary<string, ArchiveItem> byPath)
        {
            var present = new List<InstalledFile>();
            int content = 0;
            var candidates = new List<KeyValuePair<string, ArchiveItem>>();
            foreach (KeyValuePair<string, string> pair in map)
            {
                string path = GamePath(pair.Key);
                bool editable = IsEditable(pair.Key);
                if (!File.Exists(path))
                {
                    if (IsDocument(pair.Key))
                        continue;
                    return null;
                }
                if (editable)
                {
                    present.Add(new InstalledFile { Path = pair.Key, Size = new FileInfo(path).Length, Hash = null });
                    continue;
                }
                content++;
                if (new FileInfo(path).Length == byPath[pair.Value].Size)
                    candidates.Add(new KeyValuePair<string, ArchiveItem>(pair.Key, byPath[pair.Value]));
            }

            // Nothing but text and settings files: then those are the evidence, and must match exactly.
            if (content == 0)
            {
                bool identical = present.Count > 0 && present.All(f => map.ContainsKey(f.Path)
                    && Crc32.OfFile(GamePath(f.Path)).Equals(byPath[map[f.Path]].Crc, StringComparison.OrdinalIgnoreCase));
                return identical ? present : null;
            }

            // Sizes first: that rules out most archives without reading any game files.
            if (candidates.Count < content * 0.8)
                return null;
            int same = 0;
            foreach (KeyValuePair<string, ArchiveItem> candidate in candidates)
            {
                if (!string.IsNullOrEmpty(candidate.Value.Crc)
                    && !Crc32.OfFile(GamePath(candidate.Key)).Equals(candidate.Value.Crc, StringComparison.OrdinalIgnoreCase))
                    continue;
                same++;
                present.Add(new InstalledFile { Path = candidate.Key, Size = candidate.Value.Size });
            }
            return same > 0 && same >= content * 0.8 ? present : null;
        }

        private static bool IsDocument(string path)
        {
            return new[] { ".txt", ".md", ".pdf", ".rtf", ".html", ".url", ".jpg", ".png" }
                .Contains(Path.GetExtension(path).ToLowerInvariant());
        }

        private static bool IsEditable(string path)
        {
            return IsDocument(path) || new[] { ".ini", ".json", ".xml", ".toml" }
                .Contains(Path.GetExtension(path).ToLowerInvariant());
        }

        private List<ModEntry> FindWithoutArchive()
        {
            var found = new List<ModEntry>();
            var claimed = new HashSet<string>(
                Mods.Where(m => m.IsInstalled()).SelectMany(m => m.Files).Select(f => f.Path), StringComparer.OrdinalIgnoreCase);
            string data = Path.Combine(_game, "Data");
            string[] dataFiles = Directory.Exists(data)
                ? Directory.GetFiles(data).Select(Path.GetFileName).ToArray()
                : new string[0];

            if (File.Exists(GamePath("f4se_loader.exe")) && !claimed.Contains("f4se_loader.exe"))
            {
                found.Add(AddWithoutArchive("Fallout 4 Script Extender (F4SE)", "Tools and Frameworks",
                    Directory.GetFiles(_game, "f4se_*").Select(Path.GetFileName)));
            }

            foreach (string plugin in dataFiles.Where(f => ArchiveLayout.IsPlugin(f) && !IsOfficialPlugin(f) && !claimed.Contains("Data/" + f)))
            {
                string stem = Path.GetFileNameWithoutExtension(plugin);
                IEnumerable<string> files = dataFiles.Where(f => !claimed.Contains("Data/" + f)
                    && (f == plugin
                        || f.Equals(stem + ".ba2", StringComparison.OrdinalIgnoreCase)
                        || f.Equals(stem + ".ini", StringComparison.OrdinalIgnoreCase)
                        || (f.StartsWith(stem + " - ", StringComparison.OrdinalIgnoreCase) && f.EndsWith(".ba2", StringComparison.OrdinalIgnoreCase))));
                found.Add(AddWithoutArchive(stem, null, files.Select(f => "Data/" + f)));
            }

            string dlls = Path.Combine(data, "F4SE", "Plugins");
            if (Directory.Exists(dlls))
            {
                string[] beside = Directory.GetFiles(dlls).Select(Path.GetFileName).ToArray();
                foreach (string dll in beside.Where(f => f.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
                    && !claimed.Contains("Data/F4SE/Plugins/" + f)))
                {
                    string stem = Path.GetFileNameWithoutExtension(dll);
                    found.Add(AddWithoutArchive(stem, null, beside
                        .Where(f => Path.GetFileNameWithoutExtension(f).Equals(stem, StringComparison.OrdinalIgnoreCase)
                            && !claimed.Contains("Data/F4SE/Plugins/" + f))
                        .Select(f => "Data/F4SE/Plugins/" + f)));
                }
            }
            return found;
        }

        private ModEntry AddWithoutArchive(string name, string category, IEnumerable<string> paths)
        {
            // Finding a mod again after it was removed reuses its old record, notes and all.
            ModEntry mod = Mods.FirstOrDefault(m => m.ArchiveFile == null && !m.IsInstalled() && m.Name == name);
            if (mod == null)
            {
                mod = new ModEntry { Name = name, Id = NewId(name), Category = category ?? ModNaming.GuessCategory(name) };
                Mods.Add(mod);
            }
            List<InstalledFile> files = paths.Select(p => new InstalledFile { Path = p, Size = new FileInfo(GamePath(p)).Length }).ToList();
            MarkFound(mod, files, "Found in the game folder, with no matching archive in the mod folder.");
            return mod;
        }

        private void MarkFound(ModEntry mod, List<InstalledFile> files, string log)
        {
            mod.Files = files;
            mod.Needs = ReadInstalledNeeds(mod);
            mod.Plugins = PluginsIn(files);
            mod.InstallOrder = NextOrder();
            mod.InstalledOn = files.Max(f => (DateTime?)File.GetCreationTime(GamePath(f.Path)));
            mod.State = ModState.Installed;
            mod.AddLog(log);
            Save(mod);
        }

        // ---------------------------------------------------------------- questions about mods

        /// <summary>Files this mod shares with other installed mods, and whose version the game uses.</summary>
        public List<Conflict> FindConflicts(ModEntry mod)
        {
            var conflicts = new List<Conflict>();
            if (!mod.IsInstalled())
                return conflicts;
            Dictionary<string, List<ModEntry>> owners = OwnersByPath(mod);
            foreach (InstalledFile file in mod.Files.Where(f => owners.ContainsKey(f.Path)))
            {
                foreach (ModEntry other in owners[file.Path])
                {
                    bool wins = mod.InstallOrder > other.InstallOrder;
                    conflicts.Add(new Conflict
                    {
                        Path = file.Path,
                        Winner = wins ? mod.Name : other.Name,
                        Loser = wins ? other.Name : mod.Name
                    });
                }
            }
            return conflicts;
        }

        /// <summary>Works out a mod's needs from the files about to be installed.</summary>
        public ModNeeds ReadNeeds(StagedMod staged, Dictionary<string, string> map)
        {
            return Requirements.Read(map.ToDictionary(p => p.Key, p => InsideFolder(staged.Folder, p.Value)));
        }

        /// <summary>
        /// Reads what a mod needs, and its description, author and version, without installing it. Changes no
        /// records, so it can run in the background. In the result, Needs is null if the mod couldn't be read.
        /// </summary>
        public ModEntry Inspect(ModEntry mod, string modFolder)
        {
            var result = new ModEntry();
            string archive = mod.ArchiveFile == null ? null : Path.Combine(modFolder, mod.ArchiveFile);
            if (mod.IsInstalled() && (archive == null || !File.Exists(archive)))
            {
                result.Needs = ReadInstalledNeeds(mod);
                return result;
            }

            string temp = Path.Combine(_work, "Temp", Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                var byPath = new Dictionary<string, ArchiveItem>();
                foreach (ArchiveItem item in _sevenZip.List(archive))
                    byPath[item.Path] = item;
                List<string> files = byPath.Keys.ToList();

                string fomod = ArchiveLayout.FindFomodBase(files);
                string config = fomod == null ? null
                    : files.First(f => f.Equals(fomod + "fomod/ModuleConfig.xml", StringComparison.OrdinalIgnoreCase));
                string info = files.FirstOrDefault(f => f.EndsWith("fomod/info.xml", StringComparison.OrdinalIgnoreCase));
                List<string> readable = files.Where(f => byPath[f].Size <= ReadmeReader.LargestFile).ToList();
                string readme = ReadmeReader.PickReadme(readable);
                string help = ReadmeReader.PickHelp(readable);

                var papers = new[] { config, info, readme, help }.Where(f => f != null).ToList();
                if (papers.Count > 0)
                    _sevenZip.Extract(archive, temp, null, papers.Select(f => byPath[f].RawPath));
                if (info != null)
                    FomodConfig.ReadInfo(Path.Combine(temp, ToLocal(info)), result);
                if (readme != null)
                    ReadmeReader.ReadReadme(Path.Combine(temp, ToLocal(readme)), result);
                if (help != null)
                    ReadmeReader.ReadHelp(Path.Combine(temp, ToLocal(help)), result);

                if (mod.IsInstalled())
                {
                    result.Needs = ReadInstalledNeeds(mod);
                    return result;
                }

                Dictionary<string, string> map;
                if (config != null)
                {
                    // Only what is always installed. What the options need is checked once they are chosen.
                    map = FomodSession.Expand(FomodConfig.Load(Path.Combine(temp, ToLocal(config)), fomod).RequiredItems, fomod, files);
                }
                else
                {
                    ArchiveLayout layout = ArchiveLayout.Analyse(files);
                    map = layout == null ? new Dictionary<string, string>() : Flip(layout.Map);
                }

                List<string> toRead = map.Where(p => Requirements.MustRead(p.Key)).Select(p => byPath[p.Value].RawPath).ToList();
                for (int i = 0; i < toRead.Count; i += 50) // In batches, as a command line can only be so long.
                    _sevenZip.Extract(archive, temp, null, toRead.Skip(i).Take(50));
                result.Needs = Requirements.Read(map.ToDictionary(p => p.Key, p => InsideFolder(temp, p.Value)));
            }
            catch (Exception ex) when (ex is ModException || ex is IOException || ex is UnauthorizedAccessException)
            {
                // Left without needs, so it is tried again next time.
            }
            finally
            {
                TryDeleteFolder(temp);
            }
            return result;
        }

        private ModNeeds ReadInstalledNeeds(ModEntry mod)
        {
            try
            {
                return Requirements.Read(mod.Files.ToDictionary(f => f.Path, f => GamePath(f.Path)));
            }
            catch (IOException)
            {
                return null; // In use by another program; it is tried again next time.
            }
        }

        /// <param name="without">Leave this mod's files out, to see what would break if it went.</param>
        public GameState ReadGameState(ModEntry without)
        {
            return ReadGameStateWithout(without == null ? new List<ModEntry>() : new List<ModEntry> { without });
        }

        /// <summary>The same for several mods at once.</summary>
        public GameState ReadGameStateWithout(ICollection<ModEntry> without)
        {
            var leaving = new HashSet<string>(without.SelectMany(m => m.Files).Select(f => f.Path), StringComparer.OrdinalIgnoreCase);

            var state = new GameState { GameVersion = GameLocator.GameVersion(_game) };
            HashSet<string> active = _plugins.ActivePlugins();
            string data = Path.Combine(_game, "Data");
            if (Directory.Exists(data))
            {
                foreach (string name in Directory.GetFiles(data, "*.es?").Select(Path.GetFileName)
                    .Where(f => ArchiveLayout.IsPlugin(f) && !leaving.Contains("Data/" + f)))
                {
                    state.Plugins.Add(name);
                    if (!active.Contains(name) && !IsOfficialPlugin(name))
                        state.SwitchedOff.Add(name);
                }
            }

            state.ScriptExtender = File.Exists(GamePath("f4se_loader.exe")) && !leaving.Contains("f4se_loader.exe");
            string dlls = Path.Combine(data, "F4SE", "Plugins");
            string wanted = state.GameVersion == null ? "version-*.bin" : "version-" + state.GameVersion.Replace('.', '-') + "-*.bin";
            state.AddressLibrary = Directory.Exists(dlls)
                && Directory.GetFiles(dlls, wanted).Any(f => !leaving.Contains("Data/F4SE/Plugins/" + Path.GetFileName(f)));
            state.ConfigMenu = File.Exists(Path.Combine(dlls, "mcm.dll")) && !leaving.Contains("Data/F4SE/Plugins/mcm.dll");

            foreach (ModEntry mod in Mods.Where(m => !m.IsInstalled() && m.Needs != null && !without.Contains(m)))
            {
                foreach (string plugin in mod.Needs.Provides)
                    state.ReadyToInstall[plugin] = mod.Name;
            }
            return state;
        }

        /// <summary>Installed mods that work now but would be missing something without this one.</summary>
        public List<ModEntry> FindDependents(ModEntry mod)
        {
            GameState now = ReadGameState(null);
            GameState after = ReadGameState(mod);
            return Mods.Where(m => m != mod && m.IsInstalled()
                && Requirements.FindMissing(m.Needs, after).Count > Requirements.FindMissing(m.Needs, now).Count).ToList();
        }

        /// <summary>Things likely to stop this mod working, in plain words.</summary>
        public List<string> FindWarnings(ModEntry mod)
        {
            var warnings = new List<string>();
            string wanted = ModNaming.TargetGameVersion(NameInArchive(mod));
            string actual = GameLocator.GameVersion(_game);
            if (wanted != null && actual != null && wanted != actual)
                warnings.Add("Its name says it is for game version " + wanted + ", but yours is " + actual + ".");

            if (!mod.IsInstalled())
                return warnings;
            GameState game = ReadGameState(null);
            if (mod.Needs != null && mod.Needs.ScriptExtender && game.ScriptExtender && actual != null
                && !File.Exists(GamePath("f4se_" + actual.Replace('.', '_') + ".dll")))
                warnings.Add("Your F4SE doesn't look like the one for game version " + actual + ", so this mod may not load.");
            if (mod.Needs != null && mod.Needs.ConfigMenu && !game.ConfigMenu)
                warnings.Add("Install Mod Configuration Menu (MCM) if you want its settings page in the game.");
            int missing = mod.Files.Count(f => !File.Exists(GamePath(f.Path)));
            if (missing > 0)
                warnings.Add(missing + " of its files are missing from the game folder. Reinstall it to put them back.");
            foreach (string plugin in mod.Plugins.Where(p => !_plugins.IsActive(p)))
                warnings.Add("The plugin " + plugin + " is switched off in the game's plugin list.");
            return warnings;
        }

        public static bool HasLooseFiles(ModEntry mod)
        {
            string[] folders = { "textures", "meshes", "materials", "scripts", "sound", "music", "interface", "strings" };
            return mod.Files.Any(f => folders.Any(d => f.Path.StartsWith("Data/" + d + "/", StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>Answers an installer menu's question about a file in Data.</summary>
        public string FileState(string file)
        {
            string name = file.Replace('\\', '/').TrimStart('/');
            string path = Path.GetFullPath(Path.Combine(_game, "Data", ToLocal(name)));
            if (!File.Exists(path))
                return "Missing";
            bool off = ArchiveLayout.IsPlugin(name) && !IsOfficialPlugin(name) && !_plugins.IsActive(name);
            return off ? "Inactive" : "Active";
        }

        // ---------------------------------------------------------------- helpers

        private int NextOrder()
        {
            return Mods.Count == 0 ? 1 : Mods.Max(m => m.InstallOrder) + 1;
        }

        /// <summary>For each game path, the other mods that own it, earliest install first.</summary>
        private Dictionary<string, List<ModEntry>> OwnersByPath(ModEntry except)
        {
            var owners = new Dictionary<string, List<ModEntry>>(StringComparer.OrdinalIgnoreCase);
            foreach (ModEntry mod in Mods.Where(m => m != except && m.State != ModState.NotInstalled).OrderBy(m => m.InstallOrder))
            {
                foreach (InstalledFile file in mod.Files)
                {
                    List<ModEntry> list;
                    if (!owners.TryGetValue(file.Path, out list))
                        owners[file.Path] = list = new List<ModEntry>();
                    list.Add(mod);
                }
            }
            return owners;
        }

        private Dictionary<string, byte[]> ReadEditedInis(ModEntry mod)
        {
            var edited = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            foreach (InstalledFile file in mod.Files.Where(f => f.Path.EndsWith(".ini", StringComparison.OrdinalIgnoreCase)))
            {
                string path = GamePath(file.Path);
                // With no hash (a mod found by scanning) there's no telling, so the user's copy is kept.
                if (File.Exists(path) && new FileInfo(path).Length <= LargestKeptIni && (file.Hash == null || HashOfIni(path) != file.Hash))
                    edited[file.Path] = File.ReadAllBytes(path);
            }
            return edited;
        }

        private static string HashOfIni(string path)
        {
            if (!path.EndsWith(".ini", StringComparison.OrdinalIgnoreCase))
                return null;
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
        }

        private static List<string> PluginsIn(IEnumerable<InstalledFile> files)
        {
            return files.Select(f => f.Path)
                .Where(p => ArchiveLayout.IsPlugin(p) && p.StartsWith("Data/", StringComparison.OrdinalIgnoreCase) && p.LastIndexOf('/') == 4)
                .Select(p => p.Substring(5))
                .ToList();
        }

        private static Dictionary<string, string> Flip(Dictionary<string, string> sourceToTarget)
        {
            var flipped = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, string> pair in sourceToTarget)
                flipped[pair.Value] = pair.Key;
            return flipped;
        }

        private static List<string> ListFiles(string folder)
        {
            int skip = folder.TrimEnd('\\', '/').Length + 1;
            return new DirectoryInfo(folder).GetFiles("*", SearchOption.AllDirectories)
                .Where(f => (f.Attributes & FileAttributes.ReparsePoint) == 0) // No shortcuts out of the folder.
                .Select(f => f.FullName.Substring(skip).Replace('\\', '/'))
                .ToList();
        }

        private static string ToLocal(string path)
        {
            return path.Replace('/', Path.DirectorySeparatorChar);
        }

        /// <summary>Full path in the game folder. Refuses anything that would land outside it.</summary>
        private string GamePath(string relative)
        {
            string full = InsideFolder(_game, relative);
            if (full.StartsWith(_work + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ModException("This mod tries to write into the mod manager's own folder, so it was not installed.");
            return full;
        }

        private static string InsideFolder(string folder, string relative)
        {
            string root = Path.GetFullPath(folder);
            string full = Path.GetFullPath(Path.Combine(root, ToLocal(relative)));
            if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ModException("This mod tries to write outside the game folder, so it was not installed:" + Environment.NewLine + relative);
            return full;
        }

        private string BackupPath(string owner, string relative)
        {
            return Path.Combine(_work, "Backups", owner, ToLocal(relative));
        }

        private static void MoveFile(string from, string to)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            DeleteFile(to);
            File.Move(from, to);
            File.SetAttributes(to, FileAttributes.Normal);
        }

        private static void DeleteFile(string path)
        {
            if (!File.Exists(path))
                return;
            File.SetAttributes(path, FileAttributes.Normal);
            File.Delete(path);
        }

        private void DeleteEmptyFolders(string folder)
        {
            string data = Path.Combine(_game, "Data");
            while (folder != null && folder.Length > _game.Length && !folder.Equals(data, StringComparison.OrdinalIgnoreCase)
                && Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Directory.Delete(folder);
                folder = Path.GetDirectoryName(folder);
            }
        }

        private static void TryDeleteFolder(string folder)
        {
            try
            {
                if (!Directory.Exists(folder))
                    return;
                foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                    File.SetAttributes(file, FileAttributes.Normal);
                Directory.Delete(folder, true);
            }
            catch (IOException) { }                 // Leftovers in the work folder do no harm,
            catch (UnauthorizedAccessException) { } // and are cleared at the next start.
        }
    }
}
