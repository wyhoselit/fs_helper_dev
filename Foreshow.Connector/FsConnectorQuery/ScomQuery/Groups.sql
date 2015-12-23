
-- complete list of objects/entities.
select * from basemanagedentity



--Groups Section:



--To find all groups for a given computer/object (change ¡§computername¡¨ in the query below):

SELECT SourceObjectDisplayName AS 'Group' , TargetObjectDisplayName
FROM RelationshipGenericView 
WHERE 
--TargetObjectDisplayName like ('%computername%') AND 
(SourceObjectDisplayName IN 
	(SELECT ManagedEntityGenericView.DisplayName 
			FROM ManagedEntityGenericView INNER JOIN 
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
																							FROM dbo.fn_DerivedManagedTypes(dbo.fn_ManagedTypeId_Group()) AS fn_DerivedManagedTypes_1))) 
																							AS GetOnlyGroups ON 
																											GetOnlyGroups.BaseManagedEntityId = ManagedEntityGenericView.Id)) 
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
