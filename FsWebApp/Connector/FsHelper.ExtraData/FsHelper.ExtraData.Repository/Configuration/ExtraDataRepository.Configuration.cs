using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsHelper.ExtraData.Model;

namespace FsHelper.ExtraData.Repository
{
    public partial class ExtraDataRepository
    {
        public bool IsConfigComplete
            => ExtraDataConfiguration.IsComplete;

        public void AddConfig(string config)
        {
            Logger.Debug($"AddConfig: {config}");
            if (config.CheckAbsoluteUri())
            {
                Logger.Debug($"AddConfig: Url {config}");
                ExtraDataConfiguration.ExtraUrls.Add(config);
            }
            else
            {
                Logger.Debug($"AddConfig: Local File {config}");
                ExtraDataConfiguration.ExtraLocalFiles.Add(config);
            }
        }

        public ExtraDataList GetExtraAllData()
        {
            var allData = new ExtraDataList();

            if (!IsConfigComplete)
            {
                Logger.Warn($"GetExtraAllData: Config is not Complete #{ExtraDataConfiguration.ToJson()}");
                return allData;
            }
            if (ExtraDataConfiguration.ExtraUrls.Any())
            {
                Logger.Debug($"GetExtraAllData: Url Data from #{ExtraDataConfiguration.ExtraUrls.Count}");
                allData.AddRange(GetUrlDataAsync().Result);
            }

            if (ExtraDataConfiguration.ExtraLocalFiles.Any())
            {
                Logger.Debug($"GetExtraAllData: Local Data from #{ExtraDataConfiguration.ExtraLocalFiles.Count}");
                allData.AddRange(GetLocalData());
            }

            return allData;
        }

        public void AddConfig(List<string> configs)
        {
            if (configs == null) return;
            foreach (var config in configs)
            {
                AddConfig(config);
            }
        }
    }
}