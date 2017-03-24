using System.Threading;
using Foreshow.Helper.Model;

namespace FsHelper.Netiq.Repository
{
    #region

    using System;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.DB;
    using Foreshow.Helper.Repository;

    using FsHelper.Netiq.Model;

    using log4net;

    #endregion

    public partial class NetiqRepository : RepositoryBase<NetiqDbContext>, INetiqRepository
    {
        //http://csharpindepth.com/Articles/General/Singleton.aspx
        //http://stackoverflow.com/questions/19995931/parallelize-multi-thread-a-singleton-object-method-call
        //private static readonly Lazy<NetiqRepository> repoLazy = new Lazy<NetiqRepository>(() => new NetiqRepository()); 
        //public static NetiqRepository Instance => repoLazy.Value;

        // static holder for instance, need to use lambda to enter code here
        //construct since constructor private
        //hanging?
        //private static Lazy<NetiqConfiguration> _netiqConfiguration;


        private NetiqConfiguration _netiqConfiguration;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        private TimeSpan _cacheTimeSpan;

        #region RepoInit

        public NetiqRepository()
            : this(new NetiqConfiguration())
        {
        }

        public NetiqRepository(NetiqConfiguration config)
        {
            if (config.IsNull())
            {
                Logger.Error("config is Null?");
                _repoOperationStatus.Add("config is null", new ArgumentNullException("Config not defined"));
                throw new ArgumentNullException("Config not defined");
            }
            
            _cacheTimeSpan = TimeSpan.FromSeconds(5);


            _netiqConfiguration =config;
            DataContext.ChangeDatabase(config.NetiqDb);

            //DataContext.ChangeConnectionString(config.NetiqDb.ToProviderSqlConnectionString());


            _netiqConfiguration.PropertyChanged += NetiqConfiguration_PropertyChanged;
        }

        private void NetiqConfiguration_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            //on property change. 
           if(e.PropertyName == "NetiqDb")
           {

                DataContext.ChangeDatabase(_netiqConfiguration.NetiqDb);
                Logger.Debug($"NetiqDb_PropertyChanged: {_netiqConfiguration.GetConfigId()}");
            }
        }

        public NetiqConfiguration NetiqConfiguration
        {
            get
            {
                return _netiqConfiguration;
            }
        }

        //public static DbConnection GetSqlDbConnection
        //{
        //    get
        //    {
        //        return new SqlConnection(_netiqConfiguration.NetiqDb.ToSqlConnectionString());
        //    }
        //}

        #endregion
    }
}