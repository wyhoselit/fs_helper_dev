using Foreshow.Helper.Model;

namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;
    using System.Threading.Tasks;

    using FSHelper.Scom.Model;

    #endregion

    public partial interface IScomRepository
    {

        ScomConfiguration ScomConfiguration { get; }
        OperationStatus RepoOperationStatus { get; }
        void Dispose();
    }
}