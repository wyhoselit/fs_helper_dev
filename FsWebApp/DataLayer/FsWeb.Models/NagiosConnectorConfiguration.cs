namespace FsWeb.Models
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using Foreshow.Helper;

    using Newtonsoft.Json;

    #endregion

    [Table("NagiosConfiguration")]
    public class NagiosConnectorConfiguration
    {
        private string _server;

        private string _database;

        private int _port;

        private string _username;

        private string _password;

        private long _cacheDbMinute;

        private string _cacheFolder;

        //private int _webAppRepositoryConfigId;

        private DateTime _lastUpdateTime;
        private bool _active;
        [Key]
        public int Id { get; set; }

        //public int WebAppRepositoryConfigId
        //{
        //    get
        //    {
        //        return this._webAppRepositoryConfigId;
        //    }
        //    set
        //    {
        //        SetPropertyField("WebAppRepositoryConfigId", ref this._webAppRepositoryConfigId, value);
        //    }
        //}

        public string Server
        {
            get
            {
                return _server;
            }
            set
            {
                SetPropertyField("Server", ref _server, value);
            }
        }

        /// <summary>
        ///     Gets or sets the database.
        /// </summary>
        public string Database
        {
            get
            {
                return _database;
            }
            set
            {
                SetPropertyField("Database", ref _database, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether integrated secuity.
        /// </summary>
        public int Port
        {
            get
            {
                return _port;
            }
            set
            {
                SetPropertyField("Port", ref _port, value);
            }
        }

        /// <summary>
        ///     Gets or sets the user name.
        /// </summary>
        public string UserName
        {
            get
            {
                return _username;
            }
            set
            {
                SetPropertyField("UserName", ref _username, value);
            }
        }

        /// <summary>
        ///     Gets or sets the password.
        /// </summary>
        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                SetPropertyField("Password", ref _password, value);
            }
        }

        public long CacheDatabaseMinute
        {
            get
            {
                return _cacheDbMinute;
            }
            set
            {
                SetPropertyField("CacheDatabaseMinute", ref _cacheDbMinute, value);
            }
        }

        public string CacheFolder
        {
            get
            {
                return _cacheFolder;
            }
            set
            {
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        public DateTime LastUpdateTime
        {
            get
            {
                return _lastUpdateTime;
            }
            set
            {
                SetPropertyField("LastUpdateTime", ref _lastUpdateTime, value);
            }
        }

        public int NumberOfStatus { get; set; }

        public int NumberOfPerformance { get; set; }

        public int NumberOfRetry { get; set; }

        public bool CanConnect { get; set; }

        public bool Active
        {
            get
            {
                return _active;
            }
            set
            {
                SetPropertyField("Active", ref _active, value);
            }
        }
        [JsonIgnore]
        public virtual string ConfigId
        {
            get
            {
                return "{0}{1}{2}{3}".FormatString(Server, Port, Database, UserName);
            }
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
            PropertyChangedEventHandler handler = PropertyChanged;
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

    }
}