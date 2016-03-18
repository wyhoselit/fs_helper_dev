namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;

    using FSHelper.Scom.Model;

    #endregion

    public partial interface IScomRepository
    {

        ScomConfiguration ScomConfiguration { get; }
    }
}