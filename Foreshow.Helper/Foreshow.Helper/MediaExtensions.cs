#region

using System;
using System.IO;
using System.Media;
using System.Reflection;
using log4net;

#endregion

namespace Foreshow.Helper
{
    public static class MediaExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void Play(this string path, int repeat = 1)
        {
            if (!File.Exists(path)) return;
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