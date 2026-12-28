using System;
using System.Diagnostics;
using Microsoft.VisualBasic.FileIO;

namespace ModTether.Core.Workshop
{
    /// <summary>The one place that decides which Workshop is used. To use another, return your own IWorkshop here.</summary>
    public static class WorkshopFactory
    {
        /// <param name="gameFolder">Null if the game hasn't been found. The tools kept in its folder are then missing.</param>
        public static IWorkshop Create(string gameFolder)
        {
            // With all its dialogs, Windows asks first if something is too big for the Recycle Bin.
            return Create(WorkshopPlaces.OnThisPc(gameFolder), start => Process.Start(start)?.Dispose(),
                folder => FileSystem.DeleteDirectory(folder, UIOption.AllDialogs, RecycleOption.SendToRecycleBin, UICancelOption.DoNothing));
        }

        /// <summary>For tests, with folders and a bin of their own.</summary>
        internal static IWorkshop Create(WorkshopPlaces places, Action<ProcessStartInfo> start, Action<string> recycle)
        {
            return new WorkshopGuard(new WorkshopEngine(places, start, recycle));
        }
    }
}
