using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using MM.Monitor.Client;
using System.Collections.Generic;
using System.Windows.Forms;
using Version = MM.Monitor.Client.Version;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public class SCOMNotificationView : ClientPlugin
    {
        private const int Major = 1;
        private const int Minor = 1;
        private const int Revision = 2014110802;
        private SCOMManagementServer _scomManagementServer = new SCOMManagementServer();
        private List<string> _notificationList = new List<string>();

        public override Groups GetAdditionalComputerDetails()
        {
            GetScomServerSetting();
            NotificationHelper notificationHelper = new NotificationHelper(_scomManagementServer);

            var notificationContainer = new Groups();

            Group subscriptionGroup = new Group("Notification Subscriptions");
            if (notificationHelper.ManagementGroupStatus.Status)
            {
                var subscriptionList = notificationHelper.GetAllNotificationSubscription();
                int commandId = 0;

                foreach (var subscription in subscriptionList)
                {
                    commandId++;

                    _notificationList.Add(subscription.Name);
                    var title = "{0} : {1}".FormatString(
                        subscription.DisplayName
                        , (subscription.Enabled) ? " Enabled -> Disabled" : "Disabled-> Enabled"
                        );
                    var summary = notificationHelper.NotificationSubscriptionSummary(subscription);
                    subscriptionGroup.Items.Add(
                        new CommandItem(commandId
                            , title
                            , summary)
                        );
                }

                notificationContainer.Add(subscriptionGroup);
            }
            else
            {
                notificationContainer.Add(ScomError(notificationHelper));
            }

            return notificationContainer;
        }

        public override void CommandReceived(int commandId)
        {
            var notificationName = _notificationList[commandId - 1];
            NotificationHelper notificationHelper = new NotificationHelper(_scomManagementServer);

            var switchResult = notificationHelper.SwitchNotificationSubscription(notificationName);
        }

        private void GetScomServerSetting()
        {
            string scomServer = base.GetValueForKey("scomServer");
            string scomDomain = base.GetValueForKey("scomDomain");
            string scomUsername = base.GetValueForKey("scomUsername");
            string scomPassword = base.GetValueForKey("scomPassword");

            string windowsAuth = base.GetValueForKey("windowsAuth");
            windowsAuth = (windowsAuth.IsNull()) ? true.ToString() : false.ToString();

            _scomManagementServer.Server = (scomServer.IsNull()) ? "localhost" : scomServer;

            if (windowsAuth != true.ToString())
            {
                _scomManagementServer.Domain = scomDomain;
                _scomManagementServer.Username = scomUsername;
                _scomManagementServer.SecurePassword = scomPassword.ToSecure();
            }
        }

        public override Form GetConfigurationForm()
        {
            return new ScomNotificationViewConfig(this, this.GetPluginVersion());
        }

        private Group ScomError(NotificationHelper notificationHelper)
        {
            Group scomErrorGroup = new Group("SCOM Connection Error");
            SimpleItem message = new SimpleItem("Message: ", notificationHelper.ManagementGroupStatus.Message, SimpleItemStyle.ERROR);
            SimpleItem exception = new SimpleItem("Exception: ", notificationHelper.ManagementGroupStatus.ExceptionMessage, SimpleItemStyle.ERROR);

            scomErrorGroup.Items.Add(message);
            scomErrorGroup.Items.Add(exception);
            return scomErrorGroup;
        }

        public override string GetPluginName()
        {
            return "Foreshow SCOM Notification Plugin";
        }

        public override string GetPluginDescription()
        {
            return "Foreshow Plugin for SCOM Notification";
        }

        public override Version GetPluginVersion()
        {
            var v = new Version(
                major: Major
               , minor: Minor
               , revision: Revision
                );
            return v;
        }
    }
}