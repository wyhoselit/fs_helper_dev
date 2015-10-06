#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET
{
    public class FetSocketCountRepository : IFetSocketCountRepository
    {
        public FetSocketCounts GetAllFetSocketCounts()
        {
            return GetAllFetSocketCounts(new FetSocketCountFilter());
        }

        public FetSocketCounts GetAllFetSocketCounts(FetSocketCountFilter filter)
        {
            var counts = GetCacheNodes();
            AsyncCompleted();
            return counts.Filter(filter);
        }

        public List<FetSocketCountGroupView> GetInitialColGroup()
        {
            return GetInitialColGroup(new FetSocketCountFilter());
        }

        public List<FetSocketCountGroupView> GetInitialColGroup(FetSocketCountFilter filter)
        {
            var counts = GetCacheNodes();
            AsyncCompleted();
            var fetCountViews = counts.Filter(filter)
                .OrderBy(o => o.TimeStamp)
                .GroupBy(g => new
                {
                    g.Initial,
                    g.Col1
                }
                ).Select(g => new FetSocketCountGroupView
                {
                    Initial = g.Key.Initial,
                    Col1 = g.Key.Col1,
                    Count = g.Count(),
                    FetSocketCounts = g.ToList().ToFetSocketCounts(),
                }).ToList();
            return fetCountViews;
        }

        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<FetSocketCounts>();
            Logger.Debug("UpdateTrafficRawLog: Finish update raw Log");
        }

        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }

        #region Initailize

        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketCountRepository));
        private readonly LogFileConfiguration _configuration;
        private readonly FetSocketCountEngine _countEngine;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();
        private FetSocketCounts _fetSocketCounts = new FetSocketCounts();

        public FetSocketCountRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = @"FetSocketCount",
                LogFileFilter = new List<string> {".log"},
                Delimiter = ";",
                HasHeaderRecord = false,
            })
        {
        }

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

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion

        #region DataUpdate

        private FetSocketCounts GetCacheNodes()
        {
            if (_fetSocketCounts.Any())
            {
                //Not First time. Already call updateLog
                return _fetSocketCounts;
            }

            _fetSocketCounts = _countEngine.GetFetSocketCounts();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                //update or get new .
                UpdateFetSocketCountRawLog();
            }
            if (_fetSocketCounts.IsNull()) _fetSocketCounts = new FetSocketCounts();
            return _fetSocketCounts;
        }

        private void UpdateFetSocketCountRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateFetSocketCountRawLog: Call Update FetSocket Traps Log with {0}".FormatString(async
                    ? "Async"
                    : "normal"));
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

        private void AsyncCompleted()
        {
            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion
    }
}