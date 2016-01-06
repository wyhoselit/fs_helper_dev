namespace FsHelper.Repository.WebApp.WinSetting
{
    #region

    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.IO;
    using System.Reflection;
    using System.Windows.Forms;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using FsHelper.Repository.WebApp.Models;

    using log4net;

    #endregion

    public partial class WebAppConfigSetting : Form
    {
        private WebAppConfig _webAppConfig;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private bool _serviceStarted;

        public WebAppConfigSetting(WebAppConfig config)
        {
            if (config.IsNull())
            {
                throw new ArgumentNullException("WebAppConfig null?");
            }
            _webAppConfig = config;

            _webAppConfig.PropertyChanged += _webAppConfig_PropertyChanged;
            InitializeComponent();
            Text += "<V: {0}>".FormatString(GetType().Assembly.GetName().Version);
            SetFormValue();
            ResetRegistryInstall();
            helper_toolTips.SetToolTip(btn_Save, "Save To: " + _webAppConfig.GetConfigFile);
        }

        private void _webAppConfig_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            statusStrip1.Text = e.PropertyName + " Changed.";
            if (e.PropertyName.Match("config"))
            {
                ResetRegistryInstall();
                helper_toolTips.SetToolTip(btn_Save, "Save To: " + _webAppConfig.GetConfigFile);
            }
            btn_startService.Enabled = _webAppConfig.IsConfigComplete;

            if (_webAppConfig.IsConfigComplete)
            {
                helper_toolTips.SetToolTip(btn_startService, "Start Service.");
            }
            else
            {
                helper_toolTips.SetToolTip(btn_startService, "Please Complete Form.");
            }
            if (IsRegistryExisted)
            {
                btn_uninstallReg.Enabled = true;
                btn_Install.Text = "Update Registry";
                helper_toolTips.SetToolTip(btn_Install, "Update Registry.");
            }
            else
            {
                btn_uninstallReg.Enabled = false;
                btn_Install.Text = "Install Registry";
                helper_toolTips.SetToolTip(btn_Install, "Install Registry.");
                helper_toolTips.SetToolTip(btn_uninstallReg, "Not Found installed Registry.");
            }
        }

        private void SetFormValue()
        {
            if (!_webAppConfig.Host.IsEmpty())
            {
                input_Host.Text = _webAppConfig.Host;
            }
            if (_webAppConfig.Port > 0)
            {
                input_Port.Text = _webAppConfig.Port.ToString();
            }
            input_ConfigFolder.Text = _webAppConfig.ConfigFolder;

            hostUrlLink.Links.Add(new LinkLabel.Link { LinkData = _webAppConfig.GetHostUrl });
        }

        private void SetToRunComplete()
        {
            Cursor = Cursors.Default;
            btn_Save.Enabled = true;
            btn_Install.Enabled = true;
        }

        private void SetToWaiting()
        {
            Cursor = Cursors.WaitCursor;
            btn_Save.Enabled = false;
            btn_Install.Enabled = false;
        }

        private void hostUrlLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_serviceStarted)
            {
                StartBrowser();
                
            }
            else
            {
                StartService();
            }
            //StartBrowser();
        }

        private void StartBrowser()
        {
            var processStart = false;
            //http://www.dotnetperls.com/linklabel
            try
            {
                Process.Start("chrome", _webAppConfig.GetHostUrl);
                processStart = true;
            }
            catch (Exception)
            {
                if (!processStart)
                {
                    Process.Start(_webAppConfig.GetHostUrl);
                }
            }
            finally
            {
                if (!processStart)
                {
                    var startInfo = new ProcessStartInfo("iexplore", _webAppConfig.GetHostUrl);
                    Process.Start(startInfo);
                }
            }
        }

        private void WebAppConfigSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void input_Save_Click(object sender, EventArgs e)
        {
            SetToWaiting();
            var optStatus = new OperationStatus { Status = true };
            if (!_webAppConfig.IsConfigComplete)
            {
                optStatus.Status = false;
                optStatus.Message = "Form Not Complete. Please Fill All.";
                PopupReturnMessage(optStatus);
                return;
            }
            optStatus = this.SaveConfig();
            Logger.Debug("Save Config Status.".Add(string.Empty, optStatus.Message));
            optStatus.Message = "Configuration Saved.".Add(string.Empty, optStatus.Message);

            this.PopupReturnMessage(optStatus);
            SetToRunComplete();
        }

        private void PopupReturnMessage(OperationStatus optStatus)
        {
            if (optStatus.Status)
            {
                MessageBox.Show(optStatus.Message);
            }
            else
            {
                MessageBox.Show(
                    "Operation Message Error.\n" + optStatus.Message,
                    "Operation Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_Install_Click(object sender, EventArgs e)
        {
            SetToWaiting();
            //if (IsRegistryExisted)
            //{
            //    UnInstallRegistry();
            //}
            //else
            //{
                var optStatus = SaveConfig();
                if (optStatus.Status)
                {
                    InstallRegistry();
                }
                else
                {
                    optStatus.Message = "Config File Save Problem. We Don't save to registry".Add(
                        string.Empty,
                        optStatus.Message);
                }
            //}
            SetToRunComplete();
        }

        private void ResetRegistryInstall()
        {
            if (IsRegistryExisted)
            {
                btn_Install.Text = "Update Reg.";
                btn_uninstallReg.Enabled = true;
            }
            else
            {
                btn_Install.Text = "Install Reg.";
                btn_uninstallReg.Enabled = false;
            }
        }

        private bool IsRegistryExisted
        {
            get
            {
                var regHelper = new RegistryHelper();
                return
                    regHelper.RegistryRead(_webAppConfig.RegistryKey, _webAppConfig.RegistrySubKey, "ConfigFolder").Status;
            }
        }

        private void InstallRegistry()
        {
            var regStatus = _webAppConfig.SaveToRegistry();

            if (!regStatus.Status)
            {
                PopupReturnMessage(regStatus);
                return;
            }
            ResetRegistryInstall();
            regStatus.Message = "Registry Installed Sucessful.";

            PopupReturnMessage(regStatus);
        }

        private void UnInstallRegistry()
        {
            var regStatus = _webAppConfig.RemoveRegistry();
            PopupReturnMessage(regStatus);
        }

        private OperationStatus SaveConfig()
        {
            Logger.Debug("Save Config.");
            var oldConfigFile = _webAppConfig.GetConfigFile;
            SetConfigFromForm();
            var saveState = _webAppConfig.SaveConfig();
            if (saveState.Status)
            {
                if (File.Exists(oldConfigFile))
                {
                    File.Delete(oldConfigFile);
                }
            }
            return saveState;
        }

        private void SetConfigFromForm()
        {
            _webAppConfig.Host = input_Host.Text;
            var inputPort = Convert.ToInt32(input_Port.Text);
            _webAppConfig.Port = inputPort > 0 ? inputPort : _webAppConfig.Port;
            _webAppConfig.ConfigFolder = input_ConfigFolder.Text;
            Logger.Debug("Config Changed.".Add("", _webAppConfig.ToJsonNullIgnore()));
        }

        private void selectFolder_Click(object sender, EventArgs e)
        {
            var openFolderDialog = new FolderBrowserDialog();

            openFolderDialog.RootFolder = Environment.SpecialFolder.MyComputer;
            openFolderDialog.SelectedPath = input_ConfigFolder.Text;
            //Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);

            if (openFolderDialog.ShowFolderBrowser() == DialogResult.OK)
            {
                input_ConfigFolder.Text = openFolderDialog.SelectedPath;
                helper_toolTips.SetToolTip(
                    btn_Save,
                    "Save To: " + Path.Combine(input_ConfigFolder.Text, _webAppConfig.ConfigFile));
            }
        }

        private void StartService()
        {
            var hostUrl = "http://{0}:{1}".FormatString(_webAppConfig.Host, _webAppConfig.Port);
            NancySelfHostService hostService = new NancySelfHostService(hostUrl);
            _serviceStarted = hostService.Start().Status;
            if (_serviceStarted)
            {
                StartBrowser();
            }
            ResetServiceBtn();
        }

        private void StopService()
        {
            var hostUrl = "http://{0}:{1}".FormatString(_webAppConfig.Host, _webAppConfig.Port);
            NancySelfHostService hostService = new NancySelfHostService(hostUrl);
            hostService.Stop();
            _serviceStarted = false;
            ResetServiceBtn();
        }

        private void ResetServiceBtn()
        {
            if (_serviceStarted)
            {
                btn_startService.Text = "Stop Service";
            }
            else
            {
                btn_startService.Text = "Start Service";
            }
        }
        private void btn_startService_Click(object sender, EventArgs e)
        {
            if (btn_startService.Text.Match("Start"))
            {
                StartService();
            }
            else
            {
                StopService();
            }
            ResetServiceBtn();
        }
    }
}