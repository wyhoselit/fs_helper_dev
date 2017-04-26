--Monitors Section:

--Monitors Per MP:

SELECT mp.MPName, COUNT(*) As MonitorsPerMPPerCategory 
FROM Monitor m 
INNER JOIN ManagementPack mp ON mp.ManagementPackID = m.ManagementPackID 
GROUP BY mp.MPName 
ORDER BY COUNT(*) Desc

--To find your Monitor by common name:

select * from Monitor m 
Inner join LocalizedText LT on LT.ElementName = m.MonitorName 
where LTValue = 'Monitor Common Name'

--To find your Monitor by ID name:

select * from Monitor m 
Inner join LocalizedText LT on LT.ElementName = m.MonitorName 
where m.monitorname = 'Monitor ID name'

--To find all monitors targeted at a specific class:

SELECT * FROM monitor 
WHERE TargetManagedEntityType =
 (SELECT ManagedTypeId FROM ManagedType WHERE TypeName = 'Microsoft.Windows.Computer')

 SELECT 
mt.*,
		[MonitorId]
      ,[MonitorTypeId]
      ,[ParentMonitorId]
      ,[IsUnitMonitor]
      ,[IsAggregateMonitor]
      ,[IsDependencyMonitor]
      ,m.[ManagementPackId]
      ,[MonitorName]
	  
      ,[MonitorAccessibility]
      ,[TargetManagedEntityType]
      ,[MonitorEnabled]
      ,[MonitorAlgorithm]
      ,[AlgorithmParameter]
      ,[RelationshipTypeId]
      ,[MemberMonitorId]
      ,[ConfigurationXML]
      ,[MonitorCategory]
      ,[MonitorPriority]
      ,[MonitorRemotable]
      ,[AlertOnState]
      ,[AlertAutoResolve]
      ,[AlertPriority]
      ,[AlertSeverity]
      ,[RunAs]
      ,[MemberInMaintenance]
      ,[MemberUnavailable]
      ,m.[Comment]
      ,m.[TimeAdded]
      ,m.[LastModified]
      ,[AlertMessage]
      ,[AlertParameter1]
      ,[AlertParameter2]
      ,[AlertParameter3]
      ,[AlertParameter4]
      ,[AlertParameter5]
      ,[AlertParameter6]
      ,[AlertParameter7]
      ,[AlertParameter8]
      ,[AlertParameter9]
      ,[AlertParameter10]
      ,[ConfirmDelivery]
  FROM [dbo].[Monitor] m
  inner join ManagedType mt on m.TargetManagedEntityType = mt.ManagedTypeId
  inner join LocalizedText lt on lt.MPElementId = mt.ManagedTypeId and lt.LanguageCode = 'ENU'
where mt.TypeName like '%hyper%virtual%network'


select mt.TypeName, lt.LTValue, mt.*,lt.* from ManagedType mt
inner join LocalizedText lt on
	 lt.MPElementId = mt.ManagedTypeId 
	 and lt.LTStringType =1
	 and lt.LanguageCode = 'ENU'

where lt.LTValue like  '%Nano server%'
