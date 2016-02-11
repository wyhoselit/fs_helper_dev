namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    #endregion

    public partial interface IWebAppRepository
    {
        OperationStatus SaveScomConnectorConfig(ScomConnectorConfigView scomConnectorView);

        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations();

        ScomConnectorConfigView GetScomConnectorView(int configId);

        OperationStatus DeleteScomConfig(ScomConnectorConfigView scomView);

        OperationStatus DeleteScomConfig(int configId);
    }
}