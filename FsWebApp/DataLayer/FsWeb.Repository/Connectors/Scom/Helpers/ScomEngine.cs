using System;
using System.Reflection;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using log4net;

namespace FsWeb.Repository.Scom.Helpers
{
    #region

    

    #endregion

    public partial class ScomEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ScomConfiguration _configuration;
        private static readonly object _cacheLockObject = new object();
        private static readonly InMemoryCache _cacheMemory = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        public ScomEngine()
            : this(new ScomConfiguration())
        {
        }

        public ScomEngine(ScomConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("Configuration is null?");
                throw new ArgumentException("Configuration null");
            }
            
            _configuration = configuration;
        }

        public virtual ScomConfiguration Configuration
        {
            get { return _configuration; }
        }
    }
}