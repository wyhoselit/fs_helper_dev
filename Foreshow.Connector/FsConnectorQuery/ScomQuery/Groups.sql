select * from RelationshipGenericView 
                                        where [IsDeleted] =0 
                                        and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')
and SourceObjectDisplayName like 'fsdb%'

--current version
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
UNION
SELECT    SourceObjectDisplayName, TargetObjectId
                                                        FROM         RelationshipGenericView 
                                                        WHERE    isdeleted=0 and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%')

---for older version

SELECT   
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


-- complete list of objects/entities.
select * from basemanagedentity

(select charindex('7.', DBVersion) from __MOMManagementGroupInfo__)

Declare @version int
select @version = charindex('7.', DBVersion) from __MOMManagementGroupInfo__
print @version
if @version > 0

	(select * from RelationshipGenericView 
                                        where [IsDeleted] =0 
                                        and (SourceObjectFullName like N'%group' OR SourceObjectFullName like N'UINameSpace%'));
else
	(SELECT      [Id] AS [Id], 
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
                                where [IsDeleted] =0 and (SourceMonitoringObjectFullName like N'%group' OR SourceMonitoringObjectFullName like N'UINameSpace%'));




--Groups Section:

SELECT *
FROM RelationshipGenericView 
WHERE 
 (IsDeleted = 0 AND 
  ( SourceObjectFullName like '%Group'
	OR SourceObjectFullName like 'UINameSpace%'
  )
   )
 AND
targetobjectdisplayname = 'RD-HV01.FSRD.Foreshow' 

SELECT 
    [Extent1].[Id] AS [Id], 
    [Extent1].[SourceObjectFullName] AS [SourceObjectFullName], 
    [Extent1].[SourceObjectDisplayName] AS [SourceObjectDisplayName], 
    [Extent1].[SourceObjectId] AS [SourceObjectId], 
    [Extent1].[RelationshipId] AS [RelationshipId], 
    [Extent1].[TargetObjectDisplayName] AS [TargetObjectDisplayName], 
    [Extent1].[TargetObjectId] AS [TargetObjectId], 
    [Extent1].[IsDeleted] AS [IsDeleted], 
    [Extent1].[LastModified] AS [LastModified], 
    [Extent1].[SourceObjectName] AS [SourceObjectName], 
    [Extent1].[SourceObjectPath] AS [SourceObjectPath], 
    [Extent1].[TargetObjectFullName] AS [TargetObjectFullName], 
    [Extent1].[TargetObjectName] AS [TargetObjectName], 
    [Extent1].[TargetObjectPath] AS [TargetObjectPath]
    FROM [dbo].[RelationshipGenericView] AS [Extent1]
    WHERE (0 = [Extent1].[IsDeleted]) AND (([Extent1].[SourceObjectFullName] LIKE N'%group%') OR ([Extent1].[SourceObjectFullName] LIKE N'%UINameSpace%'))


select * from RelationshipGenericView

where 

-- SourceObjectDisplayName like 'foreshow%' OR SourceObjectDisplayName like 'fs-hs%'
TargetObjectName is null

--To find all groups for a given computer/object (change ¡§computername¡¨ in the query below):



SELECT SourceObjectDisplayName AS 'Group' , TargetObjectDisplayName
FROM RelationshipGenericView 
WHERE 
targetobjectdisplayname = 'RD-HV01.FSRD.Foreshow' AND
--TargetObjectDisplayName like ('%computername%') AND 
(SourceObjectDisplayName IN 
	(SELECT ManagedEntityGenericView.DisplayName 
			FROM ManagedEntityGenericView 
			INNER JOIN 
				(SELECT     BaseManagedEntityId 
						FROM          BaseManagedEntity WITH (NOLOCK) 
									WHERE      
									(BaseManagedEntityId = TopLevelHostEntityId) AND
									(BaseManagedEntityId NOT IN 
													(
													--BaseManagedEntityId not TargetEntityId
														SELECT     R.TargetEntityId 
														FROM          Relationship AS R WITH (NOLOCK) INNER JOIN 
														dbo.fn_ContainmentRelationshipTypes() AS CRT ON R.RelationshipTypeId = CRT.RelationshipTypeId 
														WHERE      (R.IsDeleted = 0)
													--TargetEntityId	
														)
														)
														) AS GetTopLevelEntities ON 
															GetTopLevelEntities.BaseManagedEntityId = ManagedEntityGenericView.Id INNER JOIN 
																(
																--GetOnlyGroups
																SELECT DISTINCT BaseManagedEntityId 
																	FROM          TypedManagedEntity WITH (NOLOCK) 
																		WHERE      (ManagedTypeId IN 
																						(
																							SELECT     DerivedManagedTypeId 
																							FROM dbo.fn_DerivedManagedTypes(dbo.fn_ManagedTypeId_Group()) AS fn_DerivedManagedTypes_1
																							))
																--GetOnlyGroups
																) 
																AS GetOnlyGroups 
																ON 
																GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id
																)) 
ORDER BY 'Group'

SELECT BaseTypeId AS ManagedTypeId, DerivedTypeId AS DerivedManagedTypeId, Level AS Depth, DerivedIsAbstract AS IsAbstract, Level
  FROM [dbo].[DerivedManagedTypes]

  select * FROM dbo.RelationshipGenericView

select * from dbo.fn_DerivedManagedTypes(dbo.fn_ManagedTypeId_Group()) 


--To find all members of a given group (change the group name below):
select * from RelationshipGenericView 

select SourceObjectDisplayName as 'Group Name', 
TargetObjectDisplayName as 'Group Members' 
from RelationshipGenericView 
where isDeleted=0 
--AND SourceObjectDisplayName = 'Agent Managed Computer Group' 
ORDER BY TargetObjectDisplayName

--Find find the entity data on all members of a given group (change the group name below):

SELECT bme.* 
FROM BaseManagedEntity bme 
INNER JOIN RelationshipGenericView rgv WITH(NOLOCK) ON bme.basemanagedentityid = rgv.TargetObjectid 
WHERE bme.IsDeleted = '0' 
--AND rgv.SourceObjectDisplayName = 'Agent Managed Computer Group' 
ORDER BY bme.displayname

--http://blogs.technet.com/b/jonathanalmquist/archive/2009/04/25/operations-manager-2007-sql-queries.aspx

SELECT    Id,SourceObjectId As 'GroupId', SourceObjectFullName 'GroupFullName', SourceObjectDisplayName AS 'GroupDisplayName', TargetObjectDisplayName AS 'MemberDisplayName' ,TargetObjectFullName as 'MemberFullName', TargetObjectId as 'MemberId' 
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
                                                                                      FROM          dbo.fn_DerivedManagedTypes(dbo.fn_ManagedTypeId_Group()) AS fn_DerivedManagedTypes_1))) AS GetOnlyGroups ON 
                                                   GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
ORDER BY 'Group'
