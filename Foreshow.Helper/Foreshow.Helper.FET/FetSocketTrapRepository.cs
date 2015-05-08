using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using log4net;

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

        
        #region Initailize

        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketTrapRepository));
        private readonly LogFileConfiguration _configuration;
        private readonly FetSocketTrapEngine _trapEngine;
        private readonly List<Task<LogHistory>> _runUpdateTasks = new List<Task<LogHistory>>();
        private FetSocketTraps _fetSocketNodes = new FetSocketTraps();

        public FetSocketTrapRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = @"FetSocketTrap",
                LogFileFilter = new List<string> { ".log" },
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

        private void UpdateFetSocketTrapsRawLog(bool async = true)
        {
            var rawAsyncEngine = new RawAsyncEngine(_configuration);
            Logger.Debug(
                "UpdateFetSocketTrapsRawLog: Call Update FetSocket Traps Log with {0}".FormatString(async ? "Async" : "normal"));

            _runUpdateTasks.Add(rawAsyncEngine.UpdateAllRawHistoryAsync<FetSocketTraps>());
            if (!async)
            {
                //Need to wait?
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
