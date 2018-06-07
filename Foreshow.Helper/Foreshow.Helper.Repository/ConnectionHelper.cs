// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConnectionHelper.cs" company="">
//   
// </copyright>
// <summary>
//   The connection helper.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using Foreshow.Helper.Model.DB;

namespace Foreshow.Helper.Repository
{
    #region

    using Foreshow.Helper.Repository.Model;

    #endregion

    // http://www.c-sharpcorner.com/UploadFile/dacca2/pass-connection-string-in-run-time-to-entity-framework/

    /// <summary>
    /// The connection helper.
    /// </summary>
    public class ConnectionHelper
    {
        /// <summary>
        /// The _db setting.
        /// </summary>
        private static DBSetting _dbSetting;

        // private string _connectionString = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionHelper"/> class.
        /// </summary>
        public ConnectionHelper()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionHelper"/> class.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        public ConnectionHelper(DBSetting dbSetting)
        {
            _dbSetting = dbSetting;
        }

        /// <summary>
        /// Gets the ef connection string.
        /// </summary>
        public static string EfConnectionString
        {
            get
            {
                if (_dbSetting.IsNull())
                {
                    return null;
                }

                return _dbSetting.ToEfConnectionString();
            }
        }

        /// <summary>
        /// The create ef connection string.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string CreateEfConnectionString(DBSetting dbSetting)
        {
            _dbSetting = dbSetting;
            return _dbSetting.ToEfConnectionString();
        }

        /// <summary>
        /// The create ef connection string.
        /// </summary>
        /// <param name="dataSource">
        /// The data source.
        /// </param>
        /// <param name="database">
        /// The database.
        /// </param>
        /// <param name="userName">
        /// The user name.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <param name="integratedSecurity">
        /// The integrated security.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string CreateEfConnectionString(
            string dataSource = "", 
            string database = "", 
            string userName = "", 
            string password = "", 
            bool integratedSecurity = true)
        {
            var auth = 
            _dbSetting = new DBSetting
                             {
                                 DataSource = dataSource, 
                                 Database = database, 
                                 UserName = userName, 
                                 Password = password, 
                                 Auth = (integratedSecurity) ? LoginType.WindowsUser:LoginType.SqlLogin
        };
            return _dbSetting.ToEfConnectionString();
        }
    }
}