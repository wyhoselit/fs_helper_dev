namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    public partial class ScomEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ScomConfiguration _configuartion;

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
            this._configuartion = configuration;
        }

        public virtual ScomConfiguration Configuration
        {
            get
            {
                return this._configuartion;
            }
        }
    }
}