// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.FET.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The fet socket trap repository.
    /// </summary>
    public class FetSocketTrapRepository : IFetSocketTrapRepository
    {
        /// <summary>
        /// The get all socket traps.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        public FetSocketTraps GetAllSocketTraps()
        {
            return GetAllSocketTraps(new FetSocketTrapFilter());
        }

        /// <summary>
        /// The get all socket traps.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        public FetSocketTraps GetAllSocketTraps(FetSocketTrapFilter filter)
        {
            var traps = GetCacheNodes();
            AsyncCompleted();
            return traps.Filter(filter);
        }

        /// <summary>
        /// The get node alert group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<FetSocketTrapGroupView> GetNodeAlertGroup()
        {
            return GetNodeAlertGroup(new FetSocketTrapFilter());
        }

        /// <summary>
        /// The get node alert group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<FetSocketTrapGroupView> GetNodeAlertGroup(FetSocketTrapFilter filter)
        {
            var traps = GetCacheNodes();
            var fetSocketViews =
                traps.Filter(filter)
                    .OrderBy(o => o.TimeStamp)
                    .GroupBy(g => new { g.Node, g.AlertGroup, g.AlertKey })
                    .Select(
                        g =>
                        new FetSocketTrapGroupView
                            {
                                Node = g.Key.Node, 
                                AlertGroup = g.Key.AlertGroup, 
                                AlertKey = g.Key.AlertKey, 
                                Count = g.Count(), 
                                FetSocketTraps = g.ToList().ToFetSocketTraps(), 
                                Severity = g.Last().Severity, 
                                TrapName = g.Last().TrapName
                            })
                    .ToList();
            AsyncCompleted();
            return fetSocketViews;
        }

        /// <summary>
        /// The update raw log.
        /// </summary>
        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<FetSocketTraps>();
            Logger.Debug("UpdateRawLog: Finish update raw Log");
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

        #region Initailize

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FetSocketTrapRepository));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// The _run update tasks.
        /// </summary>
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        /// <summary>
        /// The _trap engine.
        /// </summary>
        private readonly FetSocketTrapEngine _trapEngine;

        /// <summary>
        /// The _fet socket nodes.
        /// </summary>
        private FetSocketTraps _fetSocketNodes = new FetSocketTraps();

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapRepository"/> class.
        /// </summary>
        public FetSocketTrapRepository()
            : this(
                new LogFileConfiguration
                    {
                        LogFolder = @"FetSocketTrap", 
                        LogFileFilter = new List<string> { ".log" }, 
                        Delimiter = ";", 
                        HasHeaderRecord = false, 
                    })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FetSocketTrapRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }

            Logger.Debug("FetSocketTrapRepository: Call with Configuration Setting.");
            _configuration = configuration;
            _trapEngine = new FetSocketTrapEngine(_configuration);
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

        #endregion

        #region GetSocketTraps

        #region DataUpdate

        /// <summary>
        /// The get cache nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        private FetSocketTraps GetCacheNodes()
        {
            if (_fetSocketNodes.Any())
            {
                // Not First time. Already call updateLog
                return _fetSocketNodes;
            }

            _fetSocketNodes = _trapEngine.GetFetSocketTraps();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                // update or get new .
                UpdateFetSocketTrapsRawLog();
            }

            if (_fetSocketNodes.IsNull())
            {
                _fetSocketNodes = new FetSocketTraps();
            }

            return _fetSocketNodes;
        }

        /// <summary>
        /// The update fet socket traps raw log.
        /// </summary>
        /// <param name="async">
        /// The async.
        /// </param>
        private void UpdateFetSocketTrapsRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateFetSocketTrapsRawLog: Call Update FetSocket Traps Log with {0}".FormatString(
                    async ? "Async" : "normal"));
            if (async)
            {
                _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistoryAsync<FetSocketTraps>());
            }
            else
            {
                rawAsyncEngine.UpdateAllRawHistory<FetSocketTraps>();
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