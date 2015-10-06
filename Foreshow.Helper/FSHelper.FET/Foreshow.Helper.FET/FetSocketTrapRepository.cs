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
    public class FetSocketTrapRepository : IFetSocketTrapRepository
    {
        public FetSocketTraps GetAllSocketTraps()
        {
            return GetAllSocketTraps(new FetSocketTrapFilter());
        }

        public FetSocketTraps GetAllSocketTraps(FetSocketTrapFilter filter)
        {
            var traps = GetCacheNodes();
            AsyncCompleted();
            return traps.Filter(filter);
        }

        public List<FetSocketTrapGroupView> GetNodeAlertGroup()
        {
            return GetNodeAlertGroup(new FetSocketTrapFilter());
        }

        public List<FetSocketTrapGroupView> GetNodeAlertGroup(FetSocketTrapFilter filter)
        {
            var traps = GetCacheNodes();
            var fetSocketViews = traps.Filter(filter)
                .OrderBy(o => o.TimeStamp)
                .GroupBy(g => new
                {
                    g.Node,
                    g.AlertGroup,
                    g.AlertKey
                })
                .Select(g => new FetSocketTrapGroupView
                {
                    Node = g.Key.Node,
                    AlertGroup = g.Key.AlertGroup,
                    AlertKey = g.Key.AlertKey,
                    Count = g.Count(),
                    FetSocketTraps = g.ToList().ToFetSocketTraps(),
                    Severity = g.Last().Severity,
                    TrapName = g.Last().TrapName
                }).ToList();
            AsyncCompleted();
            return fetSocketViews;
        }


        public void UpdateRawLog()
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug("UpdateRawLog: Start Update Raw Log");
            rawAsyncEngine.UpdateAllRawHistory<FetSocketTraps>();
            Logger.Debug("UpdateRawLog: Finish update raw Log");
        }

        public string CleanLogFolder()
        {
            Logger.Debug("CleanLogFolder: Call");
            return _configuration.CleanLogFolder();
        }

        #region Initailize

        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketTrapRepository));
        private readonly LogFileConfiguration _configuration;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();
        private readonly FetSocketTrapEngine _trapEngine;
        private FetSocketTraps _fetSocketNodes = new FetSocketTraps();

        public FetSocketTrapRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = @"FetSocketTrap",
                LogFileFilter = new List<string> {".log"},
                Delimiter = ";",
                HasHeaderRecord = false,
            })
        {
        }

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

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion

        #region GetSocketTraps

        #region DataUpdate

        private FetSocketTraps GetCacheNodes()
        {
            if (_fetSocketNodes.Any())
            {
                //Not First time. Already call updateLog
                return _fetSocketNodes;
            }

            _fetSocketNodes = _trapEngine.GetFetSocketTraps();

            if (_configuration.UpdateLogOnCall)
            {
                // Need to Check any new Raw data.
                //update or get new .
                UpdateFetSocketTrapsRawLog();
            }
            if (_fetSocketNodes.IsNull()) _fetSocketNodes = new FetSocketTraps();
            return _fetSocketNodes;
        }

        private void UpdateFetSocketTrapsRawLog(bool async = false)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateFetSocketTrapsRawLog: Call Update FetSocket Traps Log with {0}".FormatString(async
                    ? "Async"
                    : "normal"));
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

        private void AsyncCompleted()
        {
            Logger.Debug("AsyncCompleted: waiting for task done.");
            Task.WhenAll(_runUpdateTasks).Wait();
        }

        #endregion

        #endregion
    }
}