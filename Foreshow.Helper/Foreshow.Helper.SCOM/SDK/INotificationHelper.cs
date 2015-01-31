using System.Collections.Generic;
using Foreshow.Helper.Model;
using Microsoft.EnterpriseManagement.Administration;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface INotificationHelper
    {
        /// <summary>
        ///     Check Connections the status.
        /// </summary>
        /// <returns>OperationStatus</returns>
        OperationStatus ManagementGroupStatus { get; }

        IList<NotificationSubscription> GetAllNotificationSubscription();
    }
}