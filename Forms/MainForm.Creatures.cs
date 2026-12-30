using System.IO;
using ModTether.Core.Creatures;
using ModTether.Core.LoadOrder;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    // The only part of the main window that touches creatures: telling them which plugins the game loads, and in what order.
    public partial class MainForm
    {
        ICreatures IWorkshopHost.Creatures(ModProject project)
        {
            if (_engine == null)
            {
                ShowInfo("Fallout 4 hasn't been found yet. Choose its folder in the Settings menu.");
                return null;
            }
            try
            {
                return CreaturesFactory.Create(new GameSource(_engine.GameFolder, PluginsForEditing()), Path.Combine(project.GetModFolder(), "Data"), project.Details.Name, project.Details.Author);
            }
            catch (LoadOrderException ex)
            {
                ShowError("The game's list of plugins could not be read.", ex);
                return null;
            }
        }
    }
}
