// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardExtentions.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard extentions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Model;
using FsDashboard.Model;
using log4net;
using Foreshow.Helper.Model.DB;

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    

    #endregion

    /// <summary>
    ///     The fs dashboard extentions.
    /// </summary>
    public static class FsDashboardExtentions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this DBSetting config)
        {
            return "{0}.{1}.{2}".FormatString(
                config.DataSource,
                config.Database,
                config.IntegratedSecuity ? "Integrated" : config.UserName);
        }

        public static DashboardConfiguration ToDashboardConfiguration(this IWebAppRepository webAppRepo)
        {
            var config = new DashboardConfiguration();
            return config.ToDashboardConfiguration(webAppRepo);
        }
        /// <summary>
        ///     The _cache data.
        /// </summary>
        //private static ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        public static DashboardConfiguration ToDashboardConfiguration(this DashboardConfiguration config,
            IWebAppRepository webAppRepo)
        {
            var dbConfig = webAppRepo.GetFsDashboardConfig();
            if (dbConfig.Any())
            {
                config.CacheRepoTime = dbConfig.ContainsKey("RepoCacheMinute")
                    ? TimeSpan.FromMinutes(dbConfig["RepoCacheMinute"].ToInteger())
                    : TimeSpan.FromMinutes(60);
                config.CacheFolder = dbConfig.ContainsKey("CachePath")
                    ? dbConfig["CachePath"]
                    : Path.Combine(Directory.GetCurrentDirectory(), ".Cache");
                config.CacheFileName = dbConfig.ContainsKey("CacheFileName")
                    ? dbConfig["CacheFileName"]
                    : "FsDashboard";
                config.AutoUpdateCache = (dbConfig.ContainsKey("AutoUpdateCache")
                                          && dbConfig["AutoUpdateCache"].Convert<bool>());
                config.UseSqLiteCache = (dbConfig.ContainsKey("UseSqLiteCache")
                                          && dbConfig["UseSqLiteCache"].Convert<bool>());

                if (dbConfig.ContainsKey("AutoUpdateRateSec"))
                {
                    long updateRate;
                    dbConfig["AutoUpdateRateSec"].TryParseOrDefault(out updateRate);
                    if (updateRate > 1)
                    {
                        config.AutoUpdateRate = TimeSpan.FromSeconds(updateRate);
                    }
                }
            }
            return config;
            
        }

        /// <summary>
        ///     The get alert state color.
        /// </summary>
        /// <param name="state">
        ///     The state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetAlertStateColor(this AlertState state, DashboardConfiguration config)
        {
            if (state.IsNull())
            {
                return string.Empty;
            }

            switch (state)
            {
                case AlertState.Critical:
                //return config.AlertStateColor.CriticalColor.HtmlColor();
                case AlertState.OnLine:
                //return config.AlertStateColor.OnLineColor.HtmlColor();
                case AlertState.Information:
                //return config.AlertStateColor.InformationColor.HtmlColor();
                case AlertState.OffLine:
                //return config.AlertStateColor.OffLineColor.HtmlColor();
                case AlertState.Unknown:
                default:
                    return string.Empty;
                //return config.AlertStateColor.Unknown.HtmlColor();
            }
        }
    }
}