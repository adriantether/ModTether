namespace ModTether.Forms
{
    /// <summary>What the Trading Post page needs from the main window.</summary>
    internal interface ITradingPostHost
    {
        /// <summary>Installed, Downloaded, or empty for a mod that isn't on this PC.</summary>
        string WhereIs(int nexusId);

        /// <summary>How many requests were used, and how many are left if that's known. In words.</summary>
        string DescribeUse();

        /// <summary>Call this after asking Nexus something, so that the numbers in the main window are right.</summary>
        void ShowUse();

        /// <summary>Opens a web page.</summary>
        void OpenPage(string address);
    }
}
