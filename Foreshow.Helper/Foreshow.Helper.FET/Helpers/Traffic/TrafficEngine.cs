#region

using System;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

// ReSharper disable once CheckNamespace

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficEngine
    {
        public TrafficNodes GetTrafficNodes()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<TrafficNodes>();
            return logLastHistory.Data as TrafficNodes;
        }

        #region InitialTrafficEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private readonly LogFileConfiguration _configuration;


        public TrafficEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic"
            })
        {
        }

        public TrafficEngine(LogFileConfiguration configuration)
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

        #endregion InitialTrafficEngine
    }
}