using ModTether.Core.ItemLooks;

namespace ModTether.Core.WeaponLooks
{
    /// <summary>The one place that decides how weapons get their looks. To do that another way, return your own IItemLooks here.</summary>
    internal static class WeaponLooksFactory
    {
        public static IItemLooks Create()
        {
            return new WeaponLooksEngine();
        }
    }
}
