using System;
using System.Diagnostics;

namespace ModTether.Core.Workshop
{
    /// <summary>The one place that decides which Workshop is used. To use another, return your own IWorkshop here.</summary>
    public static class WorkshopFactory
    {
        /// <param name="gameFolder">Null if the game hasn't been found. The tools kept in its folder are then missing.</param>
        public static IWorkshop Create(string gameFolder)
        {
            return Create(WorkshopPlaces.OnThisPc(gameFolder), start => Process.Start(start)?.Dispose());
        }

        /// <summary>For tests, with folders of their own.</summary>
        internal static IWorkshop Create(WorkshopPlaces places, Action<ProcessStartInfo> start)
        {
            return new WorkshopGuard(new WorkshopEngine(places, start));
        }
    }
}
