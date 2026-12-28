using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // Installing and uninstalling modpacks for Rigs, when the game is switched from one to another.
    public partial class MainForm : IRigHost
    {
        string IRigHost.ActiveRig
        {
            get { return _settings.Rig; }
            set
            {
                if (_settings.Rig == value)
                    return;
                _settings.Rig = value;
                SaveSettings();
            }
        }

        List<Modpack> IRigHost.Packs
        {
            get { return _engine == null ? new List<Modpack>() : SortedPacks().ToList(); }
        }

        void IRigHost.CountMods(Modpack pack, out int installed, out int all)
        {
            List<ModEntry> mods = _engine.ModsIn(pack);
            installed = mods.Count(m => m.IsInstalled());
            all = mods.Count;
        }

        PackChange IRigHost.PlanChange(Modpack leave, Modpack join)
        {
            return PackChange.Plan(_engine, leave, join, HasArchive);
        }

        DialogResult IRigHost.AskAboutMods(string question, string answers, PackChange change, MessageBoxButtons buttons)
        {
            if (change.ToInstall.Count > 0 && !IsReady())
            {
                ShowInfo(SetupMessage());
                return DialogResult.Cancel;
            }
            List<string> noArchive = change.ToRemove.Where(m => !HasArchive(m)).Select(m => m.Name).ToList();
            List<string> otherPacks = _engine.Packs.Where(p => p != change.Leave && p != change.Join && change.ToRemove.Any(p.Contains)).Select(p => p.Name).ToList();
            string text = question
                + Section("These will be uninstalled:", change.ToRemove.Select(m => m.Name + "  " + m.Version))
                + Section("These will be installed, in this order:", change.ToInstall.Select(s => s.Mod.Name + "  " + s.Mod.Version
                    + (s.Replaces == null ? "" : "  (replaces " + s.Replaces.Version + ")")))
                + Section("These can't be installed:", change.Skipped)
                + Section("These will still be missing something, and the game may crash when it starts:", change.Missing)
                + Section("These other mods need some of those being uninstalled, and will stop working:", change.Broken)
                + Section("These other modpacks use some of those being uninstalled:", otherPacks)
                + Section("These have no archive in your mod folder to install them from again, so their files will be kept in "
                    + ModEngine.WorkFolderName + "\\Removed in the game folder:", noArchive)
                + (change.ToRemove.Count > 0 ? Line + Line + "Saved games made with the mods being uninstalled may have problems without them." : "")
                + (answers == "" ? "" : Line + Line + answers);
            bool risky = change.ToRemove.Count > 0 || change.Missing.Count > 0;
            return ThemedMessage.Show(this, text, "Rigs", buttons, risky ? MessageBoxIcon.Warning : MessageBoxIcon.Question);
        }

        async Task<string> IRigHost.ChangeModsAsync(PackChange change)
        {
            var problems = new List<string>();
            int removed = 0, installed = 0;
            await RunAsync("Changing mods...", async () =>
            {
                int all = change.ToRemove.Count + change.ToInstall.Count, at = 0;
                foreach (ModEntry mod in change.ToRemove)
                {
                    lblStatus.Text = "Uninstalling " + ++at + " of " + all + ": " + mod.Name + "...";
                    progressMain.Style = ProgressBarStyle.Marquee;
                    try
                    {
                        bool keepCopies = !HasArchive(mod);
                        await Task.Run(() => _engine.Uninstall(mod, keepCopies));
                        removed++;
                    }
                    catch (Exception ex)
                    {
                        problems.Add(mod.Name + ": " + ex.Message);
                    }
                }
                foreach (PackChangeStep step in change.ToInstall)
                {
                    lblStatus.Text = "Installing " + ++at + " of " + all + ": " + step.Mod.Name + "...";
                    try
                    {
                        if (await InstallOneAsync(step.Mod, step.Replaces, change.After))
                            installed++;
                        else
                            problems.Add(step.Mod.Name + ": you chose not to go ahead");
                    }
                    catch (Exception ex)
                    {
                        problems.Add(step.Mod.Name + ": " + ex.Message);
                    }
                }
                return "Mods changed: " + removed + " uninstalled, " + installed + " installed.";
            });

            var done = new List<string>();
            if (change.ToRemove.Count > 0)
                done.Add("Uninstalled " + Count(removed, "mod")
                    + (change.Leave != null && change.ToRemove.All(change.Leave.Contains) ? " from " + change.Leave.Name : "") + ".");
            if (change.ToInstall.Count > 0)
                done.Add("Installed " + Count(installed, "mod") + " from " + change.Join.Name + ".");
            return string.Join(Line, done) + Section("These didn't work:", problems)
                + Section("These couldn't be installed:", change.Skipped);
        }

        /// <summary>Tells Rigs about mods and packs that were changed from the list on the left while it's open.</summary>
        private void NotifyRigs()
        {
            if (_rigs == null || !menuRigs.Checked || _busy)
                return;
            var host = (IRigHost)this;
            _rigs.NoticeMods(string.Join("|", host.Packs.Select(p =>
            {
                host.CountMods(p, out int installed, out int all);
                return p.Id + " " + p.Name + " " + p.Version + " " + installed + "/" + all;
            })));
        }
    }
}
