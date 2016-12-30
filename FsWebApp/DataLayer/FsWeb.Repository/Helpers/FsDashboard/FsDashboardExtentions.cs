// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardExtentions.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard extentions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.IO;
using FsDashboard.Model;

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Reflection;

    using ExpressionEvaluator;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository.Model;
    using Foreshow.Helper.Statistics;

    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    using log4net;

    using UnitConversionLib;

    #endregion

    
    /// <summary>
    ///     The fs dashboard extentions.
    /// </summary>
    public static class FsDashboardExtentions
    {
        
        public static string GetConfigId(this DbSetting config)
        {
            return "{0}.{1}.{2}".FormatString(
                config.DataSource,
                config.Database,
                config.IntegratedSecuity ? "Integrated" : config.UserName);
        }

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        //private static ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        public static DashboardConfiguration ToDashboardConfiguration(this IWebAppRepository webAppRepo)
        {
            var config = webAppRepo.GetFsDashboardConfig();
            if (config.Any())
            {
                return new DashboardConfiguration
                {
                    CacheRepoTime = config.ContainsKey("RepoCacheMinute") ?
                                   TimeSpan.FromMinutes(config["RepoCacheMinute"].ToInteger())
                                   : TimeSpan.FromMinutes(60),
                    CacheFolder = config.ContainsKey("CachePath") ?  
                                            config["CachePath"] 
                                        : Path.Combine(Directory.GetCurrentDirectory(), ".Cache"),
                    CacheFileName = config.ContainsKey("CacheFileName") 
                                                ?  config["CacheFileName"] : "FsDashboard",
                    AutoUpdateCache = (config.ContainsKey("AutoUpdateCache")
                                                                        && config["AutoUpdateCache"].Convert<bool>())
                };
            }
            return new DashboardConfiguration();

            //return _cacheData.GetOrSet(
            //    () =>
            //        {
            //            var config = webAppRepo.GetFsDashboardConfig();
            //            if (config.Any())
            //            {
            //                return new DashboardConfiguration
            //                           {
            //                               CacheRepoTime =
            //                                   TimeSpan.FromMinutes(
            //                                       config["RepoCacheMinute"].ToInteger()),
            //                               CacheFolder = config["CachePath"],
            //                               CacheFileName = config["CacheFileName"],
            //                               AutoUpdateCache = (config.ContainsKey("AutoUpdateCache")
            //                                                                        && config["AutoUpdateCache"].Convert<bool>())
            //                };
            //            }
            //            return new DashboardConfiguration();
            //        },
            //    "FsDashboardConfig",
            //    TimeSpan.FromSeconds(1));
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