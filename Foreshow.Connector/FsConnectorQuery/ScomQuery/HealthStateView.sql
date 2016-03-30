SELECT  TopLevelHostEntityID,   MPClassName + '@' +DisplayName + '@'  + FullName +'['+MonitorName+']' AS Legend,  MAX(HealthState) AS HealthState,max(LastModified) as LastModified,min(cast(isAvailable as int)) as isAvailable, min(cast(InMaintenanceMode as int)) as InMaintenanceMode
FROM         
(SELECT  top 1000    DisplayStringView.DisplayName AS MPClassName, MPElementView.MPElementName, StateView.MonitorName, 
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
) as StateView
WHERE     (HealthState IS NOT NULL) 
GROUP BY TopLevelHostEntityID,MPClassName,DisplayName, FullName, MonitorName
ORDER BY HealthState desc,isAvailable asc,InMaintenanceMode asc,LastModified desc 



  select Healthstate,MonitorOperationalStateName   FROM [OperationsManagerTrend].[dbo].[MonitorOperationalState]
  group by HealthState, MonitorOperationalStateName