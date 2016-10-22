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
        private static NetiqConfiguration _netiqConfiguration;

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
            _netiqConfiguration = config;
        }

        public NetiqConfiguration NetiqConfiguration
        {
            get
            {
                return _netiqConfiguration;
            }
        }

        public static DbConnection GetSqlDbConnection
        {
            get
            {
                return new SqlConnection(_netiqConfiguration.NetiqDb.ToSqlConnectionString());
            }
        }

        #endregion
    }
}