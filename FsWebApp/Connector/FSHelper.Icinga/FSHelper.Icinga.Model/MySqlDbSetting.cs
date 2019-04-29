using System.Collections.Generic;
using System.ComponentModel;
using Foreshow.Helper;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class MysqlDbSetting
    {
        private string _database;
        private string _password;
        private int _port;
        private string _server;
        private string _username;
        private string _healthFilterPath;
        private string _perfFilterPath;
        /// <summary>
        ///     Gets or sets the data source.
        /// </summary>
        public string Server
        {
            get { return _server; }
            set { SetPropertyField("Server", ref _server, value); }
        }

        /// <summary>
        ///     Gets or sets the database.
        /// </summary>
        public string Database
        {
            get { return _database; }
            set { SetPropertyField("Database", ref _database, value); }
        }
        public string HealthStateFilterPath
        {
            get { return _healthFilterPath; }
            set { SetPropertyField("HealthStateFilterPath", ref _healthFilterPath, value); }
        }
        public string PerformanceFilterPath
        {
            get { return _perfFilterPath; }
            set { SetPropertyField("PerformanceFilterPath", ref _perfFilterPath, value); }
        }
        /// <summary>
        ///     Gets or sets a value indicating whether integrated secuity.
        /// </summary>
        public int Port
        {
            get { return _port; }
            set { SetPropertyField("Port", ref _port, value); }
        }

        /// <summary>
        ///     Gets or sets the user name.
        /// </summary>
        public string UserName
        {
            get { return _username; }
            set { SetPropertyField("UserName", ref _username, value); }
        }

        /// <summary>
        ///     Gets or sets the password.
        /// </summary>
        public string Password
        {
            get { return _password; }
            set { SetPropertyField("Password", ref _password, value); }
        }

        public virtual bool IsComplete
        {
            get
            {
                return (!_server.IsEmpty()
                        && !_port.IsNull()
                        && !_username.IsEmpty()
                        && !_password.IsEmpty());
            }
        }

        #region PropertyChanged

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        /// <summary>
        ///     The set property field.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        /// <param name="field">
        ///     The field.
        /// </param>
        /// <param name="newValue">
        ///     The new value.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}