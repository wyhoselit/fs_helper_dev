using System.Data.Entity;
using CsQuery.ExtensionMethods;

namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    #endregion

    public partial class ScomRepository
    {
        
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
                if(parents == null || !parents.Any()) continue; 

                foreach (var parent in parents)
                {
                    foreach (var thisParent in GetAllParent(allRelation, parent))
                    {
                            stack.Push(thisParent);
                    }
                }
            }
        } 

        public async Task<IEnumerable<ScomDbTopLevelHostGroupView> >GetTopLevelHostGroupsAsync()
        {
            
                //return _cacheData.GetOrSet(
                //    () =>
                //        {
                try
                {
                    var allGroup =await DataContext.RelationshipGenericViews
                         .Where(w => w.IsDeleted == false)
                         .Where(w => w.SourceObjectFullName.Contains("group")
                          || w.SourceObjectFullName.Contains("UINameSpace"))
                         .ToListAsync();
               
                var topGroupView = allGroup.Select(currentRoot => new ScomDbTopLevelHostGroupView
                {
                    TopLevelHostId = currentRoot.TargetObjectId, GroupList = GetAllParent(allGroup, currentRoot).Select(s => s.SourceObjectDisplayName).ToList()
                }).ToList();


                    return topGroupView.GroupBy(g => g.TopLevelHostId)
                        .Select(t =>
                        new ScomDbTopLevelHostGroupView()
                        {
                            TopLevelHostId = t.Key,
                            Groups = t.SelectMany(s => s.GroupList).Distinct().JoinFormat(";","")
                            
                        }


                        );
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
                    Logger.Error("GetTopLevelHostGroups", exp);
                    return new List<ScomDbTopLevelHostGroupView>();
                }
                //    },
                //this.GetType().FullName + GetSqlConnectionString,
                //_cacheTimeSpan);
            
        }

        public IEnumerable<ScomDbTopLevelHostGroupView> GetTopLevelHostGroups
        {
            get
            {
                //return _cacheData.GetOrSet(
                //    () =>
                //        {
                try
                {
                   var allGroup =  DataContext.RelationshipGenericViews
                        .Where(w => w.IsDeleted == false)
                        .Where(w => w.SourceObjectFullName.Contains("group")
                         || w.SourceObjectFullName.Contains("UINameSpace"))
                        .ToList();
                   return
                        allGroup
                        .GroupBy(g => g.TargetObjectId)
                            .Select(
                                t =>
                                new ScomDbTopLevelHostGroupView
                                    {
                                        TopLevelHostId = t.Key,
                                        Groups =
                                            t.Select(s => s.SourceObjectDisplayName)
                                            .JoinFormat(";", "")
                                    })
                            .ToList();
                }
                catch (Exception exp)
                {
                    Logger.Error("GetTopLevelHostGroups", exp);
                    return new List<ScomDbTopLevelHostGroupView>();
                }
                //    },
                //this.GetType().FullName + GetSqlConnectionString,
                //_cacheTimeSpan);
            }
        }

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
                string mgVersion = DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();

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
                                                       GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";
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
                                                                                       GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";

                        var data = DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query).ToList();
                        //txn.Complete();
                        return data;
                    }
                }
                catch (Exception exp)
                {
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
                //todo:  not use task?
                var groupInfo = _cacheData.GetAsync(
                    () =>
                        {
                            //http://stackoverflow.com/questions/28133801/entity-framework-6-async-operations-and-transcationscope

                            string mgVersion =
                                DataContext.MomManagementGroupInfo.Select(v => v.DBVersion).FirstOrDefault();
                            Logger.DebugFormat("GetRelationshipGenericViewsAsync {0} Memory Cache Until: {1} ",
                                  this.GetType().FullName,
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
                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";
                                    //dbo.fn_ManagedTypeId_Group() D0B32736-5344-2FCC-74B3-F72DC64EF572
                                    return
                                        DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query)
                                            .ToListAsync();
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
                                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) ";
                                    

                                    return
                                        DataContext.Database.SqlQuery<ScomDbRelationshipGenericView>(query)
                                            .ToListAsync();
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

        public IEnumerable<ScomDbFnRuleView> GetRuleViews
        {
            get
            {
                //using (
                //    var txn = new TransactionScope(
                //        TransactionScopeOption.Required,
                //        new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
                //{
                var data = DataContext.Database.SqlQuery<ScomDbFnRuleView>(@"SELECT 
                                           Id, DisplayName,Description,Name,Category,Enabled
                                    FROM [fn_RuleView] ('CHT','ENU') ").ToList();
                //txn.Complete();
                return data;
                //}
            }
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
            return this.GetTopestHostLevelEntity(topId.TopLevelHostEntityId.Value);
            //}
        }
    }
}