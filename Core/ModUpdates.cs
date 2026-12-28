using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using ModTether.Core.Nexus;

namespace ModTether.Core
{
    public enum UpdateState
    {
        UpToDate,
        UpdateFound,
        /// <summary>The page has files, but it isn't clear which one replaces this mod's.</summary>
        Unsure,
        /// <summary>The page is hidden or was removed.</summary>
        NotOnNexus
    }

    /// <summary>What Nexus had for a mod when it was last checked. Kept with the mod's own record.</summary>
    public class UpdateCheck
    {
        public DateTime When { get; set; }
        public UpdateState State { get; set; }
        /// <summary>The new version and the name of its download, if there is one.</summary>
        public string Version { get; set; }
        public string FileName { get; set; }
        public DateTime? Uploaded { get; set; }
        /// <summary>More about it, for the user, or null.</summary>
        public string Note { get; set; }
        /// <summary>True once the mod's name, author and summary have been fetched, which takes a request of its own.</summary>
        public bool HasInfo { get; set; }
        public string NexusName { get; set; }
        /// <summary>The game's version at the time, as some files are only for one version.</summary>
        public string GameVersion { get; set; }
    }

    /// <summary>Compares an installed mod with the files on its Nexus page. It doesn't send anything itself.</summary>
    public static class ModUpdates
    {
        private static readonly Regex CopyNumber = new Regex(@"\s*\(\d+\)$"); // "Mod-12-1-0 (1)", from downloading it twice.

        /// <param name="gameVersion">Such as 1.10.163, or null if it isn't known.</param>
        public static UpdateCheck Compare(ModEntry mod, NexusModFiles page, string gameVersion)
        {
            var check = new UpdateCheck { When = DateTime.Now, HasInfo = mod.LastCheck?.HasInfo ?? false, NexusName = mod.LastCheck?.NexusName, GameVersion = gameVersion };
            if (page == null)
            {
                check.State = UpdateState.NotOnNexus;
                check.Note = "Its page on Nexus is hidden or was removed.";
                return check;
            }

            string name = ModNaming.Letters(NameInArchive(mod.ArchiveFile) ?? mod.Name);
            NexusFile own = FindOwn(mod, name, page);
            List<NexusFile> sameName = page.Files.Where(f => f.IsCurrent && f != own && IsNamed(f, name)).ToList();

            // The author's own word for what replaces it comes first. After that, a later file with the same name.
            var newer = new List<NexusFile>();
            NexusFile last = FollowReplacements(own, page);
            if (last != null)
                newer.Add(last);
            if (own != null)
                newer.AddRange(sameName.Where(f => f.Uploaded > own.Uploaded && ModNaming.CompareVersions(f.Version, own.Version ?? mod.Version) >= 0));
            else if (!string.IsNullOrEmpty(mod.Version))
                newer.AddRange(sameName.Where(f => ModNaming.CompareVersions(f.Version, mod.Version) > 0));

            List<NexusFile> fitting = newer.Where(f => FitsGame(f, gameVersion)).ToList();
            NexusFile best = fitting.Contains(last) ? last : fitting.OrderByDescending(f => f.Uploaded).FirstOrDefault();
            if (best != null)
            {
                check.State = UpdateState.UpdateFound;
                check.Version = string.IsNullOrWhiteSpace(best.Version) ? "a newer file" : best.Version.Trim();
                check.FileName = best.FileName;
                check.Uploaded = best.Uploaded;
            }
            else if (newer.Count > 0)
            {
                check.State = UpdateState.UpToDate;
                check.Note = "There is a newer file, but it is for another version of the game than yours.";
            }
            else if (own != null ? own.IsCurrent : sameName.Count > 0 && !string.IsNullOrEmpty(mod.Version))
                check.State = UpdateState.UpToDate;
            else
            {
                check.State = UpdateState.Unsure;
                check.Note = own != null ? "Its author has moved your version to the old files, without saying what replaces it. Have a look at its Nexus page."
                    : "The app can't tell which file on its Nexus page is yours. Have a look at the page.";
            }
            return check;
        }

        // ---------------------------------------------------------------- saving requests

        /// <summary>
        /// True if the last answer is good enough that only a change on Nexus can make it wrong. Then the list of recent updates
        /// may be all that is needed, and that takes one request for any number of mods.
        /// </summary>
        public static bool IsKnown(ModEntry mod, string gameVersion, DateTime now)
        {
            UpdateCheck last = mod.LastCheck;
            return last != null && last.HasInfo && last.State != UpdateState.NotOnNexus && last.When <= now && last.When > now.AddDays(-26)
                && (last.GameVersion == gameVersion || (last.GameVersion == null && last.Note == null));
        }

        /// <summary>The shortest list that goes back to the oldest of these checks.</summary>
        public static NexusPeriod PeriodFor(IEnumerable<ModEntry> known, DateTime now)
        {
            TimeSpan age = now - known.Min(m => m.LastCheck.When);
            return age < TimeSpan.FromHours(20) ? NexusPeriod.Day : age < TimeSpan.FromDays(6) ? NexusPeriod.Week : NexusPeriod.Month;
        }

        /// <summary>True if the list goes back far enough to say that the mod has had no new file since its last check.</summary>
        public static bool IsUnchanged(ModEntry mod, NexusUpdatedList list)
        {
            // Nexus can take a while to put a new file in the list, so an hour is allowed for that.
            DateTime checkedOn = mod.LastCheck.When.ToUniversalTime().AddHours(-1);
            return checkedOn >= list.Since && (!list.LatestFile.TryGetValue(mod.NexusId, out DateTime latest) || latest <= checkedOn);
        }

        /// <summary>The last answer still holds, as of when the list was made.</summary>
        public static void Confirm(ModEntry mod, NexusUpdatedList list)
        {
            DateTime when = list.Fetched.ToLocalTime();
            if (when > mod.LastCheck.When)
                mod.LastCheck.When = when;
        }

        /// <summary>After an update to the version that was found, there is no need to ask again. Null if it's another version.</summary>
        public static UpdateCheck AfterUpdate(ModEntry old, ModEntry update)
        {
            UpdateCheck last = old.LastCheck;
            if (last == null || last.State != UpdateState.UpdateFound || update.ArchiveFile == null || string.IsNullOrEmpty(last.FileName)
                || !Stem(update.ArchiveFile).Equals(Stem(last.FileName), StringComparison.OrdinalIgnoreCase))
                return null;
            return new UpdateCheck { When = last.When, State = UpdateState.UpToDate, HasInfo = last.HasInfo, NexusName = last.NexusName, GameVersion = last.GameVersion };
        }

        /// <summary>Fills in what the mod's own files didn't say. It never changes what is there already.</summary>
        public static void AddInfo(ModEntry mod, UpdateCheck check, NexusModInfo info)
        {
            check.HasInfo = true;
            if (info == null)
                return;
            check.NexusName = info.Name;
            if (string.IsNullOrWhiteSpace(mod.Author) && !string.IsNullOrWhiteSpace(info.Author))
                mod.Author = info.Author.Trim();
            if (string.IsNullOrWhiteSpace(mod.Description) && !string.IsNullOrWhiteSpace(info.Summary))
            {
                string text = Regex.Replace(info.Summary, @"<br\s*/?>\s*", "\n", RegexOptions.IgnoreCase);
                text = WebUtility.HtmlDecode(Regex.Replace(text, "<[^>]+>", ""));
                mod.Description = ReadmeReader.RemoveForumCodes(text).Trim().Replace("\r", "").Replace("\n", Environment.NewLine);
            }
        }

        private static NexusFile FindOwn(ModEntry mod, string name, NexusModFiles page)
        {
            if (mod.ArchiveFile != null)
            {
                string stem = Stem(mod.ArchiveFile);
                NexusFile exact = page.Files.FirstOrDefault(f => !string.IsNullOrEmpty(f.FileName) && Stem(f.FileName).Equals(stem, StringComparison.OrdinalIgnoreCase));
                if (exact != null)
                    return exact;
            }
            if (string.IsNullOrEmpty(mod.Version))
                return null;
            List<NexusFile> alike = page.Files.Where(f => IsNamed(f, name) && ModNaming.CompareVersions(f.Version, mod.Version) == 0).ToList();
            return alike.Count == 1 ? alike[0] : alike.OrderByDescending(f => f.IsCurrent).ThenByDescending(f => f.Uploaded).FirstOrDefault();
        }

        /// <summary>The end of the chain from an old file to the one that replaces it, or null if nothing current does.</summary>
        private static NexusFile FollowReplacements(NexusFile own, NexusModFiles page)
        {
            if (own == null)
                return null;
            var seen = new HashSet<long> { own.Id };
            NexusFile found = null;
            long at = own.Id;
            while (page.ReplacedBy.TryGetValue(at, out long next) && seen.Add(next))
            {
                at = next;
                found = page.Files.FirstOrDefault(f => f.Id == at && f.IsCurrent) ?? found;
            }
            return found;
        }

        private static bool IsNamed(NexusFile file, string letters)
        {
            return letters != "" && (ModNaming.Letters(file.Name) == letters || ModNaming.Letters(NameInArchive(file.FileName)) == letters);
        }

        private static bool FitsGame(NexusFile file, string gameVersion)
        {
            string target = ModNaming.TargetGameVersion(file.Name) ?? ModNaming.TargetGameVersion(NameInArchive(file.FileName));
            return gameVersion == null || target == null || target == gameVersion;
        }

        private static string NameInArchive(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return null;
            var parts = new ModEntry { ArchiveFile = Stem(fileName) + ".7z" };
            ModNaming.FillFromFileName(parts);
            return parts.Name;
        }

        private static string Stem(string fileName)
        {
            return CopyNumber.Replace(Path.GetFileNameWithoutExtension(fileName), "");
        }
    }
}
