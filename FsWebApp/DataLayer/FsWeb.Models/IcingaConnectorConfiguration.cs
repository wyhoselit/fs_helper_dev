using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Foreshow.Helper;

namespace FsWeb.Models
{
    public class IcingaConnectorConfiguration : IConnectorStatus
    {
        private bool _active;
        private float _cacheDbMinute;
        private bool _collectHealthState;
        private bool _collectPerformance;
        private string _database;
        //private int _webAppRepositoryConfigId;

        private DateTime _lastUpdateTime;
        private string _password;
        private int _port;
        private string _server;
        private string _username;


        private string _defaultHealthStateFilterPath;
        private string _defaultPerformanceFilterPath;

        [Key]
        public int Id { get; set; }

        public string MysqlServer
        {
            get { return _server; }
            set { SetPropertyField("Server", ref _server, value); }
        }

        /// <summary>
        ///     Gets or sets the database.
        /// </summary>
        public string MysqlDatabase
        {
            get { return _database; }
            set { SetPropertyField("Database", ref _database, value); }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether integrated secuity.
        /// </summary>
        public int MysqlPort
        {
            get { return _port; }
            set { SetPropertyField("Port", ref _port, value); }
        }

        /// <summary>
        ///     Gets or sets the user name.
        /// </summary>
        public string MysqlUsername
        {
            get { return _username; }
            set { SetPropertyField("UserName", ref _username, value); }
        }

        /// <summary>
        ///     Gets or sets the password.
        /// </summary>
        public string MysqlPassword
        {
            get { return _password; }
            set { SetPropertyField("Password", ref _password, value); }
        }

        public string MysqlHealthStateFilterPath
        {
            get
            {
                if (_defaultHealthStateFilterPath.IsEmpty())
                {
                    return ConfigId() + "_Health.json";
                }
                return _defaultHealthStateFilterPath;
            }
            set { SetPropertyField("MysqlHealthStateFilterPath", ref _defaultHealthStateFilterPath, value); }
        }

        public string MysqlPerformanceFilterPath
        {
            get
            {
                if (_defaultPerformanceFilterPath.IsEmpty())
                {
                    return ConfigId() + "_Perf.json";
                }
                return _defaultPerformanceFilterPath;
            }
            set { SetPropertyField("MysqlPerformanceFilterPath", ref _defaultPerformanceFilterPath, value); }
        }
        public float CacheDatabaseMinute
        {
            get { return _cacheDbMinute; }
            set { SetPropertyField("CacheDatabaseMinute", ref _cacheDbMinute, value); }
        }

        public virtual bool IsComplete => !(MysqlServer.IsEmpty() || MysqlDatabase.IsEmpty() || MysqlPort <= 0
                                            || MysqlUsername.IsEmpty() || MysqlPassword.IsEmpty());

        public bool Active
        {
            get { return _active; }
            set { SetPropertyField("Active", ref _active, value); }
        }

        public bool CollectPerformance
        {
            get { return _collectPerformance; }
            set { SetPropertyField("CollectPerformance", ref _collectPerformance, value); }
        }

        public bool CollectHealthState
        {
            get { return _collectHealthState; }
            set { SetPropertyField("CollectHealthState", ref _collectHealthState, value); }
        }

        [NotMapped]
        public DateTime LastUpdateTime
        {
            get { return _lastUpdateTime; }
            set { SetPropertyField("LastUpdateTime", ref _lastUpdateTime, value); }
        }

        [NotMapped]
        public int NumberOfStatus { get; set; }

        [NotMapped]
        public DateTime LastStatusTime { get; set; }

        [NotMapped]
        public DateTime CacheStatusTime { get; set; }

        [NotMapped]
        public string StatusOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfPerformance { get; set; }

        [NotMapped]
        public DateTime LastPerformanceTime { get; set; }

        [NotMapped]
        public DateTime CachePerformanceTime { get; set; }

        [NotMapped]
        public string PerformanceOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfAlert { get; set; }

        [NotMapped]
        public DateTime LastAlertTime { get; set; }

        [NotMapped]
        public DateTime CacheAlertTime { get; set; }

        [NotMapped]
        public string AlertOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfRetry { get; set; }

        [NotMapped]
        public bool CanConnect { get; set; }

        [NotMapped]
        public string Message { get; set; }

        [NotMapped]
        public string ExceptionMessage { get; set; }

        public virtual string ConfigId()
        {
            return "{0}-{1}-{2}-{3}".FormatString(MysqlServer, MysqlPort, MysqlDatabase, MysqlUsername);
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}