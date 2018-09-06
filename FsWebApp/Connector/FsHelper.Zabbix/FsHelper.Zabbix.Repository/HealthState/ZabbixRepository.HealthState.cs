using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Zabbix.Models;
using FsHelper.Zabbix.Repository.HealthState;

namespace FsHelper.Zabbix.Repository
{
    public partial class ZabbixRepository
    {
        public ZabbixHealthStateDataViews GetAllHealhStateDataViews()
        {
            return GetAllHealhStateDataViewsAsync().Result;
        }

        public async Task<ZabbixHealthStateDataViews> GetAllHealhStateDataViewsAsync()
        {
            var queryTimer = DateRange.StartFrom(DateTime.Now);
            var stateViews = new ZabbixHealthStateDataViews();

            var lastDatas = await GetLastDataAsync();
            if (lastDatas.IsNull() || !lastDatas.Any())
            {
                queryTimer.End = DateTime.Now;
                _repoOperationStatus.Add(
                    $"{_zabbixConfiguration.GetConfigId()}: no icmp Last data.  [QueryTime:  {queryTimer}]");

                Logger.Info(
                    $"GetAllHealhStateDataViewsAsync: Cannot Get icmp data from db: {_zabbixConfiguration.GetConfigId()} " +
                    $" [QueryTime:  {queryTimer}]: ");
                return stateViews;
            }
            //add icmpping
            stateViews.AddRange(
                lastDatas.ToZabbixHealthStateDataViews(GetHostGroups)
                //lastDatas.ToZabbixHealthStateDataViews(new List<ZabbixHostGroups>())
                );

            queryTimer.End = DateTime.Now;

            _repoOperationStatus.Add(
                $"# of HealthState: {stateViews.Count} [QueryTime:  {queryTimer}] ");
            Logger.Info(
                $"GetAllHealthSateDataViewsFromCacheAsync: {_zabbixConfiguration.GetConfigId()}: # of HealthState: {stateViews.Count} [QueryTime:  {queryTimer}]");

            return stateViews;
        }
    }
}