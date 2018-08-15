// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConnectionTools.cs" company="">
//   
// </copyright>
// <summary>
//   The connection tools.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.Repository
{
    #region

    

    #endregion

    /// <summary>
    ///     The connection tools.
    /// </summary>
    public static class ConnectionTools
    {
        public static OperationStatus CheckConnection(this DbContext source)
        {
            //https://stackoverflow.com/questions/19211082/testing-an-entity-framework-database-connection
            var opStatus = new OperationStatus {Status = true};

            try
            {
                source.Database.Connection.Open();

                if (!source.Database.Exists())
                {
                    opStatus.Status = false;
                    opStatus.Message = $"Database: {source.Database.Connection.ConnectionString} not Exists";

                }
                    

                source.Database.Connection.Close();
            }
            catch (SqlException exp)
            {
                return
                    OperationStatus.CreateFromException(
                        $"Sql Exception: {source.Database.Connection.ConnectionString}", exp);
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException($"Exception: {source.Database.Connection.ConnectionString}",
                    exp);
            }


            return opStatus;
        }

        // http://stackoverflow.com/questions/20216147/entity-framework-change-connection-at-runtime
        // all params are optional
        /// <summary>
        ///     The change database.
        /// </summary>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <param name="initialCatalog">
        ///     The initial catalog.
        /// </param>
        /// <param name="dataSource">
        ///     The data source.
        /// </param>
        /// <param name="userId">
        ///     The user id.
        /// </param>
        /// <param name="password">
        ///     The password.
        /// </param>
        /// <param name="integratedSecuity">
        ///     The integrated secuity.
        /// </param>
        /// <param name="configConnectionStringName">
        ///     The config connection string name.
        /// </param>
        public static void ChangeDatabase(
            this DbContext source,
            string initialCatalog = "",
            string dataSource = "",
            string userId = "",
            string password = "",
            bool integratedSecuity = true,
            string configConnectionStringName = "") /* this would be used if the
        *  connectionString name varied from 
        *  the base EF class name */
        {
            try
            {
                // use the const name if it's not null, otherwise
                // using the convention of connection string = EF contextname
                // grab the type name and we're done
                var configNameEf = string.IsNullOrEmpty(configConnectionStringName)
                    ? source.GetType().Name
                    : configConnectionStringName;

                // add a reference to System.Configuration
                var entityCnxStringBuilder =
                    new EntityConnectionStringBuilder(
                        ConfigurationManager.ConnectionStrings[configNameEf].ConnectionString);

                // init the sqlbuilder with the full EF connectionstring cargo
                var sqlCnxStringBuilder = new SqlConnectionStringBuilder(
                    entityCnxStringBuilder.ProviderConnectionString);

                // only populate parameters with values if added
                if (!string.IsNullOrEmpty(initialCatalog))
                {
                    sqlCnxStringBuilder.InitialCatalog = initialCatalog;
                }

                if (!string.IsNullOrEmpty(dataSource))
                {
                    sqlCnxStringBuilder.DataSource = dataSource;
                }

                if (!string.IsNullOrEmpty(userId))
                {
                    sqlCnxStringBuilder.UserID = userId;
                }

                if (!string.IsNullOrEmpty(password))
                {
                    sqlCnxStringBuilder.Password = password;
                }

                // set the integrated security status
                sqlCnxStringBuilder.IntegratedSecurity = integratedSecuity;

                // now flip the properties that were changed
                source.Database.Connection.ConnectionString = sqlCnxStringBuilder.ConnectionString;
            }
            catch (Exception)
            {
                // set log item if required
            }
        }
    }
}