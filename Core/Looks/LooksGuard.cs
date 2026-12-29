using System;
using System.Collections.Generic;
using System.Drawing;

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

        public LookPicture Show(LookPart part, Color? colour, int size)
        {
            return Run(() => _looks.Show(part, colour, size));
        }

        public Dictionary<string, LookMaterial> Make(ItemLook look, Color colour, string name)
        {
            return Run(() => _looks.Make(look, colour, name));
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
