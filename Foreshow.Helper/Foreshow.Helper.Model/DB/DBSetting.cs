// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DBSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The db setting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Concurrent;

namespace Foreshow.Helper.Model.DB
{
    /// <summary>
    ///     The db setting.
    /// </summary>
    public class DBSetting
    {
        /// <summary>
        ///     Gets or sets the data source.
        /// </summary>
        public string DataSource { get; set; }

        /// <summary>
        ///     Gets or sets the database.
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        ///     Gets or sets the auth.
        /// </summary>
        public LoginType Auth { get; set; }

        /// <summary>
        ///     Gets or sets the user name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        ///     Gets or sets the password.
        /// </summary>
        public string Password { get; set; }

        public OperationStatus IsSettingCompleted()
        {
            var opStatus = new OperationStatus() {Status = true};
            if(string.IsNullOrEmpty(DataSource) )
            {
                opStatus.Status = false;
                opStatus.Message = $"\nPlease fill DataSource";
            }
            if (string.IsNullOrEmpty(Database))
            {
                opStatus.Status = false;
                opStatus.Message += $"\nPlease fill Database";
            }

            if (Auth == null || Auth.Equals(LoginType.None))
            {
                if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
                {
                    opStatus.Status = false;
                    opStatus.Message += $"\nPlease Select Login Type.";
                }
            }
            if (Auth.Equals(LoginType.SqlLogin) || Auth.Equals(LoginType.WebForm))
            {
                if(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
                {
                    opStatus.Status = false;
                    opStatus.Message += $"\nPlease fill Sql Login Info.";
                }
            }
            return opStatus;
        }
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