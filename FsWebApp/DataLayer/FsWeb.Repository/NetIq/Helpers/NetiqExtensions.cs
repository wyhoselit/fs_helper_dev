using System.Reflection;
using Foreshow.Helper;
using FsWeb.Models;
using log4net;

namespace FsWeb.Repository.Netiq.Helpers
{
    #region

    

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string ConfigId(this NetiqConnectorConfiguration config)
        {
            return "{0}{1}{2}".FormatString(
                config.NetiqDbDataSource,
                config.NetiqDbDatabase,
                config.NetiqDbIntegratedSerurity ? "Integrated" : config.NetiqDbUsername);
        }
    }
}