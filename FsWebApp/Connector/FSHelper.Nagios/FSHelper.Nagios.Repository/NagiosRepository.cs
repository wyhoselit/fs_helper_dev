// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosRepository.cs" company="Foreshow">
//   
// </copyright>
// <summary>
//   The nagios repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;
using FSHelper.Repo.SqLite;
using log4net;

namespace FSHelper.Nagios.Repository
{

    #region

    #endregion

    /// <summary>
    ///     The nagios repository.
    /// </summary>
    public partial class NagiosRepository : RepositoryBase<NagiosDbContext>, INagiosRepository
    {
        /// <summary>
        ///     The _nagios configuration.
        /// </summary>
        private NagiosConfiguration _nagiosConfiguration;

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private readonly ISqLiteCacheRepository _sqLiteCache;

        private bool _dataChanged;

        public NagiosRepository(NagiosConfiguration config)
            :this(config, new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"),null)
        { }
        /// <summary>
        ///     Initializes a new instance of the <see cref="NagiosRepository" /> class.
        /// </summary>
        /// <param name="nagiosConfiguration">
        ///     The nagios configuration.
        /// </param>
        /// <exception cref="ArgumentException">
        /// </exception>
        public NagiosRepository(NagiosConfiguration nagiosConfiguration, ICache memCache, ISqLiteCacheRepository sqLiteCache)
        {
            if (nagiosConfiguration.IsNull())
            {
                Logger.Error("NagiosRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }
            _cacheData = memCache ?? new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

            _nagiosConfiguration = nagiosConfiguration;
            DataContext.ChangeConnectionString(_nagiosConfiguration.Mysql.ToConnectionString());
            //Logger.Debug("Renew NagiosRepository. NagiosConfiguration.".Add(_nagiosConfiguration.ToJsonNullIgnore()));

            _sqLiteCache = sqLiteCache ??  new SqLiteCacheRepository(_nagiosConfiguration.NagiosCachePath);

            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;
            DataContext.ChangeConnectionString(_nagiosConfiguration.Mysql.ToConnectionString());
            _nagiosConfiguration.PropertyChanged += _nagiosConfiguration_PropertyChanged;
        }

        /// <summary>
        ///     Gets the get sql connection string.
        /// </summary>
        public string GetSqlConnectionString
        {
            get { return _nagiosConfiguration.Mysql.ToConnectionString(); }
        }
        
        //public static DbConnection GetDbConnection
        //{
        //    get
        //    {
        //        var connectionFactory = new MySqlConnectionFactory();
        //        return connectionFactory.CreateConnection(_nagiosConfiguration.Mysql.ToConnectionString());
        //    }
        //}

        public OperationStatus DbConnectionStatus
        {
            get
            {
                var nagiosData = GetNagiosServiceData();
                if (nagiosData.Status)
                {
                    nagiosData.Data = (nagiosData.Data as List<NagiosServiceStateView>).Count;
                }
                return nagiosData;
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
                    opStatus.Message = "Cannot Get Nagios Data.";
                    opStatus.ExceptionMessage = ex.Message;
                    return opStatus;
                }
            }
        }

        public NagiosConfiguration NagiosConfiguration
        {
            get { return _nagiosConfiguration; }
        }

        private void _nagiosConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("cache"))
            {
                Logger.DebugFormat("_nagiosConfiguration_PropertyChanged: id: {0}", _nagiosConfiguration.GetConfigId());
                _sqLiteCache.SqLiteConfiguration.DbPath = _nagiosConfiguration.NagiosCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;

                Logger.DebugFormat("_nagiosConfiguration_PropertyChanged sqLiteCache: {0}", _sqLiteCache.ToJson());
            }
            if (e.PropertyName.Match("Mysqldb"))
            {
                DataContext.ChangeConnectionString(_nagiosConfiguration.Mysql.ToConnectionString());
            }
        }
        public void Dispose()
        {
            if(_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
        }
    }
}