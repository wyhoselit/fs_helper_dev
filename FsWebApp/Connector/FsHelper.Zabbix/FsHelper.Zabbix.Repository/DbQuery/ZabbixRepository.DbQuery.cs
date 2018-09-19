using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Zabbix.Models;
using FsHelper.Zabbix.Models.ZabbixDb;

namespace FsHelper.Zabbix.Repository
{
    public partial class ZabbixRepository
    {

        public List<ZabbixHostGroups> GetHostGroups
        {
            get
            {
                return _cacheData.GetOrSetRuntimeData(
                    () =>
                    {
                        try
                        {
                            var queryTimer = DateRange.StartFrom(DateTime.Now);

                            var tableQuery = @"SHOW TABLES LIKE 'hstgrp'";
                            var isHstGrp = DataContext.Database.SqlQuery<string>(tableQuery);

                            //Logger.Debug($"isHstGrp: {isHstGrp.JoinFormat(";","")} [{isHstGrp.Any()}] ");

                            var query = @"SELECT hg.hostid , g.name as GroupName  FROM hosts_groups hg 
join hstgrp g on g.groupid = hg.groupid";

                            if (!isHstGrp.Any())
                            {
                                query = @"SELECT hg.hostid , g.name as GroupName  FROM hosts_groups hg 
join groups g on g.groupid = hg.groupid";
                            }
                            var hostGroups = DataContext.Database.SqlQuery<ZabbixDbHostIdGroup>(query).ToList();

                            queryTimer.End = DateTime.Now;
                            RepoOperationStatus.Add(
                                $"# of hostGroup: {hostGroups.Count()} [QueryTime:  {queryTimer}] ");
                            Logger.Debug($"# of hostGroup: {hostGroups.Count()} [QueryTime:  {queryTimer}] ");

                            return hostGroups?.ToList()
                                .GroupBy(g => g.HostId)
                                .Select(t =>
                                    new ZabbixHostGroups
                                    {
                                        HostId = t.Key,
                                        Groups = t.Select(s => s.GroupName)
                                            .Distinct()
                                            .JoinFormat(";", "")
                                    })
                                .ToList();
                        }
                        catch (Exception ex)
                        {
                            RepoOperationStatus.Add($"GetHostGroups: Error", ex);
                            Logger.Error($"GetHostGroups: Error{_zabbixConfiguration.ToJsonNullIgnore()}", ex);
                            return null;
                        }
                    }
                    , $"GetHostGroups.{_zabbixConfiguration.GetConfigId()}"
                    ) ?? new List<ZabbixHostGroups>();
            }
        }

        public async Task<List<ZabbixLastData>> GetLastDataAsync()
        {
            var queryTimer = DateRange.StartFrom(DateTime.Now);
            try
            {
                var lastQuery = @"SELECT 
                                h.hostId as HostId, h.host as Host, h.name as HostName 
                                ,i.name as itemName, i.key_ as ItemKey
                                ,hu.value as Value, FROM_UNIXTIME(hu.clock) as UpdateAt, hu.clock as Clock
                            FROM
                                items i
                                join hosts h on h.hostid = i.hostid
                                    INNER JOIN
                                (SELECT 
                                    itemid, MAX(clock) AS lastUpdate
                                FROM
                                    history_uint
                                GROUP BY itemid) AS ld ON i.itemid = ld.itemid
                                inner join 
                                (select * from history_uint ) as hu on hu.itemid = ld.itemid and hu.clock = ld.lastUpdate 
                            where i.key_ = ""icmpping""";
                //https://stackoverflow.com/questions/12788972/set-database-timeout-in-entity-framework
                DataContext.Database.CommandTimeout = 3 * 60;
                var query = DataContext.Database.SqlQuery<ZabbixLastData>(lastQuery);

                queryTimer.End = DateTime.Now;

                //Logger.Debug($"GetLastData Zabbix Query: {query.ToString()} ");
                RepoOperationStatus.Add(
                    $"# of State: {query.Count()} [QueryTime:  {queryTimer}] ");
                return await query.ToListAsync();
            }
            catch (Exception exp)
            {
                RepoOperationStatus.Add($"{_zabbixConfiguration.GetConfigId()} Error", exp);
                Logger.Error($"GetLastData Zabbix Db Error : {_zabbixConfiguration.GetConfigId()} ",
                    exp);
                return null;
            }
        }

        public List<ZabbixLastData> GetLastData()
        {
            return GetLastDataAsync().Result;

//            var queryTimer = DateRange.StartFrom(DateTime.Now);
//            try
//            {
//                //var query = (from items in DataContext.ZabbixDbItems
//                //             join hosts in DataContext.ZabbixDbHosts
//                //                 on new { items.HostId } equals new { hosts.HostId }
//                //             join history in DataContext.ZabbixDbHistoryUints
//                //             on items.ItemId equals history.ItemId
//                //             let lastVal = DataContext.ZabbixDbHistoryUints
//                //             .Where(
//                //                     h => h.ItemId == items.ItemId
//                //                     )
//                //                 .OrderByDescending(o => o.Clock)
//                //                 .FirstOrDefault()
//                //             where items.ItemKey == "icmpping"
//                //                   &&
//                //             select new ZabbixLastData
//                //             {
//                //                 Host = hosts.Host,
//                //                 HostName = hosts.HostName,
//                //                 ItemKey = items.ItemKey,
//                //                 ItemName = items.ItemName,

//                //                 Value = history.Value,
//                //                 Clock = history.Clock

//                //                 Value = (lastVal != null) ? lastVal.Value : Double.NaN,
//                //                 Clock = lastVal.Clock
//                //             });
//                var lastQuery = @"SELECT 
//  h.host as Host, h.name as HostName ,  i.name as itemName, i.key_ as ItemKey, hu.value as Value, FROM_UNIXTIME(hu.clock) as UpdateAt, hu.clock as Clock
//FROM
//    items i
//    join hosts h on h.hostid = i.hostid
//        INNER JOIN
//    (SELECT 
//        itemid, MAX(clock) AS lastUpdate
//    FROM
//        history_uint
//    GROUP BY itemid) AS ld ON i.itemid = ld.itemid
//    inner join 
//    (select * from history_uint ) as hu on hu.itemid = ld.itemid and hu.clock = ld.lastUpdate 
//where i.key_ = ""icmpping""";
//                var query = DataContext.Database.SqlQuery<ZabbixLastData>(lastQuery);

//                queryTimer.End = DateTime.Now;

//                //Logger.Debug($"GetLastData Zabbix Query: {query.ToString()} ");
//                RepoOperationStatus.Add(
//                    $"# of State: {query.Count()} [QueryTime:  {queryTimer}] ");

//                return query.ToList();
//            }
//            catch (Exception exp)
//            {
//                RepoOperationStatus.Add($"{_zabbixConfiguration.GetConfigId()} Error", exp);
//                Logger.Error($"GetLastData Zabbix Db Error : {_zabbixConfiguration.GetConfigId()} ",
//                    exp);
//                return null;
//            }

            /*
             * 
             */
        }
    }
}