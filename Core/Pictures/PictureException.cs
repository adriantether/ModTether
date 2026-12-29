using System;

namespace ModTether.Core.Pictures
{
    /// <summary>A picture can't be shown. The message is for the user.</summary>
    public class PictureException : Exception
    {
        public PictureException(string message) : base(message) { }

        public PictureException(string message, Exception inner) : base(message, inner) { }
    }
}
