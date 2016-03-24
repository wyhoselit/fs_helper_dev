SELECT   MPClassName ,DisplayName ,MonitorName,  FullName , MAX(HealthState) AS HealthState,max(LastModified) as LastModified
FROM         
(SELECT     DisplayStringView.DisplayName AS MPClassName, MPElementView.MPElementName, StateView.MonitorName, 
                      ManagedEntityGenericView.DisplayName, ManagedEntityGenericView.FullName
					  ,isnull( ManagedEntityGenericView.Name, ManagedEntityGenericView.Path)  as Name
					  ,isnull( ManagedEntityGenericView.Path, ManagedEntityGenericView.Name)  as Path
					  , CASE WHEN ManagedEntityGenericView.isAvailable IS NULL THEN CAST(0 AS BIT) ELSE ManagedEntityGenericView.isAvailable END AS [IsAvailable]
                      ,CASE WHEN ManagedEntityGenericView.InMaintenanceMode IS NULL THEN CAST(0 AS BIT) ELSE ManagedEntityGenericView.InMaintenanceMode END AS  InMaintenanceMode
					  ,StateView.HealthState, StateView.StateId, StateView.BaseManagedEntityId, 
                      StateView.MonitorId, StateView.OperationalState, StateView.OperationalStateName, StateView.LastModified, 
                      StateView.ParentMonitorId, StateView.IsDependencyMonitor, StateView.RelationshipTypeId, StateView.MemberMonitorId, 
                      StateView.TargetManagedEntityType, BME.TopLevelHostEntityID
FROM         StateView INNER JOIN
                      ManagedEntityGenericView  WITH (NOLOCK) ON ManagedEntityGenericView.Id = StateView.BaseManagedEntityId INNER JOIN
                      MPElementView  WITH (NOLOCK) ON MPElementView.MPElementId = ManagedEntityGenericView.MonitoringClassId
					  INNER JOIN
                      DisplayStringView  WITH (NOLOCK) ON DisplayStringView.LanguageCode = 'ENU' and  DisplayStringView.MPElementId = MPElementView.MPElementId
                       inner JOIN dbo.BaseManagedEntity AS BME WITH (NOLOCK)
                      ON BME.BaseManagedEntityId = ManagedEntityGenericView.Id

WHERE     (StateView.HealthState IS NOT NULL) 
--and DisplayStringView.DisplayName like 'health service watcher%'
and StateView.MonitorName like '%ComputerDown%'
--and  MPElementView.MPElementName like '%computer%'
--and ManagedEntityGenericView.fullname like 'Microsoft.SystemCenter.HealthService:%'
--and DisplayStringView.DisplayName like '%'
--and ( StateView.MonitorName like '%AvailabilityState%'  or StateView.MonitorName like '%process%')

) as StateView

GROUP BY TopLevelHostEntityID,MPClassName,DisplayName, FullName, MonitorName
ORDER BY MPClassName,DisplayName,MonitorName