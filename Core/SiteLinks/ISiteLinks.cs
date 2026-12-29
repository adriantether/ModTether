using System;

namespace ModTether.Core.SiteLinks
{
    /// <summary>
    /// The links behind the Mod Manager Download buttons on the Nexus site. A browser hands those to one program on the PC, and this lets the user make that
    /// ModTether, and gives it back to the program that had them before. It only passes the links on, and knows nothing about downloading.
    /// The forms only know this interface, and get it from SiteLinksFactory. Whatever goes wrong comes out as a SiteLinksException.
    /// </summary>
    public interface ISiteLinks : IDisposable
    {
        /// <summary>Which program gets the links at the moment. Never throws.</summary>
        LinkOwner Owner { get; }

        /// <summary>The name of that program, for the user. Null if there is none.</summary>
        string OwnerName { get; }

        /// <summary>From now on they come here. Only do this when the user asks for it.</summary>
        void TurnOn();

        /// <summary>Gives them back to the program that had them before, if there was one.</summary>
        void TurnOff();

        /// <summary>Has Windows open a link that's only for this, in the way that a browser does. If all is well, Tested comes a moment later.</summary>
        void Test();

        event EventHandler Tested;

        /// <summary>A link has come in, on the thread that called Listen.</summary>
        event EventHandler<SiteLinkEventArgs> Arrived;

        /// <summary>Starts waiting for links. When a button is pressed, Windows starts the app once more, and that one hands its link to this one. Never throws.</summary>
        void Listen();
    }
}
