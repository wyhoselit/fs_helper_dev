#region

using Foreshow.Helper.Repository.Model;

#endregion

namespace Foreshow.Helper.Repository
{
    //http://www.c-sharpcorner.com/UploadFile/dacca2/pass-connection-string-in-run-time-to-entity-framework/

    public class ConnectionHelper
    {
        private static DbSetting _dbSetting;
//        private string _connectionString = null;

        public ConnectionHelper()
        {
        }

        public ConnectionHelper(DbSetting dbSetting)
        {
            _dbSetting = dbSetting;
        }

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

        public static string CreateEfConnectionString(
            DbSetting dbSetting)
        {
            _dbSetting = dbSetting;
            return _dbSetting.ToEfConnectionString();
        }

        public static string CreateEfConnectionString(
            string dataSource = "",
            string database = "",
            string userName = "",
            string password = "",
            bool integratedSecurity = true
            )
        {
            _dbSetting = new DbSetting
            {
                DataSource = dataSource,
                Database = database,
                UserName = userName,
                Password = password,
                IntegratedSecuity = integratedSecurity
            };
            return _dbSetting.ToEfConnectionString();
        }
    }
}