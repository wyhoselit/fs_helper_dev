SELECT 
      [Extent4].[FullName] AS [FullName2], 
    [Extent4].[Path] AS [Path2], 
	 [Extent1].[ObjectName] AS [ObjectName], 
    [Extent1].[CounterName] AS [CounterName], 
      [Limit1].[SampleValue] AS [SampleValue], 
    [Limit1].[TimeAdded] AS [TimeAdded], 

    [Limit1].[PerformanceDataId] AS [PerformanceDataId], 
    [Limit1].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId1], 
    [Limit1].[TimeSampled] AS [TimeSampled], 

	    [Extent1].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], 
    [Extent1].[Id] AS [Id], 
    [Extent1].[ManagedEntityId] AS [ManagedEntityId], 
    [Extent1].[RuleId] AS [RuleId], 
   [Extent1].[ScaleFactor] AS [ScaleFactor], 
    [Extent1].[ScaleLegend] AS [ScaleLegend], 
    [Extent1].[LastModified] AS [LastModified], 
    [Extent1].[InstanceName] AS [InstanceName], 
    [Extent2].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent2].[BaseManagedEntityInternalId] AS [BaseManagedEntityInternalId], 
    [Extent2].[FullName] AS [FullName], 
    [Extent2].[Path] AS [Path], 
    [Extent2].[DisplayName] AS [DisplayName], 
    [Extent2].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent2].[IsDeleted] AS [IsDeleted], 
    [Limit2].[Id] AS [Id1], 
    [Limit2].[FullName] AS [FullName1], 
    [Limit2].[DisplayName] AS [DisplayName1], 
    [Limit2].[IsDeleted] AS [IsDeleted1], 
    [Limit2].[LastModified] AS [LastModified1], 
    [Limit2].[MonitoringClassId] AS [MonitoringClassId], 
    [Limit2].[TypedMonitoringObjectIsDeleted] AS [TypedMonitoringObjectIsDeleted], 
    [Limit2].[Name] AS [Name], 
    [Limit2].[Path] AS [Path1], 
    [Limit2].[IsManaged] AS [IsManaged], 
    [Limit2].[HealthState] AS [HealthState], 
    [Limit2].[StateLastModified] AS [StateLastModified], 
    [Limit2].[IsAvailable] AS [IsAvailable], 
    [Limit2].[AvailabilityLastModified] AS [AvailabilityLastModified], 
    [Limit2].[InMaintenanceMode] AS [InMaintenanceMode], 
    [Limit2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], 

    [Extent4].[BaseManagedEntityId] AS [BaseManagedEntityId1], 
    [Extent4].[BaseManagedEntityInternalId] AS [BaseManagedEntityInternalId1], 

    [Extent4].[DisplayName] AS [DisplayName2], 
    [Extent4].[TopLevelHostEntityId] AS [TopLevelHostEntityId1], 
    [Extent4].[IsDeleted] AS [IsDeleted2]
    FROM     [dbo].[PerformanceCounterView] AS [Extent1]
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent2] ON [Extent1].[ManagedEntityId] = [Extent2].[BaseManagedEntityId]
    OUTER APPLY  (SELECT TOP (1) [Project1].[PerformanceDataId] AS [PerformanceDataId], [Project1].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], [Project1].[TimeSampled] AS [TimeSampled], [Project1].[TimeAdded] AS [TimeAdded], [Project1].[SampleValue] AS [SampleValue]
        FROM ( SELECT 
            [Extent3].[PerformanceDataId] AS [PerformanceDataId], 
            [Extent3].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], 
            [Extent3].[TimeSampled] AS [TimeSampled], 
            [Extent3].[TimeAdded] AS [TimeAdded], 
            [Extent3].[SampleValue] AS [SampleValue]
            FROM [dbo].[PerformanceDataInsertView] AS [Extent3]
            WHERE [Extent3].[PerformanceSourceInternalId] = [Extent1].[PerformanceSourceInternalId]
        )  AS [Project1]
        ORDER BY [Project1].[TimeSampled] DESC ) AS [Limit1]
    INNER JOIN [dbo].[BaseManagedEntity] AS [Extent4] ON [Extent2].[TopLevelHostEntityId] = [Extent4].[BaseManagedEntityId]
    OUTER APPLY  (SELECT TOP (1) [Project2].[Id] AS [Id], [Project2].[FullName] AS [FullName], [Project2].[DisplayName] AS [DisplayName], [Project2].[IsDeleted] AS [IsDeleted], [Project2].[LastModified] AS [LastModified], [Project2].[MonitoringClassId] AS [MonitoringClassId], [Project2].[TypedMonitoringObjectIsDeleted] AS [TypedMonitoringObjectIsDeleted], [Project2].[Name] AS [Name], [Project2].[Path] AS [Path], [Project2].[IsManaged] AS [IsManaged], [Project2].[HealthState] AS [HealthState], [Project2].[StateLastModified] AS [StateLastModified], [Project2].[IsAvailable] AS [IsAvailable], [Project2].[AvailabilityLastModified] AS [AvailabilityLastModified], [Project2].[InMaintenanceMode] AS [InMaintenanceMode], [Project2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified]
        FROM ( SELECT 
            [Extent5].[Id] AS [Id], 
            [Extent5].[FullName] AS [FullName], 
            [Extent5].[DisplayName] AS [DisplayName], 
            [Extent5].[IsDeleted] AS [IsDeleted], 
            [Extent5].[LastModified] AS [LastModified], 
            [Extent5].[MonitoringClassId] AS [MonitoringClassId], 
            [Extent5].[TypedMonitoringObjectIsDeleted] AS [TypedMonitoringObjectIsDeleted], 
            [Extent5].[Name] AS [Name], 
            [Extent5].[Path] AS [Path], 
            [Extent5].[IsManaged] AS [IsManaged], 
            [Extent5].[HealthState] AS [HealthState], 
            [Extent5].[StateLastModified] AS [StateLastModified], 
            [Extent5].[IsAvailable] AS [IsAvailable], 
            [Extent5].[AvailabilityLastModified] AS [AvailabilityLastModified], 
            [Extent5].[InMaintenanceMode] AS [InMaintenanceMode], 
            [Extent5].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified]
            FROM [dbo].[ManagedEntityGenericView] AS [Extent5]
            WHERE [Extent5].[Id] = [Extent1].[ManagedEntityId]
        )  AS [Project2]
        ORDER BY [Project2].[StateLastModified] DESC ) AS [Limit2]
    WHERE (0 = [Extent2].[IsDeleted]) AND ( NOT (([Limit1].[PerformanceDataId] IS NULL) AND ([Limit1].[PerformanceSourceInternalId] IS NULL) AND ([Limit1].[TimeSampled] IS NULL) AND ([Limit1].[TimeAdded] IS NULL)))

	and  countername like '%disk time%'
	order by samplevalue