// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConnectionExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The connection extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Repository
{
    #region

    using System;
    using System.Configuration;
    using System.Data.Entity;
    using System.Data.Entity.Core.EntityClient;
    using System.Data.SqlClient;

    using Foreshow.Helper.Repository.Model;

    #endregion

    /// <summary>
    /// The connection extensions.
    /// </summary>
    public static class ConnectionExtensions
    {
        /// <summary>
        /// The to sql connection.
        /// </summary>
        /// <param name="dbSetting">
        /// The db setting.
        /// </param>
        /// <returns>
        /// The <see cref="SqlConnection"/>.
        /// </returns>
        public static SqlConnection ToSqlConnection(this DbSetting dbSetting)
        {
            var sqlConn = new SqlConnection(dbSetting.ToSqlConnectionString());
            return sqlConn;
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
        public static string ToSqlConnectionString(this DbSetting dbSetting)
        {
            var sqlConn = new SqlConnectionStringBuilder() { // InitialCatalog = dbSetting.Database,
                                                               DataSource = dbSetting.DataSource, 

                                                               // UserID = dbSetting.UserName,
                                                               // Password = dbSetting.Password,
                                                               IntegratedSecurity = dbSetting.IntegratedSecuity };

            if (!dbSetting.Database.IsEmpty())
            {
                sqlConn.InitialCatalog = dbSetting.Database;
            }

            if (!dbSetting.DataSource.IsEmpty())
            {
                sqlConn.DataSource = dbSetting.DataSource;
            }

            if (!dbSetting.UserName.IsEmpty())
            {
                sqlConn.UserID = dbSetting.UserName;
            }

            if (!dbSetting.Password.IsEmpty())
            {
                sqlConn.Password = dbSetting.Password;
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
        public static string ToEfConnectionString(this DbSetting dbSetting)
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
            this DbContext dbContext, 
            DbSetting dbSetting, 
            string configConnectionStringName = "")
        {
            // http://stackoverflow.com/questions/20216147/entity-framework-change-connection-at-runtime
            try
            {
                // use the const name if it's not null, otherwise
                // using the convention of connection string = EF contextname
                // grab the type name and we're done
                var configNameEf = configConnectionStringName.IsEmpty()
                                       ? dbContext.GetType().Name
                                       : configConnectionStringName;

                // add a reference to System.Configuration
                var entityStringBuilder =
                    new EntityConnectionStringBuilder(
                        ConfigurationManager.ConnectionStrings[configNameEf].ConnectionString);

                // init the sqlbuilder with the full EF connectionstring cargo
                var sqlStringBuilder = new SqlConnectionStringBuilder(entityStringBuilder.ProviderConnectionString);

                // only populate parameters with values if added
                if (!dbSetting.Database.IsEmpty())
                {
                    sqlStringBuilder.InitialCatalog = dbSetting.Database;
                }

                if (!dbSetting.DataSource.IsEmpty())
                {
                    sqlStringBuilder.DataSource = dbSetting.DataSource;
                }

                if (!dbSetting.UserName.IsEmpty())
                {
                    sqlStringBuilder.UserID = dbSetting.UserName;
                }

                if (!dbSetting.Password.IsEmpty())
                {
                    sqlStringBuilder.Password = dbSetting.Password;
                }

                // set the integrated security status
                sqlStringBuilder.IntegratedSecurity = dbSetting.IntegratedSecuity;

                // now flip the properties that were changed
                dbContext.Database.Connection.ConnectionString = sqlStringBuilder.ConnectionString;
            }
            catch (Exception)
            {
                // set log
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
            var dbSetting = new DbSetting
                                {
                                    DataSource = dataSource, 
                                    Database = initialCatalog, 
                                    UserName = userId, 
                                    Password = password, 
                                    IntegratedSecuity = integratedSecuity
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