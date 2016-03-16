namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FSHelper.Repo.SqLite;
    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.Helper;

    using log4net;

    #endregion

    public class ScomRepository : RepositoryBase<ScomDbContext>, IScomRepository
    {
        private static ScomConfiguration _scomConfiguration;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        private TimeSpan _cacheTimeSpan;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private ISqlLiteCacheRepository _sqlLiteCache;

        public ScomPerformanceDataViews GetPerformanceDataViews()
        {
            return GetPerformanceDataViews(new ScomPerformanceDataFilter());
        }

        public ScomPerformanceDataViews GetPerformanceDataViews(List<ScomPerformanceDataFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var perfDataDb = GetAllPerformanceDataViewsFromDb();
                        foreach (var filter in filters)
                        {
                            perfDataDb = perfDataDb.Filter(filter);
                        }
                        return perfDataDb;
                    },
                this.GetType().FullName + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _cacheTimeSpan);
        }

        public async Task<ScomPerformanceDataViews> GetPerformanceDataViewsAsync(
            List<ScomPerformanceDataFilter> filters)
        {
            try
            {
                var perfDataDb = await this.GetAllPerformanceDataViewsFromDbAsync();

                foreach (var filter in filters)
                {
                    perfDataDb = perfDataDb.Filter(filter);
                }
                return perfDataDb;
            }
            catch (Exception exp)
            {
                Logger.Error("GetPerformanceDataViewsAsync Error.", exp);
                return null;
            }
        }

        public ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter)
        {
            return this.GetPerformanceDataViews(new List<ScomPerformanceDataFilter> { filter });
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViews()
        {
            return _cacheData.GetOrSet(
                () => { return GetAllPerformanceDataViewsFromDb(); },
                this.GetType().FullName + GetSqlConnectionString,
                _cacheTimeSpan);
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViewsFromCache()
        {
            //http://stackoverflow.com/questions/32372167/convert-sql-server-query-to-linq-query/32372420#32372420
            return _sqlLiteCache.GetOrSet(
                () => { return GetAllPerformanceDataViewsFromDb(); },
                this.GetType().FullName + GetSqlConnectionString,
                _scomConfiguration.CacheDatabaseTime);
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViewsFrom2007Db()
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

        public IEnumerable<ScomDbTopLevelHostGroupView> GetTopLevelHostGroups
        {
            get
            {
                try
                {
                    return
                        GetRelationshipGenericViewsAsync.GroupBy(g => g.TargetObjectId)
                            .Select(
                                t =>
                                new ScomDbTopLevelHostGroupView
                                    {
                                        TopLevelHostId = t.Key,
                                        Groups =
                                            t.Select(s => s.SourceObjectDisplayName)
                                            .JoinFormat("|", "")
                                    });
                }
                catch (Exception exp)
                {
                    Logger.Error("GetTopLevelHostGroups", exp);
                    return new List<ScomDbTopLevelHostGroupView>();
                }
            }
        }

        public IEnumerable<ScomDbRelationshipGenericView> GetRelationshipGenericViews
        {
            get
            {
                string mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();

                try
                {
                    if (mgVersion.Match("^6.1.*"))
                    {
                        var query = @"SELECT    id
                                                    , [SourceObjectFullName]= [SourceMonitoringObjectFullName]
                                                  ,[SourceObjectName] = [SourceMonitoringObjectName]
                                                  ,[SourceObjectPath] = [SourceMonitoringObjectPath]
                                                  ,[SourceObjectDisplayName] = [SourceMonitoringObjectDisplayName]
                                                  ,[SourceObjectId] = [SourceMonitoringObjectId]
                                                  ,[RelationshipId] = [MonitoringRelationshipClassId]
                                                  ,[TargetObjectFullName] = [TargetMonitoringObjectFullName]
                                                  ,[TargetObjectName] = [TargetMonitoringObjectName]
                                                  ,[TargetObjectPath] = [TargetMonitoringObjectPath]
                                                  ,[TargetObjectDisplayName] = [TargetMonitoringObjectDisplayName]
                                                  ,[TargetObjectId]= [TargetMonitoringObjectId]
                                                  ,[IsDeleted]
                                                  ,[LastModified]
                                    FROM         RelationshipGenericView 
                                    WHERE     (SourceMonitoringObjectDisplayName IN 
                                          (SELECT     ManagedEntityGenericView.DisplayName 
                                            FROM          ManagedEntityGenericView INNER JOIN 
                                                                       (SELECT     BaseManagedEntityId 
                                                                         FROM          BaseManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (BaseManagedEntityId = TopLevelHostEntityId) AND (BaseManagedEntityId NOT IN 
                                                                                                    (SELECT     R.TargetEntityId 
                                                                                                      FROM          Relationship AS R WITH (NOLOCK) INNER JOIN 
                                                                                                                             dbo.fn_ContainmentRelationshipTypes() AS CRT ON R.RelationshipTypeId = CRT.RelationshipTypeId 
                                                                                                      WHERE      (R.IsDeleted = 0)))) AS GetTopLevelEntities ON 
                                                                   GetTopLevelEntities.BaseManagedEntityId = ManagedEntityGenericView.Id INNER JOIN 
                                                                       (SELECT DISTINCT BaseManagedEntityId 
                                                                         FROM          TypedManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (ManagedTypeId IN 
                                                                                                    (SELECT     DerivedManagedTypeId 
                                                                                                      FROM          dbo.fn_DerivedManagedTypes('D0B32736-5344-2FCC-74B3-F72DC64EF572') AS fn_DerivedManagedTypes_1))) AS GetOnlyGroups ON 
                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";
                        //dbo.fn_ManagedTypeId_Group() D0B32736-5344-2FCC-74B3-F72DC64EF572
                        return DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query);
                    }
                    else
                    {
                        var query = @"SELECT    *
                                                    FROM         RelationshipGenericView 
                                                    WHERE     (SourceObjectDisplayName IN 
                                                          (SELECT     ManagedEntityGenericView.DisplayName 
                                                            FROM          ManagedEntityGenericView INNER JOIN 
                                                                                       (SELECT     BaseManagedEntityId 
                                                                                         FROM          BaseManagedEntity WITH (NOLOCK) 
                                                                                         WHERE      (BaseManagedEntityId = TopLevelHostEntityId) AND (BaseManagedEntityId NOT IN 
                                                                                                                    (SELECT     R.TargetEntityId 
                                                                                                                      FROM          Relationship AS R WITH (NOLOCK) INNER JOIN 
                                                                                                                                             dbo.fn_ContainmentRelationshipTypes() AS CRT ON R.RelationshipTypeId = CRT.RelationshipTypeId 
                                                                                                                      WHERE      (R.IsDeleted = 0)))) AS GetTopLevelEntities ON 
                                                                                   GetTopLevelEntities.BaseManagedEntityId = ManagedEntityGenericView.Id INNER JOIN 
                                                                                       (SELECT DISTINCT BaseManagedEntityId 
                                                                                         FROM          TypedManagedEntity WITH (NOLOCK) 
                                                                                         WHERE      (ManagedTypeId IN 
                                                                                                                    (SELECT     DerivedManagedTypeId 
                                                                                                                      FROM          dbo.fn_DerivedManagedTypes('D0B32736-5344-2FCC-74B3-F72DC64EF572') AS fn_DerivedManagedTypes_1))) AS GetOnlyGroups ON 
                                                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";

                        return DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query);
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("GetRelationshipGenericViews From " + mgVersion + " Error.", exp);
                }
                return new List<ScomDbRelationshipGenericView>();
            }
        }

        public List<ScomDbRelationshipGenericView> GetRelationshipGenericViewsAsync
        {
            get
            {
                var groupInfo = _cacheData.GetAsync(
                    () =>
                        {
                            string mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();

                            try
                            {
                                if (mgVersion.Match("^6.1.*"))
                                {
                                    var query = @"SELECT    id
                                                    , [SourceObjectFullName]= [SourceMonitoringObjectFullName]
                                                  ,[SourceObjectName] = [SourceMonitoringObjectName]
                                                  ,[SourceObjectPath] = [SourceMonitoringObjectPath]
                                                  ,[SourceObjectDisplayName] = [SourceMonitoringObjectDisplayName]
                                                  ,[SourceObjectId] = [SourceMonitoringObjectId]
                                                  ,[RelationshipId] = [MonitoringRelationshipClassId]
                                                  ,[TargetObjectFullName] = [TargetMonitoringObjectFullName]
                                                  ,[TargetObjectName] = [TargetMonitoringObjectName]
                                                  ,[TargetObjectPath] = [TargetMonitoringObjectPath]
                                                  ,[TargetObjectDisplayName] = [TargetMonitoringObjectDisplayName]
                                                  ,[TargetObjectId]= [TargetMonitoringObjectId]
                                                  ,[IsDeleted]
                                                  ,[LastModified]
                                    FROM         RelationshipGenericView 
                                    WHERE     (SourceMonitoringObjectDisplayName IN 
                                          (SELECT     ManagedEntityGenericView.DisplayName 
                                            FROM          ManagedEntityGenericView INNER JOIN 
                                                                       (SELECT     BaseManagedEntityId 
                                                                         FROM          BaseManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (BaseManagedEntityId = TopLevelHostEntityId) AND (BaseManagedEntityId NOT IN 
                                                                                                    (SELECT     R.TargetEntityId 
                                                                                                      FROM          Relationship AS R WITH (NOLOCK) INNER JOIN 
                                                                                                                             dbo.fn_ContainmentRelationshipTypes() AS CRT ON R.RelationshipTypeId = CRT.RelationshipTypeId 
                                                                                                      WHERE      (R.IsDeleted = 0)))) AS GetTopLevelEntities ON 
                                                                   GetTopLevelEntities.BaseManagedEntityId = ManagedEntityGenericView.Id INNER JOIN 
                                                                       (SELECT DISTINCT BaseManagedEntityId 
                                                                         FROM          TypedManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (ManagedTypeId IN 
                                                                                                    (SELECT     DerivedManagedTypeId 
                                                                                                      FROM          dbo.fn_DerivedManagedTypes('D0B32736-5344-2FCC-74B3-F72DC64EF572') AS fn_DerivedManagedTypes_1))) AS GetOnlyGroups ON 
                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";
                                    //dbo.fn_ManagedTypeId_Group() D0B32736-5344-2FCC-74B3-F72DC64EF572
                                    return DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToListAsync();
                                }
                                else
                                {
                                    var query = @"SELECT    *
                                    FROM         RelationshipGenericView 
                                    WHERE     (SourceObjectDisplayName IN 
                                          (SELECT     ManagedEntityGenericView.DisplayName 
                                            FROM          ManagedEntityGenericView INNER JOIN 
                                                                       (SELECT     BaseManagedEntityId 
                                                                         FROM          BaseManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (BaseManagedEntityId = TopLevelHostEntityId) AND (BaseManagedEntityId NOT IN 
                                                                                                    (SELECT     R.TargetEntityId 
                                                                                                      FROM          Relationship AS R WITH (NOLOCK) INNER JOIN 
                                                                                                                             dbo.fn_ContainmentRelationshipTypes() AS CRT ON R.RelationshipTypeId = CRT.RelationshipTypeId 
                                                                                                      WHERE      (R.IsDeleted = 0)))) AS GetTopLevelEntities ON 
                                                                   GetTopLevelEntities.BaseManagedEntityId = ManagedEntityGenericView.Id INNER JOIN 
                                                                       (SELECT DISTINCT BaseManagedEntityId 
                                                                         FROM          TypedManagedEntity WITH (NOLOCK) 
                                                                         WHERE      (ManagedTypeId IN 
                                                                                                    (SELECT     DerivedManagedTypeId 
                                                                                                      FROM          dbo.fn_DerivedManagedTypes('D0B32736-5344-2FCC-74B3-F72DC64EF572') AS fn_DerivedManagedTypes_1))) AS GetOnlyGroups ON 
                                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";

                                    return DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToListAsync();
                                }
                                
                            }
                            catch (Exception exp)
                            {
                                Logger.Error("GetRelationshipGenericViewsAsync From " + mgVersion + " Error.", exp);
                            }

                           
                            var result = new List<ScomDbRelationshipGenericView>();
                            return Task.FromResult(result);
                        },
                    this.GetType().FullName + GetSqlConnectionString,
                    _cacheTimeSpan);
                return AsyncHelper.RunSync(() => groupInfo);
            }
        }

        public IEnumerable<ScomDbRuleView> GetRuleViews
        {
            get
            {
                return
                    DataContext.Database.SqlQuery<ScomDbFnRuleView>("SELECT * FROM [fn_RuleView] ('CHT','ENU') ")
                        .ToRuleView();
            }
        }

        public ScomDbBaseManagedEntity GetTopestHostLevelEntity(Guid topHostId)
        {
            var topId = DataContext.BaseManagedEntities.FirstOrDefault(w => w.BaseManagedEntityId == topHostId);
            if (topId.TopLevelHostEntityId == null || topId.TopLevelHostEntityId == topId.BaseManagedEntityId)
            {
                return topId;
            }
            return this.GetTopestHostLevelEntity(topId.TopLevelHostEntityId.Value);
        }

        public ScomRepository()
            : this(new ScomConfiguration())
        {
        }

        public ScomRepository(ScomConfiguration scomConfiguration)
        {
            if (scomConfiguration.IsNull())
            {
                Logger.Error("ScomRepository: configuration is null?");
                throw new ArgumentException("Configuration not defined");
            }
            _cacheTimeSpan = TimeSpan.FromSeconds(5);
            _scomConfiguration = scomConfiguration;
            _sqlLiteCache = new SqlLiteCacheRepository(_scomConfiguration.ScomCachePath);
            _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;

            _scomConfiguration.PropertyChanged += _scomConfiguration_PropertyChanged;
        }

        private void _scomConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //Logger.Debug("ScomConfiguration Change.");
            if (e.PropertyName.Match("cache"))
            {
                _sqlLiteCache.SqLiteConfiguration.DbPath = _scomConfiguration.ScomCachePath;
                _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;
            }
        }

        public ScomConfiguration ScomConfiguration
        {
            get
            {
                return _scomConfiguration;
            }
        }

        public static string GetSqlConnectionString
        {
            get
            {
                return _scomConfiguration.ScomDb.ToSqlConnectionString();
            }
        }

        public static DbConnection GetSqlDbConnection
        {
            get
            {
                return new SqlConnection(_scomConfiguration.ScomDb.ToSqlConnectionString());
            }
        }
    }
}