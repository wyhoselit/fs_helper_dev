// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DbSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The db setting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Repository.Model
{
    #region

    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.InteropServices.WindowsRuntime;

    using Newtonsoft.Json;

    #endregion

    /// <summary>
    ///     The db setting.
    /// </summary>
    public class DbSetting
    {
        private string _datasource;

        private bool _integratedSecurity;

        private string _database;

        private string _username;

        private string _password;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DbSetting" /> class.
        /// https://www.connectionstrings.com/sql-server/
        /// </summary>
        public DbSetting()
        {
            _datasource = ".";
            _integratedSecurity = true;
        }

        /// <summary>
        ///     Gets or sets the data source.
        /// </summary>
        public string DataSource
        {
            get
            {
                return _datasource;
            }
            set
            {
                SetPropertyField("DataSource", ref _datasource, value);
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
        public bool IntegratedSecuity
        {
            get
            {
                return _integratedSecurity;
            }
            set
            {
                SetPropertyField("IntegratedSecuity", ref _integratedSecurity, value);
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

        [JsonIgnore]
        public virtual bool IsComplete
        {
            get
            {
                if (_datasource.IsEmpty()|| _database.IsEmpty()) return false;
                if(_integratedSecurity) return true;
                if (_username.IsEmpty() || _password.IsEmpty()) return false;
               return true;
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
            PropertyChangedEventHandler handler = PropertyChanged;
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