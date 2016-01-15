using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Repository.Helper.Scom
{
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Repository;
    using FSHelper.Scom.Repository.Model;

    using global::FsDashboard.Repository.Models;

    using log4net;

    public class ScomEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ScomConfiguration _configuartion;

        
        public FsDbPerformanceList GetAllScomPerformance(ScomPerformanceDataFilter filter)
        {
            using (var scomRepo = new ScomRepository(_configuartion))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filter);
                return scomPerfData.ToFsDbPerformanceList(_configuartion);
              }
        }


        public ScomEngine()
            :this(new ScomConfiguration())
        {}

        public ScomEngine(ScomConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("Configuration is null?");
                throw new ArgumentException("Configuration null");
            }
            _configuartion = configuration;

        }

        public virtual ScomConfiguration Configuration
        {
            get
            {
                return _configuartion;
                
            }
        }
    }
}
