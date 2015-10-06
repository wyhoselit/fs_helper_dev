#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET
{
    /// <summary>
    ///     Class TrafficRepository.
    /// </summary>
    public class TrafficRepository : ITrafficRepository
    {
        //http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly LogFileConfiguration _configuration;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        private readonly TrafficEngine _trafficEngine;
        private string _trafficLogFile = "TrafficLogConfig.conf";
        private TrafficNodes _trafficNodes = new TrafficNodes();

        #region Initialize TrafficRepository

        public TrafficRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic"
            })
        {
        }

        public TrafficRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            //AutoMapperConfiguration.Configuration();
            _configuration = configuration;

            _trafficEngine = new TrafficEngine(_configuration);
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        private void SetTrafficLogFile()
        {
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _trafficLogFile = Path.Combine(appBaseDir, _trafficLogFile);
        }

        #endregion Initialize TrafficRepository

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

        [Obsolete("Please use UpdateRawLog()")]
        public void UpdateTrafficRawLog()
        {
            UpdateRawLog();
        }

        [Obsolete("Please use UpdateRawLog(). Async have many problems.")]
        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            //var rawEngine = new TrafficRawAsyncEngine(_configuration);
//            return await rawEngine.TrafficNodesFromRawSaveHistory();
            var rawEngine = new RawAsyncEngine(_configuration);
            var logHistory = await rawEngine.UpdateAllRawHistoryAsync<TrafficNodes>();
            return logHistory.Data as TrafficNodes;
        }

        #region Call Method TrafficNode

        /// <summary>
        ///     Gets the traffic single node.
        /// </summary>
        /// <param name="networkNodeId">The network node identifier.</param>
        /// <returns>TrafficNode.</returns>
        public TrafficNode GetTrafficNodeSingle(string networkNodeId)
        {
            return GetTrafficNodeSingle(new TrafficFilter
            {
                NetworkNodeId = networkNodeId
            });
        }

        public TrafficNode GetTrafficNodeSingle(TrafficFilter filter)
        {
            var trafficNodes = GetCacheNodes();
//            Logger.Debug("GetTrafficSingleNode: {0}".FormatString(
//                filter.ToString()));
            if (!trafficNodes.Any()) return new TrafficNode();
            AsyncCompleted();
            return trafficNodes.Filter(filter)
                .DefaultIfEmpty(new TrafficNode())
                .First();
        }

        public TrafficNodes GetTrafficNodes()
        {
            return GetTrafficNodes(new TrafficFilter());
        }

        public TrafficNodes GetTrafficNodes(TrafficFilter filter)
        {
            var trafficNodes = GetCacheNodes();
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            if (trafficNodes.Count == 0) return new TrafficNodes();
            AsyncCompleted();
            return trafficNodes.Filter(filter);
        }

        public TrafficNodes GetInCompleteNodes()
        {
            return GetInCompleteNodes(new TrafficFilter());
        }

        public TrafficNodes GetInCompleteNodes(TrafficFilter trafficFilter)
        {
            var trafficNodes = GetCacheNodes();
            Logger.Debug("GetInCompleteNodes: ");
            if (! trafficNodes.Any()) return new TrafficNodes();
            AsyncCompleted();
            return trafficNodes.GetEmptyValue();
        }

        public List<TrafficNode> GetTrafficHistoryNodes(TrafficFilter filter)
        {
            var historyNodes = GetAllLogHistory();
            var trafficNodeList = new List<TrafficNode>();
            Logger.Debug("GetTrafficHistoryNodes: Call GetTrafficHistoryNodes ");
            foreach (var historyNode in historyNodes)
            {
                var trafficNodes = historyNode.Data as TrafficNodes;
                trafficNodeList.AddRange(
                    trafficNodes.Filter(filter)
                    );
            }
            return trafficNodeList;
        }

        #endregion Call Method TrafficNode

        #region Call Method TrafficGroup

        public TrafficGroupView GetTrafficGroupSummarySingle(string groupId)
        {
            return GetTrafficGroupSummarySingle(new TrafficFilter
            {
                GroupId = groupId
            });
        }

        public TrafficGroupView GetTrafficGroupSummarySingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupSummary(trafficFilter)
                .DefaultIfEmpty(new TrafficGroupView())
                .First();
        }

        public List<TrafficGroupView> GetTrafficGroupSummary()
        {
            return GetTrafficGroupSummary(new TrafficFilter());
        }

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

        public TrafficGroupIdListView GetTrafficGroupIdSingle(string groupId)
        {
            return GetTrafficGroupIdSingle(new TrafficFilter
            {
                GroupId = groupId
            });
        }

        public TrafficGroupIdListView GetTrafficGroupIdSingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupIdList(trafficFilter)
                .DefaultIfEmpty(
                    new TrafficGroupIdListView()
                ).First();
        }

        public List<TrafficGroupIdListView> GetTrafficGroupIdList()
        {
            return GetTrafficGroupIdList(new TrafficFilter());
        }

        public List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupIdList: Call GetTrafficGroupIDList ");
            var trafficNodes = GetCacheNodes();
            if (trafficNodes.Any())
            {
                return trafficNodes.Filter(filter)
                    .GroupBy(g => g.GroupId)
                    .Select(g => new TrafficGroupIdListView
                    {
                        GroupId = g.Key,
                        Count = g.Count(),
                        TrafficNodeList = g.Select(s => s.NetworkNodeId)
                            .OrderBy(o => o.RegReplace(@"<(.*)>", ""))
                            .ThenBy(o => o.RegReplace(@".*?<(.*)>", "$1").ToInteger())
                            .ToList()
                    }).ToList();
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            AsyncCompleted();
            return new List<TrafficGroupIdListView>();
        }

        #endregion Call Method TrafficGroup

        public List<LogHistory> GetAllLogHistory()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            return rawEngine.GetAllLogHistory();
        }

        public void SaveLogSimulation(int loop = 5)
        {
            SaveLogSimulation(GetCacheNodes(), loop);
        }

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

            //A20140311.1500+0800-20140311.1505+0800_timeseriesraw.csv
            var logFileName = Path.GetFullPath(Path.Combine(
                Configuration.LogFolder,
                "A{0}-{1}_timeseriesraw.csv".FormatString(
                    starttime.ToString("yyyyMMdd.HHmmzzz"),
                    DateTime.Now.ToString("yyyyMMdd.HHmmzzz")
                    ).Replace(":", "")
                )
                );
            Logger.Info("SaveLogSimulation: save to : " + logFileName);

            trafficRawSample.SaveToCsv(logFileName);
            Logger.Info("SaveLogSimulation: Save Done");
        }

        public TrafficNodes GetCacheNodes()
        {
            if (_trafficNodes.Any())
            {
                Logger.Debug("GetCacheNodes: Return Memory Nodes");
                //Not First time. Already call updateLog
                return _trafficNodes;
            }

            _trafficNodes = _trafficEngine.GetTrafficNodes();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                //update or get new .
//                UpdateTrafficRawLog(true);
                UpdateRawLog();
            }
            if (_trafficNodes.IsNull()) _trafficNodes = new TrafficNodes();
            return _trafficNodes;
        }

        #region UpdateTrafficLog

        /// <summary>
        ///     Updates the traffic raw log.
        /// </summary>
        /// <param name="async">if set to <c>true</c> [asynchronous].</param>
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

        private void AsyncCompleted()
        {
//            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion Call Async Method

        #endregion UpdateTrafficLog
    }
}