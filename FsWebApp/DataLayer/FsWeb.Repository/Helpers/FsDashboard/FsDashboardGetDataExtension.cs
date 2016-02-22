// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardGetDataExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard get data extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    using System.Linq;
    using System.Reflection;

    using FsWeb.Models;

    using global::FsDashboard.Model;

    using log4net;
    using AutoMapper;

    using Foreshow.Helper;

    using FsWeb.Repository.Nagios.Helpers;
    using FsWeb.Repository.Netiq.Helpers;
    using FsWeb.Repository.Scom.Helpers;

    #endregion

    /// <summary>
    /// The fs dashboard get data extension.
    /// </summary>
    public static class FsDashboardGetDataExtension
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The get all fs db health state from repo.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <param name="webAppRepo"></param>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public static FsDbHealthStateList GetAllFsDbHealthStateFromRepo(this IWebAppRepository webAppRepo)
        {
            var healthStateList = new FsDbHealthStateList();

            //ToDo: Async version.
            foreach (var connector in webAppRepo.GetAllNagiosConfigs()
                                                                    .Where(w => w.Active 
                                                                        && w.CollectHealthState))
            {
                Logger.Debug("Get Health From ".Add(connector.ConfigId));
                healthStateList.AddRange(connector.GetHealthStateList(webAppRepo));
            }

            foreach (var connector in webAppRepo.GetAllScomConnectorConfigurations()
                                                                            .Where(w => w.Active 
                                                                                && w.CollectHealthState))
            {
                Logger.Debug("Get Health From ".Add(connector.ConfigId()));
                healthStateList.AddRange(connector.GetHealthStateList(webAppRepo));
            }

            // Logger.Debug("GetAllFsDbHealthStateFromRepo:" + healthStateList.Count);
            return healthStateList;
        }

        /// <summary>
        /// The get all fs db performance list.
        /// </summary>
        /// <param name="webAppRepo">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbPerformanceList"/>.
        /// </returns>
        public static FsDbPerformanceList GetAllFsDbPerformanceListFromRepo(this IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            //todo: MultiTrace
            foreach (var nagiosConnector in webAppRepo.GetAllNagiosConfigs()
                .Where(w => w.Active && w.CollectPerformance)
                )
            {
                Logger.Debug("Get Performance From ".Add(nagiosConnector.ConfigId));
               perfList.AddRange(nagiosConnector.GetDbPerformanceList(webAppRepo));
            }

            foreach (var connector in webAppRepo.GetAllScomConnectorConfigurations()
                                                                .Where(w => w.Active && w.CollectPerformance))
            {
                Logger.Debug("Get Performance From ".Add(connector.ConfigId()));
                perfList.AddRange(connector.GetDbPerformanceList(webAppRepo));
            }

            foreach (var connector in webAppRepo.GetAllNetiqConnectorConfigurations()
                                                                .Where(w => w.Active && w.CollectPerformance))
            {
                Logger.Debug("Get Performance From ".Add(connector.ConfigId()));
                perfList.AddRange(connector.GetDbPerformanceList(webAppRepo));
            }

            //perfList.AddRange(webAppRepo.FsScomConfiguration.GetDbPerformanceList());
            return perfList;
        }
    }
}