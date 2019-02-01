using System;
using Foreshow.Helper;
using FsHelper.Netiq.Model;

namespace FsHelper.Netiq.Repository.Helpers
{
    #region

    using System.Reflection;

    using log4net;

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this Lazy<NetiqConfiguration> configLazy )
        {
            return "{0}-{1}-{2}".FormatString(
                       configLazy.Value.NetiqDb.DataSource,
                       configLazy.Value.NetiqDb.Database,
                       configLazy.Value.NetiqDb.UserName);
        }

    }
}