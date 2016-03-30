
Select 
MoT.MonitorTypeId
, MoT.MNTName
, LT.ElementName
,LT.LTValue
	From 
		MonitorType MoT
		 LEFT OUTER JOIN
		 dbo.LocalizedText AS LT
			ON LT.LTStringId = MoT.MonitorTypeId 
				AND LT.LTStringType = 1 
				AND  LT.LanguageCode = 'ENU'

SELECT   
dbo.MonitorType.MonitorTypeId AS Id, 
dbo.MonitorType.MNTName AS Name, 
dbo.MonitorType.ManagementPackId, 
dbo.MonitorType.MNTAccessibility AS Accessibility, 
dbo.MonitorType.MNTImplementationXML AS ImplementationXml, 

dbo.MonitorType.MNTConfigurationXSD AS ConfigurationXsd, 
dbo.MonitorType.MNTRunAs AS RunAsId, 
dbo.MonitorType.TimeAdded, 
dbo.MonitorType.LastModified, 
CAST((CASE WHEN EXISTS
                    (SELECT   UIPageSetId
                     FROM      UIPageSet
                     WHERE   UIPageSetTypeDefinitionId = dbo.[MonitorType].[MonitorTypeId]) THEN 1 ELSE 0 END) AS bit) AS HasMonitoringPageSet, 
	LT1.LTValue AS DisplayName,
	LT1.LanguageCode, 
	LT2.LTValue AS Description
FROM      dbo.MonitorType LEFT OUTER JOIN
                dbo.LocalizedText AS LT1 ON LT1.LTStringId = dbo.MonitorType.MonitorTypeId AND LT1.LTStringType = 1 LEFT OUTER JOIN
                dbo.LocalizedText AS LT2 ON LT2.LTStringId = dbo.MonitorType.MonitorTypeId AND LT2.LanguageCode = LT1.LanguageCode AND LT2.LTStringType = 2 INNER JOIN
                dbo.ManagementPack ON dbo.ManagementPack.ManagementPackId = dbo.MonitorType.ManagementPackId AND dbo.ManagementPack.ContentReadable = 1