using fsWeb.WebApp.Core;

namespace FsWeb.WebApp.WinSetting
{
    #region

    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceProcess;
    using System.Windows.Forms;

    using FsWeb.WebApp.HostServices;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using FsWeb.WebApp.Models;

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
            string path = new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;

            this._webAppConfig = config;
            if (_webAppConfig.Host.IsEmpty()) _webAppConfig.Host = "localhost";
            if (_webAppConfig.Port.IsNull() || _webAppConfig.Port < 1) _webAppConfig.Port = 55555;
            if (_webAppConfig.ConfigFolder.IsEmpty()) _webAppConfig.ConfigFolder = path.GetFolder();

            //Logger.Debug("Setting Config: " + _webAppConfig.ToJsonNullIgnore());
            //var defaultConfig = new WebAppConfig();
            //if (_webAppConfig.ServiceName.IsEmpty())
            //{
            //    _webAppConfig.ServiceName = defaultConfig.ServiceName;
            //    _webAppConfig.ServiceDescription = defaultConfig.ServiceDescription;
            //    _webAppConfig.ServiceDisplayName = defaultConfig.ServiceDisplayName;
            //}
            //if (_webAppConfig.ConfigFile.IsEmpty())
            //{
            //    _webAppConfig.ConfigFile = defaultConfig.ConfigFile;
            //}


            this._webAppConfig.PropertyChanged += this._webAppConfig_PropertyChanged;
            this.InitializeComponent();
            this.Text += "<V: {0}>".FormatString(this.GetType().Assembly.GetVersion());
            this.SetFormValue();
            this.ResetRegistryInstall();
            this.helper_toolTips.SetToolTip(this.btn_Save, "Save To: " + this._webAppConfig.GetConfigFile);
            this.SwichServiceInstall();
        }

        private void _webAppConfig_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.statusStrip1.Text = e.PropertyName + " Changed.";
            if (e.PropertyName.Match("config"))
            {
                this.ResetRegistryInstall();
                this.helper_toolTips.SetToolTip(this.btn_Save, "Save To: " + this._webAppConfig.GetConfigFile);
            }
            this.btn_startService.Enabled = this._webAppConfig.IsConfigComplete;

            if (this._webAppConfig.IsConfigComplete)
            {
                this.helper_toolTips.SetToolTip(this.btn_startService, "Start Service.");
            }
            else
            {
                this.helper_toolTips.SetToolTip(this.btn_startService, "Please Complete Form.");
            }
            if (this.IsRegistryExisted)
            {
                this.btn_uninstallReg.Enabled = true;
                this.btn_Install.Text = "Update Registry";
                this.helper_toolTips.SetToolTip(this.btn_Install, "Update Registry.");
            }
            else
            {
                this.btn_uninstallReg.Enabled = false;
                this.btn_Install.Text = "Install Registry";
                this.helper_toolTips.SetToolTip(this.btn_Install, "Install Registry.");
                this.helper_toolTips.SetToolTip(this.btn_uninstallReg, "Not Found installed Registry.");
            }
            SwichServiceInstall();
        }

        private void SetFormValue()
        {
            if (!this._webAppConfig.Host.IsEmpty())
            {
                this.input_Host.Text = this._webAppConfig.Host;
            }
            if (this._webAppConfig.Port > 0)
            {
                this.input_Port.Text = this._webAppConfig.Port.ToString();
            }
            this.input_ConfigFolder.Text = this._webAppConfig.ConfigFolder;

            this.hostUrlLink.Links.Add(new LinkLabel.Link { LinkData = this._webAppConfig.GetHostUrl });
        }

        private void SetToRunComplete()
        {
            this.Cursor = Cursors.Default;
            this.btn_Save.Enabled = true;
            this.btn_Install.Enabled = true;
            this.btn_startService.Enabled = true;
            this.btn_uninstallReg.Enabled = true;
        }

        private void SetToWaiting()
        {
            this.Cursor = Cursors.WaitCursor;
            this.btn_startService.Enabled = false;
            this.btn_uninstallReg.Enabled = false;
            this.btn_Save.Enabled = false;
            this.btn_Install.Enabled = false;
        }

        private void hostUrlLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (this._serviceStarted)
            {
                this.StartBrowser();
                
            }
            else
            {
                this.StartService();
            }
            //StartBrowser();
        }

        private void StartBrowser()
        {
            var processStart = false;
            //http://www.dotnetperls.com/linklabel
            try
            {
                Process.Start("chrome", this._webAppConfig.GetHostUrl);
                processStart = true;
            }
            catch (Exception)
            {
                if (!processStart)
                {
                    Process.Start(this._webAppConfig.GetHostUrl);
                }
            }
            finally
            {
                if (!processStart)
                {
                    var startInfo = new ProcessStartInfo("iexplore", this._webAppConfig.GetHostUrl);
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
            this.SetToWaiting();

            var optStatus = new OperationStatus { Status = true };
            //if (!this._webAppConfig.IsConfigComplete)
            //{
            //    optStatus.Status = false;
            //    optStatus.Message = "Form Not Complete. Please Fill All.";
            //    this.PopupReturnMessage(optStatus);
            //    return;
            //}
            optStatus = this.SaveConfig();
            Logger.Debug("Save Config Status.".Add(string.Empty, optStatus.Message));
            optStatus.Message = "Configuration Saved.".Add(string.Empty, optStatus.Message);

            this.PopupReturnMessage(optStatus);
            this.SetToRunComplete();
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

        private void SwichServiceInstall()
        {
            var isInstalled = IsServiceInstalled();
            btn_FsWebUninstall.Enabled = isInstalled;
            
            if (!_webAppConfig.IsConfigComplete)
            {
                btn_installFsWebService.Enabled = false;
            }
            else
            {
                if (isInstalled)
                {
                    btn_installFsWebService.Text = "Service Installed";
                    btn_installFsWebService.Enabled = false;
                }
                else
                {
                    btn_installFsWebService.Text = "Install " + _webAppConfig.ServiceDisplayName;
                    btn_installFsWebService.Enabled = true;
                }
            }

        }
        private bool IsServiceInstalled()
        {
            return ServiceController.GetServices().Any(s => s.ServiceName == _webAppConfig.ServiceName);
        }

        private void btn_Install_Click(object sender, EventArgs e)
        {
            this.SetToWaiting();
            //if (IsRegistryExisted)
            //{
            //    UnInstallRegistry();
            //}
            //else
            //{
                var optStatus = this.SaveConfig();
                if (optStatus.Status)
                {
                    this.InstallRegistry();
                }
                else
                {
                    optStatus.Message = "Config File Save Problem. We Don't save to registry".Add(
                        string.Empty,
                        optStatus.Message);
                }
            //}
            this.SetToRunComplete();
        }

        private void ResetRegistryInstall()
        {
            if (this.IsRegistryExisted)
            {
                this.btn_Install.Text = "Update Reg.";
                this.btn_uninstallReg.Enabled = true;
            }
            else
            {
                this.btn_Install.Text = "Install Reg/Server";
                this.btn_uninstallReg.Enabled = false;
            }
        }

        private bool IsRegistryExisted
        {
            get
            {
                var regHelper = new RegistryHelper();
                return
                    regHelper.RegistryRead(this._webAppConfig.RegistryKey, this._webAppConfig.RegistrySubKey, "ConfigFolder").Status;
            }
        }

        private void InstallRegistry()
        {
            var regStatus = this._webAppConfig.SaveToRegistry();

            if (!regStatus.Status)
            {
                this.PopupReturnMessage(regStatus);
                return;
            }
            this.ResetRegistryInstall();
            regStatus.Message = "Registry Installed Sucessful.";

            this.PopupReturnMessage(regStatus);
        }

        private void UnInstallRegistry()
        {
            var regStatus = this._webAppConfig.RemoveRegistry();
            this.PopupReturnMessage(regStatus);
        }

        private OperationStatus SaveConfig()
        {
            Logger.Debug("Save Config.");
            var lastConfig = _webAppConfig;
            this.SetConfigFromForm();
            var saveState = this._webAppConfig.SaveConfig();
            if (saveState.Status)
            {
                var oldConfigFile = Path.Combine(lastConfig.ConfigFolder, lastConfig.GetConfigFile);
                var currentConfigFile = Path.Combine(_webAppConfig.ConfigFolder, this._webAppConfig.GetConfigFile);

                if (oldConfigFile != currentConfigFile)
                {
                    if (File.Exists(oldConfigFile))
                    {
                        File.Delete(oldConfigFile);
                    }
                }
               
            }
            return saveState;
        }

        private void SetConfigFromForm()
        {
            if(!input_Host.Text.IsEmpty())
                this._webAppConfig.Host = this.input_Host.Text;

            if (!input_Port.Text.IsEmpty())
            {
                int getPort = 0;
                var inputPort = this.input_Port.Text.ParseOrDefault(getPort);
                this._webAppConfig.Port = inputPort > 0 ? inputPort : this._webAppConfig.Port;
            }
           if(!input_ConfigFolder.Text.IsEmpty())
                this._webAppConfig.ConfigFolder = this.input_ConfigFolder.Text;

            Logger.Debug("Config Changed.".Add("", this._webAppConfig.ToJsonNullIgnore()));
        }

        private void selectFolder_Click(object sender, EventArgs e)
        {
            var openFolderDialog = new FolderBrowserDialog();

            openFolderDialog.RootFolder = Environment.SpecialFolder.MyComputer;
            openFolderDialog.SelectedPath = this.input_ConfigFolder.Text;
            //Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);

            if (openFolderDialog.ShowFolderBrowser() == DialogResult.OK)
            {
                this.input_ConfigFolder.Text = openFolderDialog.SelectedPath;
                this.helper_toolTips.SetToolTip(
                    this.btn_Save,
                    "Save To: " + Path.Combine(this.input_ConfigFolder.Text, this._webAppConfig.ConfigFile));
            }
        }

        private void StartService()
        {
            var hostUrl = "http://{0}:{1}".FormatString(this._webAppConfig.Host, this._webAppConfig.Port);
            NancySelfHostService hostService = new NancySelfHostService(hostUrl);
            this._serviceStarted = hostService.Start().Status;
            if (this._serviceStarted)
            {
                this.StartBrowser();
            }
            this.ResetServiceBtn();
        }

        private void StopService()
        {
            var hostUrl = "http://{0}:{1}".FormatString(this._webAppConfig.Host, this._webAppConfig.Port);
            NancySelfHostService hostService = new NancySelfHostService(hostUrl);
            hostService.Stop();
            this._serviceStarted = false;
            this.ResetServiceBtn();
        }

        private void ResetServiceBtn()
        {
            if (this._serviceStarted)
            {
                this.btn_startService.Text = "Stop Service";
            }
            else
            {
                this.btn_startService.Text = "Start Service";
            }
        }
        private void btn_startService_Click(object sender, EventArgs e)
        {
            if (this.btn_startService.Text.Match("Start"))
            {
                this.StartService();
            }
            else
            {
                this.StopService();
            }
            this.ResetServiceBtn();
        }

        private void btn_uninstallReg_Click(object sender, EventArgs e)
        {
            this.UnInstallRegistry();
        }

        private void btn_installFsWebService_Click(object sender, EventArgs e)
        {
            TopshelfInstaller.Install();
            this.SwichServiceInstall();
        }

        private void btn_FsWebUninstall_Click(object sender, EventArgs e)
        {
            TopshelfInstaller.Uninstall();
            this.SwichServiceInstall();
        }

        private void btn_AddSsl_Click(object sender, EventArgs e)
        {
            //netsh http add sslcert ipport=0.0.0.0:1234 certhash=303b4adb5aeb17eeac00d8576693a908c01e0b71 appid={00112233-4455-6677-8899-AABBCCDDEEFF} clientcertnegotiation=enable
            //https://coderead.wordpress.com/2014/08/07/enabling-ssl-for-self-hosted-nancy/

            //netsh http add urlacl url=https://+:4443/ user=YOUR_USERNAME
            //http://stackoverflow.com/questions/23869177/import-certificate-to-trusted-root-but-not-to-personal-command-line
            //certutil -importpfx somepfx.pfx

            //The appid is just a random guid, feel free to create your own.
            //netsh http add sslcert ipport=0.0.0.0:4443 certhash=‎YOUR_THUMBPRINT_WITHOUT_SPACES appid={06aabebd-3a91-4b80-8a15-adfd3c8a0b14} 
            //string certPath = @"E:\Projects\FSHelper.Dev\FsWebApp\FsWebApp.p12";
            //string certPass = "foreshow";

            //// Create a collection object and populate it using the PFX file
            //X509Certificate2Collection collection = new X509Certificate2Collection();
            //collection.Import(certPath, certPass, X509KeyStorageFlags.PersistKeySet);
            //foreach (X509Certificate2 cert in collection)
            //{
            //    Console.WriteLine("Subject is: '{0}'", cert.Subject);
            //    Console.WriteLine("Issuer is:  '{0}'", cert.Issuer);
            //}
        }

        //private void ConfigChanged(object sender, EventArgs e)
        //{
        //    this.SetConfigFromForm();
        //}
    }
}