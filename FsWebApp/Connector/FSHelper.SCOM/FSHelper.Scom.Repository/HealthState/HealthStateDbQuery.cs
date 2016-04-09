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
        public async Task<ScomHealthStateDataViews> GetAllHealthStateDataViewsFromDbAsync()
        {
            try
            {
                this.ExecuteStoreCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");

                var scomQuery = (from s in DataContext.States
                                 join m in DataContext.Monitors on s.MonitorId equals m.MonitorId
                                 join entity in DataContext.BaseManagedEntities on
                                     new { id = s.BaseManagedEntityId, isDeleted = false } equals
                                     new { id = entity.BaseManagedEntityId, isDeleted = entity.IsDeleted }
                                 join topEntity in DataContext.BaseManagedEntities on
                                     new { id = entity.TopLevelHostEntityId.Value, isDeleted = false } equals
                                     new { id = topEntity.BaseManagedEntityId, isDeleted = topEntity.IsDeleted }
                                 join mm in DataContext.MaintenanceModes on entity.BaseManagedEntityId equals
                                     mm.BaseManagedEntityId into tmpM
                                 from mm in tmpM.DefaultIfEmpty()
                                 join a in DataContext.Availabilities on entity.BaseManagedEntityId equals
                                     a.BaseManagedEntityId into tmpA
                                 from a in tmpA.DefaultIfEmpty()
                                 join mDisplay in DataContext.LocalizedTexts on
                                     new { id = m.MonitorId, type = (byte)1, code = "ENU" } equals
                                     new
                                         {
                                             id = mDisplay.LTStringId,
                                             type = mDisplay.LTStringType,
                                             code = mDisplay.LanguageCode
                                         } into dTmp
                                 from mDisplay in dTmp.DefaultIfEmpty()
                                 select
                                     new ScomHealthStateDataView
                                         {
                                             MonitorId = m.MonitorId,
                                             MonitorName = m.MonitorName,
                                             MonitorDisplayName = mDisplay.LTValue,
                                             TargetManagedEntityType = m.TargetManagedEntityType,
                                             ManagementPackId = m.ManagementPackId,
                                             MonitorEnabled = m.MonitorEnabled,
                                             EntityFullName = entity.FullName,
                                             EntityDisplayName = entity.DisplayName,
                                             EntityName = entity.Name,
                                             EntityPath = entity.Path,
                                             ManagedEntityId = entity.BaseManagedEntityId,
                                             TopLevelHostEntityId = entity.TopLevelHostEntityId,
                                             TopLevelHostDisplayName = topEntity.DisplayName,
                                             TopLevelHostFullName = topEntity.FullName,
                                             EntityHealthState = s.HealthState,
                                             EntityStateLastModified = s.LastModified,
                                             LastModified = s.LastModified,
                                             EntityInMaintenanceMode =
                                                 mm != null && mm.IsInMaintenanceMode,
                                             EntityMaintenanceModeLastModified =
                                                 mm == null ? new DateTime() : mm.LastModified,
                                             EntityIsAvailable = a != null && a.IsAvailable,
                                             EntityAvailabilityLastModified =
                                                 a == null ? new DateTime() : a.LastModified
                                         });

                var scomResult = await scomQuery.ToListAsync();
                if (scomResult.IsNotNull() && scomResult.Any())
                {
                    var stateData = (from state in scomResult
                                     join g in GetTopLevelHostGroups on state.TopLevelHostEntityId equals
                                         g.TopLevelHostId into gtmp
                                     from g in gtmp.DefaultIfEmpty()
                                     select ((Func<ScomHealthStateDataView>)(() =>
                                         {
                                             state.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;

                                             state.EntityStateLastModified =
                                                 DateTime.SpecifyKind(state.EntityStateLastModified, DateTimeKind.Utc)
                                                     .ToLocalTime();
                                             state.EntityMaintenanceModeLastModified =
                                                 DateTime.SpecifyKind(
                                                     state.EntityMaintenanceModeLastModified,
                                                     DateTimeKind.Utc).ToLocalTime();
                                             state.EntityAvailabilityLastModified =
                                                 DateTime.SpecifyKind(
                                                     state.EntityAvailabilityLastModified,
                                                     DateTimeKind.Utc).ToLocalTime();

                                             state.LastModified = 
                                                 new DateTime[]
                                             {
                                                 DateTime.SpecifyKind(state.LastModified, DateTimeKind.Utc)
                                                     .ToLocalTime(),
                                                 state.EntityStateLastModified,
                                                 state.EntityMaintenanceModeLastModified ,
                                                 state.EntityAvailabilityLastModified
                                             }.Max();
                                                 
                                             return state;
                                         }))()).ToList();

                    var stateDatas = new ScomHealthStateDataViews(stateData);
                    Logger.Debug("Get Health State Data From Db. # " + stateDatas.Count);
                    _cacheData = new InMemoryCache();
                    return stateDatas;
                }
                Logger.Info("No Data return from db.".Add(_scomConfiguration.ToJsonNullIgnore()));
            }
            catch (Exception exp)
            {
                Logger.Error("Scom Db Error".Add(_scomConfiguration.ToJsonNullIgnore()), exp);
            }
            return null;
        }
    }
}