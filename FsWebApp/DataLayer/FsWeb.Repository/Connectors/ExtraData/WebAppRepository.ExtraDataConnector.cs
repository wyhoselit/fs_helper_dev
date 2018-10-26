using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        private static string _extraDataConnectorType = "extraDataConnectorConfig";
        //private List<GeneralConnectorConfiguation> _allExtraDataConnectorConfiguations = new List<GeneralConnectorConfiguation>(); 
        public List<GeneralConnectorConfiguation> GetAllExtraDataConfiguations()
        {
            
                return GetAllGeneralConnectorConfiguations()
                    .Where(w => w.Type == _extraDataConnectorType)
                    .ToList();
                
        }

        //public OperationStatus UpdateExtraDataConnectorSetting(GeneralConnectorConfiguation setting)
        //{
        //    setting.Type = extraDataConnectorConfig;

        //    SaveGeneralConnectorConfig(setting);

        //    throw new NotImplementedException();
        //}

        public OperationStatus SaveExtraDataConnectorSetting(GeneralConnectorConfiguation config)
        {
            config.Type = _extraDataConnectorType;

            return    SaveGeneralConnectorConfig(config);
        }

        public GeneralConnectorConfiguation GetExtraDataConnectorConfiguation(int id)
        {
            return GetAllExtraDataConfiguations()
                .FirstOrDefault(i => i.Id == id) ?? new GeneralConnectorConfiguation();

        }

        public OperationStatus DeleteExtraDataConnectorConfiguration(GeneralConnectorConfiguation config)
        {
            config.Type = _extraDataConnectorType;
            return DeleteGeneralConfiguration(config);
        }

        public OperationStatus DeleteExtraDataConnectorConfiguration(int id)
        {
            return DeleteExtraDataConnectorConfiguration(GetExtraDataConnectorConfiguation(id));
        }
    }
}
