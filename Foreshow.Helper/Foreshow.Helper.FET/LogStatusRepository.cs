using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Foreshow.Helper.FET
{
    public class LogStatusRepository
    {
        private readonly LogFileConfiguration _configuration;
        private readonly List<LogStatusNode> _logStatusNodes = new List<LogStatusNode>();

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        public LogStatusRepository()
            : this(new LogFileConfiguration()
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
        }

        public LogStatusRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }
            this._configuration = configuration;
        }

        public OperationStatus LogFileManagement()
        {
            var opStatus = new OperationStatus { Status = true };
            IFileHelper fileHelper = new FileHelper();
            var currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder, _configuration.LogFileFilter);
            foreach (var currentLog in currentLogs)
            {
                var currentLogFile = currentLog.GetFileName();

                var parseOptStatus = ParseLogStatus(Path.Combine(_configuration.LogFolder, currentLogFile));
            }
            return opStatus;
        }

        private OperationStatus ParseLogStatus(string fileName)
        {
            var opStatus = new OperationStatus { Status = true };
            var engine = new LogStatusEngine();
            try
            {
                _logStatusNodes.AddRange(engine.GetLogStatusNode(fileName));
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Error Parsing File {0} ".FormatString(fileName), exp);
            }
            return opStatus;
        }

        public List<LogStatusNode> GetAllList()
        {
            return GetAllList(new LogStatusFilter());
        }

        public List<LogStatusNode> GetAllList(LogStatusFilter filter)
        {
            if (_logStatusNodes.Count == 0)
            {
                LogFileManagement();
            }

            return _logStatusNodes.Filter(filter);
        }

        public List<TypeView> GetTypeGroup()
        {
            return GetTypeGroup(new LogStatusFilter());
        }

        public List<TypeView> GetTypeGroup(LogStatusFilter filter)
        {
            if (_logStatusNodes.Count == 0)
            {
                LogFileManagement();
            }

            var logTypeViews = _logStatusNodes.Filter(filter)
                .GroupBy(g => g.LogType)
                .Select(g => new TypeView()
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
            if (_logStatusNodes.Count == 0)
            {
                LogFileManagement();
            }
            //http://stackoverflow.com/questions/3360772/linq-contains-case-insensitive
            var typeStatusViews = _logStatusNodes.Filter(filter)
                .GroupBy(g => new { g.LogType, g.Status })
                .Select(g => new TypeStatusView()
                {
                    LogType = g.Key.LogType,
                    Status = g.Key.Status,
                    Count = g.Count(),
                    LogStatusNodes = g.ToList(),
                }
                ).ToList();

            return typeStatusViews;
        }
    }
}