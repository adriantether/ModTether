namespace ModTether.Forms
{
    /// <summary>What the load order page needs from the main window.</summary>
    internal interface ILoadOrderHost
    {
        /// <summary>The name of the installed mod that a plugin came with, or "".</summary>
        string ModWith(string plugin);

        /// <summary>The category of that mod, or "".</summary>
        string CategoryOf(string plugin);

        /// <summary>The order was changed or looked at, so what the main window says about it may be different now.</summary>
        void OrderChanged();
    }
}
