using ModTether.Core.ItemLooks;

namespace ModTether.Core.ArmourLooks
{
    /// <summary>The one place that decides how armour and clothing get their looks. To do that another way, return your own IItemLooks here.</summary>
    internal static class ArmourLooksFactory
    {
        public static IItemLooks Create()
        {
            return new ArmourLooksEngine();
        }
    }
}
