using System.Reflection;
using log4net;

namespace Foreshow.Helper.Communication.NetworkShare
{
    public static class NetworkShareExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string ToUncPath(this string path, string remoteServer)
        {
            Logger.Info("ToUncPath: " + path );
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