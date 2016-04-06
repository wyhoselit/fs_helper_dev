SELECT   
        [SourceObjectDisplayName] = [SourceMonitoringObjectDisplayName]
        ,[TargetObjectId]= [TargetMonitoringObjectId]
FROM         RelationshipGenericView 
WHERE  isdeleted=0
and   [SourceMonitoringObjectDisplayName] like '%fsdashboard%'
and [TargetMonitoringObjectId] = '1B1E2236-E21C-E1FD-92CA-2649D7124B2D'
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
													 

-- 2012
SELECT    SourceObjectDisplayName, TargetObjectId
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