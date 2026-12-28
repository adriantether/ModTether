using System;
using System.Collections.Generic;

namespace ModTether.Core.Screenshots
{
    /// <summary>Stands between the pictures and the rest of the app, so that any error in there comes out as a ScreenshotsException with a message for the user.</summary>
    internal class ScreenshotsGuard : IScreenshots
    {
        private readonly IScreenshots _screenshots;

        public ScreenshotsGuard(IScreenshots screenshots)
        {
            _screenshots = screenshots;
        }

        public List<Screenshot> Load()
        {
            return Run(_screenshots.Load);
        }

        public void Delete(Screenshot screenshot)
        {
            Run(() =>
            {
                _screenshots.Delete(screenshot);
                return true;
            });
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is ScreenshotsException))
            {
                throw new ScreenshotsException(ex.Message, ex);
            }
        }
    }
}
