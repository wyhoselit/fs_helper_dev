using System.Dynamic;

namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    #endregion

    public partial interface IWebAppRepository
    {
        Dictionary<string, string> GetFsDashboardConfigCache();
        Dictionary<string, string> GetFsDashboardConfig();
        ExpandoObject GetFsDashboardConfigObject();

        ExpandoObject GetFsDashboardConfigObjectCache();


        OperationStatus SaveFsDashboardConfig(Dictionary<string, object> dbConfig);
        OperationStatus SaveFsDashboardConfig(Dictionary<string, string> dbConfig);

    }
}