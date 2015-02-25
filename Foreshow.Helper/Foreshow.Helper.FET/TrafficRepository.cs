using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET
{
    /// <summary>
    ///     Class TrafficRepository.
    /// </summary>
    public class TrafficRepository : ITrafficRepository
    {
        #region UpdateTrafficLog

        /// <summary>
        ///     Updates the traffic raw log.
        /// </summary>
        /// <param name="async">if set to <c>true</c> [asynchronous].</param>
        public void UpdateTrafficRawLog(bool async = true)
        {
            var trafficRawAsyncEngine = new TrafficRawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficLog: Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));

            _runTrafficNodesTasks.Add(trafficRawAsyncEngine.TrafficNodesFromRawSaveHistory());
            if (!async)
            {
                Task.WhenAll(_runTrafficNodesTasks).Wait();
                _trafficNodes = _runTrafficNodesTasks.First().Result;
            }
        }

        #endregion UpdateTrafficLog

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
            Logger.Debug("GetTrafficSingleNode: {0}".FormatString(
                filter.ToString()));
            OperationStatus opStatus = InitialTrafficLog();
            if (!_trafficNodes.Any()) return new TrafficNode();
            AsyncCompleted();
            return _trafficNodes.Filter(filter).FirstOrDefault();
        }

        public TrafficNodes GetTrafficNodes()
        {
            return GetTrafficNodes(new TrafficFilter());
        }

        public TrafficNodes GetTrafficNodes(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count == 0) return new TrafficNodes();
            AsyncCompleted();
            return _trafficNodes.Filter(filter);
        }

        #endregion Call Method TrafficNode
        #region Call Method TrafficGroup
        public TrafficGroupView GetTrafficGroupSummarySingle(string groupId)
        {
            return GetTrafficGroupSummary(new TrafficFilter
            {
                GroupId = groupId
            }).FirstOrDefault();
        }

        public TrafficGroupView GetTrafficGroupSummarySingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupSummary(trafficFilter).FirstOrDefault();
        }

        public List<TrafficGroupView> GetTrafficGroupSummary()
        {
            return GetTrafficGroupSummary(new TrafficFilter());
        }

        public List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupSummary: Call GetTrafficGroupSummary ");
            var trafficGroupView = new List<TrafficGroupView>();
            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count == 0)
            {
                Logger.Error("GetTrafficGroupSummary: Something wrong. Cant Get traffic Data.");
            }
            else
            {
                trafficGroupView = _trafficNodes.GroupSummary(filter);
            }

            AsyncCompleted();
            return trafficGroupView;
        }

        public TrafficGroupIdListView GetTrafficGroupIdSingle(string groupId)
        {
            return GetTrafficGroupIdList(new TrafficFilter
            {
                GroupId = groupId
            }).FirstOrDefault();
        }

        public TrafficGroupIdListView GetTrafficGroupIdSingle(TrafficFilter trafficFilter)
        {
            return GetTrafficGroupIdList(trafficFilter).FirstOrDefault();
        }
        public List<TrafficGroupIdListView> GetTrafficGroupIdList()
        {
            return GetTrafficGroupIdList(new TrafficFilter());
        }

        public List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupIdList: Call GetTrafficGroupIDList ");

            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.Filter(filter)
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

        #region Call Async Method
        private void AsyncCompleted()
        {
            Task.WhenAll(_runTrafficNodesTasks).Wait();
        }

        #endregion Call Async Method

        #region Async Method Traffic
        public async Task<TrafficNode> GetTrafficSingleNodeAsync(string networkNodeId)
        {
            return
                await Task.Run( () =>
                GetTrafficNodeSingle(networkNodeId)
                )
                ;
        }

        #endregion Async Method


        //http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRepository));

        private readonly LogFileConfiguration _configuration;
        private readonly List<Task<TrafficNodes>> _runTrafficNodesTasks = new List<Task<TrafficNodes>>();

        private readonly TrafficEngine _trafficEngine;
        private TrafficNodes _trafficNodes = new TrafficNodes();
        private string _trafficLogFile = "TrafficLogConfig.conf";
        #region Initialize TrafficRepository

        private void SetTrafficLogFile()
        {
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _trafficLogFile =  Path.Combine(appBaseDir, _trafficLogFile);
        }

        public TrafficRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            SetTrafficLogFile();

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
            _configuration = configuration;
            SetTrafficLogFile();
            _configuration.WriteJsonFile(_trafficLogFile,jsonFormat: JsonFormatting.Indented);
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

        #endregion Initialize TrafficRepository

        #region InitializeTrafficLog

        private OperationStatus InitialTrafficLog()
        {
            var opStatus = new OperationStatus {Status = true};
            var historyEngine = new TrafficHistoryEngine(_configuration);

            if (_trafficNodes.Count != 0) return opStatus;

            Logger.Debug("InitialTrafficLog: trafficNodes not in memory.");
            var fileHelper = new FileHelper();

            if (fileHelper.GetAllFiles(_configuration.CacheFolder, ".bin").Any())
            {
                //get from cache.
                //deserialize  
                try
                {
                    TrafficNodeHistory lastCacheData = historyEngine.GetLastHistoryData(_configuration.CacheFolder);
                    if (lastCacheData.TrafficNodes.Any())
                    {
                        _trafficNodes = lastCacheData.TrafficNodes;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("InitialTrafficLog: Read Cache Error. ", exp);
                }
            }

            //No Data After Read last Cache?
            if (_trafficNodes.IsNull() || !_trafficNodes.Any())
            {
                Logger.Warn("InitialTrafficLog: After Read Cache Data, No TrafficNodes in cache? \n{0}".FormatString(
                    _trafficNodes.ToJson()
                    ));
                Logger.Info("InitialTrafficLog: Try to get data from history file.");
                TrafficNodeHistory lastHistoryData = historyEngine.GetLastHistoryData(_configuration.HistoryFolder);
                if (lastHistoryData.TrafficNodes.Any())
                {
                    Logger.Warn("InitialTrafficLog: Read Cache Data Problem, save last history ");
                    //Save this to Cache.
                    _trafficEngine.SaveCacheFile(lastHistoryData);
                    _trafficNodes = lastHistoryData.TrafficNodes;
                }
                else
                {
                    opStatus.Status = false;
                    opStatus.Message = "InitialTrafficLog: No Traffic History Data in Folder: [{0}].\n Please check Log Folder: [{0}]."
                        .FormatString(
                            _configuration.HistoryFolder,
                            _configuration.LogFolder
                        );
                    Logger.Error(opStatus.Message);
                }
            }
            if (!_trafficNodes.Any())
            {
                Logger.Error(
                    "InitialTrafficLog: If this is not first time call Repo. Contact to Foreshow with error Log.");
                //Nothing we need to get New
                UpdateTrafficRawLog(false);
            }
            else
            {
                if (_configuration.UpdateLogOnCall)
                {
                    // Need to Check any new Raw data.
                    //update or get new .
                    UpdateTrafficRawLog(true);
                }
            }

            //Already Load
            //Task.WaitAll(TaskList.ToArray());
            return opStatus;
        }

        #endregion InitializeTrafficLog


        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }


        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            var rawEngine = new TrafficRawAsyncEngine(_configuration);

            return await rawEngine.TrafficNodesFromRawSaveHistory();
        }
    }
}