using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Packs a project into one file that mod managers can install, with a readme beside the Data folder. A Readme.txt in the project's own
    /// folder is used if there is one. If not, one is written from the project's details.
    /// </summary>
    internal static class Packer
    {
        private const string Readme = "Readme.txt";

        // Left behind by Windows and by other programs, or only of use to whoever makes the mod.
        private static readonly string[] JunkNames = { "thumbs.db", "desktop.ini", ".ds_store" };
        private static readonly string[] JunkEndings = { ".bak", ".tmp", ".unfinished", ".pdn", ".xcf", ".psd", ".blend", ".blend1" };

        public static PackPlan Plan(ModProject project)
        {
            Dictionary<string, string> all = TestBench.FilesOf(project);
            List<string> files = all.Keys.Where(f => !IsJunk(f)).ToList();
            if (files.Count == 0)
                throw new WorkshopException("There's nothing to pack in this project's Mod files folder yet.");
            var plan = new PackPlan
            {
                Files = files,
                LeftOut = all.Keys.Where(IsJunk).ToList(),
                Size = files.Sum(f => new FileInfo(all[f]).Length),
                IsBeingTested = TestBench.HasRecord(project),
                Name = project.Details.Name
            };
            return plan;
        }

        private static bool IsJunk(string path)
        {
            return JunkNames.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase) || JunkEndings.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Returns where the finished file is. One with the same name is replaced, but only once the new one is whole.</summary>
        public static string Pack(ModProject project, IModPacker packer, string folder, IProgress<int> progress)
        {
            PackPlan plan = Plan(project);
            string target = Path.Combine(folder, plan.FileFor(project.Details.Version));
            string unfinished = target + ".unfinished";
            string temp = Path.Combine(Path.GetTempPath(), "ModTether-" + Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                File.Delete(unfinished); // From a time that it was stopped.
                if (!plan.Files.Contains(Readme, StringComparer.OrdinalIgnoreCase))
                {
                    Directory.CreateDirectory(temp);
                    string own = Path.Combine(project.GetFolder(), Readme);
                    if (File.Exists(own))
                        File.Copy(own, Path.Combine(temp, Readme));
                    else
                        File.WriteAllText(Path.Combine(temp, Readme), Write(project, plan), Encoding.UTF8);
                    packer.Add(unfinished, temp, new[] { Readme }, null);
                }
                packer.Add(unfinished, project.GetModFolder(), plan.Files, p => progress?.Report(p));
                File.Delete(target);
                File.Move(unfinished, target);
                return target;
            }
            finally
            {
                CleanUp(unfinished, temp);
            }
        }

        private static void CleanUp(string unfinished, string temp)
        {
            try
            {
                File.Delete(unfinished);
                if (Directory.Exists(temp))
                    Directory.Delete(temp, true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Leftovers do no harm, and shouldn't hide what went wrong.
            }
        }

        private static string Write(ModProject project, PackPlan plan)
        {
            ProjectDetails details = project.Details;
            var lines = new List<string> { details.Name, new string('=', details.Name.Length), "" };
            lines.Add("Version: " + details.Version);
            if (!string.IsNullOrWhiteSpace(details.Author))
                lines.Add("Author: " + details.Author);
            if (!string.IsNullOrWhiteSpace(details.Description))
                lines.AddRange(new[] { "", details.Description.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) });
            ProjectOrigin origin = project.Origin;
            if (origin != null)
            {
                lines.AddRange(new[] { "", "Based on " + origin.Name + (string.IsNullOrEmpty(origin.Version) ? "" : " " + origin.Version) + (string.IsNullOrEmpty(origin.Author) ? "" : ", by " + origin.Author) + "." });
                if (!string.IsNullOrEmpty(origin.Page))
                    lines.Add(origin.Page);
            }
            lines.AddRange(new[] { "", "Installing", "----------", "Install it with a mod manager.",
                "To do it by hand, copy what's in this archive, apart from this readme, to your Fallout 4 folder." });
            if (plan.Files.Any(IsLooseAsset))
            {
                lines.AddRange(new[] { "", "Fallout 4 only uses this mod's files if loose files are turned on. If you haven't done that yet, add these lines to",
                    "Documents\\My Games\\Fallout4\\Fallout4Custom.ini:", "", "[Archive]", "bInvalidateOlderFiles=1", "sResourceDataDirsFinal=" });
            }
            lines.AddRange(new[] { "", "Removing", "--------", "Uninstall it with your mod manager. If you installed it by hand, delete the files you copied.", "" });
            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>A texture, model or so on that isn't in a .ba2 archive.</summary>
        private static bool IsLooseAsset(string path)
        {
            return new[] { "Texture", "Model", "Material", "Animation", "Sound", "Voice", "Script", "Menu" }.Contains(FileKinds.Of(path).Name);
        }
    }
}
