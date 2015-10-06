#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET
{
    public class LogStatusRepository : ILogStatusRepository
    {
        public LogStatusNodes GetAllLogStatusNodes()
        {
            return GetAllLogStatusNodes(new LogStatusFilter());
        }

        public LogStatusNodes GetAllLogStatusNodes(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();
            AsyncCompleted();
            return nodes.Filter(filter);
        }

        public List<LogStatusGroupView> GetTypeGroup()
        {
            return GetTypeGroup(new LogStatusFilter());
        }

        public List<LogStatusGroupView> GetTypeGroup(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();


            var logTypeViews = nodes.Filter(filter)
                .GroupBy(g => g.LogType)
                .Select(g => new LogStatusGroupView
                {
                    LogType = g.Key,
                    Count = g.Count(),
                    Hostnames = g.Select(h => h.HostName).Distinct().ToList(),
                    LogStatusNodes = g.ToList().ToLogStatusNodes(),
                }
                ).ToList();
            AsyncCompleted();
            return logTypeViews;
        }

        public List<LogStatusGroupView> GetTypeStatusGroup()
        {
            return GetTypeStatusGroup(new LogStatusFilter());
        }


        public List<LogStatusGroupView> GetTypeStatusGroup(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();

            //http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            var typeStatusViews = nodes.Filter(filter)
                .GroupBy(g => new {g.LogType, g.Status})
                .Select(g => new LogStatusGroupView
                {
                    LogType = g.Key.LogType,
                    Status = g.Key.Status,
                    Count = g.Count(),
                    Hostnames = g.Select(h => h.HostName).Distinct().ToList(),
                    LogStatusNodes = g.ToList().ToLogStatusNodes(),
                }
                ).ToList();
            AsyncCompleted();
            return typeStatusViews;
        }

        public List<LogStatusGroupView> GetTypeDescription2Group()
        {
            return GetTypeDescription2Group(
                new LogStatusFilter());
        }

        public List<LogStatusGroupView> GetTypeDescription2Group(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();

            //http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            var typeStatusViews = nodes.Filter(filter)
                .GroupBy(g => new {g.LogType, g.Description2})
                .Select(g => new LogStatusGroupView
                {
                    LogType = g.Key.LogType,
                    Description2 = g.Key.Description2,
                    Count = g.Count(),
                    Hostnames = g.Select(h => h.HostName).Distinct().ToList(),
                    LogStatusNodes = g.ToList().ToLogStatusNodes(),
                }
                ).ToList();
            AsyncCompleted();
            return typeStatusViews;
        }

        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }

        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<LogStatusNodes>();
            Logger.Debug("UpdateTrafficRawLog: Finish update raw Log");
        }

        #region Initailize

        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogStatusRepository));
        private readonly LogFileConfiguration _configuration;
        private readonly LogStatusEngine _logStatusEngine;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();
        private string _logStatusLogFile = "LogStatusLogConfig.conf";
        private LogStatusNodes _logStatusNodes = new LogStatusNodes();

        public LogStatusRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.Overwrite
            })
        {
        }

        public LogStatusRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }
            Logger.Debug("LogStatusRepository: Call with Configuration Setting.");
            _configuration = configuration;
            _logStatusEngine = new LogStatusEngine(_configuration);
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        private void SetLogStatusLogFile()
        {
            Logger.Debug("SetLogStatusLogFile: Set Log Config Location.");
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _logStatusLogFile = Path.Combine(appBaseDir, _logStatusLogFile);
        }

        #endregion

        #region GetNodes

        #region DataUpdate

        private LogStatusNodes GetCacheNodes()
        {
            if (_logStatusNodes.Any())
            {
                //Not First time. Already call updateLog
                return _logStatusNodes;
            }

            _logStatusNodes = _logStatusEngine.GetLogStatusNodes();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                //update or get new .
                UpdateLogStatusRawLog();
            }
            if (_logStatusNodes.IsNull()) _logStatusNodes = new LogStatusNodes();
            return _logStatusNodes;
        }

        private void UpdateLogStatusRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateLogStatusRawLog: Call Update LogStatus Log with {0}".FormatString(async ? "Async" : "normal"));
            if (async)
            {
                _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistoryAsync<LogStatusNodes>());
            }
            else
            {
                rawAsyncEngine.UpdateAllRawHistory<LogStatusNodes>();
                AsyncCompleted();
            }
        }


        private void AsyncCompleted()
        {
            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion

        #endregion
    }
}