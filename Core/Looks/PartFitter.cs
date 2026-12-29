using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Puts together something that comes in several models, such as a gun. Each model names the places where others fit, such as P-Barrel, and the place
    /// that it goes in itself, such as C-Barrel. A barrel can have places of its own, for what goes on the end of it.
    /// </summary>
    internal static class PartFitter
    {
        /// <param name="files">The names of the models. The first is the one that the others fit onto.</param>
        /// <param name="places">Every place where something fits, by name.</param>
        /// <returns>For each model, where it goes.</returns>
        public static List<Pose> Fit(List<string> files, List<ModelReader> models, out Dictionary<string, Pose> places)
        {
            var poses = new Pose[models.Count];
            var found = places = new Dictionary<string, Pose>(StringComparer.OrdinalIgnoreCase);
            void Put(int number, Pose pose)
            {
                poses[number] = pose;
                foreach (KeyValuePair<string, Pose> place in models[number].ReadPlaces(pose).Where(p => !found.ContainsKey(p.Key)))
                    found[place.Key] = place.Value;
            }
            Put(0, new Pose());
            List<string[]> fits = models.Select(m => m.ReadFits().Select(PlaceFor).ToArray()).ToList();
            for (int next = 1; next > 0;)
            {
                next = Math.Max(0, Enumerable.Range(0, poses.Length).ToList().FindIndex(i => poses[i] == null && fits[i].Any(found.ContainsKey)));
                if (next > 0)
                    Put(next, places[fits[next].First(places.ContainsKey)]);
            }
            for (int i = 0; i < poses.Length; i++)
            {
                if (poses[i] != null)
                    continue;
                // A few don't say where they go. Their file's name does, such as ScopeIronSights.
                string name = Path.GetFileNameWithoutExtension(files[i]);
                string place = places.Keys.Where(p => p.Length > 4 && name.IndexOf(p.Substring(2), StringComparison.OrdinalIgnoreCase) >= 0).OrderByDescending(p => p.Length).FirstOrDefault();
                Put(i, place == null ? new Pose() : places[place]);
            }
            return poses.ToList();
        }

        private static string PlaceFor(string fit)
        {
            return fit.StartsWith("C-", StringComparison.OrdinalIgnoreCase) ? "P" + fit.Substring(1) : fit;
        }
    }
}
