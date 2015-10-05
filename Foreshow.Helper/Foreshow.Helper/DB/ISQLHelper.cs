#region

using System.Collections.Generic;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.DB
{
    /// <summary>
    ///     SQL Helper
    /// </summary>
    public interface ISQLHelper
    {
        /// <summary>
        ///     Creates the store procedure.
        /// </summary>
        /// <param name="storeProcedure">The store procedure.</param>
        /// <returns></returns>
        OperationStatus CreateStoreProcedure(string storeProcedure);

        /// <summary>
        ///     Checks the sp functions exist.
        /// </summary>
        /// <param name="spNames">The sp names.</param>
        /// <returns></returns>
        OperationStatus CheckSPFunctionsExist(List<string> spNames);

        /// <summary>
        ///     Drops the store procedure.
        /// </summary>
        /// <param name="spNames">The sp names.</param>
        /// <returns></returns>
        OperationStatus DropStoreProcedure(List<string> spNames);

        /// <summary>
        ///     Drops the functions.
        /// </summary>
        /// <param name="functionNames">The function names.</param>
        /// <returns></returns>
        OperationStatus DropFunctions(List<string> functionNames);

        /// <summary>
        /// Executes the non query.
        /// </summary>
        /// <param name="tsql">TSql for execute.</param>
        /// <returns></returns>
        OperationStatus ExecuteNonQuery(string tsql);
    }
}