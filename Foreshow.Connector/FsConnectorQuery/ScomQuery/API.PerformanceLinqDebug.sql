select * from state where monitorid = 'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'
select 

	 SELECT 
    [Project1].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], 
    [Project1].[PerformanceSourceId] AS [PerformanceSourceId], 
    [Project1].[PerfmonInstanceName] AS [PerfmonInstanceName], 
    [Project1].[RuleId] AS [RuleId], 
    [Project1].[CounterName] AS [CounterName], 
    [Project1].[ObjectName] AS [ObjectName], 
    [Project1].[ScaleLegend] AS [ScaleLegend], 
    [Project1].[ScaleFactor] AS [ScaleFactor], 
    [Project1].[FullName] AS [FullName], 
    [Project1].[DisplayName] AS [DisplayName], 
    [Project1].[Name] AS [Name], 
    [Project1].[Path] AS [Path], 
    [Project1].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Project1].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Project1].[DisplayName1] AS [DisplayName1], 
    [Project1].[FullName1] AS [FullName1], 
    CASE WHEN ([Project1].[StateId] IS NULL) THEN -1 ELSE  CAST( [Project1].[HealthState] AS int) END AS [C1], 
    CASE WHEN ([Project1].[StateId] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Project1].[LastModified] END AS [C2], 
    CASE WHEN (([Project1].[BaseManagedEntityId1] IS NOT NULL) AND ([Project1].[IsInMaintenanceMode] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Project1].[BaseManagedEntityId1] IS NOT NULL) AND ([Project1].[IsInMaintenanceMode] = 1))) THEN cast(0 as bit) END AS [C3], 
    CASE WHEN ([Project1].[BaseManagedEntityId1] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Project1].[LastModified1] END AS [C4], 
    CASE WHEN (([Project1].[BaseManagedEntityId2] IS NOT NULL) AND ([Project1].[IsAvailable] = 1)) THEN cast(1 as bit) WHEN ( NOT (([Project1].[BaseManagedEntityId2] IS NOT NULL) AND ([Project1].[IsAvailable] = 1))) THEN cast(0 as bit) END AS [C5], 
    CASE WHEN ([Project1].[BaseManagedEntityId2] IS NULL) THEN convert(datetime2, '0001-01-01 00:00:00.0000000', 121) ELSE [Project1].[LastModified2] END AS [C6], 
    [Limit1].[SampleValue] AS [SampleValue], 
    [Limit1].[TimeSampled] AS [TimeSampled]
    FROM   (SELECT 
        [Extent1].[ObjectName] AS [ObjectName], 
        [Extent1].[CounterName] AS [CounterName], 
        [Extent1].[ScaleFactor] AS [ScaleFactor], 
        [Extent1].[ScaleLegend] AS [ScaleLegend], 
        [Extent2].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], 
        [Extent2].[PerformanceSourceId] AS [PerformanceSourceId], 
        [Extent2].[RuleId] AS [RuleId], 
        [Extent2].[PerfmonInstanceName] AS [PerfmonInstanceName], 
        [Extent3].[BaseManagedEntityId] AS [BaseManagedEntityId], 
        [Extent3].[FullName] AS [FullName], 
        [Extent3].[Path] AS [Path], 
        [Extent3].[Name] AS [Name], 
        [Extent3].[DisplayName] AS [DisplayName], 
        [Extent3].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
        [Extent3].[IsDeleted] AS [IsDeleted], 
        [Extent4].[FullName] AS [FullName1], 
        [Extent4].[DisplayName] AS [DisplayName1], 
        [Extent5].[StateId] AS [StateId], 
        [Extent5].[HealthState] AS [HealthState], 
        [Extent5].[LastModified] AS [LastModified], 
        [Extent6].[BaseManagedEntityId] AS [BaseManagedEntityId1], 
        [Extent6].[IsInMaintenanceMode] AS [IsInMaintenanceMode], 
        [Extent6].[LastModified] AS [LastModified1], 
        [Extent7].[BaseManagedEntityId] AS [BaseManagedEntityId2], 
        [Extent7].[IsAvailable] AS [IsAvailable], 
        [Extent7].[AvailabilityLastModified] AS [LastModified2]
        FROM       [dbo].[PerformanceCounter] AS [Extent1]
        INNER JOIN [dbo].[PerformanceSource] AS [Extent2] ON [Extent1].[PerformanceCounterId] = [Extent2].[PerformanceCounterId]
        INNER JOIN [dbo].[BaseManagedEntity] AS [Extent3] ON [Extent2].[BaseManagedEntityId] = [Extent3].[BaseManagedEntityId]
        INNER JOIN [dbo].[BaseManagedEntity] AS [Extent4] ON [Extent3].[TopLevelHostEntityId] = [Extent4].[BaseManagedEntityId]
        LEFT OUTER JOIN [dbo].[State] AS [Extent5] ON ([Extent3].[BaseManagedEntityId] = [Extent5].[BaseManagedEntityId]) AND ([Extent5].[MonitorId] = 'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5')
        LEFT OUTER JOIN [dbo].[MaintenanceMode] AS [Extent6] ON [Extent3].[BaseManagedEntityId] = [Extent6].[BaseManagedEntityId]
        LEFT OUTER JOIN [dbo].[ManagedEntityAvailabilityView] AS [Extent7] ON [Extent3].[BaseManagedEntityId] = [Extent7].[BaseManagedEntityId] ) AS [Project1]
    OUTER APPLY  (SELECT TOP (1) [Project2].[PerformanceDataId] AS [PerformanceDataId], [Project2].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], [Project2].[TimeSampled] AS [TimeSampled], [Project2].[TimeAdded] AS [TimeAdded], [Project2].[SampleValue] AS [SampleValue]
        FROM ( SELECT 
            [Extent8].[PerformanceDataId] AS [PerformanceDataId], 
            [Extent8].[PerformanceSourceInternalId] AS [PerformanceSourceInternalId], 
            [Extent8].[TimeSampled] AS [TimeSampled], 
            [Extent8].[TimeAdded] AS [TimeAdded], 
            [Extent8].[SampleValue] AS [SampleValue]
            FROM [dbo].[PerformanceDataInsertView] AS [Extent8]
            WHERE [Extent8].[PerformanceSourceInternalId] = [Project1].[PerformanceSourceInternalId]
        )  AS [Project2]
        ORDER BY [Project2].[TimeSampled] DESC ) AS [Limit1]
    WHERE (0 = [Project1].[IsDeleted]) AND ( NOT (([Limit1].[PerformanceDataId] IS NULL) AND ([Limit1].[PerformanceSourceInternalId] IS NULL) AND ([Limit1].[TimeSampled] IS NULL) AND ([Limit1].[TimeAdded] IS NULL)))
	order by C5 desc, c6 desc, FullName


	
	select * from availability where [BaseManagedEntityId] in
	 ('20FA7479-27E3-8B8C-01CB-CB10604F56FA', '96ABBACD-3E51-1AAB-ACEF-1C0B92A32523'
	 ,'A688FC86-30F7-7817-32D7-D32167F36EEC','96ABBACD-3E51-1AAB-ACEF-1C0B92A32523'
	 ) 
	 select * from [dbo].[ManagedEntityAvailabilityView] where [BaseManagedEntityId] in
	 ('20FA7479-27E3-8B8C-01CB-CB10604F56FA', '96ABBACD-3E51-1AAB-ACEF-1C0B92A32523'
	 ,'A688FC86-30F7-7817-32D7-D32167F36EEC','96ABBACD-3E51-1AAB-ACEF-1C0B92A32523'
	 ) 

	 select * from monitorview where id = 'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'

	 select * from monitorview where Name like 'System.Health%'
	 
	 select * from  [dbo].[Monitor] where monitorname like 'System.Health%'