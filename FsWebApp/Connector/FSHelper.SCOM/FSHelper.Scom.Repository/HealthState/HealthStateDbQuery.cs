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
        public async Task<ScomHealthStateDataViews> GetAllHealthStateDataViewsFromDbAsync()
        {
            //Logger.Debug("GetAllHealthStateDataViewsFromDbAsync" + _scomConfiguration.GetConfigId());

            //todo: check _cachetime;
            //Logger.DebugFormat("GetAllHealthStateDataViewsFromDbAsync: {0}", _scomConfiguration.ToJsonNullIgnore());

            var dataReturn = await _cacheData.GetAsync(async () =>
            {
                //Logger.Debug($"GetAllHealthStateDataViewsFromDbAsync: Check ConfigID: {_scomConfiguration.GetConfigId()} = {DataContext.Database.Connection.ConnectionString}");

                try
                {
                    //this.ExecuteStoreCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
                    var queryTimer = DateRange.StartFrom(DateTime.Now);

                    var scomQuery = (from s in DataContext.States
                        join m in DataContext.Monitors on s.MonitorId equals m.MonitorId
                        join target in DataContext.ManagedTypes on m.TargetManagedEntityType equals target.ManagedTypeId
                        join entity in DataContext.BaseManagedEntities on
                            new {id = s.BaseManagedEntityId, isDeleted = false} equals
                            new {id = entity.BaseManagedEntityId, isDeleted = entity.IsDeleted}
                        join topEntity in DataContext.BaseManagedEntities on
                            new {id = entity.TopLevelHostEntityId.Value, isDeleted = false} equals
                            new {id = topEntity.BaseManagedEntityId, isDeleted = topEntity.IsDeleted}
                        join mm in DataContext.MaintenanceModes on entity.BaseManagedEntityId equals
                            mm.BaseManagedEntityId into tmpM
                        from mm in tmpM.DefaultIfEmpty()
                        join a in DataContext.AvailabilityViews on entity.BaseManagedEntityId equals
                            a.BaseManagedEntityId into tmpA
                        from a in tmpA.DefaultIfEmpty()
                        join mDisplay in DataContext.LocalizedTexts on
                            new
                            {
                                id = m.MonitorId,
                                type = (byte) 1,
                                code = "ENU"
                            } equals
                            new
                            {
                                id = mDisplay.LTStringId,
                                type = mDisplay.LTStringType,
                                code = mDisplay.LanguageCode
                            } into dTmp
                        from mDisplay in dTmp.DefaultIfEmpty()
                        join mtDisplay in DataContext.LocalizedTexts on
                            new
                            {
                                id = target.ManagedTypeId,
                                type = (byte) 1,
                                code = "ENU"
                            } equals
                            new
                            {
                                id = mtDisplay.LTStringId,
                                type = mtDisplay.LTStringType,
                                code = mtDisplay.LanguageCode
                            } into mtTmp
                        from mtDisplay in mtTmp.DefaultIfEmpty()
                        //let lastStateEvent =
                        //    DataContext.StateChangeEvents.Where(
                        //        e => e.StateId == s.StateId)
                        //        .OrderByDescending(o => o.TimeGenerated)
                        //        .FirstOrDefault()
                        select
                            new ScomHealthStateDataView
                            {
                                MonitorId = m.MonitorId,
                                MonitorName = m.MonitorName,
                                MonitorDisplayName = mDisplay.LTValue,
                                TargetManagedEntityType = m.TargetManagedEntityType,
                                //TargetTypeViewName = mtDisplay.LTValue,
                                RuleDescription = target.TypeName
                                                  + ((target.IsAbstract)
                                                      ? ":Abstract"
                                                      : "")
                                                  + ((target.IsHosted)
                                                      ? ":Hosted"
                                                      : "")
                                                  + ((target.IsSingleton)
                                                      ? ":Singleton"
                                                      : ""),
                                RuleCategory = target.TypeName,
                                RuleDisplayName = mtDisplay.LTValue,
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
                                //EntityStateContext = lastStateEvent.Context,
                                LastModified = s.LastModified,
                                EntityInMaintenanceMode =
                                    mm != null && mm.IsInMaintenanceMode,
                                EntityMaintenanceModeLastModified =
                                    mm == null ? new DateTime() : mm.LastModified,
                                EntityIsAvailable = a != null && a.IsAvailable.HasValue && a.IsAvailable.Value,
                                EntityAvailabilityLastModified =
                                    (a == null || !a.AvailabilityLastModified.HasValue)
                                        ? new DateTime()
                                        : a.AvailabilityLastModified.Value
                            });

                    var scomResult = await scomQuery.ToListAsync();
                    if (scomResult.IsNotNull() && scomResult.Any())
                    {
                        var getTopGroups = await GetTopLevelHostGroupsAsync();

                        var stateData = (from state in scomResult
                            join g in getTopGroups on state.TopLevelHostEntityId equals
                                g.TopLevelHostId into gtmp
                            from g in gtmp.DefaultIfEmpty()
                            join tg in getTopGroups on state.ManagedEntityId equals tg.TopLevelHostId
                                into gbtmp
                            from tg in gbtmp.DefaultIfEmpty()
                            select ((Func<ScomHealthStateDataView>) (() =>
                            {
                                if (tg != null)
                                {
                                    state.GroupDisplayNames = tg.Groups;
                                }
                                else
                                {
                                    state.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;
                                }
                                var allGroup = string.Empty;
                                if(tg != null && !tg.Groups.IsEmpty())
                                {
                                    allGroup = tg.Groups;
                                }
                                if(g != null && !g.Groups.IsEmpty())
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
                                state.TopGroupDisplayNames = allGroup;


                                state.EntityStateLastModified =
                                    DateTime.SpecifyKind(
                                        state.EntityStateLastModified, DateTimeKind.Utc)
                                        .ToLocalTime();
                                state.EntityMaintenanceModeLastModified =
                                    DateTime.SpecifyKind(
                                        state.EntityMaintenanceModeLastModified,
                                        DateTimeKind.Utc).ToLocalTime();
                                state.EntityAvailabilityLastModified =
                                    DateTime.SpecifyKind(
                                        state.EntityAvailabilityLastModified,
                                        DateTimeKind.Utc).ToLocalTime();
                                // isAvailable set updating, cause scom no modified time.
                                // may be miss understanding.
                                state.LastModified =
                                    new[]
                                    {
                                        DateTime.SpecifyKind(
                                            state.LastModified, DateTimeKind.Utc)
                                            .ToLocalTime(),
                                        state.EntityStateLastModified,
                                        state.EntityMaintenanceModeLastModified,
                                        state.EntityAvailabilityLastModified
                                    }.Max();

                                return state;
                            }))()).ToList();
                        queryTimer.End = DateTime.Now;

                        var stateDatas = new ScomHealthStateDataViews(stateData);
                        _repoOperationStatus.Add($"# of HealthState. # {stateDatas.Count} [QueryTime:  {queryTimer}]");
                        Logger.InfoFormat(
                            "GetAllHealthStateDataViewsFromDbAsync from Db {0}. # {1} Memory cache Until: {2} [QueryTime:  {3}]",
                            ScomConfiguration.GetConfigId(),
                            stateDatas.Count,
                            DateTime.Now.Add(ScomConfiguration.CacheDatabaseTime),
                            queryTimer
                            );

                        //todo: delete healthstate only. dont renew it.
                        //_cacheData.CleanCache();

                        return stateDatas;
                    }
                    queryTimer.End = DateTime.Now;
                    _repoOperationStatus.Add(
                        $"{ScomConfiguration.GetConfigId()} No HealthState Data [QueryTime: {queryTimer}]");
                    Logger.Info(
                        $"GetAllHealthStateDataViewsFromDbAsync: _scomConfiguration.GetConfigId() - No Data return from db. [QueryTime:   {queryTimer}] ");
                }
                catch (Exception exp)
                {
                    _repoOperationStatus.Add($"{ScomConfiguration.GetConfigId()} Healthstate Exception.", exp);

                    //var debugConfig = _scomConfiguration;
                    //debugConfig.ScomDb.Password = "XXXXX";
                    Logger.Error(
                        $"GetAllHealthStateDataViewsFromDbAsync Scom Db Error: {ScomConfiguration.GetConfigId()}", exp);
                }
                return null;
            },
                "GetAllHealthStateDataViews" + ScomConfiguration.GetConfigId()
                , ScomConfiguration.CacheDatabaseTime
                );

            //if (dataReturn != null)
            //{

            //    Logger.DebugFormat("GetAllHealthStateDataViewsFromDbAsync from {0}. # {1}",
            //                            _scomConfiguration.GetConfigId() ,
            //                            dataReturn.Count);
            //}
            //else
            //{
            //    _repoOperationStatus.Add($"GetAllHealthStateDataViewsFromDbAsync : Return null.");
            //    Logger.WarnFormat("GetAllHealthStateDataViewsFromDbAsync from {0}. Return null" , _scomConfiguration.GetConfigId() );
            //}
            return dataReturn;
        }
    }
}