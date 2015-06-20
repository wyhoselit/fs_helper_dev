#region

using System.Reflection;
using log4net;

#endregion

namespace Foreshow.Helper.Communication.NetworkShare
{
    public static class NetworkShareExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Path to unc path for given remote SErver.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="remoteServer">The remote server.</param>
        /// <returns></returns>
        public static string ToUncPath(this string path, string remoteServer)
        {
            Logger.Info("ToUncPath: " + path);
            if (path.Match(@"(.*):(.*)"))
            {
                return path.RegReplace(@"(.*):(.*)",
                    @"\\" + remoteServer + @"\" + "$1" + @"@$2")
                    .Replace("@", "$");
            }
            return @"\\" + remoteServer + @"\" + path;
        }
    }
}