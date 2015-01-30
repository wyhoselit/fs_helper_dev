using CsvHelper;
using Foreshow.Helper.FET.Model;
using System;
using System.Collections.Generic;
using System.IO;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(TrafficEngine));
        private readonly LogFileConfiguration _configuration;





        #region InitialTrafficEngine
        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        public TrafficEngine()
            : this(new LogFileConfiguration()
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
            this._configuration = configuration;
        }

        #endregion


    }
}