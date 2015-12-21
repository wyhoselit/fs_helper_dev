
SELECT     
( Select DisplayName +'|' 
From DisplayStringView dsv 
Where  dsv.MPElementId = MPElementView.MPElementId  
               FOR XML PATH('') )  MPClassName, MPElementView.MPElementName, StateView.MonitorName, 
                      ManagedEntityGenericView.DisplayName, ManagedEntityGenericView.FullName
					  ,ManagedEntityGenericView.Name
					  ,ManagedEntityGenericView.Path
,ManagedEntityGenericView.isAvailable
,ManagedEntityGenericView.InMaintenanceMode
					  ,StateView.HealthState,  StateView.OperationalState, StateView.OperationalStateName, StateView.LastModified, 
                      StateView.ParentMonitorId, StateView.IsDependencyMonitor, StateView.RelationshipTypeId, StateView.MemberMonitorId, 
                      StateView.TargetManagedEntityType
FROM         StateView INNER JOIN
                      ManagedEntityGenericView ON ManagedEntityGenericView.Id = StateView.BaseManagedEntityId INNER JOIN
                      MPElementView ON MPElementView.MPElementId = ManagedEntityGenericView.MonitoringClassId
where 
 monitorname like '%'
order by inMaintenanceMode desc
