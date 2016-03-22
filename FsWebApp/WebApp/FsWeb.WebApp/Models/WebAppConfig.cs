namespace FsWeb.WebApp.Models
{
    #region

    using System;
    using System.ComponentModel;
    using System.IO;
    using System.Net;
    using System.Reflection;

    using CommandLine;
    using CommandLine.Text;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using log4net;

    using Microsoft.Win32;

    using Newtonsoft.Json;

    #endregion

    public class WebAppConfig
    {
        private string _configFile;

        private string _configFolder;

        private string _serviceName;

        private string _serviceDisplayName;

        private string _serviceDescription;


        private string _host;

        private int _port;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppConfig()
        {
            //_host = Dns.GetHostName();
            //_port = 55555;
            //_configFolder = new ServiceRootPathProvider().GetRootPath();
            _serviceName = "FsWebHost";
            _serviceDisplayName = "Foreshow Web Host";
            _serviceDescription = "Foreshow Web Host Service";
            this._configFile = "webApp.Config";
        }

        [JsonIgnore]
        public RegistryKey RegistryKey
        {
            get
            {
                return Registry.LocalMachine;
            }
        }

        public string RegistrySubKey
        {
            get
            {
                return @"SOFTWARE\FsWebApp";
            }
        }

        [Option('h', "Host", Required = false, HelpText = "Input Host, or save using GUI.")]
        public string Host
        {
            get
            {
                return this._host;
            }
            set
            {
                this.SetPropertyField("Host", ref this._host, value);
            }
        }
        [Verb("install", HelpText = "Install WebApp Service ")]
        class Install
        {
             
        }

        [Verb("uninstall", HelpText = "Uninstall WebApp Service")]
        class Uninstall
        {

        }
        
        [Option('p', "Port", Required = false, HelpText = "Input Port, or save using GUI.")]
        public int Port
        {
            get
            {
                return this._port;
            }
            set
            {
                this.SetPropertyField("Host", ref this._port, value);
            }
        }

        public string ConfigFile
        {
            get
            {
                return this._configFile;
            }
            set
            {
                this.SetPropertyField("ConfigFile", ref this._configFile, value);
            }
        }
         [Option]
        public string ConfigFolder
        {
            get
            {
                return this._configFolder;
            }
            set
            {
                this.SetPropertyField("ConfigFolder", ref this._configFolder, value);
            }
        }
         [Option("servicename")]
        public string ServiceName
        {
            get
            {
                return this._serviceName ?? "";
            }
            set
            {
                this.SetPropertyField("ServiceName", ref this._serviceName, value);
            }
        }
         [Option("displayname")]
        public string ServiceDisplayName
        {
            get
            {
                return this._serviceDisplayName;
            }
            set
            {
                this.SetPropertyField("ServiceDisplayName", ref this._serviceDisplayName, value);
            }
        }
        [Option("description")]
        public string ServiceDescription
        {
            get
            {
                return this._serviceDescription;
            }
            set
            {
                this.SetPropertyField("ServiceDescription", ref this._serviceDescription, value);
            }
        }
        [JsonIgnore]
        public virtual string GetHostUrl
        {
            get
            {
                if (this._host.IsNotNull() && this._port.IsNotNull())
                {
                    return "http://{0}:{1}".FormatString(
                    this._host.Replace("+", Dns.GetHostName()),
                    this._port
                    );
                }
                return string.Empty;
            }
        }

        public OperationStatus RemoveRegistry()
        {
            var regHelper = new RegistryHelper();
            var regStatus = regHelper.DeleteSubKeyTree(this.RegistryKey, this.RegistrySubKey);
            regStatus.Message = "Uninstall Registry MainFolder".Add(string.Empty, regStatus.Message);
            return regStatus;
        }

        public OperationStatus SaveToRegistry()
        {
            var regHelper = new RegistryHelper();

            var regStatus = new OperationStatus { Status = true };

            regStatus = regHelper.RegistryWrite(
                this.RegistryKey,
                this.RegistrySubKey,
                "ConfigFolder",
                this.GetConfigFile.GetFolder());
            regStatus.Message = "Install Registry ConfigFolder".Add(string.Empty, regStatus.Message);

            if (!regStatus.Status)
            {
                return regStatus;
            }
            regStatus = regHelper.RegistryWrite(this.RegistryKey, this.RegistrySubKey, "ConfigFile", this.ConfigFile);
            regStatus.Message = "Install Registry ConfigFile".Add(string.Empty, regStatus.Message);
            if (!regStatus.Status)
            {
                return regStatus;
            }

            return regStatus;
        }

        public static WebAppConfig GetConfigFromRegistry()
        {
            var regHelper = new RegistryHelper();
            var config = new WebAppConfig();
            var regStatus = regHelper.RegistryRead(config.RegistryKey, config.RegistrySubKey, "ConfigFile");
            if (regStatus.Status)
            {
                config.ConfigFile = regStatus.OperationID as string;
            }

            regStatus = regHelper.RegistryRead(config.RegistryKey, config.RegistrySubKey, "ConfigFolder");
            if (regStatus.Status)
            {
                config.ConfigFolder = regStatus.OperationID as string;
            }

            return config.GetConfigFromFile;
        }

        [JsonIgnore]
        public virtual string GetConfigFile
        {
            get
            {
                if (this._configFile.IsNotNull() && this._configFolder.IsNotNull())
                {

                    return Path.Combine(this._configFolder, this._configFile);
                }
                return string.Empty;
            }
        }

        public OperationStatus SaveConfig()
        {
            if (this.IsConfigComplete)
            {
                return this.WriteJsonFile(this.GetConfigFile, false, JsonFormatting.Indented);
            }
            else
            {
                Logger.Info("Config Not Complete:" + this.ToJsonNullIgnore());
            }
            return new OperationStatus { Message = "Configuration not Complete. Please Check Again.", Status = false };
        }

        [JsonIgnore]
        public bool IsConfigComplete
        {
            get
            {
                Logger.Debug("Current Config." + this.ToJsonNullIgnore());

                return !this.Host.IsEmpty() 
                    && !this.Port.IsNull()
                    && !this.ServiceName.IsEmpty();
            }
        }
        
        public string CommandHelp
        {
            get
            {
                var helpMsg = string.Empty;
                string path = new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;
                string thisExe = path.GetFileName();
                try
                {
                    var help = Parser.Default.ParseArguments<WebAppConfig>(new[] { "--help" });
                    helpMsg = HelpText.AutoBuild(help);
                }
                catch (Exception)
                {
                }
                
                helpMsg = helpMsg.Add("",
                    "Run cmd as Administrator",
                    "To install Service: " + thisExe + " install",
                    "To Test Web: " + thisExe + " start",
                    "To Uninstall Web: " + thisExe + " uninstall"
                    );
                return helpMsg;
            }
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {

            if (field == null || !field.Equals(newValue))
            {
                field = newValue;
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        [JsonIgnore]
        public virtual WebAppConfig GetConfigFromFile
        {
            get
            {
                var config = new WebAppConfig();
                if (!File.Exists(this.GetConfigFile))
                {
                    Logger.Info("No config File: ".Add(this.GetConfigFile));
                    Logger.Debug("Current Config: " + config.ToJsonNullIgnore());
                    return config;
                }
                try
                {
                    config = this.GetConfigFile.ReadJsonFile<WebAppConfig>();
                    return config.IsNotNull() ? config : new WebAppConfig();
                }
                catch (Exception exp)
                {
                    Logger.Error("Read Config Error: ".Add(exp.Message), exp);
                    return new WebAppConfig();
                }
            }
        }
    }
}