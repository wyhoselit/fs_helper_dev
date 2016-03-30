SELECT   ManagedTypeId AS MPElementId, TypeName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ManagedType' AS MPElementType, ManagementPackId
FROM      [dbo].[ManagedType]
UNION ALL
SELECT   RelationshipTypeId AS MPElementId, RelationshipTypeName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'RelationshipType' AS MPElementType, ManagementPackId
FROM      [dbo].[RelationshipType]
UNION ALL
SELECT   DatatypeId AS MPElementId, DatatypeName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Datatype' AS MPElementType, ManagementPackId
FROM      [dbo].[Datatype]
UNION ALL
SELECT   SchemaTypeId AS MPElementId, SchemaTypeName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'SchemaType' AS MPElementType, ManagementPackId
FROM      [dbo].[SchemaType]
UNION ALL
SELECT   TemplateId AS MPElementId, TemplateName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Template' AS MPElementType, ManagementPackId
FROM      [dbo].[Template]
UNION ALL
SELECT   ImageId AS MPElementId, ImageName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ImageEntity' AS MPElementType, ManagementPackId
FROM      [dbo].[ImageEntity]
UNION ALL
SELECT   LanguagePackId AS MPElementId, LanguageCode COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'LanguagePack' AS MPElementType, ManagementPackId
FROM      [dbo].[LanguagePack]
UNION ALL
SELECT   ModuleTypeId AS MPElementId, MDTName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ModuleType' AS MPElementType, ManagementPackId
FROM      [dbo].[ModuleType]
UNION ALL
SELECT   MonitorTypeId AS MPElementId, MNTName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'MonitorType' AS MPElementType, ManagementPackId
FROM      [dbo].[MonitorType]
UNION ALL
SELECT   MonitorId AS MPElementId, MonitorName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Monitor' AS MPElementType, ManagementPackId
FROM      [dbo].[Monitor]
UNION ALL
SELECT   RuleId AS MPElementId, RuleName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Rule' AS MPElementType, ManagementPackId
FROM      [dbo].[Rules]
UNION ALL
SELECT   TaskId AS MPElementId, TaskName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Task' AS MPElementType, ManagementPackId
FROM      [dbo].[Task]
UNION ALL
SELECT   ConsoleTaskId AS MPElementId, ConsoleTaskName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ConsoleTask' AS MPElementType, ManagementPackId
FROM      [dbo].[ConsoleTask]
UNION ALL
SELECT   ViewTypeId AS MPElementId, ViewTypeName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ViewType' AS MPElementType, ManagementPackId
FROM      [dbo].[ViewType]
UNION ALL
SELECT   ViewId AS MPElementId, ViewName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'View' AS MPElementType, ManagementPackId
FROM      [dbo].[Views]
UNION ALL
SELECT   FolderId AS MPElementId, FolderName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Folder' AS MPElementType, ManagementPackId
FROM      [dbo].[Folder]
UNION ALL
SELECT   UIPageId AS MPElementId, UIPageName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'UIPage' AS MPElementType, ManagementPackId
FROM      [dbo].[UIPage]
UNION ALL
SELECT   UIPageSetId AS MPElementId, UIPageSetName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'UIPageSet' AS MPElementType, ManagementPackId
FROM      [dbo].[UIPageSet]
UNION ALL
SELECT   UIPageReferenceId AS MPElementId, UIPageReferenceName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'UIPageReference' AS MPElementType, ManagementPackId
FROM      [dbo].[UIPageReference]
UNION ALL
SELECT   OverrideableParameterId AS MPElementId, OverrideableParameterName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'OverrideableParameter' AS MPElementType, ManagementPackId
FROM      [dbo].[OverrideableParameter]
UNION ALL
SELECT   ReportId AS MPElementId, ReportName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Report' AS MPElementType, ManagementPackId
FROM      [dbo].[Report]
UNION ALL
SELECT   ReportParameterControlId AS MPElementId, ReportParameterControlName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ReportParameterControl' AS MPElementType, ManagementPackId
FROM      [dbo].[ReportParameterControl]
UNION ALL
SELECT   LinkedReportId AS MPElementId, LinkedReportName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'LinkedReport' AS MPElementType, ManagementPackId
FROM      [dbo].[LinkedReport]
UNION ALL
SELECT   DataWarehouseScriptId AS MPElementId, DataWarehouseScriptName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'DataWarehouseScript' AS MPElementType, ManagementPackId
FROM      [dbo].[DataWarehouseScript]
UNION ALL
SELECT   DataWarehouseDatasetId AS MPElementId, DataWarehouseDatasetName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'DataWarehouseDataSet' AS MPElementType, ManagementPackId
FROM      [dbo].[DataWarehouseDataset]
UNION ALL
SELECT   ReportResourceId AS MPElementId, ReportResourceName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ReportResource' AS MPElementType, ManagementPackId
FROM      [dbo].[ReportResource]
UNION ALL
SELECT   ReportStringId AS MPElementId, ReportStringName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'ReportString' AS MPElementType, ManagementPackId
FROM      [dbo].[ReportString]
UNION ALL
SELECT   DiagnosticId AS MPElementId, DiagnosticName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Diagnostic' AS MPElementType, ManagementPackId
FROM      [dbo].[Diagnostic]
UNION ALL
SELECT   DiscoveryId AS MPElementId, DiscoveryName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Discovery' AS MPElementType, ManagementPackId
FROM      [dbo].[Discovery]
UNION ALL
SELECT   RecoveryId AS MPElementId, RecoveryName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Recovery' AS MPElementType, ManagementPackId
FROM      [dbo].[Recovery]
UNION ALL
SELECT   SecureReferenceId AS MPElementId, SecureReferenceName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'SecureReference' AS MPElementType, ManagementPackId
FROM      [dbo].[SecureReference]
UNION ALL
SELECT   StringResourceId AS MPElementId, StringResourceName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'StringResource' AS MPElementType, ManagementPackId
FROM      [dbo].[StringResource]
UNION ALL
SELECT   CategoryOverrideId AS MPElementId, OverrideName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Override' AS MPElementType, ManagementPackId
FROM      [dbo].[CategoryOverride]
UNION ALL
SELECT   ModuleOverrideId AS MPElementId, OverrideName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Override' AS MPElementType, ManagementPackId
FROM      [dbo].[ModuleOverride]
UNION ALL
SELECT   MonitorOverrideId AS MPElementId, OverrideName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Override' AS MPElementType, ManagementPackId
FROM      [dbo].[MonitorOverride]
UNION ALL
SELECT   SecureReferenceOverrideId AS MPElementId, OverrideName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Override' AS MPElementType, ManagementPackId
FROM      [dbo].[SecureReferenceOverride]
UNION ALL
SELECT   MonitoringOverrideId AS MPElementId, OverrideName COLLATE SQL_Latin1_General_CP1_CI_AS AS MPElementName, N'Override' AS MPElementType, ManagementPackId
FROM      [dbo].[MonitoringOverride]