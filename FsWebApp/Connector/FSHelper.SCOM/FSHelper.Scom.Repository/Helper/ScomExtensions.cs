using System.Reflection;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using log4net;

namespace FSHelper.Scom.Repository.Helper
{
    public static class ScomExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this ScomConfiguration config)
        {
            return "{0}-{1}{2}".FormatString(
                config.ScomDb.DataSource,
                config.ScomDb.Database,
                config.ScomDb.IntegratedSecuity ? "Integrated" : config.ScomDb.UserName);
        }
    }
}