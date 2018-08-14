// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DBSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The db setting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Foreshow.Helper.Model.DB
{
    /// <summary>
    ///     The db setting.
    /// </summary>
    public class DBSetting
    {
        private string _datasource;
        private int _port;
        private LoginType _loginType;
        private bool _integratedSecurity;
        private string _database;

        private string _username;

        private string _password;

        public DBSetting()
        {
            _datasource = ".";
            Auth = LoginType.WindowsUser;
        }
        /// <summary>
        ///     Gets or sets the data source.
        /// </summary>
        public string DataSource {
            get
            {
                return _datasource;
            }
            set
            {
                SetPropertyField("DataSource", ref _datasource, value);
            }
        }

        public int Port {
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
        ///     Gets or sets the database.
        /// </summary>
        public string Database {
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
        ///     Gets or sets the auth.
        /// </summary>
        public LoginType Auth {
            get
            {
                return _loginType;
            }
            set
            {
                IntegratedSecuity  = (value.Equals(LoginType.WindowsUser) || value.Equals(LoginType.None));
                SetPropertyField("Auth", ref _loginType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the user name.
        /// </summary>
        public string UserName {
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
        public string Password {
            get
            {
                return _password;
            }
            set
            {
                SetPropertyField("Password", ref _password, value);
            }
        }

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
        [JsonIgnore]
        public string SqlServerInfo => $"source={DataSource};db={Database};integrated={IntegratedSecuity}; user={UserName}";
        public OperationStatus IsSettingCompleted()
        {
            var opStatus = new OperationStatus {Status = true};
            if (string.IsNullOrEmpty(DataSource))
            {
                opStatus.Status = false;
                opStatus.Message = $"\nPlease fill DataSource";
            }
            //if (string.IsNullOrEmpty(Database))
            //{
            //    opStatus.Status = false;
            //    opStatus.Message += $"\nPlease fill Database";
            //}

            if (!IntegratedSecuity)
            {
                if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
                {
                    opStatus.Status = false;
                    opStatus.Message += $"\nPlease Select Login Type.";
                }
            }
            return opStatus;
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

    /// <summary>
    ///     The login type.
    /// </summary>
    public enum LoginType
    {
        // http://msdn.microsoft.com/en-us/library/ms219750.aspx
        // Microsoft.SqlServer.Smo
        /// <summary>
        ///     The windows user.
        /// </summary>
        WindowsUser = 10,

        /// <summary>
        ///     The sql login.
        /// </summary>
        SqlLogin = 20,

        /// <summary>
        ///     The web form.
        /// </summary>
        WebForm = 30,

        /// <summary>
        ///     The none.
        /// </summary>
        None = 40
    }

    /// <summary>
    ///     The login type name.
    /// </summary>
    public struct LoginTypeName
    {
        /// <summary>
        ///     The auth type.
        /// </summary>
        public LoginType AuthType;

        /// <summary>
        ///     The caption.
        /// </summary>
        public string Caption;

        /// <summary>
        ///     Initializes a new instance of the <see cref="LoginTypeName" /> struct.
        /// </summary>
        /// <param name="authType">
        ///     The auth type.
        /// </param>
        /// <param name="caption">
        ///     The caption.
        /// </param>
        public LoginTypeName(LoginType authType, string caption)
        {
            AuthType = authType;
            Caption = caption;
        }

        /// <summary>
        ///     The get number.
        /// </summary>
        /// <returns>
        ///     The <see cref="LoginType" />.
        /// </returns>
        public LoginType GetNumber()
        {
            return AuthType;
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return Caption;
        }
    }

    /// <summary>
    ///     The sql auth type.
    /// </summary>
    public enum SqlAuthType
    {
        /// <summary>
        ///     The windows account auth.
        /// </summary>
        WindowsAccountAuth,

        /// <summary>
        ///     The sql account auth.
        /// </summary>
        SqlAccountAuth
    }

    /// <summary>
    ///     The sql auth type name.
    /// </summary>
    public struct SqlAuthTypeName
    {
        /// <summary>
        ///     The auth type.
        /// </summary>
        public SqlAuthType AuthType;

        /// <summary>
        ///     The caption.
        /// </summary>
        public string Caption;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqlAuthTypeName" /> struct.
        /// </summary>
        /// <param name="authType">
        ///     The auth type.
        /// </param>
        /// <param name="caption">
        ///     The caption.
        /// </param>
        public SqlAuthTypeName(SqlAuthType authType, string caption)
        {
            AuthType = authType;
            Caption = caption;
        }

        /// <summary>
        ///     The get number.
        /// </summary>
        /// <returns>
        ///     The <see cref="SqlAuthType" />.
        /// </returns>
        public SqlAuthType GetNumber()
        {
            return AuthType;
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return Caption;
        }
    }
}