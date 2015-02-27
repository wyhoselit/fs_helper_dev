using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficEngine
    {

        public TrafficNodes GetTrafficNodes()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<TrafficNodes>();
            return logLastHistory.Data as TrafficNodes;

            Logger.Debug("GetTrafficNodes: trafficNodes From Cache.");
            TrafficNodes trafficNodes = GetLastHistoryData();
            if (!trafficNodes.Any())
            {
                    Logger.Debug("GetTrafficNodes: trafficNodes From Raw.");
                    trafficNodes = GetRawData();
                
            }
            return trafficNodes;
        }

        private TrafficNodes GetRawData()
        {
            var trafficRawAsyncEngine = new TrafficRawAsyncEngine(_configuration);
            Logger.Debug("GetRawData: ");

            var tasks = new List<Task<TrafficNodes>>
            {
                trafficRawAsyncEngine.TrafficNodesFromRawSaveHistory()
            };

            return tasks.First().Result;

        }
        private TrafficNodes GetLastHistoryData()
        {
            var trafficNodes = new TrafficNodes();
            var historyEngine = new TrafficHistoryEngine(_configuration);
            trafficNodes = historyEngine.GetLastNodesData(_configuration.CacheFolder);

            if (!trafficNodes.Any())
            {
                Logger.Warn("GetLastHistoryData: May be Read Cache Data Problem, save last history ");
                
                trafficNodes = historyEngine.GetLastNodesData(_configuration.HistoryFolder);
                if (trafficNodes.Any())
                {
                    this.SaveCacheFile(trafficNodes.ToTrafficNodeHistory());
                }
                else
                {
                    var message = "GetLastHistoryData: No Traffic History Data in Folder:\n [{0}].\n Please check Log Folder: [{0}]."
                    .FormatString(
                        _configuration.HistoryFolder,
                        _configuration.LogFolderInformation()
                    );
                    Logger.Error(message);
                }
            }

            return trafficNodes;
        }
        
        #region InitialTrafficEngine


        private static readonly ILog Logger = LogManager.GetLogger(typeof(TrafficEngine));
        private readonly LogFileConfiguration _configuration;


        public TrafficEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
        }

        public TrafficEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion InitialTrafficEngine
    }
}