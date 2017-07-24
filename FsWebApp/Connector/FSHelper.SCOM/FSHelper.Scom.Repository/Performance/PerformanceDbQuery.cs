using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository.Helper;

namespace FSHelper.Scom.Repository
{

    #region

    #endregion

    public partial class ScomRepository
    {
        public ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb()
        {
            return AsyncHelper.RunSync(GetAllPerformanceDataViewsFromDbAsync);
        }

        public async Task<ScomPerformanceDataViews> GetAllPerformanceDataViewsFromDbAsync()
        {
            //var dataReturn = await _cacheData.GetAsync(
            //    async () =>
            //    {
            //        //Logger.Debug($"GetAllPerformanceDataViewsFromDbAsync: Check ConfigID: {_scomConfiguration.GetConfigId()} = {DataContext.Database.Connection.ConnectionString}");

            try
            {
                //Todo Add Timer 
                var queryTimer = DateRange.StartFrom(DateTime.Now);

                //Logger.Debug("GetAllPerformanceDataViewsFromDbAsync From : " + _scomConfiguration.GetConfigId());
                //this.ExecuteStoreCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");    
                //System.Health.EntityState
                var entityState =
                    DataContext.Monitors.FirstOrDefault(s => s.MonitorName == "System.Health.EntityState")?
                        .MonitorId ??
                    Guid.Parse("E3AB86A1-34FA-35B5-B864-DA4DB993C0F5")
                    ;

                /*
                         select * from  [dbo].[Monitor] where monitorname like 'System.Health%'
                         *  System.Health.ConfigurationState
4FEA8A72-7ED1-7621-C3A3-103EF0E91574
System.Health.AvailabilityState
A6C69968-61AA-A6B9-DB6E-83A0DA6110EA
System.Health.SecurityState
C4192440-55EB-398E-F931-D3FD31CA33BF
System.Health.EntityState
E3AB86A1-34FA-35B5-B864-DA4DB993C0F5
System.Health.PerformanceState
7DB3EECE-FD0D-FDDD-3AF7-F8371A914874
                         * */

                var scomQuery = (from pc in DataContext.PerformanceCounters
                    join ps in DataContext.PerformanceSources on pc.PerformanceCounterId equals
                        ps.PerformanceCounterId
                    join entity in DataContext.BaseManagedEntities on ps.BaseManagedEntityId equals
                        entity.BaseManagedEntityId
                    join topEntity in DataContext.BaseManagedEntities on entity.TopLevelHostEntityId equals
                        topEntity.BaseManagedEntityId
                    join state in DataContext.States on entity.BaseManagedEntityId equals
                        state.BaseManagedEntityId into tmpState
                    from state in tmpState.Where(w => w.MonitorId == entityState).DefaultIfEmpty()
                    join m in DataContext.MaintenanceModes on entity.BaseManagedEntityId equals
                        m.BaseManagedEntityId into tmpM
                    from m in tmpM.DefaultIfEmpty()
                    join a in DataContext.AvailabilityViews on entity.BaseManagedEntityId equals
                        a.BaseManagedEntityId into tmpA
                    from a in tmpA.DefaultIfEmpty()
                    let lastVal =
                        DataContext.PerformanceDataInsertViews.Where(
                            p => p.PerformanceSourceInternalId == ps.PerformanceSourceInternalId)
                            .OrderByDescending(o => o.TimeSampled)
                            .FirstOrDefault()
                    where entity.IsDeleted == false && lastVal != null
                    //&& state.MonitorId == entityState
                    select
                        new ScomPerformanceDataView
                        {
                            PerformanceDataId = ps.PerformanceSourceId,
                            PerformanceSourceInternalId =
                                ps.PerformanceSourceInternalId,
                            InstanceName = ps.PerfmonInstanceName,
                            RuleId = ps.RuleId,
                            CounterName = pc.CounterName,
                            ObjectName = pc.ObjectName,
                            ScaleLegend = pc.ScaleLegend,
                            ScaleFactor = pc.ScaleFactor,
                            EntityFullName = entity.FullName,
                            EntityDisplayName = entity.DisplayName,
                            EntityName = entity.Name,
                            EntityPath = entity.Path,
                            ManagedEntityId = entity.BaseManagedEntityId,
                            TopLevelHostEntityId = entity.TopLevelHostEntityId,
                            TopLevelHostDisplayName = topEntity.DisplayName,
                            TopLevelHostFullName = topEntity.FullName,
                            EntityHealthState =
                                state == null ? -1 : state.HealthState,
                            EntityStateLastModified =
                                state == null
                                    ? new DateTime()
                                    : state.LastModified,
                            EntityInMaintenanceMode =
                                m != null && m.IsInMaintenanceMode,
                            EntityMaintenanceModeLastModified =
                                m == null ? new DateTime() : m.LastModified,
                            EntityIsAvailable = a != null && a.IsAvailable.Value,
                            EntityAvailabilityLastModified =
                                (a == null || !a.AvailabilityLastModified.HasValue)
                                    ? new DateTime()
                                    : a.AvailabilityLastModified.Value,
                            LastSampledValue = lastVal.SampleValue,
                            LastModified = lastVal.TimeSampled
                        });
                var scomPerfResult = await scomQuery.ToListAsync();
                if (scomPerfResult.IsNotNull() && scomPerfResult.Any())
                {
                    var getTopGroups = await GetTopLevelHostGroupsAsync();

                    var perfData = (from perf in scomPerfResult
                        join r in GetRuleViews on perf.RuleId equals r.Id into tr
                        from r in tr.DefaultIfEmpty()
                        join g in getTopGroups on perf.TopLevelHostEntityId equals g.TopLevelHostId
                            into gtmp
                        from g in gtmp.DefaultIfEmpty()
                        join tg in getTopGroups on perf.ManagedEntityId equals tg.TopLevelHostId
                            into gbtmp
                        from tg in gbtmp.DefaultIfEmpty()
                        //where r.Enabled == 4
                        select ((Func<ScomPerformanceDataView>) (() =>
                        {
                            if (r != null)
                            {
                                perf.RuleDisplayName = r.DisplayName;
                                perf.RuleDescription = r.Description;
                                perf.RuleName = r.Name;
                                perf.RuleCategory = r.Category;
                                perf.RuleEnabled = r.Enabled;
                            }
                            var allGroup = string.Empty;
                            if (tg != null && !tg.Groups.IsEmpty())
                            {
                                allGroup = tg.Groups;
                            }
                            if (g != null && !g.Groups.IsEmpty())
                            {
                                if (allGroup.IsEmpty())
                                {
                                    allGroup = g.Groups;
                                }
                                else
                                {
                                    allGroup += g.Groups;
                                    allGroup = allGroup.Split(";")
                                                        .Distinct()
                                                        .OrderBy(s => s)
                                                        .JoinFormat(";", "") + ";";
                                }
                            }
                            perf.GroupDisplayNames = allGroup;
                            perf.TopGroupDisplayNames = allGroup;

                            perf.EntityStateLastModified =
                                DateTime.SpecifyKind(perf.EntityStateLastModified, DateTimeKind.Utc)
                                    .ToLocalTime();
                            perf.EntityMaintenanceModeLastModified =
                                DateTime.SpecifyKind(
                                    perf.EntityMaintenanceModeLastModified,
                                    DateTimeKind.Utc).ToLocalTime();
                            perf.LastModified =
                                DateTime.SpecifyKind(perf.LastModified, DateTimeKind.Utc).ToLocalTime();
                            return perf;
                        }))()).ToList();
                    queryTimer.End = DateTime.Now;

                    var performanceDataViews = new ScomPerformanceDataViews(perfData);
                    _repoOperationStatus.Add(
                        $"# of Performance:{performanceDataViews.Count()} [QueryTime:  {queryTimer}]");

                    Logger.Info(
                        $"GetAllPerformanceDataViewsFromDbAsync: from {ScomConfiguration.GetConfigId()}." +
                        $"#{performanceDataViews?.Count} " +
                        $" Memory Cache Until: {DateTime.Now.Add(ScomConfiguration.CacheDatabaseTime)}" +
                        $" [QueryTime: {queryTimer}]"
                        );
                    //Logger.Debug("Get Data From Db. # " + performanceDataViews.Count);
                    //todo: dont renew it.

                    return performanceDataViews;
                }
                queryTimer.End = DateTime.Now;
                _repoOperationStatus.Add(
                    $"{ScomConfiguration.GetConfigId()} no Performance data.  [QueryTime:  {queryTimer}]");

                Logger.Info(
                    $"GetAllPerformanceDataViewsFromDbAsync:  {ScomConfiguration.GetConfigId()} - No Data return from db.   [QueryTime:  {queryTimer}] ");
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add($"{ScomConfiguration.GetConfigId()} Performance Error", exp);
                //var debugConfig = _scomConfiguration;
                //debugConfig.ScomDb.Password = "XXXXX";
                Logger.Error(
                    $"GetAllPerformanceDataViewsFromDbAsync Scom Db Error : {ScomConfiguration.GetConfigId()} ",
                    exp);
            }
            return null;
            //    },
            //    "GetAllPerformanceDataViews" + _scomConfiguration.GetConfigId(),
            //    _scomConfiguration.CacheDatabaseTime
            //    );

            //Logger.DebugFormat("GetAllPerformanceDataViewsFromDbAsync from {0}. # {1} ",
            //    _scomConfiguration.GetConfigId(),
            //    dataReturn?.Count);

            //return dataReturn;
        }
    }
}