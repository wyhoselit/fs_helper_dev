SELECT 
        Id, DisplayName,Description,Name,Category,Enabled
FROM [fn_RuleView] ('CHT','ENU') 


SELECT TOP (1) 
    [c].[DBVersion] AS [DBVersion]
    FROM [dbo].[__MOMManagementGroupInfo__] AS [c]



	SELECT 
    [Extent1].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent1].[BaseManagedEntityInternalId] AS [BaseManagedEntityInternalId], 
    [Extent1].[FullName] AS [FullName], 
    [Extent1].[Path] AS [Path], 
    [Extent1].[Name] AS [Name], 
    [Extent1].[DisplayName] AS [DisplayName], 
    [Extent1].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent1].[IsDeleted] AS [IsDeleted]
    FROM [dbo].[BaseManagedEntity] AS [Extent1]

	SELECT 
    [Extent1].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent1].[IsAvailable] AS [IsAvailable], 
    [Extent1].[AvailabilityLastModified] AS [AvailabilityLastModified]
    FROM [dbo].[ManagedEntityAvailabilityView] AS [Extent1]

	SELECT 
    [Extent1].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent1].[BaseManagedEntityInternalId] AS [BaseManagedEntityInternalId], 
    [Extent1].[FullName] AS [FullName], 
    [Extent1].[Path] AS [Path], 
    [Extent1].[Name] AS [Name], 
    [Extent1].[DisplayName] AS [DisplayName], 
    [Extent1].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Extent1].[IsDeleted] AS [IsDeleted]
    FROM [dbo].[BaseManagedEntity] AS [Extent1]


/****** Script for SelectTopNRows command from SSMS  ******/
SELECT TOP 1000 [ResolutionStateId]
      ,[ResolutionState]
      ,[ResolutionStateName]
      ,[IsPredefined]
      ,[ShortcutKey]
      ,[MPResourceElementId]
  FROM [OperationsManager].[dbo].[ResolutionStateView]


	SELECT 
    [Extent1].[BaseManagedEntityId] AS [BaseManagedEntityId], 
    [Extent1].[IsAvailable] AS [IsAvailable], 
    [Extent1].[AvailabilityLastModified] AS [AvailabilityLastModified]
    FROM [dbo].[ManagedEntityAvailabilityView] AS [Extent1]

	---		_internalQuery	{
	SELECT 
    [Limit1].[Id] AS [Id], 
    [Limit1].[Name] AS [Name], 
    [Limit1].[MonitoringObjectId] AS [MonitoringObjectId], 
    [Limit1].[MonitoringClassId] AS [MonitoringClassId], 
    [Limit1].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], 
    [Limit1].[MonitoringObjectFullName] AS [MonitoringObjectFullName], 
    [Limit1].[IsMonitorAlert] AS [IsMonitorAlert], 
    [Limit1].[ProblemId] AS [ProblemId], 
    [Limit1].[MonitoringRuleId] AS [MonitoringRuleId], 
    [Limit1].[ResolutionState] AS [ResolutionState], 
    [Limit1].[Priority] AS [Priority], 
    [Limit1].[Severity] AS [Severity], 
    [Limit1].[Category] AS [Category], 
    [Limit1].[TimeAdded] AS [TimeAdded], 
    [Limit1].[LastModified] AS [LastModified], 
    [Limit1].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], 
    [Limit1].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], 
    [Limit1].[ConnectorStatus] AS [ConnectorStatus], 
    [Limit1].[RepeatCount] AS [RepeatCount], 
    [Limit1].[Description] AS [Description], 
    [Limit1].[MonitoringObjectName] AS [MonitoringObjectName], 
    [Limit1].[MonitoringObjectPath] AS [MonitoringObjectPath], 
    [Limit1].[Owner] AS [Owner], 
    [Limit1].[ResolvedBy] AS [ResolvedBy], 
    [Limit1].[TimeRaised] AS [TimeRaised], 
    [Limit1].[LastModifiedBy] AS [LastModifiedBy], 
    [Limit1].[TimeResolved] AS [TimeResolved], 
    [Limit1].[CustomField1] AS [CustomField1], 
    [Limit1].[CustomField2] AS [CustomField2], 
    [Limit1].[CustomField3] AS [CustomField3], 
    [Limit1].[CustomField4] AS [CustomField4], 
    [Limit1].[CustomField5] AS [CustomField5], 
    [Limit1].[CustomField6] AS [CustomField6], 
    [Limit1].[CustomField7] AS [CustomField7], 
    [Limit1].[CustomField8] AS [CustomField8], 
    [Limit1].[CustomField9] AS [CustomField9], 
    [Limit1].[CustomField10] AS [CustomField10], 
    [Limit1].[TicketId] AS [TicketId], 
    [Limit1].[Context] AS [Context], 
    [Limit1].[ConnectorId] AS [ConnectorId], 
    [Limit1].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], 
    [Limit1].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], 
    [Limit1].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], 
    [Limit1].[StateLastModified] AS [StateLastModified], 
    [Limit1].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Limit1].[AlertStringId] AS [AlertStringId], 
    [Limit1].[AlertStringName] AS [AlertStringName], 
    [Limit1].[LanguageCode] AS [LanguageCode], 
    [Limit1].[AlertStringDescription] AS [AlertStringDescription], 
    [Limit1].[AlertParams] AS [AlertParams], 
    [Limit1].[SiteName] AS [SiteName]
    FROM   (SELECT DISTINCT 
        [Extent1].[Id] AS [Id]
        FROM [dbo].[AlertView] AS [Extent1]
        WHERE [Extent1].[LanguageCode] IN (N'ENU',N'CHT') OR [Extent1].[LanguageCode] IS NULL ) AS [Distinct1]
    OUTER APPLY  (SELECT TOP (1) [Project2].[Id] AS [Id], [Project2].[Name] AS [Name], [Project2].[MonitoringObjectId] AS [MonitoringObjectId], [Project2].[MonitoringClassId] AS [MonitoringClassId], [Project2].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], [Project2].[MonitoringObjectFullName] AS [MonitoringObjectFullName], [Project2].[IsMonitorAlert] AS [IsMonitorAlert], [Project2].[ProblemId] AS [ProblemId], [Project2].[MonitoringRuleId] AS [MonitoringRuleId], [Project2].[ResolutionState] AS [ResolutionState], [Project2].[Priority] AS [Priority], [Project2].[Severity] AS [Severity], [Project2].[Category] AS [Category], [Project2].[TimeAdded] AS [TimeAdded], [Project2].[LastModified] AS [LastModified], [Project2].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], [Project2].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], [Project2].[ConnectorStatus] AS [ConnectorStatus], [Project2].[RepeatCount] AS [RepeatCount], [Project2].[Description] AS [Description], [Project2].[MonitoringObjectName] AS [MonitoringObjectName], [Project2].[MonitoringObjectPath] AS [MonitoringObjectPath], [Project2].[Owner] AS [Owner], [Project2].[ResolvedBy] AS [ResolvedBy], [Project2].[TimeRaised] AS [TimeRaised], [Project2].[LastModifiedBy] AS [LastModifiedBy], [Project2].[TimeResolved] AS [TimeResolved], [Project2].[CustomField1] AS [CustomField1], [Project2].[CustomField2] AS [CustomField2], [Project2].[CustomField3] AS [CustomField3], [Project2].[CustomField4] AS [CustomField4], [Project2].[CustomField5] AS [CustomField5], [Project2].[CustomField6] AS [CustomField6], [Project2].[CustomField7] AS [CustomField7], [Project2].[CustomField8] AS [CustomField8], [Project2].[CustomField9] AS [CustomField9], [Project2].[CustomField10] AS [CustomField10], [Project2].[TicketId] AS [TicketId], [Project2].[Context] AS [Context], [Project2].[ConnectorId] AS [ConnectorId], [Project2].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], [Project2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], [Project2].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], [Project2].[StateLastModified] AS [StateLastModified], [Project2].[TopLevelHostEntityId] AS [TopLevelHostEntityId], [Project2].[AlertStringId] AS [AlertStringId], [Project2].[AlertStringName] AS [AlertStringName], [Project2].[LanguageCode] AS [LanguageCode], [Project2].[AlertStringDescription] AS [AlertStringDescription], [Project2].[AlertParams] AS [AlertParams], [Project2].[SiteName] AS [SiteName]
        FROM ( SELECT 
            [Extent2].[Id] AS [Id], 
            [Extent2].[Name] AS [Name], 
            [Extent2].[MonitoringObjectId] AS [MonitoringObjectId], 
            [Extent2].[MonitoringClassId] AS [MonitoringClassId], 
            [Extent2].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], 
            [Extent2].[MonitoringObjectFullName] AS [MonitoringObjectFullName], 
            [Extent2].[IsMonitorAlert] AS [IsMonitorAlert], 
            [Extent2].[ProblemId] AS [ProblemId], 
            [Extent2].[MonitoringRuleId] AS [MonitoringRuleId], 
            [Extent2].[ResolutionState] AS [ResolutionState], 
            [Extent2].[Priority] AS [Priority], 
            [Extent2].[Severity] AS [Severity], 
            [Extent2].[Category] AS [Category], 
            [Extent2].[TimeAdded] AS [TimeAdded], 
            [Extent2].[LastModified] AS [LastModified], 
            [Extent2].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], 
            [Extent2].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], 
            [Extent2].[ConnectorStatus] AS [ConnectorStatus], 
            [Extent2].[RepeatCount] AS [RepeatCount], 
            [Extent2].[Description] AS [Description], 
            [Extent2].[MonitoringObjectName] AS [MonitoringObjectName], 
            [Extent2].[MonitoringObjectPath] AS [MonitoringObjectPath], 
            [Extent2].[Owner] AS [Owner], 
            [Extent2].[ResolvedBy] AS [ResolvedBy], 
            [Extent2].[TimeRaised] AS [TimeRaised], 
            [Extent2].[LastModifiedBy] AS [LastModifiedBy], 
            [Extent2].[TimeResolved] AS [TimeResolved], 
            [Extent2].[CustomField1] AS [CustomField1], 
            [Extent2].[CustomField2] AS [CustomField2], 
            [Extent2].[CustomField3] AS [CustomField3], 
            [Extent2].[CustomField4] AS [CustomField4], 
            [Extent2].[CustomField5] AS [CustomField5], 
            [Extent2].[CustomField6] AS [CustomField6], 
            [Extent2].[CustomField7] AS [CustomField7], 
            [Extent2].[CustomField8] AS [CustomField8], 
            [Extent2].[CustomField9] AS [CustomField9], 
            [Extent2].[CustomField10] AS [CustomField10], 
            [Extent2].[TicketId] AS [TicketId], 
            [Extent2].[Context] AS [Context], 
            [Extent2].[ConnectorId] AS [ConnectorId], 
            [Extent2].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], 
            [Extent2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], 
            [Extent2].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], 
            [Extent2].[StateLastModified] AS [StateLastModified], 
            [Extent2].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
            [Extent2].[AlertStringId] AS [AlertStringId], 
            [Extent2].[AlertStringName] AS [AlertStringName], 
            [Extent2].[LanguageCode] AS [LanguageCode], 
            [Extent2].[AlertStringDescription] AS [AlertStringDescription], 
            [Extent2].[AlertParams] AS [AlertParams], 
            [Extent2].[SiteName] AS [SiteName]
            FROM [dbo].[AlertView] AS [Extent2]
            WHERE ([Extent2].[LanguageCode] IN (N'ENU',N'CHT') OR [Extent2].[LanguageCode] IS NULL) AND ([Distinct1].[Id] = [Extent2].[Id])
        )  AS [Project2]
        ORDER BY [Project2].[LanguageCode] ASC ) AS [Limit1]
		--}	System.Data.Entity.Internal.Linq.IInternalQuery<FSHelper.Scom.Model.ScomDbAlertView> {System.Data.Entity.Internal.Linq.InternalQuery<FSHelper.Scom.Model.ScomDbAlertView>}




SELECT 
    [Limit1].[Id] AS [Id], 
    [Limit1].[Name] AS [Name], 
    [Limit1].[MonitoringObjectId] AS [MonitoringObjectId], 
    [Limit1].[MonitoringClassId] AS [MonitoringClassId], 
    [Limit1].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], 
    [Limit1].[MonitoringObjectFullName] AS [MonitoringObjectFullName], 
    [Limit1].[IsMonitorAlert] AS [IsMonitorAlert], 
    [Limit1].[ProblemId] AS [ProblemId], 
    [Limit1].[MonitoringRuleId] AS [MonitoringRuleId], 
    [Limit1].[ResolutionState] AS [ResolutionState], 
    [Limit1].[Priority] AS [Priority], 
    [Limit1].[Severity] AS [Severity], 
    [Limit1].[Category] AS [Category], 
    [Limit1].[TimeAdded] AS [TimeAdded], 
    [Limit1].[LastModified] AS [LastModified], 
    [Limit1].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], 
    [Limit1].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], 
    [Limit1].[ConnectorStatus] AS [ConnectorStatus], 
    [Limit1].[RepeatCount] AS [RepeatCount], 
    [Limit1].[Description] AS [Description], 
    [Limit1].[MonitoringObjectName] AS [MonitoringObjectName], 
    [Limit1].[MonitoringObjectPath] AS [MonitoringObjectPath], 
    [Limit1].[Owner] AS [Owner], 
    [Limit1].[ResolvedBy] AS [ResolvedBy], 
    [Limit1].[TimeRaised] AS [TimeRaised], 
    [Limit1].[LastModifiedBy] AS [LastModifiedBy], 
    [Limit1].[TimeResolved] AS [TimeResolved], 
    [Limit1].[CustomField1] AS [CustomField1], 
    [Limit1].[CustomField2] AS [CustomField2], 
    [Limit1].[CustomField3] AS [CustomField3], 
    [Limit1].[CustomField4] AS [CustomField4], 
    [Limit1].[CustomField5] AS [CustomField5], 
    [Limit1].[CustomField6] AS [CustomField6], 
    [Limit1].[CustomField7] AS [CustomField7], 
    [Limit1].[CustomField8] AS [CustomField8], 
    [Limit1].[CustomField9] AS [CustomField9], 
    [Limit1].[CustomField10] AS [CustomField10], 
    [Limit1].[TicketId] AS [TicketId], 
    [Limit1].[Context] AS [Context], 
    [Limit1].[ConnectorId] AS [ConnectorId], 
    [Limit1].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], 
    [Limit1].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], 
    [Limit1].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], 
    [Limit1].[StateLastModified] AS [StateLastModified], 
    [Limit1].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
    [Limit1].[AlertStringId] AS [AlertStringId], 
    [Limit1].[AlertStringName] AS [AlertStringName], 
    [Limit1].[LanguageCode] AS [LanguageCode], 
    [Limit1].[AlertStringDescription] AS [AlertStringDescription], 
    [Limit1].[AlertParams] AS [AlertParams], 
    [Limit1].[SiteName] AS [SiteName]
    FROM   (SELECT DISTINCT 
        [Extent1].[Id] AS [Id]
        FROM [dbo].[AlertView] AS [Extent1]
        WHERE [Extent1].[LanguageCode] IN (N'ENU',N'CHT') ) AS [Distinct1]
    OUTER APPLY  (SELECT TOP (1) [Project2].[Id] AS [Id], [Project2].[Name] AS [Name], [Project2].[MonitoringObjectId] AS [MonitoringObjectId], [Project2].[MonitoringClassId] AS [MonitoringClassId], [Project2].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], [Project2].[MonitoringObjectFullName] AS [MonitoringObjectFullName], [Project2].[IsMonitorAlert] AS [IsMonitorAlert], [Project2].[ProblemId] AS [ProblemId], [Project2].[MonitoringRuleId] AS [MonitoringRuleId], [Project2].[ResolutionState] AS [ResolutionState], [Project2].[Priority] AS [Priority], [Project2].[Severity] AS [Severity], [Project2].[Category] AS [Category], [Project2].[TimeAdded] AS [TimeAdded], [Project2].[LastModified] AS [LastModified], [Project2].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], [Project2].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], [Project2].[ConnectorStatus] AS [ConnectorStatus], [Project2].[RepeatCount] AS [RepeatCount], [Project2].[Description] AS [Description], [Project2].[MonitoringObjectName] AS [MonitoringObjectName], [Project2].[MonitoringObjectPath] AS [MonitoringObjectPath], [Project2].[Owner] AS [Owner], [Project2].[ResolvedBy] AS [ResolvedBy], [Project2].[TimeRaised] AS [TimeRaised], [Project2].[LastModifiedBy] AS [LastModifiedBy], [Project2].[TimeResolved] AS [TimeResolved], [Project2].[CustomField1] AS [CustomField1], [Project2].[CustomField2] AS [CustomField2], [Project2].[CustomField3] AS [CustomField3], [Project2].[CustomField4] AS [CustomField4], [Project2].[CustomField5] AS [CustomField5], [Project2].[CustomField6] AS [CustomField6], [Project2].[CustomField7] AS [CustomField7], [Project2].[CustomField8] AS [CustomField8], [Project2].[CustomField9] AS [CustomField9], [Project2].[CustomField10] AS [CustomField10], [Project2].[TicketId] AS [TicketId], [Project2].[Context] AS [Context], [Project2].[ConnectorId] AS [ConnectorId], [Project2].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], [Project2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], [Project2].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], [Project2].[StateLastModified] AS [StateLastModified], [Project2].[TopLevelHostEntityId] AS [TopLevelHostEntityId], [Project2].[AlertStringId] AS [AlertStringId], [Project2].[AlertStringName] AS [AlertStringName], [Project2].[LanguageCode] AS [LanguageCode], [Project2].[AlertStringDescription] AS [AlertStringDescription], [Project2].[AlertParams] AS [AlertParams], [Project2].[SiteName] AS [SiteName]
        FROM ( SELECT 
            [Extent2].[Id] AS [Id], 
            [Extent2].[Name] AS [Name], 
            [Extent2].[MonitoringObjectId] AS [MonitoringObjectId], 
            [Extent2].[MonitoringClassId] AS [MonitoringClassId], 
            [Extent2].[MonitoringObjectDisplayName] AS [MonitoringObjectDisplayName], 
            [Extent2].[MonitoringObjectFullName] AS [MonitoringObjectFullName], 
            [Extent2].[IsMonitorAlert] AS [IsMonitorAlert], 
            [Extent2].[ProblemId] AS [ProblemId], 
            [Extent2].[MonitoringRuleId] AS [MonitoringRuleId], 
            [Extent2].[ResolutionState] AS [ResolutionState], 
            [Extent2].[Priority] AS [Priority], 
            [Extent2].[Severity] AS [Severity], 
            [Extent2].[Category] AS [Category], 
            [Extent2].[TimeAdded] AS [TimeAdded], 
            [Extent2].[LastModified] AS [LastModified], 
            [Extent2].[TimeResolutionStateLastModified] AS [TimeResolutionStateLastModified], 
            [Extent2].[LastModifiedByNonConnector] AS [LastModifiedByNonConnector], 
            [Extent2].[ConnectorStatus] AS [ConnectorStatus], 
            [Extent2].[RepeatCount] AS [RepeatCount], 
            [Extent2].[Description] AS [Description], 
            [Extent2].[MonitoringObjectName] AS [MonitoringObjectName], 
            [Extent2].[MonitoringObjectPath] AS [MonitoringObjectPath], 
            [Extent2].[Owner] AS [Owner], 
            [Extent2].[ResolvedBy] AS [ResolvedBy], 
            [Extent2].[TimeRaised] AS [TimeRaised], 
            [Extent2].[LastModifiedBy] AS [LastModifiedBy], 
            [Extent2].[TimeResolved] AS [TimeResolved], 
            [Extent2].[CustomField1] AS [CustomField1], 
            [Extent2].[CustomField2] AS [CustomField2], 
            [Extent2].[CustomField3] AS [CustomField3], 
            [Extent2].[CustomField4] AS [CustomField4], 
            [Extent2].[CustomField5] AS [CustomField5], 
            [Extent2].[CustomField6] AS [CustomField6], 
            [Extent2].[CustomField7] AS [CustomField7], 
            [Extent2].[CustomField8] AS [CustomField8], 
            [Extent2].[CustomField9] AS [CustomField9], 
            [Extent2].[CustomField10] AS [CustomField10], 
            [Extent2].[TicketId] AS [TicketId], 
            [Extent2].[Context] AS [Context], 
            [Extent2].[ConnectorId] AS [ConnectorId], 
            [Extent2].[MonitoringObjectInMaintenanceMode] AS [MonitoringObjectInMaintenanceMode], 
            [Extent2].[MaintenanceModeLastModified] AS [MaintenanceModeLastModified], 
            [Extent2].[MonitoringObjectHealthState] AS [MonitoringObjectHealthState], 
            [Extent2].[StateLastModified] AS [StateLastModified], 
            [Extent2].[TopLevelHostEntityId] AS [TopLevelHostEntityId], 
            [Extent2].[AlertStringId] AS [AlertStringId], 
            [Extent2].[AlertStringName] AS [AlertStringName], 
            [Extent2].[LanguageCode] AS [LanguageCode], 
            [Extent2].[AlertStringDescription] AS [AlertStringDescription], 
            [Extent2].[AlertParams] AS [AlertParams], 
            [Extent2].[SiteName] AS [SiteName]
            FROM [dbo].[AlertView] AS [Extent2]
            WHERE ([Extent2].[LanguageCode] IN (N'ENU',N'CHT')) AND ([Distinct1].[Id] = [Extent2].[Id])
        )  AS [Project2]
        ORDER BY [Project2].[LanguageCode] ASC ) AS [Limit1]