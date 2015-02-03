using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Helpers.Traffic;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.FET.Model.Traffic;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;
using log4net.Util;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : ITrafficRepository
    {
        public delegate void Func();

        public delegate TrafficNodes UpdateTrafficToCall();
        #region UpdateTrafficLog

        public void UpdateTrafficLog(bool async = true)
        {
            Logger.Debug("Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));
            // http://stackoverflow.com/questions/5290690/creating-a-new-background-thread-each-time-i-invoke-specific-method
            UpdateTrafficToCall updateTraffic = () =>
            {
                var opStatus = new OperationStatus {Status = true};
                opStatus.Stopwatch.Start();
                TrafficNodes allGroupedNode = new TrafficNodes();
                
                List<TrafficNodes> allTrafficData = _trafficEngine.UpdateTrafficFromRaw();
                if (allTrafficData.Count > 0)
                {
                    allGroupedNode = allTrafficData.ToGroupByNodeId();
                    //UPDATE CURRENT NODES
                    //_trafficNodes = allGroupedNode;
                    //SAVE TO CACHE.
                    _trafficEngine.SaveCacheFile(allGroupedNode.ToTrafficNoteHistory());

                }

                opStatus.Stopwatch.Stop();
                Logger.Info("UpdateTrafficLog span: {0}".FormatString(
                    opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                    ));
                return allGroupedNode;
            };
            if (async)
            {
                Logger.Debug("Start UpdateTrafficLog Async");
                AsyncCallback callbackFunction = ar =>
                {
                    //Excuted when update  complete.
                    var returnNodes = updateTraffic.EndInvoke(ar);
                    if (returnNodes.Count >0 )
                    {
                        Logger.Debug("New Log Data return. Update memory.");
                        _trafficNodes = returnNodes;
                    }
                    Logger.Debug("UpdateTrafficLog Async Complete.");
                };
                updateTraffic.BeginInvoke(callbackFunction, null);
            }
            else
            {
                var returnNodes = updateTraffic();
                if (returnNodes.Count > 0)
                {
                    Logger.Debug("New Log Data return. Update memory.");
                    _trafficNodes = returnNodes;
                }
            }
        }

        #endregion UpdateTrafficLog

        #region Call Method

        
        public TrafficNodes GetTrafficNodes()
        {
            return GetTrafficNodes(new TrafficFilter());
        }
        public TrafficNodes GetTrafficNodes(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count == 0) return new TrafficNodes();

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
            return new List<TrafficGroupView>();
        }

        public List<TrafficGroupIDListView> GetTrafficGroupIdList()
        {
            return GetTrafficGroupIdList(new TrafficFilter());
        }

        public List<TrafficGroupIDListView> GetTrafficGroupIdList(TrafficFilter filter)
        {
            Logger.Debug("Call GetTrafficGroupIDList ");

            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.Filter(filter)
                    .GroupBy(g => g.GroupId)
                    .Select(g => new TrafficGroupIDListView
                    {
                        GroupID = g.Key,
                        Count = g.Count(),
                        NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList();
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            return new List<TrafficGroupIDListView>();
        }

        #endregion Call Method

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRepository));

        private readonly LogFileConfiguration _configuration;

        private readonly TrafficEngine _trafficEngine;
        private TrafficNodes _trafficNodes = new TrafficNodes();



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
            var opStatus = new OperationStatus { Status = true };
            var historyEngine = new TrafficHistoryEngine(_configuration);

            if (_trafficNodes.Count != 0) return opStatus;

            Logger.Debug("trafficNodes not in memory.");
            var fileHelper = new FileHelper();
            bool async = false;

            if (fileHelper.GetAllFiles(_configuration.CacheFolder,".bin").Any())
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
                    Logger.Info("cache Info \n{0}".FormatString(
                        lastCacheData.Infomation
                        ));
                    async = (_trafficNodes.Count != 0);
                }
                catch (Exception exp)
                {
                    Logger.Error("Read Cache Error. ", exp);
                }

            }

            //No Data After Read last Cache?
            if (_trafficNodes.IsNull() || !_trafficNodes.Any())
            {
                Logger.Warn("After Read Cache Data, No TrafficNodes in cache? \n{0}".FormatString(
                    _trafficNodes.ToJson()
                    ));
                Logger.Info("Try to get data from history file.");
                TrafficNodeHistory lastHistoryData = historyEngine.GetLastHistoryData(_configuration.HistoryFolder);
                if (lastHistoryData.TrafficNodes.Any())
                {
                    Logger.Warn("Read Cache Data Problem, save last history ");
                    //Save this to Cache.
                    _trafficEngine.SaveCacheFile(lastHistoryData);
                    _trafficNodes = lastHistoryData.TrafficNodes;
                }
                else
                {
                    opStatus.Status = false;
                    opStatus.Message = "No Traffic History Data in Folder: [{0}].\n Please check Log Folder: [{0}]."
                        .FormatString(
                            _configuration.HistoryFolder,
                            _configuration.LogFolder
                        );
                    Logger.Error(opStatus.Message);
                }
            }
            if (!_trafficNodes.Any()) Logger.Error("If this is not first time call Repo. Contact to Foreshow with error Log.");

            // Need to Check any new Raw data.
            //update or get new .
            UpdateTrafficLog(async);
            //Already Load
            return opStatus;
        }

        #endregion InitializeTrafficLog
    }
}