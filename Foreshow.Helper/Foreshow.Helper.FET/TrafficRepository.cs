using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : ITrafficRepository
    {
        //http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks

        public delegate TrafficNodes UpdateTrafficToCall();

        #region UpdateTrafficLog

        public void UpdateTrafficLog(bool async = true)
        {
            var trafficRawAsyncEngine = new TrafficRawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficLog: Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));

            _runTrafficNodesTasks.Add(trafficRawAsyncEngine.UpdateTrafficLogsAsync());
            if (!async)
            {
                Task.WhenAll(_runTrafficNodesTasks).Wait();
                _trafficNodes = _runTrafficNodesTasks.First().Result;
            }

        }

        #endregion UpdateTrafficLog

        #region Call Method

        public TrafficNode GetTrafficSingleNode()
        {
            return GetTrafficSingleNode(new TrafficFilter());
        }

        public TrafficNode GetTrafficSingleNode(TrafficFilter filter)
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

        public List<TrafficGroupView> GetTrafficGroupSummary()
        {
            return GetTrafficGroupSummary(new TrafficFilter());
        }

        public List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupSummary: Call GetTrafficGroupSummary ");

            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.GroupSummary(filter);
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            AsyncCompleted();
            return new List<TrafficGroupView>();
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
                        TrafficNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList();
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            AsyncCompleted();
            return new List<TrafficGroupIdListView>();
        }

        private void AsyncCompleted()
        {
            Task.WhenAll(_runTrafficNodesTasks).Wait();
        }

        #endregion Call Method

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRepository));

        private readonly LogFileConfiguration _configuration;
        private readonly List<Task<TrafficNodes>> _runTrafficNodesTasks = new List<Task<TrafficNodes>>();

        private readonly TrafficEngine _trafficEngine;
        private TrafficNodes _trafficNodes = new TrafficNodes();
        private bool _updateLog = false;

        #region Initialize TrafficRepository

        public TrafficRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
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
            bool async = false;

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
                UpdateTrafficLog(false);
            }
            else
            {
                if (_configuration.UpdateLogOnCall)
                {
                    // Need to Check any new Raw data.
                    //update or get new .
                    UpdateTrafficLog(true);
                }
            }

            //Already Load
            //Task.WaitAll(TaskList.ToArray());
            return opStatus;
        }

        #endregion InitializeTrafficLog
    }
}