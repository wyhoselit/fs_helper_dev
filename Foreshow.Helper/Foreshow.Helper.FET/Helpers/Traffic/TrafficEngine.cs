using System;
using Foreshow.Helper.FET.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers.Traffic
{
    public class TrafficEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private readonly LogFileConfiguration _configuration;

        #region InitialTrafficEngine

        public TrafficEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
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