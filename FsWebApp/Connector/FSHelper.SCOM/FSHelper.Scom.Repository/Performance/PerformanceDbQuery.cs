namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    #endregion

    public partial class ScomRepository
    {
        public async Task<ScomPerformanceDataViews> GetAllPerformanceDataViewsFromDbAsync()
        {
            try
            {
                this.ExecuteStoreCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");    
                var entityState = Guid.Parse("E3AB86A1-34FA-35B5-B864-DA4DB993C0F5");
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
                                 join a in DataContext.Availabilities on entity.BaseManagedEntityId equals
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
                                             EntityIsAvailable = a != null && a.IsAvailable,
                                             EntityAvailabilityLastModified =
                                                 a == null ? new DateTime() : a.LastModified,
                                             LastSampledValue = lastVal.SampleValue,
                                             LastModified = lastVal.TimeSampled
                                         });
                var scomPerfResult = await scomQuery.ToListAsync();
                if (scomPerfResult.IsNotNull() && scomPerfResult.Any())
                {
                    var perfData = (from perf in scomPerfResult
                                    join r in GetRuleViews on perf.RuleId equals r.Id into tr
                                    from r in tr.DefaultIfEmpty()
                                    join g in GetTopLevelHostGroups on perf.TopLevelHostEntityId equals g.TopLevelHostId
                                        into gtmp
                                    from g in gtmp.DefaultIfEmpty()
                                    //where r.Enabled == 4
                                    select ((Func<ScomPerformanceDataView>)(() =>
                                        {
                                            if (r != null)
                                            {
                                                perf.RuleDisplayName = r.DisplayName;
                                                perf.RuleDescription = r.Description;
                                                perf.RuleName = r.Name;
                                                perf.RuleCategory = r.Category;
                                                perf.RuleEnabled = r.Enabled;
                                            }

                                            perf.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;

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
                    var performanceDataViews = new ScomPerformanceDataViews(perfData);
                    Logger.Debug("Get Data From Db. # " + performanceDataViews.Count);
                    _cacheData = new InMemoryCache();
                    return performanceDataViews;
                }
                Logger.Info("No Data return from db.".Add(_scomConfiguration.ToJsonNullIgnore()));
            }
            catch (Exception exp)
            {
                Logger.Error("Scom Db Error".Add(_scomConfiguration.ToJsonNullIgnore()), exp);
            }
            return null;
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        try
                        {
                            this.ExecuteStoreCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");    
                            var entityState = Guid.Parse("E3AB86A1-34FA-35B5-B864-DA4DB993C0F5");
                            var scomQuery = (from pc in DataContext.PerformanceCounters
                                             join ps in DataContext.PerformanceSources on pc.PerformanceCounterId equals
                                                 ps.PerformanceCounterId
                                             join entity in DataContext.BaseManagedEntities on ps.BaseManagedEntityId
                                                 equals entity.BaseManagedEntityId
                                             join topEntity in DataContext.BaseManagedEntities on
                                                 entity.TopLevelHostEntityId equals topEntity.BaseManagedEntityId
                                             join state in DataContext.States on entity.BaseManagedEntityId equals
                                                 state.BaseManagedEntityId into tmpState
                                             from state in
                                                 tmpState.Where(w => w.MonitorId == entityState).DefaultIfEmpty()
                                             join m in DataContext.MaintenanceModes on entity.BaseManagedEntityId equals
                                                 m.BaseManagedEntityId into tmpM
                                             from m in tmpM.DefaultIfEmpty()
                                             let lastVal =
                                                 DataContext.PerformanceDataInsertViews.Where(
                                                     p =>
                                                     p.PerformanceSourceInternalId == ps.PerformanceSourceInternalId)
                                                 .OrderByDescending(o => o.TimeSampled)
                                                 .FirstOrDefault()
                                             where entity.IsDeleted == false && lastVal != null
                                             //&& state.MonitorId == entityState
                                             select
                                                 new ScomPerformanceDataView
                                                     {
                                                         PerformanceDataId =
                                                             ps.PerformanceSourceId,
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
                                                         ManagedEntityId =
                                                             entity.BaseManagedEntityId,
                                                         TopLevelHostEntityId =
                                                             entity.TopLevelHostEntityId,
                                                         TopLevelHostDisplayName =
                                                             topEntity.DisplayName,
                                                         TopLevelHostFullName =
                                                             topEntity.FullName,
                                                         EntityHealthState =
                                                             state == null
                                                                 ? -1
                                                                 : state.HealthState,
                                                         EntityStateLastModified =
                                                             state == null
                                                                 ? new DateTime()
                                                                 : state.LastModified,
                                                         EntityInMaintenanceMode =
                                                             m != null && m.IsInMaintenanceMode,
                                                         EntityMaintenanceModeLastModified =
                                                             m == null
                                                                 ? new DateTime()
                                                                 : m.LastModified,
                                                         LastSampledValue = lastVal.SampleValue,
                                                         LastModified = lastVal.TimeSampled
                                                     });
                            var scomPerfResult = scomQuery.ToList();
                            if (scomPerfResult.IsNotNull() && scomPerfResult.Any())
                            {
                                var perfData = (from perf in scomPerfResult
                                                join r in GetRuleViews on perf.RuleId equals r.Id into tr
                                                from r in tr.DefaultIfEmpty()
                                                join g in GetTopLevelHostGroups on perf.TopLevelHostEntityId equals
                                                    g.TopLevelHostId into gtmp
                                                from g in gtmp.DefaultIfEmpty()
                                                //where r.Enabled == 4
                                                select ((Func<ScomPerformanceDataView>)(() =>
                                                    {
                                                        if (r != null)
                                                        {
                                                            perf.RuleDisplayName = r.DisplayName;
                                                            perf.RuleDescription = r.Description;
                                                            perf.RuleName = r.Name;
                                                            perf.RuleCategory = r.Category;
                                                            perf.RuleEnabled = r.Enabled;
                                                        }

                                                        perf.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;

                                                        perf.EntityStateLastModified =
                                                            DateTime.SpecifyKind(
                                                                perf.EntityStateLastModified,
                                                                DateTimeKind.Utc).ToLocalTime();
                                                        perf.EntityMaintenanceModeLastModified =
                                                            DateTime.SpecifyKind(
                                                                perf.EntityMaintenanceModeLastModified,
                                                                DateTimeKind.Utc).ToLocalTime();
                                                        perf.LastModified =
                                                            DateTime.SpecifyKind(perf.LastModified, DateTimeKind.Utc)
                                                                .ToLocalTime();
                                                        return perf;
                                                    }))()).ToList();
                                var performanceDataViews = new ScomPerformanceDataViews(perfData);
                                Logger.Debug("Get Data From Db. # " + performanceDataViews.Count);
                                _cacheData = new InMemoryCache();
                                return performanceDataViews;
                            }
                            Logger.Info("Cannot Get data from db.".Add(_scomConfiguration.ToJsonNullIgnore()));
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("Scom Db Error".Add(_scomConfiguration.ToJsonNullIgnore()), exp);
                        }
                        return new ScomPerformanceDataViews();
                    },
                this.GetType().FullName + GetSqlConnectionString,
                _cacheTimeSpan);
        }
    }
}