// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCountRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count repository.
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
    /// The fet socket count repository.
    /// </summary>
    public class FetSocketCountRepository : IFetSocketCountRepository
    {
        /// <summary>
        /// The get all fet socket counts.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        public FetSocketCounts GetAllFetSocketCounts()
        {
            return GetAllFetSocketCounts(new FetSocketCountFilter());
        }

        /// <summary>
        /// The get all fet socket counts.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        public FetSocketCounts GetAllFetSocketCounts(FetSocketCountFilter filter)
        {
            var counts = GetCacheNodes();
            AsyncCompleted();
            return counts.Filter(filter);
        }

        /// <summary>
        /// The get initial col group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<FetSocketCountGroupView> GetInitialColGroup()
        {
            return GetInitialColGroup(new FetSocketCountFilter());
        }

        /// <summary>
        /// The get initial col group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<FetSocketCountGroupView> GetInitialColGroup(FetSocketCountFilter filter)
        {
            var counts = GetCacheNodes();
            AsyncCompleted();
            var fetCountViews =
                counts.Filter(filter)
                    .OrderBy(o => o.TimeStamp)
                    .GroupBy(g => new { g.Initial, g.Col1 })
                    .Select(
                        g =>
                        new FetSocketCountGroupView
                            {
                                Initial = g.Key.Initial, 
                                Col1 = g.Key.Col1, 
                                Count = g.Count(), 
                                FetSocketCounts = g.ToList().ToFetSocketCounts(), 
                            })
                    .ToList();
            return fetCountViews;
        }

        /// <summary>
        /// The update raw log.
        /// </summary>
        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<FetSocketCounts>();
            Logger.Debug("UpdateTrafficRawLog: Finish update raw Log");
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
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FetSocketCountRepository));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// The _count engine.
        /// </summary>
        private readonly FetSocketCountEngine _countEngine;

        /// <summary>
        /// The _run update tasks.
        /// </summary>
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();

        /// <summary>
        /// The _fet socket counts.
        /// </summary>
        private FetSocketCounts _fetSocketCounts = new FetSocketCounts();

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountRepository"/> class.
        /// </summary>
        public FetSocketCountRepository()
            : this(
                new LogFileConfiguration
                    {
                        LogFolder = @"FetSocketCount", 
                        LogFileFilter = new List<string> { ".log" }, 
                        Delimiter = ";", 
                        HasHeaderRecord = false, 
                    })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FetSocketCountRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }

            Logger.Debug("FetSocketTrapRepository: Call with Configuration Setting.");
            _configuration = configuration;
            _countEngine = new FetSocketCountEngine(_configuration);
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

        #region DataUpdate

        /// <summary>
        /// The get cache nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        private FetSocketCounts GetCacheNodes()
        {
            if (_fetSocketCounts.Any())
            {
                // Not First time. Already call updateLog
                return _fetSocketCounts;
            }

            _fetSocketCounts = _countEngine.GetFetSocketCounts();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                // update or get new .
                UpdateFetSocketCountRawLog();
            }

            if (_fetSocketCounts.IsNull())
            {
                _fetSocketCounts = new FetSocketCounts();
            }

            return _fetSocketCounts;
        }

        /// <summary>
        /// The update fet socket count raw log.
        /// </summary>
        /// <param name="async">
        /// The async.
        /// </param>
        private void UpdateFetSocketCountRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateFetSocketCountRawLog: Call Update FetSocket Traps Log with {0}".FormatString(
                    async ? "Async" : "normal"));
            if (async)
            {
                _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistoryAsync<FetSocketCounts>());
            }
            else
            {
                rawAsyncEngine.UpdateAllRawHistory<FetSocketCounts>();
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
    }
}