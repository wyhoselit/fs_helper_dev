// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConnectionExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The connection extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Reflection;
using log4net;

namespace Foreshow.Helper.Repository
{
    #region

    using System;
    using System.Configuration;
    using System.Data.Entity;
    using System.Data.Entity.Core.EntityClient;
    using System.Data.SqlClient;

    using Foreshow.Helper.Repository.Model;
    using Helper.Model.DB;

    #endregion

    /// <summary>
    /// The connection extensions.
    /// </summary>
    public static class ConnectionExtensions
    {

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// The to sql connection.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <returns>
        /// The <see cref="SqlConnection"/>.
        /// </returns>
        public static SqlConnection ToSqlConnection(this DBSetting dbSetting)
        {
            var sqlConn = new SqlConnection(dbSetting.ToSqlConnectionString());
            return sqlConn;
        }
        public static string ToProviderSqlConnectionString(this DBSetting dbSetting)
        {
            //http://stackoverflow.com/questions/8243008/format-of-the-initialization-string-does-not-conform-to-specification-starting-a
            if (!dbSetting.IntegratedSecuity)
                return $"Server={dbSetting.DataSource};Database={dbSetting.Database};User Id={dbSetting.UserName};Password={dbSetting.Password};";
            else
            {
                return $"Server={dbSetting.DataSource};Database={dbSetting.Database};Trusted_Connection=True;";
            }
        }
        public static string ToProviderMysqlConnectionString(this DBSetting dbSetting)
        {
            //http://stackoverflow.com/questions/8243008/format-of-the-initialization-string-does-not-conform-to-specification-starting-a
            return $"Server={dbSetting.DataSource};Port={dbSetting.Port};Database={dbSetting.Database};Uid={dbSetting.UserName};Pwd={dbSetting.Password}";
            //if (!dbSetting.IntegratedSecuity)
            //    return $"Server=myServerAddress;Database=myDataBase;Uid=myUsername;Pwd=myPassword;";
            //else
            //{
            //    return $"Server=myServerAddress;Port=1234;Database=myDataBase;Uid=myUsername;Pwd=myPassword;";
            //}
        }
        /// <summary>
        /// The to sql connection string.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        /// 
        public static string ToSqlConnectionString(this DBSetting dbSetting)
        {
            var sqlConn = new SqlConnectionStringBuilder() { // InitialCatalog = dbSetting.Database,
                                                               DataSource = dbSetting.DataSource, 

                                                               // UserID = dbSetting.UserName,
                                                               // Password = dbSetting.Password,
                                                               IntegratedSecurity = dbSetting.IntegratedSecuity
            };

            if (!dbSetting.Database.IsEmpty())
            {
                sqlConn.InitialCatalog = dbSetting.Database;
            }

            if (!dbSetting.DataSource.IsEmpty())
            {
                sqlConn.DataSource = dbSetting.DataSource;
            }

            if (!dbSetting.IntegratedSecuity)
            {
                if (!dbSetting.UserName.IsEmpty())
                {
                    sqlConn.UserID = dbSetting.UserName;
                }

                if (!dbSetting.Password.IsEmpty())
                {
                    sqlConn.Password = dbSetting.Password;
                }

            }

            sqlConn.IntegratedSecurity = dbSetting.IntegratedSecuity;
            //Multiple Active Result Sets (MARS) is a feature that works with SQL Server to allow the execution of multiple batches on a single connection. When MARS is enabled for use with SQL Server, each command object used adds a session to the connection.
        //https://msdn.microsoft.com/en-us/library/h32h3abf(v=vs.110).aspx
        //http://stackoverflow.com/questions/15732642/how-to-enable-multipleactiveresultsets
        //https://msdn.microsoft.com/en-us/library/system.data.sqlclient.sqlconnectionstringbuilder.multipleactiveresultsets(v=vs.110).aspx
            sqlConn.MultipleActiveResultSets = true;
            return sqlConn.ToString();
        }

        /// <summary>
        /// The to ef connection string.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToEfConnectionString(this DBSetting dbSetting)
        {
            // Metadata
            // http://bartwullems.blogspot.tw/2011/06/entity-framework-connection-strings.html
            // One important thing to notice here is the metadata parameter. This parameter tells the Entity Framework where to find your EDMX at runtime. When your application is compiled, the EDMX is split into three parts: CSDL, MSL, and SSDL. The EDMX can be supplied to the application as embedded resources or files on disk.
            // I'm specifying the metadata by using a *.  This is the simplest approach to a connection string. It will probably fail if your resources don't happen to have the same name as your model, or if the assembly doesn't happen to be loaded.
            // http://blogs.teamb.com/craigstuntz/2010/08/13/38628/
            var entityConnectionString = new EntityConnectionStringBuilder
                                             {
                                                 Provider = "System.Data.SqlClient", 
                                                 Metadata = "res://*/", 
                                                 ProviderConnectionString =
                                                     dbSetting.ToSqlConnectionString()
                                             };
            return entityConnectionString.ConnectionString;
        }

        public static void ChangeConnectionString(
            this DbContext dbContext,
            string connectionString)
        {
            //https://msdn.microsoft.com/en-us/library/system.data.entityclient.entityconnection.connectionstring(v=vs.110).aspx
            // http://stackoverflow.com/questions/20216147/entity-framework-change-connection-at-runtime
            try
            {

                // now flip the properties that were changed
                dbContext.Database.Connection.ConnectionString = connectionString;
            }
            catch (Exception exp)
            {
                // set log
                Logger.Error($"ChangeDatabase: Error: for {connectionString}", exp);
            }
        }

        /// <summary>
        /// The change database.
        /// </summary>
        /// <param name="dbContext">
        /// The db context.
        /// </param>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <param name="configConnectionStringName">
        /// The config connection string name.
        /// </param>
        public static void ChangeDatabase(
            this DbContext source, 
            DBSetting dbSetting, 
            string configConnectionStringName = "")
        {
            // http://stackoverflow.com/questions/20216147/entity-framework-change-connection-at-runtime
            try
            {
                //// use the const name if it's not null, otherwise
                //// using the convention of connection string = EF contextname
                //// grab the type name and we're done
                ////var configNameEf = string.IsNullOrEmpty(configConnectionStringName)
                ////    ? source.GetType().Name
                ////    : configConnectionStringName;

                //// add a reference to System.Configuration
                //var entityCnxStringBuilder = new EntityConnectionStringBuilder
                //{
                //    Provider = "System.Data.SqlClient",
                //    Metadata = "res://*/",
                //    ProviderConnectionString =
                //                                     dbSetting.ToSqlConnectionString()
                //};

                ////new EntityConnectionStringBuilder
                ////{
                ////    ProviderConnectionString = dbSetting.ToEfConnectionString()
                ////};

                //// init the sqlbuilder with the full EF connectionstring cargo
                //var sqlCnxStringBuilder = new SqlConnectionStringBuilder
                //    (entityCnxStringBuilder.ProviderConnectionString);

                //// only populate parameters with values if added
                //if (!string.IsNullOrEmpty(dbSetting.Database))
                //    sqlCnxStringBuilder.InitialCatalog = dbSetting.Database;
                //if (!string.IsNullOrEmpty(dbSetting.DataSource))
                //    sqlCnxStringBuilder.DataSource = dbSetting.DataSource;
                //if (!string.IsNullOrEmpty(dbSetting.UserName))
                //    sqlCnxStringBuilder.UserID = dbSetting.UserName;
                //if (!string.IsNullOrEmpty(dbSetting.Password))
                //    sqlCnxStringBuilder.Password = dbSetting.Password;

                //// set the integrated security status
                //sqlCnxStringBuilder.IntegratedSecurity = dbSetting.IntegratedSecuity;

                // now flip the properties that were changed
                source.Database.Connection.ConnectionString
                    = dbSetting.ToSqlConnectionString();
            }
            catch (Exception exp)
            {
                // set log
                Logger.Error($"ChangeDatabase: Error: for source={dbSetting.DataSource} db={dbSetting.Database}", exp);
            }
        }

        /// <summary>
        /// The change database.
        /// </summary>
        /// <param name="dbContext">
        /// The db context.
        /// </param>
        /// <param name="initialCatalog">
        /// The initial catalog.
        /// </param>
        /// <param name="dataSource">
        /// The data source.
        /// </param>
        /// <param name="userId">
        /// The user id.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <param name="integratedSecuity">
        /// The integrated secuity.
        /// </param>
        /// <param name="configConnectionStringName">
        /// The config connection string name.
        /// </param>
        public static void ChangeDatabase(
            this DbContext dbContext, 
            string initialCatalog = "", 
            string dataSource = "", 
            string userId = "", 
            string password = "", 
            bool integratedSecuity = true, 
            string configConnectionStringName = "")
        {
            var dbSetting = new DBSetting
                                {
                                    DataSource = dataSource, 
                                    Database = initialCatalog, 
                                    UserName = userId, 
                                    Password = password, 
                                    Auth = integratedSecuity ?LoginType.WindowsUser : LoginType.SqlLogin
                                };

            // // assumes a connectionString name in .config of MyDbEntities
            // var selectedDb = new MyDbEntities();
            // // so only reference the changed properties
            // // using the object parameters by name
            // selectedDb.ChangeDatabase
            // (
            // initialCatalog: "name-of-another-initialcatalog",
            // userId: "jackthelady",
            // password: "nomoresecrets",
            // dataSource: @".\sqlexpress" // could be ip address 120.273.435.167 etc
            // );
            dbContext.ChangeDatabase(dbSetting, configConnectionStringName);
        }
    }
}