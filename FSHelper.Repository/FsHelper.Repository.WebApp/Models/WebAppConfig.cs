namespace FsHelper.Repository.WebApp.Models
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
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
        
        private string _host;

        private int _port;

        
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppConfig()
        {
            _host = "+";
            _port = 55555;
            _configFolder = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);

            _configFile = "webApp.Config";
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
                return @"SOFTWARE\ForeshowRepo";
            }
        }
        [Option('h', "Host", Required = false, HelpText = "Input Host, or save using GUI Default: +.")]
        public string Host
        {
            get
            {
                return _host;
            }
            set
            {
                SetPropertyField("Host", ref  _host, value);
            }
        }

        [Option('p', "Port", Required = false, HelpText = "Input Port, or save using GUI Default: 55555.")]
        public int Port
        {
            get
            {
                return _port;
            }
            set
            {
                SetPropertyField("Host", ref  _port, value);
            }
        }

        public string ConfigFile
        {
            get
            {
                return _configFile;
            }
            set
            {
                SetPropertyField("ConfigFile", ref  _configFile, value);
            }
        }
        public string ConfigFolder
        {
            get
            {
                return _configFolder;
            }
            set
            {
                SetPropertyField("ConfigFolder", ref  _configFolder, value);
            }
        }
        [JsonIgnore]
        public virtual string GetHostUrl
        {
            get
            {
                return "http://".AddString(_host.RegReplace("+","localhost"), ":", Port);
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
            
            var regStatus = new OperationStatus{Status = true};
            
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
            regStatus = regHelper.RegistryWrite(
                this.RegistryKey,
                this.RegistrySubKey,
                "ConfigFile",
                this.ConfigFile);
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
           var regStatus = regHelper.RegistryRead(config.RegistryKey,
                config.RegistrySubKey,
                "ConfigFile"
                );
            if(regStatus.Status)
           config.ConfigFile = regStatus.OperationID as string;

           regStatus = regHelper.RegistryRead(config.RegistryKey,
                config.RegistrySubKey,
                "ConfigFolder"
                );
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
                return Path.Combine(_configFolder, _configFile);
            }
        }

        public OperationStatus SaveConfig()
        {
            if (IsConfigComplete)
            {
                  return this.WriteJsonFile(GetConfigFile, false, JsonFormatting.Indented);
            }
            return new OperationStatus { Message = "Configuration not Complete. Please Check Again.", Status = false };
        }

        
        public bool IsConfigComplete
        {
            get
            {
                return !Host.IsEmpty() && !Port.IsNull();
            }
        }

        public string CommandHelp
        {
            get
            {
                var help = Parser.Default.ParseArguments<WebAppConfig>(new[] { "--help" });
                return HelpText.AutoBuild(help);
            }
        }

        #region PropertyChanged
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!field.Equals(newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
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
                if (!File.Exists(GetConfigFile))
                {
                    Logger.Info("No config File: ".Add(GetConfigFile));
                    return config;
                }
                try
                {
                    config = GetConfigFile.ReadJsonFile<WebAppConfig>();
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