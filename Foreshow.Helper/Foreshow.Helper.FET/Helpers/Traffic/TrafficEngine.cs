using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private readonly LogFileConfiguration _configuration;

        //https://msdn.microsoft.com/en-us/library/wkays279.aspx
        //private BackgroundWorker _updateTrafficRawWorker  = new BackgroundWorker();

        //public void UpdateRawData()
        //{
        //    InitializeUpdateWorker();
        //}

        //private void InitializeUpdateWorker()
        //{
        //    _updateTrafficRawWorker.DoWork += new DoWorkEventHandler(UpdateRaw_DoWork);
        //}

        //private void UpdateRaw_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    var trafficEngine = new TrafficEngine(_configuration);
        //    e.Result = trafficEngine.UpdateTrafficFromRaw();
        //}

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