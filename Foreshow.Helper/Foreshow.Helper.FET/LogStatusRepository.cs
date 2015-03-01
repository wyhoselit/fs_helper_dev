using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;
using log4net.Repository.Hierarchy;

namespace Foreshow.Helper.FET
{
    public class LogStatusRepository
    {
        

        public LogStatusNodes GetAllList()
        {
            return GetAllList(new LogStatusFilter());
        }

        public LogStatusNodes GetAllList(LogStatusFilter filter)
        {
            LogStatusNodes nodes = GetCacheNodes();

            return nodes.Filter(filter);
        }

        public List<TypeView> GetTypeGroup()
        {
            return GetTypeGroup(new LogStatusFilter());
        }

        public List<TypeView> GetTypeGroup(LogStatusFilter filter)
        {
            LogStatusNodes nodes = GetCacheNodes();


            List<TypeView> logTypeViews = nodes.Filter(filter)
                .GroupBy(g => g.LogType)
                .Select(g => new TypeView
                {
                    LogType = g.Key,
                    Count = g.Count(),
                    LogStatusNodes = g.ToList(),
                }
                ).ToList();

            return logTypeViews;
        }

        public List<TypeStatusView> GetTypeStatusGroup()
        {
            return GetTypeStatusGroup(new LogStatusFilter());
        }

        public List<TypeStatusView> GetTypeStatusGroup(LogStatusFilter filter)
        {
            LogStatusNodes nodes = GetCacheNodes();

            //http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            List<TypeStatusView> typeStatusViews = nodes.Filter(filter)
                .GroupBy(g => new {g.LogType, g.Status})
                .Select(g => new TypeStatusView
                {
                    LogType = g.Key.LogType,
                    Status = g.Key.Status,
                    Count = g.Count(),
                    LogStatusNodes = g.ToList(),
                }
                ).ToList();

            return typeStatusViews;
        }

        
        #region Initailize

        private readonly LogFileConfiguration _configuration;
        private LogStatusNodes _logStatusNodes = new LogStatusNodes();
        private string _logStatusLogFile = "LogStatusLogConfig.conf";
        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusRepository));
        List<Task<LogStatusNodes>> _runUpdateTasks = new List<Task<LogStatusNodes>>();
        private readonly LogStatusEngine _logStatusEngine;

        private void SetLogStatusLogFile()
        {
            Logger.Debug("SetLogStatusLogFile: Set Log Config Location.");
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _logStatusLogFile = Path.Combine(appBaseDir, _logStatusLogFile);
        }

        public LogStatusRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
            _logStatusEngine = new LogStatusEngine(_configuration);
            Logger.Debug("LogStatusRepository: Default Call.");
            SetLogStatusLogFile();
            if (File.Exists(_logStatusLogFile))
            {
                var savedConfig = _logStatusLogFile.ReadJsonFile<LogFileConfiguration>();
                if (savedConfig.IsNotNull()) _configuration = savedConfig;
            }

        }

        public LogStatusRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }
            Logger.Debug("LogStatusRepository: Call with Configuration Setting.");

            _configuration = configuration;
            SetLogStatusLogFile();
            _configuration.WriteJsonFile(_logStatusLogFile, jsonFormat: JsonFormatting.Indented);

            _logStatusEngine = new LogStatusEngine(_configuration);

        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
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
                //UpdateTrafficRawLog(true);
            }
            if (_logStatusNodes.IsNull()) _logStatusNodes = new LogStatusNodes();
            return _logStatusNodes;
        }

        #endregion

        #endregion
    }
}