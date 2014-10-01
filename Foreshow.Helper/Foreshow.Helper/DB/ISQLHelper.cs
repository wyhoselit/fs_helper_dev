using Foreshow.Helper.Model;
using System.Collections.Generic;

namespace Foreshow.Helper.DB
{
    public interface ISQLHelper
    {
        OperationStatus CreateStoreProcedure(string storeProcedure);

        OperationStatus CheckSPFunctionsExist(List<string> spNames);

        OperationStatus DropStoreProcedure(List<string> spNames);

        OperationStatus DropFunctions(List<string> functionNames);
    }
}