namespace FsHelper.Netiq.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FsHelper.Netiq.Model;
    using FsHelper.Netiq.Model.NetiqDb;
    using FsHelper.Netiq.Repository.Helpers;
    using FsHelper.Netiq.Repository.Performance;

    #endregion

    public partial class NetiqRepository
    {
        public NetiqPerformanceDataViews GetPerformanceDataViews()
        {
            return GetPerformanceDataViews(new NetiqPerformanceDataFilter());
        }

        public NetiqPerformanceDataViews GetPerformanceDataViews(NetiqPerformanceDataFilter filter)
        {
            return GetPerformanceDataViews(new List<NetiqPerformanceDataFilter> { filter });
        }

        public NetiqPerformanceDataViews GetPerformanceDataViews(List<NetiqPerformanceDataFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var perfDataDb = AsyncHelper.RunSync(this.GetAllPerformanceDataViewsFromCacheAsync);  //  GetAllPerformanceDataViewsFromDb;
                        foreach (var filter in filters)
                        {
                            perfDataDb = perfDataDb.Filter(filter);
                        }
                        //Logger.DebugFormat("Netiq GetPerformanceDataViews {0} Memory Cache Until: {1} ",
                        //            this.GetType().FullName + filters.ToJsonNullIgnore()
                        //                + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                        //        DateTime.Now.Add(_cacheTimeSpan)
                        //        );
                        return perfDataDb;
                    },
                this.GetType().FullName + filters.ToJsonNullIgnore()
                + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                _cacheTimeSpan);
        }

        public async Task<NetiqPerformanceDataViews> GetPerformanceDataViewsAsync(List<NetiqPerformanceDataFilter> filters)
        {
            var perfDataDb = await GetAllPerformanceDataViewsFromCacheAsync();
            foreach (var filter in filters)
            {
                perfDataDb = perfDataDb.Filter(filter);
            }
            return perfDataDb;
        }

        public async Task<NetiqPerformanceDataViews> GetAllPerformanceDataViewsFromCacheAsync()
        {
            return await _cacheData.GetAsync(()=>
            {
                Logger.DebugFormat("GetAllPerformanceDataViewsFromCacheAsync {0} Memory Cache Until: {1} ",
                                 _netiqConfiguration.GetConfigId(),
                               DateTime.Now.Add(_cacheTimeSpan)
                               );

               return this.GetAllPerformanceDataViewsFromDbAsync();
            }
                , this.GetType().FullName + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                    _cacheTimeSpan);
        }

        private async Task<NetiqPerformanceDataViews> GetAllPerformanceDataViewsFromDbAsync()
        {
            try
                {
                    var objects = DataContext.Objects;
                    var vDataHeader = DataContext.VDataHeaders;
                    var dataHeader = DataContext.DataHeaders;
                    var job = DataContext.Jobs;
                    var timezone = DataContext.VTimezones;

                var outdateHours = DateTime.UtcNow.AddHours(- _netiqConfiguration.OutdateHours).DateTimeToUnixTimestamp() ;
                    var s1 = 0x40;
                    var s2 = 0x08000000;
                    var dbPerfDataList = (from vdh in vDataHeader
                                          where 
                                          (_netiqConfiguration.OutdateHours <= 0 ||
                                                vdh.ModificationTime <= outdateHours 
                                           )

                                          join dh in dataHeader on vdh.DataID equals dh.DataID
                                          join jb in job on dh.JobID equals jb.JobID
                                          join obj in objects on dh.MCMachineObjID equals obj.ObjID
                                          join tz in timezone on dh.MCMachineObjID equals tz.objid
                                          where
                                              //(jb.Status & 0x10) > 0  //Get Only Running Jobs
                                              //&&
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
                        var serverView = GetServerObjectViews.ToList();
                        perfDataViews = new NetiqPerformanceDataViews(
                            from pdv in perfDataViews
                            from v in serverView.Where(v => v.ServerObjID == pdv.MachineObjID).DefaultIfEmpty()
                            select ((Func<NetiqPerformanceDataView>)(() =>
                                {
                                    pdv.Views = (v.IsNull()) ? string.Empty : v.Views;
                                    return pdv;
                                }))());
                    _repoOperationStatus.Add($"GetAllPerformanceDataViewsFromDbAsync #{perfDataViews.Count()}");
                        Logger.DebugFormat("GetAllPerformanceDataViewsFromDbAsync Data From Db {0}. # {1}",
                             _netiqConfiguration.GetConfigId(),
                            perfDataViews.Count());
                        return perfDataViews;
                    }
                _repoOperationStatus.Add($"GetAllPerformanceDataViewsFromDbAsync no Data Return");
                Logger.Info($"Cannot Get data from db: {_netiqConfiguration.ToJsonNullIgnore()}");
                //Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: {querydebug}");
                Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: outdate: {outdateHours}");
                }
                catch (Exception ex)
                {
                _repoOperationStatus.Add("Get NetIQ Db Error", ex);
                    Logger.Error("Get NetIQ Db Error : _netiqConfiguration.ToJsonNullIgnore()", ex);
                }

                return null;
        }

        public NetiqPerformanceDataViews GetAllPerformanceDataViewsFromDb
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                        {
                            try
                            {
                                var objects = DataContext.Objects;
                                var vDataHeader = DataContext.VDataHeaders;
                                var dataHeader = DataContext.DataHeaders;
                                var job = DataContext.Jobs;
                                var timezone = DataContext.VTimezones;

                                var s1 = 0x40;
                                var s2 = 0x08000000;

                                var dbPerfDataList = (from vdh in vDataHeader
                                                      join dh in dataHeader on vdh.DataID equals dh.DataID
                                                      join jb in job on dh.JobID equals jb.JobID
                                                      join obj in objects on dh.MCMachineObjID equals obj.ObjID
                                                      join tz in timezone on dh.MCMachineObjID equals tz.objid
                                                      where
                                                          //(jb.Status & 0x10) > 0  //Get Only Running Jobs
                                                          //&&
                                                          dh.Status == 0
                                                          && !((obj.Status & s1) == s1 && (obj.Status & s2) == 0)
                                                          && (dh.LastVal != null && dh.LastVal >= 0)
                                                      select
                                                          new NetiqDbPerformanceView
                                                              {
                                                                  DataHeader = dh,
                                                                  Job = jb,
                                                                  VDataHeader = vdh,
                                                                  Object = obj,
                                                                  VTimezone = tz
                                                              });

                                var perfDataViews = dbPerfDataList.ToNetiqPerformanceDataViews();

                                if (perfDataViews.Any())
                                {
                                    var serverView = GetServerObjectViews.ToList();
                                    perfDataViews = new NetiqPerformanceDataViews(
                                        from pdv in perfDataViews
                                        from v in
                                            serverView.Where(v => v.ServerObjID == pdv.MachineObjID).DefaultIfEmpty()
                                        select ((Func<NetiqPerformanceDataView>)(() =>
                                            {
                                                pdv.Views = (v.IsNull()) ? string.Empty : v.Views;
                                                return pdv;
                                            }))());
                                    _repoOperationStatus.Add($"GetAllPerformanceDataViewsFromDb #{perfDataViews.Count()}");
                                    Logger.DebugFormat("GetAllPerformanceDataViewsFromDb Data From Db {0}. # {1} Memory Cache Until {2}",
                                            _netiqConfiguration.GetConfigId(),
                                           perfDataViews.Count(),
                                           DateTime.Now.Add(_cacheTimeSpan));
                                    
                                    return perfDataViews;
                                }

                                _repoOperationStatus.Add($"GetAllPerformanceDataViewsFromDb no Data Return");
                                Logger.Info("Cannot Get data from db.".Add(_netiqConfiguration.ToJsonNullIgnore()));
                            }
                            catch (Exception ex)
                            {
                                _repoOperationStatus.Add($"GetAllPerformanceDataViewsFromDb DB Error", ex);
                                Logger.Error("Get NetIQ Db Error".Add(_netiqConfiguration.ToJsonNullIgnore()), ex);
                            }
                            
                            return new NetiqPerformanceDataViews();
                        },
                    this.GetType().FullName + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                    _cacheTimeSpan);
            }
        }

        public IEnumerable<NetiqDbServerObjViews> GetServerObjectViews
        {
            get
            {
                try
                {
                    var views = from vs in DataContext.VViewServer
                                join v in DataContext.View on vs.ViewID equals v.ViewID
                                select new { vViewServer = vs, View = v };

                    return
                        views.ToList()
                            .GroupBy(g => g.vViewServer.ServerObjID)
                            .Select(
                                t =>
                                new NetiqDbServerObjViews
                                {
                                    ServerObjID = t.Key,
                                    Views = t.Select(s => s.View.Name).JoinFormat(";", "")
                                });
                }
                catch (Exception exp)
                {
                    _repoOperationStatus.Add($"GetServerObjectViews DB Error", exp);
                    Logger.Error("GetServerObjectViews Db Error".Add(_netiqConfiguration.ToJsonNullIgnore()), exp);
                    return new List<NetiqDbServerObjViews>();
                }
               
            }
        }
    }
}