// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MediaExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The media extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.IO;
    using System.Media;
    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     The media extensions.
    /// </summary>
    public static class MediaExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The play.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="repeat">
        /// The repeat.
        /// </param>
        public static void Play(this string path, int repeat = 1)
        {
            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                var sound = new SoundPlayer(path);
                for (var i = 0; i < repeat; i++)
                {
                    sound.Play();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Playsound Error: " + exp.Message, exp);
            }
        }
    }
}