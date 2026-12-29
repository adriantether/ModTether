using System;
using System.Collections.Generic;

namespace ModTether.Core.Looks
{
    /// <summary>Stands between this and the rest of the app, so that any error in there comes out as a LooksException with a message for the user.</summary>
    internal class LooksGuard : ILooks
    {
        private readonly ILooks _looks;

        public LooksGuard(ILooks looks)
        {
            _looks = looks;
        }

        public ItemLook Find(IEnumerable<LookModel> models)
        {
            return Run(() => _looks.Find(models));
        }

        public LookPicture Show(LookPart part, LookColours colours, int size)
        {
            return Run(() => _looks.Show(part, colours, size));
        }

        public List<string> ListScenes(ItemLook look)
        {
            return Run(() => _looks.ListScenes(look));
        }

        public LookScene OpenScene(ItemLook look, int number)
        {
            return Run(() => _looks.OpenScene(look, number));
        }

        public void Refresh()
        {
            _looks.Refresh();
        }

        public LookPiece FindPatch(LookPiece piece)
        {
            return Run(() => _looks.FindPatch(piece));
        }

        public LookDrawing Draw(LookScene scene, LookColours colours, LookAngle angle, int width, int height, LookPiece? lit)
        {
            return Run(() => _looks.Draw(scene, colours, angle, width, height, lit));
        }

        public Dictionary<string, LookMaterial> Make(ItemLook look, LookColours colours, string name)
        {
            return Run(() => _looks.Make(look, colours, name));
        }

        public void Delete(string name)
        {
            Run(() =>
            {
                _looks.Delete(name);
                return true;
            });
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is LooksException))
            {
                throw new LooksException(ex.Message, ex);
            }
        }
    }
}
