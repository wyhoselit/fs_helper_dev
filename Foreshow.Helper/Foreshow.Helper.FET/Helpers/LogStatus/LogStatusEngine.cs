using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using Foreshow.Helper.FET.Helpers.LogStatus;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class LogStatusEngine
    {
        public LogStatusNodes GetLogStatusNodes()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<LogStatusNodes>();
            return logLastHistory.Data as LogStatusNodes;

        }

        #region InitialLogStatusEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogStatusEngine));
        private readonly LogFileConfiguration _configuration;


        public LogStatusEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
        }

        public LogStatusEngine(LogFileConfiguration configuration)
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

        #endregion InitialLogStatusEngine
    }
}