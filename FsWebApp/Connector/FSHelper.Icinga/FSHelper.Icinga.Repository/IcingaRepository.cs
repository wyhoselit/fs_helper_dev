// --------------------------------------------------------------------------------------------------------------------
// <copyright file="icingaRepository.cs" company="Foreshow">
//   
// </copyright>
// <summary>
//   The icinga repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Repository.Helper;
using FSHelper.Repo.SqLite;
using log4net;

namespace FSHelper.Icinga.Repository
{

    #region

    #endregion

    /// <summary>
    ///     The Icinga repository.
    /// </summary>
    public partial class IcingaRepository : RepositoryBase<IcingaDbContext>, IIcingaRepository
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _icinga configuration.
        /// </summary>
        private readonly IcingaConfiguration _icingaConfiguration;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private readonly ISqLiteCacheRepository _sqLiteCache;

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData;

        private bool _dataChanged;

        public IcingaRepository(IcingaConfiguration config)
            : this(config, new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"), null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IcingaRepository" /> class.
        /// </summary>
        /// <param name="icingaConfiguration">
        ///     The icinga configuration.
        /// </param>
        /// <exception cref="ArgumentException">
        /// </exception>
        public IcingaRepository(IcingaConfiguration icingaConfiguration, ICache memCache,
            ISqLiteCacheRepository sqLiteCache)
        {
            if (icingaConfiguration.IsNull())
            {
                Logger.Error("icingaRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }
            _cacheData = memCache ??
                         new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

            _icingaConfiguration = icingaConfiguration;
            DataContext.ChangeConnectionString(_icingaConfiguration.Mysql.ToConnectionString());
            //Logger.Debug("Renew IcingaRepository. IcingaConfiguration.".Add(_icingaConfiguration.ToJsonNullIgnore()));

            _sqLiteCache = sqLiteCache ?? new SqLiteCacheRepository(_icingaConfiguration.IcingaCachePath);

            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _icingaConfiguration.CacheDatabaseTime;
            DataContext.ChangeConnectionString(_icingaConfiguration.Mysql.ToConnectionString());
            _icingaConfiguration.PropertyChanged += _icingaConfiguration_PropertyChanged;
        }

        /// <summary>
        ///     Gets the get sql connection string.
        /// </summary>
        public string GetSqlConnectionString
        {
            //+ ";charset=utf8;"
            //Charset = 'latin1';
            //+";charset=latin1;"
            get { return _icingaConfiguration.Mysql.ToConnectionString(); }
        }

        //public static DbConnection GetDbConnection
        //{
        //    get
        //    {
        //        var connectionFactory = new MySqlConnectionFactory();
        //        return connectionFactory.CreateConnection(_icingaConfiguration.Mysql.ToConnectionString());
        //    }
        //}

        public OperationStatus DbConnectionStatus
        {
            get
            {
                var icingaData = GetIcingaServiceData();
                if (icingaData.Status)
                {
                    icingaData.Data = (icingaData.Data as List<IcingaServiceStateView>).Count;
                }
                return icingaData;
            }
        }

        public OperationStatus GetDatabaseStatus
        {
            get
            {
                var opStatus = new OperationStatus {Status = true};
                opStatus.Data =
                    new
                    {
                        StatusCount = 0,
                        PerformanceCount = 0
                    }.ToExpando();

                try
                {
                    opStatus.Data =
                        new
                        {
                            StatusCount = GetServiceStateViews().Count,
                            PerformanceCount = GetPerformanceRawViews().Count
                        }.ToExpando();

                    return opStatus;
                }
                catch (Exception ex)
                {
                    opStatus.Status = false;
                    opStatus.Message = "Cannot Get Icinga Data.";
                    opStatus.ExceptionMessage = ex.Message;
                    return opStatus;
                }
            }
        }

        public IcingaConfiguration IcingaConfiguration
        {
            get { return _icingaConfiguration; }
        }

        public void Dispose()
        {
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
        }

        private void _icingaConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("cache"))
            {
                Logger.DebugFormat("_icingaConfiguration_PropertyChanged: id: {0}", _icingaConfiguration.GetConfigId());
                _sqLiteCache.SqLiteConfiguration.DbPath = _icingaConfiguration.IcingaCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _icingaConfiguration.CacheDatabaseTime;

                Logger.DebugFormat("_icingaConfiguration_PropertyChanged sqLiteCache: {0}", _sqLiteCache.ToJson());
            }
            if (e.PropertyName.Match("Mysqldb"))
            {
                DataContext.ChangeConnectionString(_icingaConfiguration.Mysql.ToConnectionString());
            }
        }
    }
}