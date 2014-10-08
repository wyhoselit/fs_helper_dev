using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model;
using Microsoft.EnterpriseManagement.Administration;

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
