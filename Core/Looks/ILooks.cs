using System.Collections.Generic;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Gives a copy of an item a colour of its own. It finds the textures that the item's models use, makes recoloured copies of those, and says
    /// which materials to use in place of the game's. The forms only know this interface and the plain data it hands out, and get it from
    /// LooksFactory. It knows nothing about plugins. Whatever goes wrong comes out as a LooksException.
    /// </summary>
    public interface ILooks
    {
        /// <summary>What an item looks like now, in parts that can each have a colour.</summary>
        ItemLook Find(IEnumerable<LookModel> models);

        /// <summary>A small picture of a part's texture.</summary>
        /// <param name="colours">The colours to show it in, or null for as it is.</param>
        /// <param name="size">The most it can be, in each direction.</param>
        LookPicture Show(LookPart part, LookColours colours, int size);

        /// <summary>The item's models that can be shown in 3D, by name. Empty if there are none.</summary>
        List<string> ListScenes(ItemLook look);

        /// <summary>Gets one of those ready, with all the pieces that can have a colour of their own.</summary>
        LookScene OpenScene(ItemLook look, int number);

        /// <summary>Only the patch of the same colour around the place that was clicked, such as a pocket that's painted on. It may be all of the piece.</summary>
        LookPiece FindPatch(LookPiece piece);

        /// <summary>Call this if the game's textures may have changed. What's drawn next has the new ones.</summary>
        void Refresh();

        /// <summary>Draws it, with the colours of the pieces.</summary>
        /// <param name="colours">Null for the original, without any of the pieces that were painted.</param>
        /// <param name="lit">The piece to show a little lighter, or null.</param>
        LookDrawing Draw(LookScene scene, LookColours colours, LookAngle angle, int width, int height, LookPiece? lit);

        /// <summary>Makes the recoloured textures, and materials that use them, for each part that these colours change.</summary>
        /// <param name="name">A name of its own for this look, for its folders.</param>
        /// <returns>Every material that is different for this item, by the name that its models have for it.</returns>
        Dictionary<string, LookMaterial> Make(ItemLook look, LookColours colours, string name);

        /// <summary>Takes away everything that Make made under this name. It's fine if there's nothing.</summary>
        void Delete(string name);
    }

    /// <summary>What the app lends to this: the game's files.</summary>
    public interface ILookSource
    {
        /// <summary>A file as the game uses it now, or null if there isn't one.</summary>
        /// <param name="name">Its place in the Data folder, with forward slashes. Capitals don't matter.</param>
        byte[] Read(string name);
    }
}
