// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MultipleDbConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The multiple db configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Repository.Model
{
    #region

    using System;
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.Entity.Core.Common;
    using System.Data.SQLite;
    using System.Data.SQLite.EF6;

    using MySql.Data.Entity;
    using MySql.Data.MySqlClient;

    #endregion

    /// <summary>
    ///     The multiple db configuration.
    ///     http://stackoverflow.com/questions/26361592/same-application-different-databases-entity-framework-6-x-mysql-sql-server
    /// </summary>
    public class MultipleDbConfiguration : DbConfiguration
    {
        public MultipleDbConfiguration()
        {
            //Mysql
            //<add name="MySQL Data Provider" invariant="MySql.Data.MySqlClient" description=".Net Framework Data Provider for MySQL" type="MySql.Data.MySqlClient.MySqlClientFactory, MySql.Data, Version=6.8.3.0" />
            string invariantname = MySqlProviderInvariantName.ProviderName; //MySql.Data.MySqlClient
            SetDefaultConnectionFactory(new MySqlConnectionFactory());
            //this.AddDependencyResolver(new SingletonDependencyResolver<IDbConnectionFactory>(new MySql.Data.Entity.MySqlConnectionFactory()));
            SetProviderFactory(invariantname, new MySqlClientFactory());
            SetProviderServices(invariantname, new MySqlProviderServices());

            //http://stackoverflow.com/questions/20460357/problems-using-entity-framework-6-and-sqlite;
            //SQLite
            SetProviderFactory("System.Data.SQLite", SQLiteFactory.Instance);
            SetProviderFactory("System.Data.SQLite.EF6", SQLiteProviderFactory.Instance);
            SetProviderServices(
                "System.Data.SQLite",
                (DbProviderServices)SQLiteProviderFactory.Instance.GetService(typeof(DbProviderServices)));
            // EF dhttp://stackoverflow.com/questions/20354083/ef6-and-multiple-configurations-sql-server-and-sql-server-compactoes not know if the ce provider by default,
            // therefore it is required to be informed about it.
            // The connection factories are not necessary since the connection
            // is always created in the UnitOfWork classes
            //http://stackoverflow.com/questions/20354083/ef6-and-multiple-configurations-sql-server-and-sql-server-compact
            //SqlCe
            //SetProviderServices(SqlCeProviderServices.ProviderInvariantName, SqlCeProviderServices.Instance);
        }

        public static DbConnection GetMySqlConnection(string connectionString)
        {
            var connectionFactory = new MySqlConnectionFactory();
            return connectionFactory.CreateConnection(connectionString);
        }

        public static DbConnection GetSqLiteConnection(string connectionString)
        {
            return new SQLiteConnection
                       {
                           ConnectionString =
                               new SQLiteConnectionStringBuilder
                                   {
                                       DataSource = connectionString,
                                       ForeignKeys = true,
                                       DateTimeFormat =
                                           SQLiteDateFormats.UnixEpoch,
                                       DateTimeKind = DateTimeKind.Utc
                                   }
                               .ConnectionString
                       };
        }
    }
}