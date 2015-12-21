namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FSHelper.Repo.SqLite;
    using FSHelper.Scom.Repository.Model;

    using log4net;

    #endregion

    public class ScomRepository : RepositoryBase<ScomDbContext>
    {
        private static ScomConfiguration _scomConfiguration;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ScomConfiguration scomConfiguration;

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private ISqlLiteCacheRepository _sqlLiteCache;


        //public Guid GetGroupGroupTypeId
        //{
        //    get
        //    {
        //        //var  DataContext.Database.SqlQuery("select dbo.fn_ManagedTypeId_Group()");
                
        //    }
        //}

        public ScomPerformanceDataViews GetAllPerformanceDataViews()
        {
            return _sqlLiteCache.GetOrSet(
                () =>
                    {
                        try
                        {
                            using (var context = DataContext)
                            {
                                var scomPerfDataList = (from perfCounter in context.PerformanceCounterViews
                                                        join rule in context.RuleViews on perfCounter.RuleId equals
                                                            rule.Id
                                                        join entityView in context.ManagedEntityGenericViews on
                                                            perfCounter.ManagedEntityId equals entityView.Id
                                                        let lastData = context.PerformanceDataInsertViews
                                                                            .Where(p => p.PerformanceSourceInternalId == perfCounter.PerformanceSourceInternalId)
                                                                            .OrderByDescending(o => o.TimeSampled)
                                                                            .FirstOrDefault()
                                                        where lastData != null
                                                        //join baseEntity in context.ManagedEntityGenericViews on 
                                                        //    entityView.BaseManagedEntityId equals baseEntity.Id
                                                        select
                                                            new ScomDbPerformanceDataLastDataView()
                                                                {
                                                                    RuleView = rule,
                                                                    EntityGenericView = entityView,
                                                                    PerformanceCounterView = perfCounter,
                                                                    PerformanceDataInsertView = lastData
                                                                });
                                var perList = scomPerfDataList.ToScomPerformanceDataViews();

                                if (perList.Any())
                                {
                                    Logger.Debug("Get Data From Db. # " + perList.Count());
                                    _cacheData = new InMemoryCache();
                                    return (new ScomPerformanceDataViews(perList));
                                }
                                Logger.Info("Cannot Get data from db.".Add(_scomConfiguration.ToJsonNullIgnore()));
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("Scom Db Error".Add(_scomConfiguration.ToJsonNullIgnore()), exp);
                        }
                        return null;
                    },
                this.GetType().FullName + GetSqlConnectionString,
                _scomConfiguration.CacheDatabaseTime);
        }

        public ScomRepository()
            : this(new ScomConfiguration())
        {
        }

        public ScomRepository(ScomConfiguration scomConfiguration)
        {
            if (scomConfiguration.IsNull())
            {
                Logger.Error("ScomRepository: configuration is null?");
                throw new ArgumentException("Configuration not defined");
            }

            _scomConfiguration = scomConfiguration;
            _sqlLiteCache = new SqlLiteCacheRepository(_scomConfiguration.ScomCachePath);
            _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;

            _scomConfiguration.PropertyChanged += _scomConfiguration_PropertyChanged;
        }

        private void _scomConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //Logger.Debug("ScomConfiguration Change.");
            if (e.PropertyName.Match("cache"))
            {
                _sqlLiteCache.SqLiteConfiguration.DbPath = _scomConfiguration.ScomCachePath;
                _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;
                //Logger.Debug("SQLiteConfiguration.".Add(
                //_sqlLiteCache.SqLiteConfiguration.ToJsonNullIgnore()
                //));
            }
        }

        public ScomConfiguration ScomConfiguration
        {
            get
            {
                return _scomConfiguration;
            }
        }

        public static string GetSqlConnectionString
        {
            get
            {
                return _scomConfiguration.DbSetting.ToSqlConnectionString();
            }
        }

        public static DbConnection GetSqlDbConnection
        {
            get
            {
                return new SqlConnection(_scomConfiguration.DbSetting.ToSqlConnectionString());
            }
        }
    }
}