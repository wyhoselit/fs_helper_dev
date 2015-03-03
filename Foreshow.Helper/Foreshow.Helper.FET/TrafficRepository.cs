using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.FET
{
    /// <summary>
    ///     Class TrafficRepository.
    /// </summary>
    public class TrafficRepository : ITrafficRepository
    {
        //http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRepository));

        private readonly LogFileConfiguration _configuration;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        private readonly TrafficEngine _trafficEngine;
        private string _trafficLogFile = "TrafficLogConfig.conf";
        private TrafficNodes _trafficNodes = new TrafficNodes();

        #region Initialize TrafficRepository

        public TrafficRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            SetTrafficLogFile();

            //Sample of AutoMapper.
            //AutoMapperConfiguration.Configuration();
            if (File.Exists(_trafficLogFile))
            {
                var savedConfig = _trafficLogFile.ReadJsonFile<LogFileConfiguration>();
                if (savedConfig.IsNotNull()) _configuration = savedConfig;
            }
            _trafficEngine = new TrafficEngine(_configuration);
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
            SetTrafficLogFile();
            _configuration.WriteJsonFile(_trafficLogFile, jsonFormat: JsonFormatting.Indented);
            _trafficEngine = new TrafficEngine(configuration);
            //if (Directory.Exists(_configuration.LogFolder))
            //{
            //   // InitialTrafficLog();
            //}
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        private void SetTrafficLogFile()
        {
            string appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _trafficLogFile = Path.Combine(appBaseDir, _trafficLogFile);
        }

        #endregion Initialize TrafficRepository

        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }


        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            //var rawEngine = new TrafficRawAsyncEngine(_configuration);
//            return await rawEngine.TrafficNodesFromRawSaveHistory();
            var rawEngine = new RawAsyncEngine(_configuration);
            LogHistory logHistory = await rawEngine.UpdateAllRawHistory<TrafficNodes>();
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
            TrafficNodes trafficNodes = GetCacheNodes();
            Logger.Debug("GetTrafficSingleNode: {0}".FormatString(
                filter.ToString()));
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
            TrafficNodes trafficNodes = GetCacheNodes();
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            if (trafficNodes.Count == 0) return new TrafficNodes();
            AsyncCompleted();
            return trafficNodes.Filter(filter);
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
            TrafficNodes trafficNodes = GetCacheNodes();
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
            TrafficNodes trafficNodes = GetCacheNodes();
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

        private TrafficNodes GetCacheNodes()
        {
            if (_trafficNodes.Any())
            {
                //Not First time. Already call updateLog
                return _trafficNodes;
            }

            _trafficNodes = _trafficEngine.GetTrafficNodes();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                //update or get new .
                UpdateTrafficRawLog();
            }
            if (_trafficNodes.IsNull()) _trafficNodes = new TrafficNodes();
            return _trafficNodes;
        }

        #region UpdateTrafficLog

        /// <summary>
        ///     Updates the traffic raw log.
        /// </summary>
        /// <param name="async">if set to <c>true</c> [asynchronous].</param>
        public void UpdateTrafficRawLog(bool async = true)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficLog: Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));

            _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistory<TrafficNodes>());
            if (!async)
            {
                //Need to wait?
                AsyncCompleted();
                //_trafficNodes = (TrafficNodes)_runUpdateTasks.First().Result.Data;
            }
        }

        #region Call Async Method

        private void AsyncCompleted()
        {
            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion Call Async Method

        #endregion UpdateTrafficLog
    }
}