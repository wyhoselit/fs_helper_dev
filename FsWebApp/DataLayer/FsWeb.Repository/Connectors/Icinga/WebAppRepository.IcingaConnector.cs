using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Icinga.Helpers;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public static readonly string IcingaConnectorType = "icingaConnectorConfig";

        public List<IcingaConnectorConfiguration> GetAllIcingaConnectorConfiguations()
        {
            return GetAllGeneralConnectorConfiguations()
                .Where(w => w.Type == IcingaConnectorType)
                .Select(s => s
                    .ToIcingaConnectorConfiguration())
                .ToList();
        }

        //public OperationStatus UpdateIcingaConnectorSetting(GeneralConnectorConfiguation setting)
        //{
        //    setting.Type = extraDataConnectorConfig;

        //    SaveGeneralConnectorConfig(setting);

        //    throw new NotImplementedException();
        //}

        public OperationStatus SaveIcingaConnectorConfiguration(IcingaConnectorConfiguration config)
        {
            if (config.Id.IsNotNull() && config.Id > 0)
            {
                var currentConfig = GetIcingaConnectorConfiguation(config.Id);
                //check password is change?
                if (config.MysqlPassword != currentConfig.MysqlPassword)
                {
                    //re encrypt
                    config.MysqlPassword = config.MysqlPassword.Encrypt();
                }
            }
            else
            {
                config.MysqlPassword = config.MysqlPassword.Encrypt();
            }


            var saveConfig = config.ToGeneralConnectorConfiguation();
            
            var saved = SaveGeneralConnectorConfig(saveConfig);
            if (saved.Status)
            {
                saved.Data = ((GeneralConnectorConfiguation)saved.Data).ToIcingaConnectorConfiguration();
            }
            return saved;
        }

        public IcingaConnectorConfiguration GetIcingaConnectorConfiguation(int id)
        {
            return GetAllIcingaConnectorConfiguations()
                .FirstOrDefault(i => i.Id == id)
                   ?? new IcingaConnectorConfiguration();
        }

        public OperationStatus DeleteIcingaConnectorConfiguration(IcingaConnectorConfiguration config)
        {
            var delConfig = config.ToGeneralConnectorConfiguation();
            
            var deleted = DeleteGeneralConfiguration(delConfig);
            //deleted.Data = GetAllIcingaConnectorConfiguations();
            return deleted;
        }

        public OperationStatus DeleteIcingaConnectorConfiguration(int id)
        {
            return DeleteIcingaConnectorConfiguration(GetIcingaConnectorConfiguation(id));
        }
    }
}