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

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;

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

            return perfList;
        }


        public static async Task<FsDbPerformanceList> GetAllFsDbPerfListFromRepoAsync(this IWebAppRepository webAppRepo)
        {
            try
            {
                List<Task<FsDbPerformanceList>> allTask = new List<Task<FsDbPerformanceList>>();

                var perfList = new FsDbPerformanceList();
                foreach (var nagiosConnector in webAppRepo.GetAllNagiosConfigs()
                    .Where(w => w.Active && w.CollectPerformance)
                    )
                {
                    Logger.Debug("Get Performance From ".Add(nagiosConnector.ConfigId));
                    allTask.Add(nagiosConnector.GetDbPerformanceListAsync(webAppRepo));
                }

                foreach (var connector in webAppRepo.GetAllScomConnectorConfigurations()
                                                                    .Where(w => w.Active && w.CollectPerformance))
                {
                    Logger.Debug("Get Performance From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbPerformanceListAsync(webAppRepo));
                }

                foreach (var connector in webAppRepo.GetAllNetiqConnectorConfigurations()
                                                                    .Where(w => w.Active && w.CollectPerformance))
                {
                    Logger.Debug("Get Performance From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbPerformanceListAsync(webAppRepo));
                }

                await Task.WhenAll(allTask);
                try
                {
                    foreach (var task in allTask)
                    {
                        if(task.Result.IsNotNull())
                        {
                            perfList.AddRange(task.Result);
                        }
                        
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAllFsDbPerfListFromRepoAsync Return Task Error: ", exp);
                }
                
                if (perfList.Any())
                {
                    return perfList;
                }
                else
                {
                    Logger.Warn("No Data.");
                    return null;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllFsDbPerformanceListFromRepoAsync: Error.", exp);
                return null;
            }
             
        }


    }
}