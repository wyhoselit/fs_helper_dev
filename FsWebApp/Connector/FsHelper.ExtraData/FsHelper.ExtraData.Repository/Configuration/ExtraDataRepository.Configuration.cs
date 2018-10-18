using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsHelper.ExtraData.Model;
using FsHelper.ExtraData.Repository.Helper;

namespace FsHelper.ExtraData.Repository
{
    public partial class ExtraDataRepository
    {
        public void AddConfig(string config)
        {
            Logger.Debug($"AddConfig: {config}");
            if (config.CheckAbsoluteUri())
            {
                Logger.Debug($"AddConfig: Url {config}"); ExtraDataConfiguration.ExtraUrls.Add(config);
            }
            else
            {
                Logger.Debug($"AddConfig: Local File {config}"); ExtraDataConfiguration.ExtraLocalFiles.Add(config);
            }
        }
        public void AddConfig(List<string> configs)
        {
            if(configs == null ) return;
            foreach (var config in configs)
            {
                AddConfig(config);
            }
        }

        public List<ExtraDataFormat> GetExtraAllData()
        {
            var allData = new List<ExtraDataFormat>();

            if (ExtraDataConfiguration.ExtraUrls.Any())
            {
                Logger.Debug($"GetExtraData: Url Data from #{ExtraDataConfiguration.ExtraUrls.Count}");
                allData.AddRange(GetUrlDataAsync().Result);
            }

            if (ExtraDataConfiguration.ExtraLocalFiles.Any())
            {
                Logger.Debug($"GetExtraData: Local Data from #{ExtraDataConfiguration.ExtraLocalFiles.Count}");
                allData.AddRange(GetLocalData());
            }

            return allData;
        }
    }
}