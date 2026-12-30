using System;
using System.Collections.Generic;

namespace ModTether.Core.EasyEdits
{
    /// <summary>Stands between this and the rest of the app, so that any error in there comes out as an EasyEditsException with a message for the user.</summary>
    internal class EasyEditsGuard : IEasyEdits
    {
        private readonly IEasyEdits _edits;

        public EasyEditsGuard(IEasyEdits edits)
        {
            _edits = edits;
        }

        public List<string> Unread
        {
            get { return Run(() => _edits.Unread); }
        }

        public string PluginName
        {
            get { return Run(() => _edits.PluginName); }
        }

        public string AddOn
        {
            get { return Run(() => _edits.AddOn); }
        }

        public string WhyNotHere(EasyItem item)
        {
            return Run(() => _edits.WhyNotHere(item));
        }

        public int? PlacesFor(EasyItem item)
        {
            return Run(() => _edits.PlacesFor(item));
        }

        public string RecipeCost(EasyItem item)
        {
            return Run(() => _edits.RecipeCost(item));
        }

        public List<ItemModel> FindModels(EasyItem item)
        {
            return Run(() => _edits.FindModels(item));
        }

        public void SetMaterials(EasyItem own, Dictionary<string, ItemMaterial> materials)
        {
            Run(() =>
            {
                _edits.SetMaterials(own, materials);
                return true;
            });
        }

        public EasyItem MakeOwn(EasyItem original, ItemValues values)
        {
            return Run(() => _edits.MakeOwn(original, values));
        }

        public List<EasyItem> Load()
        {
            return Run(_edits.Load);
        }

        public string Check(ItemValues values)
        {
            return Run(() => _edits.Check(values));
        }

        public void Save(EasyItem item, ItemValues values)
        {
            Run(() =>
            {
                _edits.Save(item, values);
                return true;
            });
        }

        public void Undo(EasyItem item)
        {
            Run(() =>
            {
                _edits.Undo(item);
                return true;
            });
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is EasyEditsException))
            {
                throw new EasyEditsException(ex.Message, ex);
            }
        }
    }
}
