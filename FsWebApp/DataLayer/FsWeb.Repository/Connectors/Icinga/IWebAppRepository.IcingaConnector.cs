using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        string IcingaModule { get; }
        List<IcingaConnectorConfiguration> GetAllIcingaConnectorConfiguations();
        //OperationStatus UpdateIcingaConnectorSetting(GeneralConnectorConfiguation setting);
        OperationStatus SaveIcingaConnectorConfiguration(IcingaConnectorConfiguration config);
        IcingaConnectorConfiguration GetIcingaConnectorConfiguation(int id);
        OperationStatus DeleteIcingaConnectorConfiguration(IcingaConnectorConfiguration config);
        OperationStatus DeleteIcingaConnectorConfiguration(int id);
    }
}