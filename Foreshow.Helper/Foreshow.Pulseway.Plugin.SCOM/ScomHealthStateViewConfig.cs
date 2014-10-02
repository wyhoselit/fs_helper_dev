using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using MM.Monitor.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Version = MM.Monitor.Client.Version;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public partial class ScomHealthStateViewConfig : Form
    {
        private IDataStore dataStore;

        private static readonly List<string> MpClassList = new List<string>
        {
            SCOMMPClass.MicrosoftWindowsComputer,
            SCOMMPClass.SystemWebSite,
            SCOMMPClass.MicrosoftSQLServerDBEngine,
            SCOMMPClass.SystemDatabase,
            SCOMMPClass.MicrosoftSystemCenterAgent,
            SCOMMPClass.MicrosoftSystemCenterHealthService,
            SCOMMPClass.MicrosoftUnixComputer,
            SCOMMPClass.MicrosoftWindowsHyperVVirtualMachine,
            SCOMMPClass.MicrosoftWindowsServerADSite,
            SCOMMPClass.MicrosoftWindowsServerDNSDNSDomain
        };

        private string _userMpClassLIst = String.Empty;

        public ScomHealthStateViewConfig(IDataStore dataStore, Version version)
        {
            this.dataStore = dataStore;

            InitializeComponent();

            this.Text.Add("v{0}.{1}.{2}".FormatString(version.Major, version.Minor, version.Revision));
            GetDataStoreData();
        }

        private void GetDataStoreData()
        {
            string scomServer = dataStore.GetValueForKey("scomServer");
            input_scomServer.Text = scomServer.IsNotNull() ? scomServer : "localhost";

            string windowsAuth = dataStore.GetValueForKey("windowsAuth");

            if (windowsAuth == true.ToString())
            {
                ckb_WindowsAuth.Checked = true;
            }
            else
            {
                ckb_WindowsAuth.Checked = false;

                string scomDomain = dataStore.GetValueForKey("scomDomain");
                input_scomDomain.Text = scomDomain;
                string scomUsername = dataStore.GetValueForKey("scomUsername");
                input_scomUsername.Text = scomUsername;
                var scomPassword = dataStore.GetValueForKey("scomPassword");
                input_scomPassword.Text = scomPassword;
            }
            _userMpClassLIst = dataStore.GetValueForKey("mpClassList");
        }

        private void ckb_WindowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            input_scomDomain.ReadOnly = ckb_WindowsAuth.Checked;
            input_scomUsername.ReadOnly = ckb_WindowsAuth.Checked;
            input_scomPassword.ReadOnly = ckb_WindowsAuth.Checked;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveData();
            Close();
        }

        private void SaveData()
        {
            dataStore.SetValueForKey("scomServer", input_scomServer.Text);
            dataStore.SetValueForKey("windowsAuth", ckb_WindowsAuth.Checked.ToString());
            dataStore.SetValueForKey("scomDomain", input_scomDomain.Text);
            dataStore.SetValueForKey("scomUsername", input_scomUsername.Text);
            dataStore.SetValueForKey("scomPassword", input_scomPassword.Text);
            //http://msdn.microsoft.com/en-us/library/system.windows.forms.checkedlistbox.checkeditems(v=vs.110).aspx
            //foreach (var indexChecked in input_healthStateList.CheckedItems)
            var mpClassList = input_mpClassList.CheckedItems.ToJson();
            dataStore.SetValueForKey("mpClassList", mpClassList);
        }

        private void btn_scomTestConnection_Click(object sender, EventArgs e)
        {
            System.Threading.Tasks.Task.Factory.StartNew(MonitoringHelperTest);
        }

        private SCOMManagementServer GetScomServerSetting()
        {
            string scomServer = input_scomServer.Text;
            string scomDomain = input_scomDomain.Text;
            string scomUsername = input_scomUsername.Text;
            string scomPassword = input_scomPassword.Text;
            SCOMManagementServer scomManagementServer = new SCOMManagementServer { Server = scomServer };

            if (!ckb_WindowsAuth.Checked)
            {
                scomManagementServer.Domain = scomDomain;
                scomManagementServer.Username = scomUsername;
                scomManagementServer.SecurePassword = scomPassword.ToSecure();
            }
            return scomManagementServer;
        }

        private void Message(string title, string message, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }

        private void Running(bool isRunning)
        {
            btn_Save.Enabled = (!isRunning);
            btn_scomTestConnection.Enabled = (!isRunning);
            input_scomDomain.Enabled = (!isRunning);
            input_scomServer.Enabled = (!isRunning);
            input_scomUsername.Enabled = (!isRunning);
            input_scomPassword.Enabled = (!isRunning);
            ckb_WindowsAuth.Enabled = (!isRunning);
        }

        private void MonitoringHelperTest()
        {
            //var healthStateJson = input_healthStateList.CheckedItems.ToJson();

            //Message("Health Select", healthStateJson);

            Running(true);
            SCOMManagementServer scomManagementServer = GetScomServerSetting();

            if (scomManagementServer.Server.IsEmpty())
            {
                Message("SCOM Server Empty", "SCOM Server name can't be empty. Please Fill this information.", MessageBoxIcon.Error);
                input_scomServer.Focus();
                Running(false);
                return;
            }

            MonitoringHelper monitoringHelper = new MonitoringHelper(
            scomManagementServer
            );
            var opStatus = monitoringHelper.ManagementGroupStatus;

            if (opStatus.Status)
            {
                //btn_Save.Enabled = true;
                Message("SCOM Connection Test.",
                                    "Connect to {0} successfully.".FormatString(scomManagementServer.Server));

                SaveData();
            }
            else
            {
                Message("SCOM Connection Test",
                    "Connection fail to {0}\n Error: {1}\n Exception:{2}".FormatString(
                        scomManagementServer.Server,
                        opStatus.Message,
                        opStatus.ExceptionMessage
                    ),
                    MessageBoxIcon.Error
                    );
                //btn_Save.Enabled = false;
            }
            Running(false);
        }

        private void ScomHealthStateViewConfig_Load(object sender, EventArgs e)
        {
            //Form Init
            input_mpClassList.CheckOnClick = true;
            var classItem = input_mpClassList.Items;
            //http://www.dotnetperls.com/checkedlistbox
            var userMpClassList = _userMpClassLIst.JsonToList();

            foreach (var mpClass in MpClassList)
            {
                var isChecked = true;

                if (userMpClassList.Count > 0)
                {
                    isChecked = userMpClassList.Any(f => f.Contains(mpClass)) ? true : false;
                }
                classItem.Add(mpClass, isChecked);
            }
        }
    }
}