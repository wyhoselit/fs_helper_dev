using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Model.NetiqDb;
using FsHelper.Netiq.Repository.Helpers;
using FsHelper.Netiq.Repository.Performance;

namespace FsHelper.Netiq.Repository
{

    #region

    #endregion

    public partial class NetiqRepository
    {
        public IList<NetiqDbServerObjViews> GetServerObjectViews
        {
            get
            {
                return _cacheData.GetOrSetRuntimeData(
                    () =>
                    {
                        try
                        {
                            //1047    3594    33  33  Switch: Switch[172.18.1.210]    798 MNG05 MNG05
                            //1047    3735    NULL    3734    AP  1   NULL[TPIntra]
                            //1047    3736    NULL    3734    Database    1   NULL[TPIntra]
                            var views = from vs in DataContext.VViewServer
                                where vs.MachineObjID != null
                                join v in DataContext.View on vs.ViewID equals v.ViewID
                                select new {vViewServer = vs, View = v};

                            return views?.ToList()
                                .GroupBy(g => g.vViewServer.ServerObjID)
                                .Select(
                                    t =>
                                        new NetiqDbServerObjViews
                                        {
                                            ServerObjID = t.Key,
                                            Views = t.Select(s => s.View.Name).JoinFormat(";", "")
                                        }).ToList();
                        }
                        catch (Exception exp)
                        {
                            _repoOperationStatus.Add($"GetServerObjectViews DB Error: {exp.Message}", exp);
                            Logger.Error($"GetServerObjectViews Db Error: {NetiqConfiguration.ToJsonNullIgnore()}",
                                exp);
                            return null;
                        }
                    }
                    , "GetServerObjectViews." + NetiqConfiguration.GetConfigId()
                    ) ?? new List<NetiqDbServerObjViews>();
            }
        }

        public NetiqPerformanceDataViews GetPerformanceDataViews()
        {
            return GetPerformanceDataViews(new NetiqPerformanceDataFilter());
        }

        public NetiqPerformanceDataViews GetPerformanceDataViews(NetiqPerformanceDataFilter filter)
        {
            return GetPerformanceDataViews(new List<NetiqPerformanceDataFilter> {filter});
        }

        public NetiqPerformanceDataViews GetPerformanceDataViews(List<NetiqPerformanceDataFilter> filters)
        {
            var perfDataDb = GetAllPerformanceDataViewsFromDb;

            return filters.Aggregate(perfDataDb, (current, filter) => current.Filter(filter));

            //return _cacheData.GetAsync(
            //    () =>
            //    {
            //        //  GetAllPerformanceDataViewsFromDb;
            //        //Logger.DebugFormat("Netiq GetPerformanceDataViews {0} Memory Cache Until: {1} ",
            //        //            this.GetType().FullName + filters.ToJsonNullIgnore()
            //        //                + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
            //        //        DateTime.Now.Add(_cacheTimeSpan)
            //        //        );
            //    },
            //    "GetPerformanceDataViews" + filters.ToJsonNullIgnore()
            //    + NetiqConfiguration.GetConfigId(),
            //    _cacheTimeSpan).Result;
        }

        public NetiqPerformanceDataViews GetAllPerformanceDataViewsFromDb
        {
            get { return GetAllPerformanceDataViewsFromCache().Result; }
        }

        public async Task<NetiqPerformanceDataViews> GetPerformanceDataViewsAsync(
            List<NetiqPerformanceDataFilter> filters)
        {
            var perfDataDb = await GetAllPerformanceDataViewsFromCache();
            foreach (var filter in filters)
            {
                perfDataDb = perfDataDb.Filter(filter);
            }
            return perfDataDb;
        }

        public string GetKSGroupName(string rawKs)
        {
            var pattern = @"^(\d+):.*";
            if (!rawKs.Match(pattern)) return string.Empty;
            var ksGroupId = rawKs.RegReplace(pattern, "$1").ToInteger();

            var virtualKs = _cacheData.GetOrSetRuntimeData(() =>
            {
                try
                {
                    var vs = DataContext.VirtualKS.ToList();
                    Logger.Debug($"GetKSGroupName: GetDbData return #{vs.Count}");
                    return vs;
                }
                catch (Exception exp)
                {
                    Logger.Warn($"GetKSGroupName: Error", exp);
                    return null;
                }
            },
                "GetVirtualKs." + NetiqConfiguration.GetConfigId()
                );
            if (virtualKs.IsNull()) return string.Empty;

            return virtualKs.Where(w => w.VirtualKSID == ksGroupId).Select(s => s.Name).JoinFormat(";", "");
        }

        public async Task<NetiqPerformanceDataViews> GetAllPerformanceDataViewsFromCache()
        {
            return await _cacheData.GetAsync(
                async () => { return await GetAllPerformanceDataViewsFromDbAsync(); },
                "GetAllPerformanceDataViews" +
                NetiqConfiguration.GetConfigId(),
                _cacheTimeSpan);
        }

        //[Obsolete("Direct Call GetAllPerformanceDataViewsFromDbAsync")]
        //public async Task<NetiqPerformanceDataViews> GetAllPerformanceDataViewsFromCacheAsync()
        //{
        //    return await _cacheData.GetAsync(() =>
        //    {
        //        Logger.DebugFormat("GetAllPerformanceDataViewsFromCacheAsync {0} Memory Cache Until: {1} ",
        //            _netiqConfiguration.GetConfigId(),
        //            DateTime.Now.Add(_cacheTimeSpan)
        //            );

        //        return GetAllPerformanceDataViewsFromDbAsync();
        //    }
        //        , "GetAllPerformanceDataViews" +
        //          _netiqConfiguration.GetConfigId(),
        //        _cacheTimeSpan);
        //}

        private async Task<NetiqPerformanceDataViews> GetAllPerformanceDataViewsFromDbAsync()
        {
            //var dataReturn = await _cacheData.GetAsync(
            //    async () =>
            //    {
            //Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: Check ConfigID: {_netiqConfiguration.GetConfigId()} = {DataContext.Database.Connection.ConnectionString}");
            try
            {
                var queryTimer = DateRange.StartFrom(DateTime.Now);

                var objects = DataContext.Objects;
                var vDataHeader = DataContext.VDataHeaders;
                var dataHeader = DataContext.DataHeaders;
                var job = DataContext.Jobs;
                var timezone = DataContext.VTimezones;

                var outDateUnixTime =
                    DateTime.UtcNow.AddHours(-NetiqConfiguration.OutdateHours).DateTimeToUnixTimestamp();
                var s1 = 0x40;
                var s2 = 0x08000000;
                var dbPerfDataList = (from vdh in vDataHeader
                    join dh in dataHeader on vdh.DataID equals dh.DataID
                    join jb in job on dh.JobID equals jb.JobID
                    join obj in objects on dh.MCMachineObjID equals obj.ObjID
                    join tz in timezone on dh.MCMachineObjID equals tz.objid
                    where
                        //(jb.Status & 0x10) > 0  //Get Only Running Jobs
                        (NetiqConfiguration.OutdateHours <= 0 ||
                         dh.ModificationTime >= outDateUnixTime
                            )
                        &&
                        dh.Status == 0 && !((obj.Status & s1) == s1 && (obj.Status & s2) == 0)

                    //&& (dh.LastVal != null && dh.LastVal >= 0)
                    select
                        new NetiqDbPerformanceView
                        {
                            DataHeader = dh,
                            Job = jb,
                            VDataHeader = vdh,
                            Object = obj,
                            VTimezone = tz
                        });
                //var querydebug = dbPerfDataList.ToString();


                var perfResult = await dbPerfDataList.ToListAsync();


                var perfDataViews = perfResult.ToNetiqPerformanceDataViews();

                if (perfDataViews.Any())
                {
//                           NetiqRepository.Perf.cs:186) [ERROR]
//        FsHelper.Netiq.Repository.NetiqRepository - GetAllPerformanceDataViewsFromDbAsync: Get NetIQ Db Error : 10.2.10.20-QdbTp-dashboard
//System.ArgumentNullException: Value cannot be null.
//Parameter name: source
//at System.Linq.Enumerable.ToList[TSource](IEnumerable`1 source)
//   at FsHelper.Netiq.Repository.NetiqRepository.<<GetAllPerformanceDataViewsFromDbAsync>b__26_0>d.MoveNext() in E:\Projects\FSHelper.Dev\FsWebApp\Connector\FSHelper.NetIQ\FsHelper.Netiq.Repository\Performance\NetiqRepository.Perf.cs:line 186

                    var serverView = GetServerObjectViews?.ToList() ?? new List<NetiqDbServerObjViews>();

                    perfDataViews = new NetiqPerformanceDataViews(
                        from pdv in perfDataViews
                        from v in serverView.Where(v => v.ServerObjID == pdv.MachineObjID).DefaultIfEmpty()
                        select ((Func<NetiqPerformanceDataView>) (() =>
                        {
                            var views = (v.IsNull()) ? string.Empty : v.Views;
                            var ksGroup = GetKSGroupName(pdv.RawKSName);
                            if(ksGroup.IsNotNull() && ksGroup.Any())
                            {
                                views += ((views.IsEmpty())?"":";") + ksGroup;
                            }
                            pdv.Views = views;
                            return pdv;
                        }))());

                    queryTimer.End = DateTime.Now;

                    _repoOperationStatus.Add(
                        $"# of Performance: {perfDataViews.Count()} [QueryTime:  {queryTimer}] \noutDates UnixTime: {NetiqConfiguration.OutdateHours}");
                    Logger.InfoFormat(
                        "GetAllPerformanceDataViewsFromDbAsync Data From Db {0}. # {1} (outdate: {2} UnixTime:{3}) [QueryTime: {4}]",
                        NetiqConfiguration.GetConfigId(),
                        perfDataViews.Count(),
                        NetiqConfiguration.OutdateHours,
                        outDateUnixTime,
                        queryTimer);
                    return perfDataViews;
                }
                queryTimer.End = DateTime.Now;

                _repoOperationStatus.Add(
                    $"{NetiqConfiguration.GetConfigId()}: no Performance data.\n  [QueryTime:  {queryTimer}]");

                Logger.Info(
                    $"GetAllPerformanceDataViewsFromDbAsync: Cannot Get data from db: {NetiqConfiguration.GetConfigId()} " +
                    $" [QueryTime:  {queryTimer}]: "
                    + $"outdateSetting: {NetiqConfiguration.OutdateHours} (Unixtime:{outDateUnixTime})");
                //Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: {querydebug}");
                //Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: ");
            }
            catch (Exception ex)
            {
                _repoOperationStatus.Add("Get Performance Error", ex);
                Logger.Error(
                    $"GetAllPerformanceDataViewsFromDbAsync: Get NetIQ Db Error : {NetiqConfiguration.GetConfigId()}",
                    ex);
            }

            return null;
            //    },
            //    "GetAllPerformanceDataViews" + _netiqConfiguration.GetConfigId(),
            //    _netiqConfiguration.CacheDatabaseTime
            //    );

            //return dataReturn;
        }
    }
}