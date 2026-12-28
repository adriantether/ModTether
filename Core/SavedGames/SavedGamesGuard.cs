using System;
using System.Collections.Generic;

namespace ModTether.Core.SavedGames
{
    /// <summary>Stands between the saves and the rest of the app, so that any error in there comes out as a SavedGamesException with a message for the user.</summary>
    internal class SavedGamesGuard : ISavedGames
    {
        private readonly ISavedGames _saves;

        public SavedGamesGuard(ISavedGames saves)
        {
            _saves = saves;
        }

        public List<SaveFolder> FindFolders()
        {
            return Run(_saves.FindFolders);
        }

        public List<SavedGame> Load(SaveFolder folder)
        {
            return Run(() => _saves.Load(folder));
        }

        public SavePicture ReadPicture(SavedGame save)
        {
            return Run(() => _saves.ReadPicture(save));
        }

        public void Delete(SavedGame save)
        {
            Run(() =>
            {
                _saves.Delete(save);
                return true;
            });
        }

        public int CopyToGame(List<SavedGame> saves)
        {
            return Run(() => _saves.CopyToGame(saves));
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is SavedGamesException))
            {
                throw new SavedGamesException(ex.Message, ex);
            }
        }
    }
}
