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
using FsWeb.Repository.SiteScope.Helpers;
using log4net;

namespace FsWeb.Repository.FsDashboard.Performance
{
    #region

    

    #endregion

    public static class FsDbPerformanceGetDataExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static FsDbPerformanceList _lastFsDbPerformanceList;

        /// <summary>
        ///     The get all fs db performance list.
        /// </summary>
        /// <param name="webAppRepo">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbPerformanceList" />.
        /// </returns>
        public static FsDbPerformanceList GetAllFsDbPerformanceListFromRepo(this IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            foreach (
                var nagiosConnector in webAppRepo.GetAllNagiosConfigs().Where(w => w.Active && w.CollectPerformance && w.NumberOfRetry < 30))
            {
                Logger.Debug("Get Nagios Performance From ".Add(nagiosConnector.ConfigId));
                perfList.AddRange(nagiosConnector.GetDbPerformanceList(webAppRepo));
            }

            foreach (
                var connector in
                    webAppRepo.GetAllScomConnectorConfigurations().Where(w => w.Active && w.CollectPerformance && w.NumberOfRetry < 30))
            {
                Logger.Debug("Get Scom Performance From ".Add(connector.ConfigId()));
                perfList.AddRange(connector.GetDbPerformanceList(webAppRepo));
            }

            foreach (
                var connector in
                    webAppRepo.GetAllNetiqConnectorConfigurations().Where(w => w.Active && w.CollectPerformance && w.NumberOfRetry < 30))
            {
                Logger.Debug("Get NetIQ Performance From ".Add(connector.ConfigId()));
                perfList.AddRange(connector.GetDbPerformanceList(webAppRepo));
            }

            return perfList;
        }

        public static async Task<FsDbPerformanceList> GetAllFsDbPerfListFromRepoAsync(this IWebAppRepository webAppRepo)
        {
            try
            {
                var allTask = new List<Task<FsDbPerformanceList>>();
                //List<string> strings = new List<string> { "s1", "s2", "s3" };
                //List<Task> Tasks = new List<Task>();
                //http://stackoverflow.com/questions/19102966/parallel-foreach-vs-task-run-and-task-whenall
                //await Task.Run(() => Parallel.ForEach(strings, s =>
                //{
                //    DoSomething(s);
                //}));
                //todo: cache each result in memory?
                var perfList = new FsDbPerformanceList();
                foreach (
                    var nagiosConnector in webAppRepo.GetAllNagiosConfigs().Where(
                        w => w.Active 
                        && w.CollectPerformance 
                        && w.NumberOfRetry < 30)
                    )
                {
                    //get from cache first?
                    Logger.Debug("Get Nagios Performance From ".Add(nagiosConnector.ConfigId));
                    allTask.Add(nagiosConnector.GetDbPerformanceListAsync(webAppRepo));
                }

                foreach (
                    var connector in
                        webAppRepo.GetAllScomConnectorConfigurations().Where(
                            w => w.Active 
                            && w.CollectPerformance 
                            && w.NumberOfRetry < 30))
                {
                    Logger.Debug("Get Scom Performance From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbPerformanceListAsync(webAppRepo));
                }

                foreach (
                    var connector in
                        webAppRepo.GetAllNetiqConnectorConfigurations().Where(
                            w => w.Active 
                            && w.CollectPerformance 
                            && w.NumberOfRetry < 30))
                {
                    Logger.Debug("Get NetIQ Performance From ".Add(connector.ConfigId()));
                    allTask.Add(connector.GetDbPerformanceListAsync(webAppRepo));
                }

                foreach (
                    var connector in
                        webAppRepo.GetAllSitescopeConnectorConfigurations().Where(
                            w => w.Active 
                            && w.CollectPerformance 
                            && w.NumberOfRetry < 30)
                    )
                {
                    Logger.Debug("Get Sitescope Performance From ".Add(connector.ConfigId()));
                    var engine = new SitescopeEngine(connector, webAppRepo);
                    allTask.Add(engine.GetDbPerformanceListAsync());
                }


                await Task.WhenAll(allTask);
                try
                {
                    foreach (var task in allTask)
                    {
                        if (task.Result.IsNotNull())
                        {
                            perfList.AddRange(task.Result);
                        }
                    }
                    //var saveDb = webAppRepo.SaveDbChanges();
                    //Logger.DebugFormat("GetAllFsDbPerfListFromRepoAsync SaveChange: #{0}", saveDb.RecordsAffected);
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAllFsDbPerfListFromRepoAsync Return Task Error: ", exp);
                }

                if (perfList.Any())
                {
                    Logger.Debug("GetAllFsDbPerfListFromRepoAsync: # of data: " + perfList.Count);
                    _lastFsDbPerformanceList = perfList;
                    return perfList;
                }
                Logger.Warn("GetAllFsDbPerfListFromRepoAsync: No Data. Return Last Data.");
                return _lastFsDbPerformanceList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllFsDbPerformanceListFromRepoAsync: Error.", exp);
                return _lastFsDbPerformanceList;
            }
        }
    }
}