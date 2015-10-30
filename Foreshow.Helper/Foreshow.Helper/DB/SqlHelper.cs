// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlHelper.cs" company="">
//   
// </copyright>
// <summary>
//   Sql Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.DB
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    using Foreshow.Helper.Model;
    using Foreshow.Helper.Model.DB;

    using log4net;

    #endregion

    /// <summary>
    ///     Sql Helper
    /// </summary>
    public class SqlHelper : ISQLHelper
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _dbsetting.
        /// </summary>
        private readonly DBSetting _dbsetting;

        /// <summary>
        ///     The _sqlconn.
        /// </summary>
        private SqlConnection _sqlconn;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqlHelper" /> class.
        /// </summary>
        public SqlHelper()
        {
            _dbsetting = new DBSetting { Database = "master", DataSource = "localhost", Auth = LoginType.WindowsUser };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlHelper"/> class.
        /// </summary>
        /// <param name="dbsetting">
        /// The dbsetting.
        /// </param>
        public SqlHelper(DBSetting dbsetting)
        {
            _dbsetting = dbsetting;
        }

        /// <summary>
        /// Checks the sp functions exist.
        /// </summary>
        /// <param name="spNames">
        /// The sp names.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus CheckSPFunctionsExist(List<string> spNames)
        {
            var optStatus = new OperationStatus { Status = true };
            var existingSP = new List<string>();
            try
            {
                ConnectDataBase();
                _sqlconn.Open();
                var namelist = "'" + string.Join<string>("','", spNames) + "'";

                var sqlcmd = @"SELECT Name,Type FROM sysobjects
                                                     WHERE
                                                        type in ('P', 'TF','FN','IF')
                                                        and name in ({0})
                                            ".FormatString(namelist);

                var cmd = new SqlCommand(sqlcmd, _sqlconn);
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                    {
                        existingSP.Add(reader.GetOrdinal("Name").ToString());
                    }

                _sqlconn.Close();

                // IEnumerable<string> difference = spNames.Except(existingSP);
                // if (!difference.Any()) { }
                if (existingSP.Count != spNames.Count)
                {
                    Logger.Warn(
                        "CheckSPFunctionsExist: Number of search SP({0}) not match Database SP({1})".FormatString(
                            spNames.Count, 
                            existingSP.Count));
                    optStatus.Status = false;
                    optStatus.Message = "Number of search SP({0}) not match Database SP({1})".FormatString(
                        spNames.Count, 
                        existingSP.Count);
                }

                optStatus.OperationID = existingSP.Count;

                return optStatus;
            }
            catch (SqlException se)
            {
                Logger.Error("CheckSPFunctionsExist: Check Store Procedure/Functions Error", se);
                return OperationStatus.CreateFromException("Check Store Procedure/Functions Error", se);
            }
            catch (Exception ex)
            {
                Logger.Error("CheckSPFunctionsExist: Check Store Procedure/Functions Exception", ex);
                return OperationStatus.CreateFromException("Check Store Procedure/Functions Exception", ex);
            }
        }

        /// <summary>
        /// Creates the store procedure.
        /// </summary>
        /// <param name="storeProcedure">
        /// The store procedure.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus CreateStoreProcedure(string storeProcedure)
        {
            // ConnectDataBase();
            return ExecuteNonQuery(storeProcedure);
        }

        /// <summary>
        /// Drops the store procedure.
        /// </summary>
        /// <param name="spNames">
        /// The sp names.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus DropStoreProcedure(List<string> spNames)
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                // Logger.Debug("Drop SP: Call Connect Database.");
                // var connectDataBase = ConnectDataBase();
                // Logger.Debug("Drop SP: DB Open." + connectDataBase.Message);
                foreach (var spName in spNames)
                {
                    var deleteQuery = @"IF OBJECT_ID('{0}') IS NOT NULL
                                            DROP PROCEDURE {0}
                                        ".FormatString(spName);
                    Logger.Debug("Drop SP: Execute: {0}".FormatString(deleteQuery));
                    var executeNonQuery = ExecuteNonQuery(deleteQuery);
                    if (!executeNonQuery.Status)
                    {
                        executeNonQuery.DebugPrint();
                    }
                }

                Logger.Debug("Drop SP: Call CheckSPFunctionsExist");
                var existingStoreProcedure = CheckSPFunctionsExist(spNames);

                if (existingStoreProcedure.OperationID.IsNotNull())
                {
                    if ((int)existingStoreProcedure.OperationID == 0)
                    {
                        return optStatus;
                    }

                    optStatus.Status = false;
                    Logger.Debug(
                        "Drop SP:Drop Stored Procedure Error. {0} Left in Database.".FormatString(
                            (int)existingStoreProcedure.OperationID));
                    optStatus.Message =
                        "Drop Stored Procedure Error. {0} Left in Database.".FormatString(
                            (int)existingStoreProcedure.OperationID);
                }
                else
                {
                    optStatus = existingStoreProcedure; // pass error.
                    optStatus.Status = false;
                    optStatus.Message = "Can't get Store Procedure Information.";
                    Logger.Debug("Drop SP: Can't get Store Procedure Information.");
                }
            }
            catch (SqlException se)
            {
                Logger.Error("Drop SP: Check Store Procedure/Functions Error.", se);
                return OperationStatus.CreateFromException("Check Store Procedure/Functions Error", se);
            }
            catch (Exception ex)
            {
                Logger.Error("Drop SP: Check Store Procedure/Functions Exception", ex);
                return OperationStatus.CreateFromException("Check Store Procedure/Functions Exception", ex);
            }

            return optStatus;
        }

        /// <summary>
        /// Drops the functions.
        /// </summary>
        /// <param name="functionNames">
        /// The function names.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus DropFunctions(List<string> functionNames)
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                // ConnectDataBase();
                // Logger.Debug("DropFunctions: Try to Connect to Database.");
                var connectDataBase = ConnectDataBase();
                if (!connectDataBase.Status)
                {
                    return connectDataBase;
                }

                // _sqlconn.Open();
                Logger.Debug("DropFunctions: SQL Connection Open.");

                foreach (var function in functionNames)
                {
                    var deleteQuery = @"IF OBJECT_ID('{0}') IS NOT NULL
                                            DROP FUNCTION {0}
                                        ".FormatString(function);
                    Logger.Debug("DropFunctions: Execute: {0}".FormatString(deleteQuery));
                    ExecuteNonQuery(deleteQuery);
                }

                // _sqlconn.Close();
                Logger.Debug("DropFunctions: SQL Connection Closed.");
                Logger.Debug("DropFunctions: Call CheckSPFunctionsExist.");
                var existingFunction = CheckSPFunctionsExist(functionNames);

                optStatus.DebugPrint();
                if (existingFunction.OperationID.IsNotNull())
                {
                    if ((int)existingFunction.OperationID == 0)
                    {
                        return optStatus;
                    }

                    optStatus.Status = false;
                    optStatus.Message =
                        "Drop Stored Procedure Error. {0} Left in Database.".FormatString(
                            (int)existingFunction.OperationID);
                    Logger.Debug(
                        "DropFunctions: Drop Stored Procedure Error. {0} Left in Database.".FormatString(
                            (int)existingFunction.OperationID));
                }
                else
                {
                    optStatus = existingFunction; // pass error.
                    optStatus.Message += "\nCan't get Function list.";
                    Logger.Debug(
                        "DropFunctions: Drop Stored Procedure Error. {0} Left in Database.".FormatString(
                            (int)existingFunction.OperationID));
                }
            }
            catch (SqlException se)
            {
                Logger.Error("DropFunctions: Drop Function Error", se);
                return OperationStatus.CreateFromException("Drop Function Error", se);
            }
            catch (Exception ex)
            {
                Logger.Error("DropFunctions: Drop Function Error", ex);
                return OperationStatus.CreateFromException("Drop Function Exception", ex);
            }

            return optStatus;
        }

        /// <summary>
        /// The execute non query.
        /// </summary>
        /// <param name="tsql">
        /// The tsql.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus ExecuteNonQuery(string tsql)
        {
            var optStatus = new OperationStatus { Status = true };
            var connectDataBase = ConnectDataBase();

            if (!connectDataBase.Status)
            {
                return connectDataBase;
            }

            if (_sqlconn.State != ConnectionState.Open)
            {
                _sqlconn.Open();
            }

            var sqlCmds = Regex.Split(tsql, @"GO\r\n|GO\n|GO\s+\n|GO\s+\r\n");
            foreach (var thiscmd in sqlCmds)
            {
                try
                {
                    if (thiscmd.Trim().Any())
                    {
                        var sqlcmd = new SqlCommand();
                        sqlcmd.CommandText = thiscmd;
                        sqlcmd.Connection = _sqlconn;
                        var numAffect = sqlcmd.ExecuteNonQuery();
                        optStatus.Message = thiscmd + "(" + numAffect + ")";
                    }
                }
                catch (SqlException se)
                {
                    Logger.Error("ExecuteNonQuery: SQL Error {0}".FormatString(tsql), se);
                    return OperationStatus.CreateFromException("Excute Non Query Error " + se.Message, se);
                }
                catch (Exception e)
                {
                    Logger.Error("ExecuteNonQuery: Error {0}".FormatString(tsql), e);
                    return OperationStatus.CreateFromException("Excute Non Query Error " + e.Message, e);
                }
            }

            if (_sqlconn.State != ConnectionState.Closed)
            {
                _sqlconn.Close();
            }

            return optStatus;
        }

        /// <summary>
        ///     The connect data base.
        /// </summary>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        private OperationStatus ConnectDataBase()
        {
            var optStatus = new OperationStatus { Status = true };

            try
            {
                if (_sqlconn != null && _sqlconn.State == ConnectionState.Open)
                {
                    Logger.Debug("ConnectDatabase: Sql State is open.");
                    return optStatus;
                }

                // Compose and use a connection string
                // http://blogs.msdn.com/b/cbowen/archive/2007/03/05/sqlconnectionstringbuilder.aspx
                var csb = new SqlConnectionStringBuilder();

                csb.DataSource = _dbsetting.DataSource;
                csb.InitialCatalog = _dbsetting.Database;
                if (_dbsetting.Auth == LoginType.WindowsUser)
                {
                    csb.IntegratedSecurity = true;
                }
                else
                {
                    csb.UserID = _dbsetting.UserName;
                    csb.Password = _dbsetting.Password;
                }

                Logger.Debug("ConnectDatabase: Create New Sql Connection: {0}".FormatString(csb.ConnectionString));
                _sqlconn = new SqlConnection(csb.ConnectionString);
            }
            catch (SqlException se)
            {
                Logger.Error("ConnectDatabase: SQl Connection Error", se);
                return OperationStatus.CreateFromException("SQl Connection Error", se);
            }
            catch (Exception ex)
            {
                Logger.Error("ConnectDatabase: SQl Connection Error", ex);
                return OperationStatus.CreateFromException("SQl Connection Error", ex);
            }

            return optStatus;
        }
    }
}