using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository.Helper;

namespace FSHelper.Scom.Repository
{
    public partial class ScomRepository
    {
        public async Task<ScomAlertDataViews> GetAllAlertDataViewsFromDbAsync()
        {
            return await _cacheData.GetAsync(async () =>
            {
                try
                {
                    var alertQuery = DataContext.AlertViews
                        .Where(w => w.LanguageCode == null || w.LanguageCode == "ENU" || w.LanguageCode == "CHT")
                        .GroupBy(g => g.Id)
                        .Select(s =>
                            s
                                .OrderBy(o => o.LanguageCode).FirstOrDefault()
                        )
                        ;
                    //Logger.Debug($"GetAllAlertDataViewsFromDb: Query: {alertQuery}");
                    var alertResult = await alertQuery.ToListAsync();

                    if (alertResult != null && alertResult.Any())
                    {
                        var getTopGroups = await GetTopLevelHostGroupsAsync();

                        var alertViews = (from a in alertResult
                            join r in GetRuleViews on a.MonitoringRuleId equals r.Id into tr
                            from r in tr.DefaultIfEmpty(new ScomDbFnRuleView())
                            join av in DataContext.AvailabilityViews on
                                a.MonitoringObjectId equals
                                av.BaseManagedEntityId into tmpA
                            from av in tmpA.DefaultIfEmpty(new ScomDbManagedEntityAvailabilityView())
                            let topHostEntityId = a.TopLevelHostEntityId
                            where topHostEntityId != null
                            join topEntity in DataContext.BaseManagedEntities on
                                new {id = topHostEntityId.Value, isDeleted = false}
                                equals
                                new {id = topEntity.BaseManagedEntityId, isDeleted = topEntity.IsDeleted}
                            join g in getTopGroups on topHostEntityId
                                equals g.TopLevelHostId into gtmp
                            from g in gtmp.DefaultIfEmpty(new ScomDbTopLevelHostGroupView())
                            join tg in getTopGroups on a.MonitoringObjectId equals tg.TopLevelHostId
                                             into gbtmp
                                          from tg in gbtmp.DefaultIfEmpty()
                                          select new ScomAlertDataView
                            {
                                Id = a.Id,
                                Name = a.Name,
                                MonitoringObjectId = a.MonitoringObjectId,
                                MonitoringClassId = a.MonitoringClassId,
                                MonitoringObjectDisplayName = a.MonitoringObjectDisplayName,
                                MonitoringObjectName = a.MonitoringObjectName,
                                MonitoringObjectPath = a.MonitoringObjectPath,
                                MonitoringObjectFullName = a.MonitoringObjectFullName,
                                IsMonitorAlert = a.IsMonitorAlert,
                                ProblemId = a.ProblemId,
                                MonitoringRuleId = a.MonitoringRuleId,
                                ResolutionState = a.ResolutionState,
                                Priority = a.Priority,
                                Severity = a.Severity,
                                Category = a.Category,
                                Owner = a.Owner,
                                ResolvedBy = a.ResolvedBy,
                                TimeRaised = a.TimeRaised.HasValue
                                    ? DateTime.SpecifyKind(
                                        a.TimeRaised.Value, DateTimeKind.Utc)
                                        .ToLocalTime()
                                    : a.TimeRaised,
                                TimeAdded = DateTime.SpecifyKind(
                                    a.TimeAdded, DateTimeKind.Utc)
                                    .ToLocalTime(),
                                LastModified = DateTime.SpecifyKind(
                                    a.LastModified, DateTimeKind.Utc)
                                    .ToLocalTime(),
                                LastModifiedBy = a.LastModifiedBy,
                                TimeResolved = a.TimeResolved.HasValue
                                    ? DateTime.SpecifyKind(
                                        a.TimeResolved.Value, DateTimeKind.Utc)
                                        .ToLocalTime()
                                    : a.TimeResolved,
                                TimeResolutionStateLastModified = DateTime.SpecifyKind(
                                    a.TimeResolutionStateLastModified, DateTimeKind.Utc)
                                    .ToLocalTime(),
                                CustomField = $"C1:{a.CustomField1};" +
                                              $"C2:{a.CustomField2};" +
                                              $"C3:{a.CustomField3};" +
                                              $"C4:{a.CustomField4};" +
                                              $"C5:{a.CustomField5};" +
                                              $"C6:{a.CustomField6};" +
                                              $"C7:{a.CustomField7};" +
                                              $"C8:{a.CustomField8};" +
                                              $"C9:{a.CustomField9};" +
                                              $"C10:{a.CustomField10};",
                                TicketId = a.TicketId,
                                Context = a.Context,
                                ConnectorId = a.ConnectorId,
                                LastModifiedByNonConnector =
                                    DateTime.SpecifyKind(a.LastModifiedByNonConnector, DateTimeKind.Utc).ToLocalTime(),
                                MonitoringObjectInMaintenanceMode = a.MonitoringObjectInMaintenanceMode,
                                MaintenanceModeLastModified = a.MaintenanceModeLastModified.HasValue
                                    ? DateTime.SpecifyKind(a.MaintenanceModeLastModified.Value, DateTimeKind.Utc)
                                        .ToLocalTime()
                                    : a.MaintenanceModeLastModified,
                                EntityIsAvailable = av != null && av.IsAvailable.Value,
                                EntityAvailabilityLastModified =
                                    (av?.AvailabilityLastModified == null
                                        ? new DateTime()
                                        : DateTime.SpecifyKind(av.AvailabilityLastModified.Value, DateTimeKind.Utc)
                                            .ToLocalTime()
                                        ),
                                MonitoringObjectHealthState = a.MonitoringObjectHealthState ?? -1,
                                StateLastModified =
                                    a.StateLastModified.HasValue
                                        ? DateTime.SpecifyKind(a.StateLastModified.Value, DateTimeKind.Utc)
                                            .ToLocalTime()
                                        : a.StateLastModified,
                                ConnectorStatus = a.ConnectorStatus,
                                TopLevelHostEntityId = topHostEntityId,
                                RepeatCount = a.RepeatCount,
                                AlertStringId = a.AlertStringId,
                                AlertStringName = a.AlertStringName,
                                LanguageCode = a.LanguageCode,
                                AlertStringDescription = a.AlertStringDescription,
                                AlertParams = a.AlertParams,
                                SiteName = a.SiteName,
                                TopLevelHostFullName = topEntity.FullName,
                                TopLevelHostDisplayName = topEntity.DisplayName,
                                GroupDisplayNames = (tg ==null)? (g == null) ? string.Empty : g.Groups
                                : tg.Groups
                                ,
                                RuleDisplayName = r?.DisplayName ?? string.Empty,
                                RuleDescription = r?.Description ?? string.Empty,
                                RuleName = r?.Name ?? string.Empty,
                                RuleCategory = r?.Category ?? string.Empty,
                                RuleEnabled = r?.Enabled ?? -1,
                                ModificationTime = new[]
                                {
                                    DateTime.SpecifyKind(
                                        a.TimeRaised ?? new DateTime(), DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(a.StateLastModified ?? new DateTime(), DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(
                                        a.TimeAdded, DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(
                                        a.LastModified, DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(
                                        a.TimeResolved ?? new DateTime(), DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(
                                        a.TimeResolutionStateLastModified, DateTimeKind.Utc)
                                        .ToLocalTime(),
                                    DateTime.SpecifyKind(a.LastModifiedByNonConnector, DateTimeKind.Utc).ToLocalTime()
                                }.Max()
                            }
                            ).ToList();

                        var alertDatas = new ScomAlertDataViews(alertViews);
                        _repoOperationStatus.Add($"# of HealthState. # {alertDatas.Count}");
                        Logger.DebugFormat(
                            "GetAllAlertDataViewsFromDbAsync: from Db {0}. # {1} Memory cache Until: {2}",
                            ScomConfiguration.GetConfigId(),
                            alertDatas.Count,
                            DateTime.Now.Add(ScomConfiguration.CacheDatabaseTime));
                        Logger.Debug($"GetAllAlertDataViewsFromDbAsync: total");

                        return alertDatas;
                    }
                }
                catch (Exception exp)
                {
                    _repoOperationStatus.Add($"{ScomConfiguration.GetConfigId()} Healthstate Exception.", exp);

                    Logger.Error($"GetAllAlertDataViewsFromDbAsync: Error: {ScomConfiguration.GetConfigId()}", exp);
                }
                return null;
            },
                "GetAllAlertDataViews" + ScomConfiguration.GetConfigId()
                , ScomConfiguration.CacheDatabaseTime
                );
        }
    }
}