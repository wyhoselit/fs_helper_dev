using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository.Helper;

namespace FSHelper.Scom.Repository
{

    #region

    #endregion

    public partial class ScomRepository
    {
        [Obsolete("GetTopLevelHostGroupsAsync")]
        public IEnumerable<ScomDbTopLevelHostGroupView> GetTopLevelHostGroups
        {
            get
            {
                return _cacheData.GetOrSetRuntimeData(
                    () =>
                    {
                        try
                        {
                            var mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();
                            var query = "";
                            if (mgVersion.Match("^6.1.*"))
                            {
                                //[ERROR] FSHelper.Scom.Repository.ScomRepository - GetTopLevelHostGroups
                                //.System.Data.Entity.Core.EntityCommandExecutionException: An error occurred while executing the command definition. See the inner exception for details. ---> System.Data.SqlClient.SqlException: µL®Äªº¸ê®Æ¦æ¦WºÙ 'SourceObjectFullName'¡C
                                query = @"SELECT      [Id] AS [Id], 
                                [SourceMonitoringObjectFullName] AS[SourceObjectFullName], 
                                [SourceMonitoringObjectDisplayName]
                                        AS [SourceObjectDisplayName], 
                                [SourceMonitoringObjectId]
                                        AS [SourceObjectId], 
                                [MonitoringRelationshipClassId]
                                        AS [RelationshipId], 
                                [TargetMonitoringObjectDisplayName]
                                        AS [TargetObjectDisplayName], 
                                [TargetMonitoringObjectId]
                                        AS [TargetObjectId], 
                                [IsDeleted]
                                        AS [IsDeleted], 
                                [LastModified]
                                        AS [LastModified], 
                                [SourceMonitoringObjectName]
                                        AS [SourceObjectName], 
                                [SourceMonitoringObjectPath]
                                        AS [SourceObjectPath], 
                                [TargetMonitoringObjectFullName]
                                        AS [TargetObjectFullName], 
                                [TargetMonitoringObjectName]
                                        AS [TargetObjectName], 
                                [TargetMonitoringObjectPath]
                                        AS [TargetObjectPath]
                                        FROM RelationshipGenericView 
                                where [IsDeleted] =0 and (SourceMonitoringObjectFullName like N'%group' OR SourceMonitoringObjectFullName like N'UINameSpace%')";
                            }
                            else
                            {
                                query = @"select * from RelationshipGenericView 
                                        where [IsDeleted] =0 
                                        and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')";
                            }
                            var allGroup = DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToList();

                            var topGroupView = allGroup.Select(currentRoot => new ScomDbTopLevelHostGroupView
                            {
                                TopLevelHostId = currentRoot.TargetObjectId,
                                GroupList =
                                    GetAllParent(allGroup, currentRoot).Select(s => s.SourceObjectDisplayName).ToList()
                            }).ToList();


                            return topGroupView.GroupBy(g => g.TopLevelHostId)
                                .Select(t =>
                                    new ScomDbTopLevelHostGroupView
                                    {
                                        TopLevelHostId = t.Key,
                                        Groups =
                                            t.SelectMany(s => s.GroupList)
                                                .Where(w => !w.IsEmpty())
                                                .Distinct()
                                                .OrderBy(s => s)
                                                .JoinFormat(";", "") + ";"
                                    }
                                )
                                .ToList();
                        }
                        catch (Exception exp)
                        {
                            RepoOperationStatus.Add($"GetTopLevelHostGroups: Exception", exp);
                            Logger.Error("GetTopLevelHostGroups", exp);
                            return null;
                        }
                    },
                    ScomConfiguration.GetConfigId() + ".TopLevelHostGroups"
                    ) ?? new List<ScomDbTopLevelHostGroupView>();
            }
        }

        [Obsolete("GetTopLevelHostGroupsAsync")]
        public IEnumerable<ScomDbRelationshipGenericView> GetRelationshipGenericViews
        {
            get
            {
                //http://stackoverflow.com/questions/1220807/nolock-with-linq-to-sql
                //using (var txn = new TransactionScope(
                //                TransactionScopeOption.Required,
                //                new TransactionOptions
                //                {
                //                    IsolationLevel = IsolationLevel.ReadUncommitted
                //                }
                //            ))
                //{
                // Your LINQ to SQL query goes here


                //cannot get sub-group info
                var mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();

                try
                {
                    if (mgVersion.Match("^6.1.*"))
                    {
                        var query = @"SELECT   
                                                       [SourceObjectDisplayName] = [SourceMonitoringObjectDisplayName]
                                                      ,[TargetObjectId]= [TargetMonitoringObjectId]
                                        FROM         RelationshipGenericView 
                                        WHERE  isdeleted=0
                                                and    (SourceMonitoringObjectDisplayName IN 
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
                                                       GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
UNION
SELECT    SourceObjectDisplayName =[SourceMonitoringObjectDisplayName], TargetObjectId = [TargetMonitoringObjectId]
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 and (SourceMonitoringObjectFullName like N'%group' OR SourceMonitoringObjectFullName like N'UINameSpace%')
";
                        //dbo.fn_ManagedTypeId_Group() D0B32736-5344-2FCC-74B3-F72DC64EF572

                        var data = DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToList();

                        //txn.Complete();
                        return data;
                    }
                    else
                    {
                        var query = @"SELECT    SourceObjectDisplayName, TargetObjectId
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 
                                                                and     (SourceObjectDisplayName IN 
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
                                                                                       GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
UNION
SELECT    SourceObjectDisplayName, TargetObjectId
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')
";

                        var data = DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToList();
                        //txn.Complete();
                        return data;
                    }
                }
                catch (Exception exp)
                {
                    RepoOperationStatus.Add($"GetRelationshipGenericViews: From {mgVersion} Exception", exp);
                    Logger.Error("GetRelationshipGenericViews From " + mgVersion + " Error.", exp);
                }
                return new List<ScomDbRelationshipGenericView>();
                //}
            }
        }

        public List<ScomDbRelationshipGenericView> GetRelationshipGenericViewsAsync
        {
            get
            {
                return _cacheData.GetOrSetRuntimeData(
                    () =>
                    {
                        //Logger.Debug($"GetRelationshipGenericViewsAsync: Check ConfigID: {_scomConfiguration.GetConfigId()} = {DataContext.Database.Connection.ConnectionString}");

                        //http://stackoverflow.com/questions/28133801/entity-framework-6-async-operations-and-transcationscope

                        var mgVersion =
                            DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();
                        Logger.DebugFormat("GetRelationshipGenericViewsAsync {0} Memory Cache Until: {1} ",
                            GetType().FullName,
                            DateTime.Now.Add(_cacheTimeSpan)
                            );

                        try
                        {
                            if (mgVersion.Match("^6.1.*"))
                            {
                                var query = @"SELECT   
                                                    [SourceObjectDisplayName] = [SourceMonitoringObjectDisplayName]
                                                  ,[TargetObjectId]= [TargetMonitoringObjectId]
                                                 
                                    FROM         RelationshipGenericView 
                                    WHERE  IsDeleted=0 and
                                                (SourceMonitoringObjectDisplayName IN 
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
                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
UNION
SELECT    SourceObjectDisplayName =[SourceMonitoringObjectDisplayName], TargetObjectId = [TargetMonitoringObjectId]
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 and (SourceMonitoringObjectFullName like N'%group' OR SourceMonitoringObjectFullName like N'UINameSpace%')
";
                                //dbo.fn_ManagedTypeId_Group() D0B32736-5344-2FCC-74B3-F72DC64EF572
                                return
                                    DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query)
                                        .ToList();
                            }
                            else
                            {
                                var query = @"SELECT    SourceObjectDisplayName,TargetObjectId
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
                                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
UNION
SELECT    SourceObjectDisplayName, TargetObjectId
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')

";


                                return
                                    DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query)
                                        .ToList();
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("GetRelationshipGenericViewsAsync From " + mgVersion + " Error.", exp);
                        }
                        return null;
                    },
                    "ScomDbRelationshipGenericView" + GetSqlConnectionString) ??
                       new List<ScomDbRelationshipGenericView>();
            }
        }

        public IEnumerable<ScomDbFnRuleView> GetRuleViews
        {
            get
            {
                //using (
                //    var txn = new TransactionScope(
                //        TransactionScopeOption.Required,
                //        new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
                //{
                var data = _cacheData.GetOrSetRuntimeData(
                    () => { return DataContext.Database.SqlQuery<ScomDbFnRuleView>(@"SELECT 
                                           Id, DisplayName,Description,Name,Category,Enabled,LastModified
                                    FROM [fn_RuleView] ('CHT','ENU') ").ToList(); }
                    , ScomConfiguration.GetConfigId() + ".AllRule"
                    ) ?? new List<ScomDbFnRuleView>();
                //txn.Complete();
                return data;
                //}
            }
        }

        public IEnumerable<ScomDbRelationshipGenericView> GetAllParent(List<ScomDbRelationshipGenericView> allRelation,
            ScomDbRelationshipGenericView currentRoot)
        {
            var stack = new Stack<ScomDbRelationshipGenericView>();
            stack.Push(currentRoot);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                yield return current;
                var parents = allRelation.Where(w => w.TargetObjectId == current.SourceObjectId);
                if (parents == null || !parents.Any()) continue;

                foreach (var parent in parents)
                {
                    foreach (var thisParent in GetAllParent(allRelation, parent))
                    {
                        stack.Push(thisParent);
                    }
                }
            }
        }

        public async Task<IList<ScomDbTopLevelHostGroupView>> GetTopLevelHostGroupsAsync()
        {
            //Logger.Debug($"GetTopLevelHostGroupsAsync: Check ConfigID: {_scomConfiguration.GetConfigId()} = {DataContext.Database.Connection.ConnectionString}");
            //return await _cacheData.GetAsync(
            //    async () =>
            //    {
            try
            {
                var mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();
                var query = "";
                if (mgVersion.Match("^6.1.*"))
                {
                    //[ERROR] FSHelper.Scom.Repository.ScomRepository - GetTopLevelHostGroups
                    //.System.Data.Entity.Core.EntityCommandExecutionException: An error occurred while executing the command definition. See the inner exception for details. ---> System.Data.SqlClient.SqlException: µL®Äªº¸ê®Æ¦æ¦WºÙ 'SourceObjectFullName'¡C
                    query = @"SELECT      [Id] AS [Id], 
                                [SourceMonitoringObjectFullName] AS[SourceObjectFullName], 
                                [SourceMonitoringObjectDisplayName]
                                        AS [SourceObjectDisplayName], 
                                [SourceMonitoringObjectId]
                                        AS [SourceObjectId], 
                                [MonitoringRelationshipClassId]
                                        AS [RelationshipId], 
                                [TargetMonitoringObjectDisplayName]
                                        AS [TargetObjectDisplayName], 
                                [TargetMonitoringObjectId]
                                        AS [TargetObjectId], 
                                [IsDeleted]
                                        AS [IsDeleted], 
                                [LastModified]
                                        AS [LastModified], 
                                [SourceMonitoringObjectName]
                                        AS [SourceObjectName], 
                                [SourceMonitoringObjectPath]
                                        AS [SourceObjectPath], 
                                [TargetMonitoringObjectFullName]
                                        AS [TargetObjectFullName], 
                                [TargetMonitoringObjectName]
                                        AS [TargetObjectName], 
                                [TargetMonitoringObjectPath]
                                        AS [TargetObjectPath]
                                        FROM RelationshipGenericView 
                                where [IsDeleted] =0 and (SourceMonitoringObjectFullName like N'%group' OR SourceMonitoringObjectFullName like N'UINameSpace%')";
                }
                else
                {
                    query = @"select * from RelationshipGenericView 
                                        where [IsDeleted] =0 
                                        and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')";
                }
                var allGroup =
                    await DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToListAsync();


                //var allGroup = await DataContext.RelationshipGenericViews
                //    .Where(w => w.IsDeleted == false)
                //    .Where(w => w.SourceObjectFullName.Contains("group")
                //                || w.SourceObjectFullName.Contains("UINameSpace"))
                //    .ToListAsync();

                var topGroupView = allGroup.Select(currentRoot => new ScomDbTopLevelHostGroupView
                {
                    TopLevelHostId = currentRoot.TargetObjectId,
                    GroupList =
                        GetAllParent(allGroup, currentRoot)
                        .Select(s => s.SourceObjectDisplayName)
                        .ToList()
                }).ToList();


                return topGroupView.GroupBy(g => g.TopLevelHostId)
                    .Select(t =>
                        new ScomDbTopLevelHostGroupView
                        {
                            TopLevelHostId = t.Key,
                            Groups =
                                t.SelectMany(s => s.GroupList)
                                    //.Where(w => !w.IsEmpty())
                                    .Distinct()
                                    .OrderBy(s => s)
                                    .JoinFormat(";", "") +";"
                        }
                    ).ToList();
                ////recursion lambda
                // http://testasoftware.com/steve/blog/recursion-using-c-lambda-expressions
                //Action<ScomDbRelationshipGenericView> traverseAction = null;
                //traverseAction = (current) =>
                //{
                //    // do with node

                //    allGroup.Where(w => w.TargetObjectId == current.SourceObjectId)
                //    .ForEach(traverseAction);
                //};

                //return allGroup.GroupBy(g => g.TargetObjectId)
                //    .Select(t => new ScomDbTopLevelHostGroupView()
                //    {
                //        TopLevelHostId = t.Key,
                //        GroupList = allGroup.traverseAction(t.First())
                //    });


                //return
                //     allGroup
                //         .GroupBy(g => g.TargetObjectId)
                //             .Select(
                //                 t =>
                //                 new ScomDbTopLevelHostGroupView
                //                 {
                //                     TopLevelHostId = t.Key,
                //                     Groups =
                //                             t.Select(s => s.SourceObjectDisplayName)
                //                             .JoinFormat(";", "")
                //                 })
                //             ;
            }
            catch (Exception exp)
            {
                RepoOperationStatus.Add($"GetTopLevelHostGroupsAsync: Exception", exp);
                Logger.Error("GetTopLevelHostGroupsAsync", exp);
                return new List<ScomDbTopLevelHostGroupView>();
            }
            //},
            //GetType().FullName + _scomConfiguration.GetConfigId(),
            //_cacheTimeSpan);
        }

        public ScomDbBaseManagedEntity GetTopestHostLevelEntity(Guid topHostId)
        {
            //using (
            //    var txn = new TransactionScope(
            //        TransactionScopeOption.Required,
            //        new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            //{
            var topId = DataContext.BaseManagedEntities.FirstOrDefault(w => w.BaseManagedEntityId == topHostId);
            //txn.Complete();
            if (topId.TopLevelHostEntityId == null || topId.TopLevelHostEntityId == topId.BaseManagedEntityId)
            {
                return topId;
            }
            return GetTopestHostLevelEntity(topId.TopLevelHostEntityId.Value);
            //}
        }
    }
}