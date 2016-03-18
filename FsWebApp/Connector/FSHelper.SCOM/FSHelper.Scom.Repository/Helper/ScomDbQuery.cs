using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository
{
    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    public partial class ScomRepository
    {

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

    }
}
