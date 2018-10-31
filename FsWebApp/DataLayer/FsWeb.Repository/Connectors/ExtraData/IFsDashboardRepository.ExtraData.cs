using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsHelper.ExtraData.Model;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        ExtraDataList GetAllExtraDataList();
        List<CacheInformation> GetExtraDataCacheStatus();
        List<CacheInformation> CleanExtraDataCache();
    }
}