using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>The folders the Workshop works with.</summary>
    internal class WorkshopPlaces
    {
        /// <summary>Null if the game hasn't been found.</summary>
        public string GameFolder;
        public List<string> ProgramFolders = new List<string>();
        public string Roaming;
        public string Local;
        /// <summary>Where projects go unless the user chooses somewhere else.</summary>
        public string DefaultProjects;
        /// <summary>For its own settings.</summary>
        public string OwnFolder;

        public static WorkshopPlaces OnThisPc(string gameFolder)
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return new WorkshopPlaces
            {
                GameFolder = gameFolder,
                ProgramFolders = new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) }
                    .Where(f => !string.IsNullOrEmpty(f)).Distinct().ToList(),
                Roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Local = local,
                DefaultProjects = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Fallout 4 Projects"),
                OwnFolder = Path.Combine(local, "ModTether", "Workshop")
            };
        }
    }
}
