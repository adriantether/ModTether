using System.Collections.Generic;

namespace ModTether.Core.SavedGames
{
    /// <summary>
    /// Everything the app can ask about the game's saves. The forms only know this interface and the plain data it hands out, and get it from
    /// SavedGamesFactory. Whatever goes wrong comes out as a SavedGamesException.
    /// </summary>
    public interface ISavedGames
    {
        /// <summary>The folders that have saves in them, with the one the game uses first.</summary>
        List<SaveFolder> FindFolders();

        /// <summary>The saves in a folder, the newest first. One that can't be read is there too, with the reason.</summary>
        List<SavedGame> Load(SaveFolder folder);

        /// <summary>The picture the game took when it saved.</summary>
        SavePicture ReadPicture(SavedGame save);

        /// <summary>Puts a save in the Recycle Bin, with the file that F4SE keeps beside it.</summary>
        void Delete(SavedGame save);

        /// <summary>
        /// Copies saves from another folder to the one the game uses, with the files that F4SE keeps beside them. The ones they're copied from stay
        /// where they are, and one that is in the game already is never replaced. Returns how many were copied.
        /// </summary>
        int CopyToGame(List<SavedGame> saves);
    }
}
