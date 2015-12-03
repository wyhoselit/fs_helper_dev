// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The log status repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Repository;

    using log4net;

    #endregion

    /// <summary>
    /// The log status repository.
    /// </summary>
    public class LogStatusRepository : ILogStatusRepository
    {
        /// <summary>
        /// The get all log status nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        public LogStatusNodes GetAllLogStatusNodes()
        {
            return GetAllLogStatusNodes(new LogStatusFilter());
        }

        /// <summary>
        /// The get all log status nodes.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        public LogStatusNodes GetAllLogStatusNodes(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();
            AsyncCompleted();
            return nodes.Filter(filter);
        }

        /// <summary>
        /// The get type group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeGroup()
        {
            return GetTypeGroup(new LogStatusFilter());
        }

        /// <summary>
        /// The get type group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeGroup(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();

            var logTypeViews =
                nodes.Filter(filter)
                    .GroupBy(g => g.LogType)
                    .Select(
                        g =>
                        new LogStatusGroupView
                            {
                                LogType = g.Key, 
                                Count = g.Count(), 
                                Hostnames = g.Select(h => h.HostName).Distinct().ToList(), 
                                LogStatusNodes = g.ToList().ToLogStatusNodes(), 
                            })
                    .ToList();
            AsyncCompleted();
            return logTypeViews;
        }

        /// <summary>
        /// The get type status group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeStatusGroup()
        {
            return GetTypeStatusGroup(new LogStatusFilter());
        }

        /// <summary>
        /// The get type status group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeStatusGroup(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();

            // http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            var typeStatusViews =
                nodes.Filter(filter)
                    .GroupBy(g => new { g.LogType, g.Status })
                    .Select(
                        g =>
                        new LogStatusGroupView
                            {
                                LogType = g.Key.LogType, 
                                Status = g.Key.Status, 
                                Count = g.Count(), 
                                Hostnames = g.Select(h => h.HostName).Distinct().ToList(), 
                                LogStatusNodes = g.ToList().ToLogStatusNodes(), 
                            })
                    .ToList();
            AsyncCompleted();
            return typeStatusViews;
        }

        /// <summary>
        /// The get type description 2 group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeDescription2Group()
        {
            return GetTypeDescription2Group(new LogStatusFilter());
        }

        /// <summary>
        /// The get type description 2 group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LogStatusGroupView> GetTypeDescription2Group(LogStatusFilter filter)
        {
            var nodes = GetCacheNodes();

            // http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            var typeStatusViews =
                nodes.Filter(filter)
                    .GroupBy(g => new { g.LogType, g.Description2 })
                    .Select(
                        g =>
                        new LogStatusGroupView
                            {
                                LogType = g.Key.LogType, 
                                Description2 = g.Key.Description2, 
                                Count = g.Count(), 
                                Hostnames = g.Select(h => h.HostName).Distinct().ToList(), 
                                LogStatusNodes = g.ToList().ToLogStatusNodes(), 
                            })
                    .ToList();
            AsyncCompleted();
            return typeStatusViews;
        }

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
        /// The update raw log.
        /// </summary>
        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateTrafficRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<LogStatusNodes>();
            Logger.Debug("UpdateTrafficRawLog: Finish update raw Log");
        }

        #region Initailize

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusRepository));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// The _log status engine.
        /// </summary>
        private readonly LogStatusEngine _logStatusEngine;

        /// <summary>
        /// The _run update tasks.
        /// </summary>
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        /// <summary>
        /// The _log status log file.
        /// </summary>
        private string _logStatusLogFile = "LogStatusLogConfig.conf";

        /// <summary>
        /// The _log status nodes.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        /// Initializes a new instance of the <see cref="LogStatusRepository"/> class.
        /// </summary>
        public LogStatusRepository()
            : this(new LogFileConfiguration { LogFolder = "LogStatus", LogFormatType = LogFormatType.Overwrite })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogStatusRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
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
        /// The set log status log file.
        /// </summary>
        private void SetLogStatusLogFile()
        {
            Logger.Debug("SetLogStatusLogFile: Set Log Config Location.");
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _logStatusLogFile = Path.Combine(appBaseDir, _logStatusLogFile);
        }

        #endregion

        #region GetNodes

        #region DataUpdate

        /// <summary>
        /// The get cache nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        private LogStatusNodes GetCacheNodes()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var logStatusNodes = _logStatusEngine.GetLogStatusNodes();
                        //if (_configuration.UpdateLogOnCall)
                        //{
                            // Need to Check any new Raw data.
                            // update or get new .
                            UpdateLogStatusRawLog();
                        //}
                        return logStatusNodes;
                    },
                this.GetType().FullName + _configuration.LogFolder,
                TimeSpan.FromMinutes(1));
        }

        /// <summary>
        /// The update log status raw log.
        /// </summary>
        /// <param name="async">
        /// The async.
        /// </param>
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

        /// <summary>
        /// The async completed.
        /// </summary>
        private void AsyncCompleted()
        {
            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion

        #endregion
    }
}