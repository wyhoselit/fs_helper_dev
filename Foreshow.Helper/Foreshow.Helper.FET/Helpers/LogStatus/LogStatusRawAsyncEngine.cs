using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers.LogStatus
{

    public class LogStatusRawAsyncEngine
    {

        

        #region InitialLogStatusRawAsyncEngine

        public LogStatusRawAsyncEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
            
        }

        public LogStatusRawAsyncEngine(LogFileConfiguration configuration)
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

        #endregion TrafficLogStatusRawAsyncEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusRawAsyncEngine));
        private readonly LogFileConfiguration _configuration;
           
    }
}
