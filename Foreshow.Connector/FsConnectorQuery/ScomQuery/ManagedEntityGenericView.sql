SELECT   
B.BaseManagedEntityId AS Id
, B.FullName
, B.Name
, B.Path
, B.DisplayName
, B.IsManaged
, B.IsDeleted
, B.LastModified

, T.TypedManagedEntityId
, T.ManagedTypeId AS MonitoringClassId
, T.IsDeleted AS TypedMonitoringObjectIsDeleted

, S.HealthState

, OS.MonitorOperationalStateId AS OperationalState
, S.LastModified AS StateLastModified

, CASE WHEN MAX(CAST(A.[IsAvailable] AS int)) IS NULL THEN CAST(0 AS BIT) 
                ELSE CAST(MAX(CAST(A.[IsAvailable] AS int)) AS BIT) END AS IsAvailable
, MAX(A.LastModified) AS AvailabilityLastModified
, MM.IsInMaintenanceMode AS InMaintenanceMode
, MM.LastModified AS MaintenanceModeLastModified
FROM      dbo.BaseManagedEntity AS B WITH (NOLOCK) INNER JOIN
                dbo.TypedManagedEntity AS T WITH (NOLOCK) ON B.BaseManagedEntityId = T.BaseManagedEntityId LEFT OUTER JOIN
                dbo.State AS S WITH (NOLOCK) ON B.BaseManagedEntityId = S.BaseManagedEntityId AND S.MonitorId = dbo.fn_ManagedTypeId_SystemHealthEntityState() LEFT OUTER JOIN
                dbo.MonitorOperationalState AS OS WITH (NOLOCK) ON OS.MonitorId = S.MonitorId AND OS.HealthState = S.HealthState LEFT OUTER JOIN
                dbo.MaintenanceMode AS MM WITH (NOLOCK) ON B.BaseManagedEntityId = MM.BaseManagedEntityId LEFT OUTER JOIN
                dbo.Relationship AS R WITH (NOLOCK) ON B.TopLevelHostEntityId = R.TargetEntityId AND R.RelationshipTypeId = dbo.fn_ManagedTypeId_MicrosoftSystemCenterHealthServiceManagesEntity() AND R.IsDeleted = 0 LEFT OUTER JOIN
                dbo.Availability AS A WITH (NOLOCK) ON A.BaseManagedEntityId = R.SourceEntityId
WHERE   (B.IsDeleted = 0) AND (T.IsDeleted = 0)
GROUP BY B.BaseManagedEntityId, B.FullName, B.Name, B.Path, B.DisplayName, B.IsManaged, B.IsDeleted, B.LastModified, T.TypedManagedEntityId, T.ManagedTypeId, T.IsDeleted, S.HealthState, OS.MonitorOperationalStateId, 
                S.LastModified, MM.IsInMaintenanceMode, MM.LastModified