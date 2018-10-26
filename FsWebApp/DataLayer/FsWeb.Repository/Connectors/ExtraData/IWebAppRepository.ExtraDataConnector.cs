using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        List<GeneralConnectorConfiguation> GetAllExtraDataConfiguations();
        //OperationStatus UpdateExtraDataConnectorSetting(GeneralConnectorConfiguation setting);
        OperationStatus SaveExtraDataConnectorSetting(GeneralConnectorConfiguation config);
        GeneralConnectorConfiguation GetExtraDataConnectorConfiguation(int id);
        OperationStatus DeleteExtraDataConnectorConfiguration(GeneralConnectorConfiguation config);
        OperationStatus DeleteExtraDataConnectorConfiguration(int id);
    }
}