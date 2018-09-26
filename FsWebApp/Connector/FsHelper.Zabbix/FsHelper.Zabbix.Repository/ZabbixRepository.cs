using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FsHelper.Zabbix.Models;
using FsHelper.Zabbix.Repository.Helper;
using log4net;

namespace FsHelper.Zabbix.Repository
{
    public partial class ZabbixRepository : RepositoryBase<ZabbixDbContext>, IZabbixRepository
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ICache _cacheData;

        private OperationStatus _repoOperationStatus = new OperationStatus { Status = true };

        public OperationStatus RepoOperationStatus => _repoOperationStatus;

        private readonly ZabbixConfiguration _zabbixConfiguration;
        private bool disposed = false;
        public ZabbixRepository(ZabbixConfiguration config)
            : this(config, new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"))
        {
            
        }
        public ZabbixRepository(ZabbixConfiguration config, ICache memCache)
        {
            if (config.IsNull())
            {
                Logger.Error("ZabbixRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }
            _cacheData = memCache ?? new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
            _zabbixConfiguration = config;
            DataContext.ChangeConnectionString(_zabbixConfiguration.Mysql.ToConnectionString());
            _zabbixConfiguration.PropertyChanged += _zabbixConfiguration_PropertyChanged;
        }
        /// <summary>
        ///     Gets the get sql connection string.
        /// </summary>
        public string GetSqlConnectionString => _zabbixConfiguration.Mysql.ToConnectionString();

        public OperationStatus DbConnectionStatus
        {
            get
            {
                var opStatus = new OperationStatus {Status = true};
                opStatus = _zabbixConfiguration.Mysql.Server.CheckPort(_zabbixConfiguration.Mysql.Port);

                if (opStatus.Status)
                {
                    opStatus = DataContext.CheckConnection();
                }

                return opStatus;
            }
        }

        private void _zabbixConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("Mysqldb"))
            {
                DataContext.ChangeConnectionString(_zabbixConfiguration.Mysql.ToConnectionString());
            }
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.Debug($"ZabbixRepository: disposing");
                Dispose();
            }
        }
        public void Dispose()
        {
            Logger.Debug($"ZabbixRepository: Dispose");
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
            //Dispose(true);
            GC.SuppressFinalize(this);
        }
        public virtual string AssemblyFileVersion
        {
            get { return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; }
        }

    }
}