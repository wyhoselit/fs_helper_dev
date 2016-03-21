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
                var performanceCounterViews = DataContext.PerformanceCounterViews;
                var baseManagedEntities = DataContext.BaseManagedEntities;
                var managedEntityGenericViews = DataContext.ManagedEntityGenericViews;
                var perfInsertData = DataContext.PerformanceDataInsertViews;

                var scomPerfDataList = (from perfCounter in performanceCounterViews
                                        join baseEntity in baseManagedEntities on perfCounter.ManagedEntityId equals
                                            baseEntity.BaseManagedEntityId
                                        let lastData =
                                            perfInsertData.Where(
                                                p =>
                                                p.PerformanceSourceInternalId == perfCounter.PerformanceSourceInternalId)
                                            .OrderByDescending(o => o.TimeSampled)
                                            .FirstOrDefault()
                                        join topLevelHostEntity in baseManagedEntities on
                                            baseEntity.TopLevelHostEntityId equals
                                            topLevelHostEntity.BaseManagedEntityId
                                        let entityView =
                                            managedEntityGenericViews.Where(m => m.Id == perfCounter.ManagedEntityId)
                                            .OrderByDescending(o => o.StateLastModified)
                                            .FirstOrDefault()
                                        //    perfCounter.ManagedEntityId equals entityView.Id
                                        where baseEntity.IsDeleted == false && lastData != null
                                        select
                                            new ScomDbPerformanceDataLastDataView
                                                {
                                                    PerformanceCounterView = perfCounter,
                                                    BasemanagedEntity = baseEntity,
                                                    EntityGenericView = entityView,
                                                    PerformanceDataInsertView = lastData,
                                                    TopLevelHostEntity =
                                                        topLevelHostEntity ?? baseEntity
                                                }).ToListAsync();
                //Logger.Debug("scomPerfDataList #" + scomPerfDataList.Result.Count);
                var scomPerfResult = await scomPerfDataList;

                //var GroupList = GetRelationshipGenericViews;
                //http://stackoverflow.com/questions/807797/linq-select-an-object-and-change-some-properties-without-creating-a-new-object
                var perfList = from perf in scomPerfResult
                               join r in GetRuleViews on perf.PerformanceCounterView.RuleId equals r.Id
                               where r.Enabled == 4
                               select ((Func<ScomDbPerformanceDataLastDataView>)(() =>
                                   {
                                       perf.RuleView = r;
                                       return perf;
                                   }))();

                var performanceDataViewList = perfList.ToScomPerformanceDataViewLists();

                if (performanceDataViewList.IsNotNull() && performanceDataViewList.Any())
                {
                    var topLevelHostGroup = GetTopLevelHostGroups.ToList();

                    var performanceDataViews = new ScomPerformanceDataViews(
                        from p in performanceDataViewList
                        from g in
                            topLevelHostGroup.Where(g => g.TopLevelHostId == p.TopLevelHostEntityId).DefaultIfEmpty()
                        // <== makes join left join
                        select ((Func<ScomPerformanceDataView>)(() =>
                            {
                                p.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;
                                return p;
                            }))());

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
            return null;
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        try
                        {
                            var performanceCounterViews = DataContext.PerformanceCounterViews;
                            var baseManagedEntities = DataContext.BaseManagedEntities;
                            var managedEntityGenericViews = DataContext.ManagedEntityGenericViews;
                            //var ruleViews = DataContext.RuleViews;
                            var perfInsertData = DataContext.PerformanceDataInsertViews;

                            var scomPerfDataList = (from perfCounter in performanceCounterViews
                                                    join baseEntity in baseManagedEntities on
                                                        perfCounter.ManagedEntityId equals
                                                        baseEntity.BaseManagedEntityId
                                                    let lastData =
                                                        perfInsertData.Where(
                                                            p =>
                                                            p.PerformanceSourceInternalId
                                                            == perfCounter.PerformanceSourceInternalId)
                                                        .OrderByDescending(o => o.TimeSampled)
                                                        .FirstOrDefault()
                                                    
                                                    join topLevelHostEntity in baseManagedEntities on
                                                        baseEntity.TopLevelHostEntityId equals
                                                        topLevelHostEntity.BaseManagedEntityId
                                                    
                                                    let entityView =
                                                        managedEntityGenericViews.Where(
                                                            m => m.Id == perfCounter.ManagedEntityId)
                                                        .OrderByDescending(o => o.StateLastModified)
                                                        .FirstOrDefault()
                                                    //    perfCounter.ManagedEntityId equals entityView.Id
                                                    where baseEntity.IsDeleted == false && lastData != null
                                                    select
                                                        new ScomDbPerformanceDataLastDataView
                                                            {
                                                                PerformanceCounterView
                                                                    = perfCounter,
                                                                BasemanagedEntity =
                                                                    baseEntity,
                                                                EntityGenericView =
                                                                    entityView,
                                                                PerformanceDataInsertView
                                                                    = lastData,
                                                                TopLevelHostEntity =
                                                                    topLevelHostEntity
                                                                    ?? baseEntity
                                                            })
                                .ToList();
                            Logger.Debug("scomPerfDataList #" + scomPerfDataList.Count);

                            //var GroupList = GetRelationshipGenericViews;
                            //http://stackoverflow.com/questions/807797/linq-select-an-object-and-change-some-properties-without-creating-a-new-object
                            var perfList = from perf in scomPerfDataList
                                           join r in GetRuleViews on perf.PerformanceCounterView.RuleId equals r.Id
                                           where r.Enabled == 4
                                           select ((Func<ScomDbPerformanceDataLastDataView>)(() =>
                                               {
                                                   perf.RuleView = r;
                                                   return perf;
                                               }))();

                            var performanceDataViews = perfList.ToScomPerformanceDataViews();

                            if (performanceDataViews.Any())
                            {
                                var topLevelHostGroup = GetTopLevelHostGroups.ToList();
                                performanceDataViews = new ScomPerformanceDataViews(
                                    from p in performanceDataViews
                                    from g in
                                        topLevelHostGroup.Where(g => g.TopLevelHostId == p.TopLevelHostEntityId)
                                        .DefaultIfEmpty()
                                    // <== makes join left join
                                    select ((Func<ScomPerformanceDataView>)(() =>
                                        {
                                            p.GroupDisplayNames = (g == null) ? string.Empty : g.Groups;
                                            return p;
                                        }))());

                                Logger.Debug("Get Data From Db. # " + performanceDataViews.Count());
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