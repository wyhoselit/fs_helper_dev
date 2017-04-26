SELECT 
    1 AS [C1], 
    [Extent2].[MonitorId] AS [MonitorId], 
    [Extent2].[MonitorName] AS [MonitorName], 
    [Extent8].TypeName AS TypeName, 
    [Extent7].[LTValue] AS [LTValue], 
    [Extent2].[TargetManagedEntityType] AS [TargetManagedEntityType], 
    [Extent2].[ManagementPackId] AS [ManagementPackId], 
    [Extent2].[MonitorEnabled] AS [MonitorEnabled], 
    [Extent3].[FullName] AS [FullName], 
    [Extent3].[DisplayName] AS [DisplayName], 
    [Extent3].[Name] AS [Name], 
    [Extent3].[Path] AS [Path], 
    [Extent3].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent3].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent4].[DisplayName] AS [DisplayName1], 
    [Extent4].[FullName] AS [FullName1], 
     CAST( [Extent1].[HealthState] AS int) AS [C2], 
    [Extent1].[LastModified] AS [LastModified], 
    CASE WHEN (([Extent5].[BaseManagedEntityId] IS NOT NULL) AND ([Extent5].[IsInMaintenanceMode] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent5].[BaseManagedEntityId] IS NOT NULL) AND ([Extent5].[IsInMaintenanceMode] = 1))) THEN cast(0 as bit) END AS [C3], 
    CASE WHEN ([Extent5].[BaseManagedEntityId] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent5].[LastModified] END AS [C4], 
    CASE WHEN (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsAvailable] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsAvailable] = 1))) THEN cast(0 as bit) END AS [C5], 
    CASE WHEN ([Extent6].[BaseManagedEntityId] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent6].[AvailabilityLastModified] END AS [C6]
    FROM       [dbo].[State] AS [Extent1]
    INNER JOIN [dbo].[Monitor] AS [Extent2] ON [Extent1].[MonitorId] = [Extent2].[MonitorId]
	INNER JOIN [dbo].[ManagedType] AS [Extent8] ON [Extent8].ManagedTypeId = [Extent2].TargetManagedEntityType
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent3] ON ([Extent1].[BaseManagedEntityId] = [Extent3].[BaseManagedEntityId]) AND (0 = [Extent3].[IsDeleted])
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent4] ON ([Extent3].[TopLevelHostEntityId] = [Extent4].[BaseManagedEntityId]) AND (0 = [Extent4].[IsDeleted]) 
	LEFT OUTER JOIN [dbo].[MaintenanceMode] AS [Extent5] ON [Extent3].[BaseManagedEntityId] = [Extent5].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[ManagedEntityAvailabilityView] AS [Extent6] ON [Extent3].[BaseManagedEntityId] = [Extent6].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[LocalizedText] AS [Extent7] ON ([Extent2].[MonitorId] = [Extent7].[LTStringId]) AND (1 = [Extent7].[LTStringType]) AND (N'ENU' = [Extent7].[LanguageCode])

	order by c5 desc



	SELECT 
    1 AS [C1], 
    [Extent2].[MonitorId] AS [MonitorId], 
    [Extent2].[MonitorName] AS [MonitorName], 
    [Extent7].[LTValue] AS [LTValue], 
    [Extent2].[TargetManagedEntityType] AS [TargetManagedEntityType], 
    [Extent2].[ManagementPackId] AS [ManagementPackId], 
    [Extent2].[MonitorEnabled] AS [MonitorEnabled], 
    [Extent3].[FullName] AS [FullName], 
    [Extent3].[DisplayName] AS [DisplayName], 
    [Extent3].[Name] AS [Name], 
    [Extent3].[Path] AS [Path], 
    [Extent3].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent3].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent4].[DisplayName] AS [DisplayName1], 
    [Extent4].[FullName] AS [FullName1], 
     CAST( [Extent1].[HealthState] AS int) AS [C2], 
    [Extent1].[LastModified] AS [LastModified], 
    CASE WHEN (([Extent5].[BaseManagedEntityId] IS NOT NULL) AND ([Extent5].[IsInMaintenanceMode] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent5].[BaseManagedEntityId] IS NOT NULL) AND ([Extent5].[IsInMaintenanceMode] = 1))) THEN cast(0 as bit) END AS [C3], 
    CASE WHEN ([Extent5].[BaseManagedEntityId] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent5].[LastModified] END AS [C4], 
    CASE WHEN (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsAvailable] IS NOT NULL) AND ([Extent6].[IsAvailable] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsAvailable] IS NOT NULL) AND ([Extent6].[IsAvailable] = 1))) THEN cast(0 as bit) END AS [C5], 
    CASE WHEN ([Extent6].[BaseManagedEntityId] IS NULL OR [Extent6].[AvailabilityLastModified] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent6].[AvailabilityLastModified] END AS [C6]
    FROM       [dbo].[State] AS [Extent1]
    INNER JOIN [dbo].[Monitor] AS [Extent2] ON [Extent1].[MonitorId] = [Extent2].[MonitorId]
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent3] ON ([Extent1].[BaseManagedEntityId] = [Extent3].[BaseManagedEntityId]) AND (0 = [Extent3].[IsDeleted])
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent4] ON ([Extent3].[TopLevelHostEntityId] = [Extent4].[BaseManagedEntityId]) AND (0 = [Extent4].[IsDeleted])
    LEFT OUTER JOIN [dbo].[MaintenanceMode] AS [Extent5] ON [Extent3].[BaseManagedEntityId] = [Extent5].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[ManagedEntityAvailabilityView] AS [Extent6] ON [Extent3].[BaseManagedEntityId] = [Extent6].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[LocalizedText] AS [Extent7] ON ([Extent2].[MonitorId] = [Extent7].[LTStringId]) AND (1 = [Extent7].[LTStringType]) AND (N'ENU' = [Extent7].[LanguageCode])





	SELECT 
    1 AS [C1], 
    [Extent2].[MonitorId] AS [MonitorId], 
    [Extent2].[MonitorName] AS [MonitorName], 
    [Extent8].[LTValue] AS [LTValue], 
    [Extent2].[TargetManagedEntityType] AS [TargetManagedEntityType], 
    [Extent9].[LTValue] AS [LTValue1], 
    [Extent2].[ManagementPackId] AS [ManagementPackId], 
    [Extent2].[MonitorEnabled] AS [MonitorEnabled], 
    [Extent4].[FullName] AS [FullName], 
    [Extent4].[DisplayName] AS [DisplayName], 
    [Extent4].[Name] AS [Name], 
    [Extent4].[Path] AS [Path], 
    [Extent4].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent4].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent5].[DisplayName] AS [DisplayName1], 
    [Extent5].[FullName] AS [FullName1], 
     CAST( [Extent1].[HealthState] AS int) AS [C2], 
    [Extent1].[LastModified] AS [LastModified], 
    CASE WHEN (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsInMaintenanceMode] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent6].[BaseManagedEntityId] IS NOT NULL) AND ([Extent6].[IsInMaintenanceMode] = 1))) THEN cast(0 as bit) END AS [C3], 
    CASE WHEN ([Extent6].[BaseManagedEntityId] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent6].[LastModified] END AS [C4], 
    CASE WHEN (([Extent7].[BaseManagedEntityId] IS NOT NULL) AND ([Extent7].[IsAvailable] IS NOT NULL) AND ([Extent7].[IsAvailable] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Extent7].[BaseManagedEntityId] IS NOT NULL) AND ([Extent7].[IsAvailable] IS NOT NULL) AND ([Extent7].[IsAvailable] = 1))) THEN cast(0 as bit) END AS [C5], 
    CASE WHEN ([Extent7].[BaseManagedEntityId] IS NULL OR [Extent7].[AvailabilityLastModified] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Extent7].[AvailabilityLastModified] END AS [C6]
    FROM         [dbo].[State] AS [Extent1]
    INNER JOIN [dbo].[Monitor] AS [Extent2] ON [Extent1].[MonitorId] = [Extent2].[MonitorId]
    INNER JOIN [dbo].[ManagedType] AS [Extent3] ON [Extent2].[TargetManagedEntityType] = [Extent3].[ManagedTypeId]
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent4] ON ([Extent1].[BaseManagedEntityId] = [Extent4].[BaseManagedEntityId]) AND (0 = [Extent4].[IsDeleted])
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent5] ON ([Extent4].[TopLevelHostEntityId] = [Extent5].[BaseManagedEntityId]) AND (0 = [Extent5].[IsDeleted])
    LEFT OUTER JOIN [dbo].[MaintenanceMode] AS [Extent6] ON [Extent4].[BaseManagedEntityId] = [Extent6].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[ManagedEntityAvailabilityView] AS [Extent7] ON [Extent4].[BaseManagedEntityId] = [Extent7].[BaseManagedEntityId]
    LEFT OUTER JOIN [dbo].[LocalizedText] AS [Extent8] ON ([Extent2].[MonitorId] = [Extent8].[LTStringId]) AND (1 = [Extent8].[LTStringType]) AND (N'ENU' = [Extent8].[LanguageCode])
    LEFT OUTER JOIN [dbo].[LocalizedText] AS [Extent9] ON ([Extent3].[ManagedTypeId] = [Extent9].[LTStringId]) AND (1 = [Extent9].[LTStringType]) AND (N'ENU' = [Extent9].[LanguageCode])
	where [Extent9].[LTValue]  like '%windows opera%'

