using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.Nagios.Helpers;
using FsWeb.Repository.Netiq.Helpers;
using FsWeb.Repository.Scom.Helpers;
using log4net;

namespace FsWeb.Repository.FsDashboard.HealthState
{

    #region

    #endregion

    public static class FsDbHealthStateGetDataExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static FsDbHealthStateList _lastAllDataFsDbHealthStateList;

        /// <summary>
        ///     The get all fs db health state from repo.
        /// </summary>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <param name="webAppRepo"></param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbHealthStateList GetAllFsDbHealthStateFromRepo(this IWebAppRepository webAppRepo)
        {
            var healthStateList = new FsDbHealthStateList();

            //Todo: add retry limit
            foreach (var connector in webAppRepo.GetAllNagiosConfigs()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && w.NumberOfRetry < 30
                            ))
            {
                Logger.Debug("Get Health From ".Add(connector.ConfigId));
                healthStateList.AddRange(connector.GetHealthStateList(webAppRepo));
            }

            foreach (var connector in webAppRepo.GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && w.NumberOfRetry < 30
                            ))
            {
                Logger.Debug("Get Health From ".Add(connector.ConfigId()));
                healthStateList.AddRange(connector.GetDbHealthStateList(webAppRepo));
            }

            // Logger.Debug("GetAllFsDbHealthStateFromRepo:" + healthStateList.Count);
            return healthStateList;
        }
        [Obsolete("Please use: GetFsDbHealthStateAsync();")]
        public static async Task<FsDbHealthStateList> GetAllFsDbHealthStateFromRepoAsync(
            this IWebAppRepository webAppRepo)
        {
            try
            {

                //todo: move to parallel
                //http://stackoverflow.com/questions/19102966/parallel-foreach-vs-task-run-and-task-whenall
                var allTask = new List<Task<FsDbHealthStateList>>();

                var dataList = new FsDbHealthStateList();
                foreach (
                    var nagiosConnector in webAppRepo.GetAllNagiosConfigs().Where(
                        w => w.Active 
                        && w.CollectHealthState
                        && w.NumberOfRetry < 30)
                    )
                {
                    Logger.Debug("Get Nagios HealthState From ".Add(nagiosConnector.ConfigId));
                    allTask.Add(nagiosConnector.GetDbHealthStateListAsync(webAppRepo));
                }

                foreach (
                    var connector in
                        webAppRepo.GetAllScomConnectorConfigurations().Where(
                            w => w.Active 
                            && w.CollectHealthState
                            && w.NumberOfRetry < 30))
                {
                    Logger.Debug("Get Scom HealthState From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbHealthStateListAsync(webAppRepo));
                }

                foreach (
                    var connector in
                        webAppRepo.GetAllNetiqConnectorConfigurations().Where(
                            w => w.Active 
                            && w.CollectHealthState 
                            && w.NumberOfRetry < 30))
                {
                    Logger.Debug("Get Netiq HealthState From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbHealthStateListAsync(webAppRepo));
                }

                await Task.WhenAll(allTask);
                try
                {
                    foreach (var task in allTask)
                    {
                        if (task.Result.IsNotNull())
                        {
                            dataList.AddRange(task.Result);
                        }
                    }
                    //var saveDb = webAppRepo.SaveDbChanges();
                    //Logger.DebugFormat("GetAllFsDbHealthStateFromRepoAsync SaveChange: #{0}", saveDb.RecordsAffected );
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAllFsDbHealthStateFromRepoAsync Return Task Error: ", exp);
                }

                if (dataList.Any())
                {
                    Logger.Debug("GetAllFsDbHealthStateFromRepoAsync: # of data: " + dataList.Count);
                    _lastAllDataFsDbHealthStateList = dataList;
                    return dataList;
                }
                Logger.Warn("GetAllFsDbHealthStateFromRepoAsync: No Data. Return LastData.");
                return _lastAllDataFsDbHealthStateList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllFsDbHealthStateFromRepoAsync: Error.", exp);
                return _lastAllDataFsDbHealthStateList;
            }
        }
    }
}