using System;
using System.ComponentModel;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository;
using FsHelper.Netiq.Model;
using log4net;

namespace FsHelper.Netiq.Repository
{

    #region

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


        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private ICache _cacheData;
        private readonly TimeSpan _cacheTimeSpan;

        #region RepoInit

        public NetiqRepository()
            : this(new NetiqConfiguration())
        {
        }
        public NetiqRepository(NetiqConfiguration config)
            : this(config, new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"))
        {
        }
        public NetiqRepository(NetiqConfiguration config, ICache memCache)
        {
            if (config.IsNull())
            {
                Logger.Error("config is Null?");
                _repoOperationStatus.Add("config is null", new ArgumentNullException("Config not defined"));
                throw new ArgumentNullException("Config not defined");
            }
            _cacheData = memCache ?? new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

            _cacheTimeSpan = TimeSpan.FromSeconds(5);


            NetiqConfiguration = config;
            DataContext.ChangeDatabase(config.NetiqDb);

            //DataContext.ChangeConnectionString(config.NetiqDb.ToProviderSqlConnectionString());


            NetiqConfiguration.PropertyChanged += NetiqConfiguration_PropertyChanged;
        }

        private void NetiqConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //on property change. 
            if (e.PropertyName == "NetiqDb")
            {
                DataContext.ChangeDatabase(NetiqConfiguration.NetiqDb);
                Logger.Debug($"NetiqDb_PropertyChanged: {NetiqConfiguration.GetConfigId()}");
            }
        }

        public NetiqConfiguration NetiqConfiguration { get; }
        public void Dispose()
        {
            Logger.Debug($"NetiqRepository: Dispose.");
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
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