using System;
using System.Collections.Generic;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.Creatures
{
    /// <summary>Stands between this and the rest of the app, so that any error in there comes out as a CreaturesException with a message for the user.</summary>
    internal class CreaturesGuard : ICreatures
    {
        private readonly ICreatures _creatures;

        public CreaturesGuard(ICreatures creatures)
        {
            _creatures = creatures;
        }

        public List<string> Unread
        {
            get { return Run(() => _creatures.Unread); }
        }

        public string PluginName
        {
            get { return Run(() => _creatures.PluginName); }
        }

        public List<Creature> Load()
        {
            return Run(() => _creatures.Load());
        }

        public string Check(CreatureValues values)
        {
            return Run(() => _creatures.Check(values));
        }

        public Creature MakeOwn(Creature original, CreatureValues values)
        {
            return Run(() => _creatures.MakeOwn(original, values));
        }

        public List<ItemModel> FindModels(Creature creature)
        {
            return Run(() => _creatures.FindModels(creature));
        }

        public string LookName(Creature creature)
        {
            return Run(() => _creatures.LookName(creature));
        }

        public string WhyNotHere(Creature creature)
        {
            return Run(() => _creatures.WhyNotHere(creature));
        }

        public void Save(Creature creature, CreatureValues values)
        {
            Run(() =>
            {
                _creatures.Save(creature, values);
                return true;
            });
        }

        public void Undo(Creature creature)
        {
            Run(() =>
            {
                _creatures.Undo(creature);
                return true;
            });
        }

        public void SetMaterials(Creature creature, Dictionary<string, ItemMaterial> materials)
        {
            Run(() =>
            {
                _creatures.SetMaterials(creature, materials);
                return true;
            });
        }

        public void TakeOffMaterials(Creature creature)
        {
            Run(() =>
            {
                _creatures.TakeOffMaterials(creature);
                return true;
            });
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is CreaturesException))
            {
                throw new CreaturesException(ex.Message, ex);
            }
        }
    }
}
