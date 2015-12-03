// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficRepository.cs" company="">
//   
// </copyright>
// <summary>
//   Class TrafficRepository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.InteropServices.WindowsRuntime;
    using System.Threading;
    using System.Threading.Tasks;

    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Repository;

    using log4net;

    #endregion

    /// <summary>
    ///     Class TrafficRepository.
    /// </summary>
    public class TrafficRepository : ITrafficRepository
    {
        // http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// The _run update tasks.
        /// </summary>
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        /// <summary>
        /// The _traffic engine.
        /// </summary>
        private readonly TrafficEngine _trafficEngine;

        /// <summary>
        /// The _traffic log file.
        /// </summary>
        private string _trafficLogFile = "TrafficLogConfig.conf";

        /// <summary>
        /// The _traffic nodes.
        /// </summary>
        //private TrafficNodes _trafficNodes = new TrafficNodes();

        /// <summary>
        /// The clean log folder.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }

        /// <summary>
        ///     Updates the raw log.
        /// </summary>
        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<TrafficNodes>();
            Logger.Debug("UpdateRawLog: Finish update raw Log");
        }

        /// <summary>
        /// The update traffic raw log.
        /// </summary>
        [Obsolete("Please use UpdateRawLog()")]
        public void UpdateTrafficRawLog()
        {
            UpdateRawLog();
        }

        /// <summary>
        /// The update traffic logs async.
        /// </summary>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        [Obsolete("Please use UpdateRawLog(). Async have many problems.")]
        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            // var rawEngine = new TrafficRawAsyncEngine(_configuration);
            // return await rawEngine.TrafficNodesFromRawSaveHistory();
            var rawEngine = new RawAsyncEngine(_configuration);
            var logHistory = await rawEngine.UpdateAllRawHistoryAsync<TrafficNodes>();
            return logHistory.Data as TrafficNodes;
        }

        /// <summary>
        /// The get all log history.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogHistory> GetAllLogHistory()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            return rawEngine.GetAllLogHistory();
        }

        /// <summary>
        /// The save log simulation.
        /// </summary>
        /// <param name="loop">
        /// The loop.
        /// </param>
        public void SaveLogSimulation(int loop = 5)
        {
            SaveLogSimulation(GetCacheNodes(), loop);
        }

        /// <summary>
        /// The save log simulation.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <param name="loop">
        /// The loop.
        /// </param>
        public void SaveLogSimulation(TrafficNodes trafficNodes, int loop = 5)
        {
            var starttime = DateTime.Now;
            var trafficRawSample = new List<TrafficLogRawFormat>();

            for (var i = 0; i < loop; i++)
            {
                Logger.Info("SaveLogSimulation: Create Sample Raw Log.");
                trafficRawSample.AddRange(trafficNodes.ToTrafficLogRawRandomFormats());

                Thread.Sleep(10000);
            }

            Logger.Info("SaveLogSimulation: # of Sample Log: " + trafficRawSample.Count);

            // A20140311.1500+0800-20140311.1505+0800_timeseriesraw.csv
            var logFileName =
                Path.GetFullPath(
                    Path.Combine(
                        Configuration.LogFolder, 
                        "A{0}-{1}_timeseriesraw.csv".FormatString(
                            starttime.ToString("yyyyMMdd.HHmmzzz"), 
                            DateTime.Now.ToString("yyyyMMdd.HHmmzzz")).Replace(":", string.Empty)));
            Logger.Info("SaveLogSimulation: save to : " + logFileName);

            trafficRawSample.SaveToCsv(logFileName);
            Logger.Info("SaveLogSimulation: Save Done");
        }

        /// <summary>
        /// The get cache nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetCacheNodes()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                       return _trafficEngine.GetTrafficNodes() ?? new TrafficNodes();
                    }
                ,this.GetType().FullName +_configuration.LogFolder,
                TimeSpan.FromMinutes(1)
                );
        }

        #region Initialize TrafficRepository

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficRepository"/> class.
        /// </summary>
        public TrafficRepository()
            : this(new LogFileConfiguration { LogFolder = "Traffic" })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public TrafficRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;

            _trafficEngine = new TrafficEngine(_configuration);
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public virtual LogFileConfiguration Configuration
        {
            get
            {
                return _configuration;
            }
        }

        /// <summary>
        /// The set traffic log file.
        /// </summary>
        private void SetTrafficLogFile()
        {
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _trafficLogFile = Path.Combine(appBaseDir, _trafficLogFile);
        }

        #endregion Initialize TrafficRepository

        #region Call Method TrafficNode

        /// <summary>
        /// Gets the traffic single node.
        /// </summary>
        /// <param name="networkNodeId">
        /// The network node identifier.
        /// </param>
        /// <returns>
        /// TrafficNode.
        /// </returns>
        public TrafficNode GetTrafficNodeSingle(string networkNodeId)
        {
            var filter = new TrafficFilter
                    {
                        NetworkNodeIds = networkNodeId.Split("$$$").ToList()
                    };
            var trafficNodes = GetCacheNodes();
            AsyncCompleted();
            return trafficNodes.Filter(filter)
                .Where(w => w.NetworkNodeId.Equals(networkNodeId,StringComparison.OrdinalIgnoreCase) )
                .DefaultIfEmpty(new TrafficNode())
                .First();
        }

        /// <summary>
        /// The get traffic node single.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNode"/>.
        /// </returns>
        public TrafficNode GetTrafficNodeSingle(TrafficFilter filter)
        {
            var trafficNodes = GetCacheNodes();

            // Logger.Debug("GetTrafficSingleNode: {0}".FormatString(
            // filter.ToString()));
            if (!trafficNodes.Any())
            {
                return new TrafficNode();
            }

            AsyncCompleted();
            return trafficNodes.Filter(filter).DefaultIfEmpty(new TrafficNode()).First();
        }

        /// <summary>
        /// The get traffic nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetTrafficNodes()
        {
            return GetTrafficNodes(new TrafficFilter());
        }

        /// <summary>
        /// The get traffic nodes.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetTrafficNodes(TrafficFilter filter)
        {
            var trafficNodes = GetCacheNodes();
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            if (trafficNodes.Count == 0)
            {
                return new TrafficNodes();
            }

            AsyncCompleted();
            return trafficNodes.Filter(filter);
        }

        /// <summary>
        /// The get in complete nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetInCompleteNodes()
        {
            return GetInCompleteNodes(new TrafficFilter());
        }

        /// <summary>
        /// The get in complete nodes.
        /// </summary>
        /// <param name="trafficFilter">
        /// The traffic filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetInCompleteNodes(TrafficFilter trafficFilter)
        {
            var trafficNodes = GetCacheNodes();
            Logger.Debug("GetInCompleteNodes: ");
            if (!trafficNodes.Any())
            {
                return new TrafficNodes();
            }

            AsyncCompleted();
            return trafficNodes.GetEmptyValue();
        }

        /// <summary>
        /// The get traffic history nodes.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<TrafficNode> GetTrafficHistoryNodes(TrafficFilter filter)
        {
            var historyNodes = GetAllLogHistory();
            var trafficNodeList = new List<TrafficNode>();
            Logger.Debug("GetTrafficHistoryNodes: Call GetTrafficHistoryNodes ");
            foreach (var historyNode in historyNodes)
            {
                var trafficNodes = historyNode.Data as TrafficNodes;
                trafficNodeList.AddRange(trafficNodes.Filter(filter));
            }

            return trafficNodeList;
        }

        #endregion Call Method TrafficNode

        #region Call Method TrafficGroup

        /// <summary>
        /// The get traffic group summary single.
        /// </summary>
        /// <param name="groupId">
        /// The group id.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficGroupView"/>.
        /// </returns>
        public TrafficGroupView GetTrafficGroupSummarySingle(string groupId)
        {
            var filter = new TrafficFilter()
                             {
                                 GroupIds = groupId.Split("$$$$").ToList()
                             };
            return GetTrafficGroupSummary(filter)
                .Where( g=> g.GroupId.Equals(groupId,StringComparison.OrdinalIgnoreCase))
                .DefaultIfEmpty(new TrafficGroupView()).First();
        }

        /// <summary>
        /// The get traffic group summary single.
        /// </summary>
        /// <param name="trafficFilter">
        /// The traffic filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficGroupView"/>.
        /// </returns>
        public TrafficGroupView GetTrafficGroupSummarySingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupSummary(trafficFilter).DefaultIfEmpty(new TrafficGroupView()).First();
        }

        /// <summary>
        /// The get traffic group summary.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<TrafficGroupView> GetTrafficGroupSummary()
        {
            return GetTrafficGroupSummary(new TrafficFilter());
        }

        /// <summary>
        /// The get traffic group summary.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter filter)
        {
            var trafficNodes = GetCacheNodes();
            Logger.Debug("GetTrafficGroupSummary: Call GetTrafficGroupSummary ");
            var trafficGroupView = new List<TrafficGroupView>();
            if (!trafficNodes.Any())
            {
                Logger.Error("GetTrafficGroupSummary: Something wrong. Cant Get traffic Data.");
            }
            else
            {
                trafficGroupView = trafficNodes.GroupSummary(filter);
            }

            AsyncCompleted();
            return trafficGroupView;
        }

        /// <summary>
        /// The get traffic group id single.
        /// </summary>
        /// <param name="groupId">
        /// The group id.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficGroupIdListView"/>.
        /// </returns>
        public TrafficGroupIdListView GetTrafficGroupIdSingle(string groupId)
        {
            return GetTrafficGroupIdSingle(new TrafficFilter { GroupId = groupId });
        }

        /// <summary>
        /// The get traffic group id single.
        /// </summary>
        /// <param name="trafficFilter">
        /// The traffic filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficGroupIdListView"/>.
        /// </returns>
        public TrafficGroupIdListView GetTrafficGroupIdSingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupIdList(trafficFilter).DefaultIfEmpty(new TrafficGroupIdListView()).First();
        }

        /// <summary>
        /// The get traffic group id list.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<TrafficGroupIdListView> GetTrafficGroupIdList()
        {
            return GetTrafficGroupIdList(new TrafficFilter());
        }

        /// <summary>
        /// The get traffic group id list.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupIdList: Call GetTrafficGroupIDList ");
            var trafficNodes = GetCacheNodes();
            if (trafficNodes.Any())
            {
                return
                    trafficNodes.Filter(filter)
                        .GroupBy(g => g.GroupId)
                        .Select(
                            g =>
                            new TrafficGroupIdListView
                                {
                                    GroupId = g.Key, 
                                    Count = g.Count(), 
                                    TrafficNodeList =
                                        g.Select(s => s.NetworkNodeId)
                                        .OrderBy(o => o.RegReplace(@"<(.*)>", string.Empty))
                                        .ThenBy(o => o.RegReplace(@".*?<(.*)>", "$1").ToInteger())
                                        .ToList()
                                })
                        .ToList();
            }

            Logger.Error("Something wrong. Cant Get traffic Data.");
            AsyncCompleted();
            return new List<TrafficGroupIdListView>();
        }

        #endregion Call Method TrafficGroup

        #region UpdateTrafficLog

        /// <summary>
        /// Updates the traffic raw log.
        /// </summary>
        /// <param name="async">
        /// if set to <c>true</c> [asynchronous].
        /// </param>
        [Obsolete("Please use UpdateRawLog()")]
        public void UpdateTrafficRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficLog: Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));

            if (async)
            {
                _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistoryAsync<TrafficNodes>());
            }
            else
            {
                rawAsyncEngine.UpdateAllRawHistory<TrafficNodes>();
                AsyncCompleted();
            }
        }

        #region Call Async Method

        /// <summary>
        /// The async completed.
        /// </summary>
        private void AsyncCompleted()
        {
            // Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion Call Async Method

        #endregion UpdateTrafficLog
    }
}