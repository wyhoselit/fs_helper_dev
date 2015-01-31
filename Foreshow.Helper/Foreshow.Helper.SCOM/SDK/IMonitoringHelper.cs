using System.Collections.Generic;
using Foreshow.Helper.Model;
using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface IMonitoringHelper
    {
        /// <summary>
        ///     Check Connections the status.
        /// </summary>
        /// <returns>OperationStatus</returns>
        OperationStatus ManagementGroupStatus { get; }

        /// <summary>
        ///     Gets all classes.
        /// </summary>
        /// <param name="search">SQl Like search.</param>
        /// <returns></returns>
        IList<ManagementPackClass> GetAllClasses(string search = "");

        /// <summary>
        ///     Gets the monitoring objects.
        /// </summary>
        /// <param name="searchClass">SQl Like search.</param>
        /// <returns></returns>
        List<MonitoringObject> GetMonitoringObjects(string searchClass = "");

        /// <summary>
        ///     Gets the health state list.
        /// </summary>
        /// <param name="searchClass">SQl Like search.</param>
        /// <returns></returns>
        HealthStateList GetHealthStateList(string searchClass = "");

        /// <summary>
        ///     Gets the partial monitoring objects.
        /// </summary>
        /// <param name="searchClass">SQl Like search.</param>
        /// <returns></returns>
        List<PartialMonitoringObject> GetPartialMonitoringObjects(string searchClass = "");
    }
}