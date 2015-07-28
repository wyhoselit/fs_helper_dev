#region

using System;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

// ReSharper disable once CheckNamespace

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
                LogFormatType = LogFormatType.Overwrite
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