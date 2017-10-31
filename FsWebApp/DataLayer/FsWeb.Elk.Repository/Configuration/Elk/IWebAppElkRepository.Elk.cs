using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    #region

    

    #endregion

    public partial interface IWebAppElkRepository
    {
        OperationStatus DeleteElkConfiguration(int configId);
        OperationStatus DeleteElkConfiguration(ElkConfiguration config);
        OperationStatus SaveElkConfiguration(ElkConfiguration saveConfig);
        List<ElkConfiguration> GetAllElkConfigurations();
        ElkConfiguration GetElkConfiguration(int configId);
    }
}