using Foreshow.Helper.Model;
using Microsoft.EnterpriseManagement.Administration;
using System.Collections.Generic;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface INotificationHelper
    {
        IList<NotificationSubscription> GetAllNotificationSubscription();

        /// <summary>
        /// Check Connections the status.
        /// </summary>
        /// <returns>OperationStatus</returns>
        OperationStatus ManagementGroupStatus { get; }
    }
}