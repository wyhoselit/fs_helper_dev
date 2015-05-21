#region

using System;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public class FetSocketCountEngine
    {
        public FetSocketCounts GetFetSocketCounts()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<FetSocketCounts>();
            return logLastHistory.Data as FetSocketCounts;
        }

        #region InitialFetSocketCountEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketTrapEngine));
        private readonly LogFileConfiguration _configuration;


        public FetSocketCountEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "FetSocketCount",
                Delimiter = ";"
            })
        {
        }

        public FetSocketCountEngine(LogFileConfiguration configuration)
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

        #endregion InitialFetSocketCountEngine
    }
}