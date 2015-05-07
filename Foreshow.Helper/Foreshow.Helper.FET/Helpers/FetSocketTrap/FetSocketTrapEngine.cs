using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using log4net;
using log4net.Repository.Hierarchy;

namespace Foreshow.Helper.FET.Helpers
{
    public class FetSocketTrapEngine
    {
        public FetSocketTraps GetFetSocketTraps()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<FetSocketTraps>();
            return logLastHistory.Data as FetSocketTraps;
        }

        #region InitialFetSocketTrapEngine
        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketTrapEngine));
        private readonly LogFileConfiguration _configuration;


        public FetSocketTrapEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "FetSocketTrap",
                Delimiter = ";"
            })
        {
        }

        public FetSocketTrapEngine(LogFileConfiguration configuration)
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
