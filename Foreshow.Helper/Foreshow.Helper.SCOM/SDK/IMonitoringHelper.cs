using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System.Collections.Generic;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface IMonitoringHelper
    {
        IList<ManagementPackClass> GetAllClasses(string search = "");

        List<MonitoringObject> GetMonitoringObjects(string searchClass = "");
        List<PartialMonitoringObject> GetPartialMonitoringObjects(string searchClass = "");
    }
}