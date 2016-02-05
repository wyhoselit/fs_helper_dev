using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;
using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Administration;

namespace Foreshow.Helper.SCOM.SDK
{
    public class NotificationHelper : INotificationHelper
    {
        private readonly ManagementGroup _managementGroup;
        private readonly OperationStatus _mgStatus = new OperationStatus {Status = true};

        public NotificationHelper(SCOMManagementServer managementServer)
        {
            var scomHelper = new SCOMHelper(managementServer);
            _mgStatus = scomHelper.ManagementGroupStatus;
            _managementGroup = scomHelper.GetManagementGroup();
        }

        public NotificationHelper(ManagementGroupConnectionSettings managementGroupConnection)
        {
            var scomHelper = new SCOMHelper(managementGroupConnection);
            _mgStatus = scomHelper.ManagementGroupStatus;
            _managementGroup = scomHelper.GetManagementGroup();
        }

        public NotificationHelper(string managementServer)
        {
            var scomHelper = new SCOMHelper(managementServer);
            _mgStatus = scomHelper.ManagementGroupStatus;
            _managementGroup = scomHelper.GetManagementGroup();
        }

        public NotificationHelper(ManagementGroup managementGroup)
        {
            if (managementGroup.IsNull())
            {
                _mgStatus.Status = false;
                _mgStatus.Message = "ManagementGroup is null";
            }
            _managementGroup = managementGroup;
        }

        public NotificationHelper(SCOMManagementServer managementServer, int timeout)
        {
            //http://stackoverflow.com/questions/4238345/asynchronously-wait-for-taskt-to-complete-with-timeout
        }

        public IList<NotificationSubscription> GetAllNotificationSubscription()
        {
            if (_managementGroup.IsConnected)
            {
                IList<NotificationSubscription> notificationSubscriptions =
                    _managementGroup.Notifications.GetNotificationSubscriptions();
                return notificationSubscriptions;
            }
            return null;
        }

        public OperationStatus ManagementGroupStatus
        {
            get { return _mgStatus; }
        }

        public NotificationSubscription GetNotificationSubscription(string notificationName)
        {
            NotificationSubscription notificationSubscription =
                _managementGroup.Notifications.GetNotificationSubscription(notificationName);
            return notificationSubscription;
        }

        public NotificationSubscription GetNotificationSubscription(Guid guid)
        {
            NotificationSubscription notificationSubscription =
                _managementGroup.Notifications.GetNotificationSubscription(guid);

            return notificationSubscription;
        }

        public string NotificationSubscriptionSummary(NotificationSubscription notificationSubscription)
        {
            string summary = String.Empty;

            //summary = summary.Add("Name:  {0}\n".FormatString(notificationSubscription.DisplayName));

            summary = summary.Add("Current Status: {0}\n".FormatString(
                (notificationSubscription.Enabled) ? "Enabled" : "Disabled"
                ));

            if (!notificationSubscription.Description.IsEmpty())
            {
                summary = summary.Add("Description\n{0}".FormatString(notificationSubscription.Description));
            }

            //summary = summary.Add("Criteria\n");

            //var alertSubscription = (AlertNotificationSubscription)notificationSubscription;

            //summary = summary.Add("{0}".FormatString(
            //   alertSubscription.Configuration.Criteria.ToJson()
            //    ));
            summary = summary.Add("Recipients \n");
            summary = notificationSubscription.ToRecipients.Aggregate(summary,
                (current, recipient) => current.Add("  {0}\n".FormatString(recipient.Name)));
            summary = notificationSubscription.CcRecipients.Aggregate(summary,
                (current, recipient) => current.Add("  {0}\n".FormatString(recipient.Name)));
            summary = notificationSubscription.BccRecipients.Aggregate(summary,
                (current, recipient) => current.Add("  {0}\n".FormatString(recipient.Name)));

            summary = summary.Add("Channels\n");
            summary = notificationSubscription.Actions.Aggregate(summary,
                (current, action) => current.Add("  {0}({1})\n".FormatString(action.DisplayName, action.Description)));
            return summary;
        }

        public OperationStatus SwitchNotificationSubscription(NotificationSubscription notificationSubscription)
        {
            var operationStatus = new OperationStatus {Status = true};
            try
            {
                notificationSubscription.Enabled = !notificationSubscription.Enabled;
                notificationSubscription.Update();
                operationStatus.OperationID = notificationSubscription;
                return operationStatus;
            }
            catch (Exception ex)
            {
                return OperationStatus.CreateFromException("Switch Notification Subscrition Error.", ex);
            }
        }

        public OperationStatus SwitchNotificationSubscription(string subscriptionName)
        {
            return SwitchNotificationSubscription(
                GetNotificationSubscription(subscriptionName)
                );
        }
    }
}