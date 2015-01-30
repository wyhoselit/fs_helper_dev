using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Windows;
using log4net;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : ITrafficRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(TrafficRepository));

        private readonly LogFileConfiguration _configuration;
        private TrafficNodes _trafficNodes = new TrafficNodes();
        private readonly List<string> _sucessFiles = new List<string>();
        private List<string> _errorFiles = new List<string>();

        private readonly TrafficEngine _trafficEngine;

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #region Initialize TrafficRepository

        public TrafficRepository()
            : this(new LogFileConfiguration()
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            _trafficEngine = new TrafficEngine(_configuration);
            InitialTrafficLog();
        }

        public TrafficRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            this._configuration = configuration;
            _trafficEngine = new TrafficEngine(configuration);
        }

        #endregion Initialize TrafficRepository

        #region InitializeTrafficLog

        private OperationStatus InitialTrafficLog()
        {
            var opStatus = new OperationStatus { Status = true };
            {
                Logger.Debug("trafficNodes not in memory.");
                if (File.Exists(_configuration.CacheName))
                {
                    //get from cache.
                    //deserialize
                    var async = false;
                    try
                    {
                        //in bad format .

                        var trafficCache = _trafficEngine.GetCacheFile(_configuration.CacheName);

                        _trafficNodes = trafficCache.TrafficNodes;

                        Logger.Info("cache Info \n{0}".FormatString(
                            trafficCache.Summary
                            ));
                        async = (_trafficNodes.Count != 0);
                    }
                    catch (Exception exp)
                    {
                        Logger.Error("Read Cache Error. ", exp);
                    }

                    //update or get new .
                    UpdateTrafficLog(async);
                }
                else
                {
                    // May be First Time we need to parse data.
                    UpdateTrafficLog(false);
                }
            }
            //No Data?
            if (_trafficNodes.IsNull() || _trafficNodes.Count == 0)
            {
                var historyEngine = new TrafficHistoryEngine(_configuration);
                var lastHistoryData = historyEngine.GetLastHistoryData();
                _trafficNodes = lastHistoryData.TrafficNodes;

                if (_trafficNodes.Count == 0)
                {
                    opStatus.Status = false;
                    opStatus.Message = "No Traffic Data. Please check Log Folder.";
                    Logger.Error(opStatus.Message);
                }
            }
            //Already Load
            return opStatus;
        }

        #endregion InitializeTrafficLog


        public delegate void Func();

        #region UpdateTrafficLog

        public void UpdateTrafficLog(bool async = true)
        {
            Logger.Debug("Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));
            // http://stackoverflow.com/questions/5290690/creating-a-new-background-thread-each-time-i-invoke-specific-method
            Func updateTraffic = () =>
            {
                var opStatus = new OperationStatus { Status = true };
                opStatus.Stopwatch.Start();

                var allTrafficData = _trafficEngine.UpdateTrafficFromRaw();
                _trafficNodes = allTrafficData.ToGroupByNodeId();

                opStatus.Stopwatch.Stop();
                Logger.Debug("UpdateTrafficLog span: {0}".FormatString(
                        opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                    ));
                
            };
            if (async)
            {
                Logger.Debug("Start UpdateTrafficLog Async");
                AsyncCallback callbackFunction = ar =>
                {
                    //Excuted when update  complete.
                    Logger.Debug("UpdateTrafficLog Async Complete.");
                };
                updateTraffic.BeginInvoke(callbackFunction, null);
            }
            else
            {
                updateTraffic();
            }
        }

 
        #endregion UpdateTrafficLog



        #region Call Method

        public List<TrafficGroupIDListView> GetTrafficGroupIDList()
        {
            Logger.Debug("Call GetTrafficGroupIDList");

            var opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.GroupBy(g => g.GroupId)
                    .Select(g => new TrafficGroupIDListView()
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


        public List<TrafficGroupView> GetTrafficGroup()
        {
            throw new NotImplementedException();
        }

        public List<TrafficGroupIDListView> GetTrafficGroupSummary()
        {
            throw new NotImplementedException();
        }
    }
}