namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;
    using System.Dynamic;
    using System.Threading.Tasks;

    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    #endregion

    public partial interface IWebAppRepository
    {
        OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration scomConnectorView);

        Task<OperationStatus> SaveScomConnectorConfigAsync(ScomConnectorConfiguration scomConnectorView);

        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations();

        ScomConnectorConfiguration GetScomConnectorConfig(int configId);

        OperationStatus DeleteScomConfig(ScomConnectorConfiguration scomView);

        OperationStatus DeleteScomConfig(int configId);

        ExpandoObject GetFsDashboardConfigObject();
    }
}