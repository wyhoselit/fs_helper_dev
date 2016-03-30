SELECT   
--PerformanceSource
PS.PerformanceSourceId AS Id  
,PS.PerformanceSourceInternalId 
,PS.BaseManagedEntityId AS ManagedEntityId 
,PS.RuleId
,PS.PerfmonInstanceName AS InstanceName 
-- novalue
,PS.LastSampledValue 
,PS.LastModified

--PerformanceCounter
,PC.ObjectName 
,PC.CounterName 
,PC.ScaleFactor 
,PC.ScaleLegend
,BME.FullName 
,BME.Name 
,BME.Path
,BME.DisplayName
,BME.TopLevelHostEntityId 
,TME.FullName as TopFullName
,TME.Name as TopName
,S.HealthState
,S.LastModified AS StateLastModified

,TS.HealthState As TopAvailState
--,TS.MonitorId As TopMonitorId
,TS.LastModified AS TopStateLastModified

--,A.[IsAvailable]
--,A.LastModified AS AvailabilityLastModified 
--MaintenanceMode
,MM.IsInMaintenanceMode AS InMaintenanceMode 
,MM.LastModified AS MaintenanceModeLastModified

FROM      dbo.PerformanceSource AS PS WITH (NOLOCK) 
					INNER JOIN
                dbo.PerformanceCounter AS PC WITH (NOLOCK) ON PS.PerformanceCounterId = PC.PerformanceCounterId
				 INNER JOIN
                dbo.BaseManagedEntity AS BME WITH (NOLOCK) ON PS.BaseManagedEntityId = BME.BaseManagedEntityId AND BME.IsDeleted = 0 
				INNER JOIN
				dbo.BaseManagedEntity AS TME WITH (NOLOCK) ON BME.[TopLevelHostEntityId] = TME.BaseManagedEntityId 
				LEFT OUTER JOIN
				dbo.State AS S WITH (NOLOCK) ON  S.BaseManagedEntityId =BME.BaseManagedEntityId
													AND S.MonitorId ='7DB3EECE-FD0D-FDDD-3AF7-F8371A914874' 
													--7DB3EECE-FD0D-FDDD-3AF7-F8371A914874	System.Health.PerformanceState
				LEFT OUTER JOIN
				dbo.State AS TS WITH (NOLOCK) ON  TS.BaseManagedEntityId = TME.BaseManagedEntityId
													AND TS.MonitorId = 'A6C69968-61AA-A6B9-DB6E-83A0DA6110EA	' 
				
													--A6C69968-61AA-A6B9-DB6E-83A0DA6110EA	System.Health.AvailabilityState
													--E3AB86A1-34FA-35B5-B864-DA4DB993C0F5	System.Health.EntityState
				LEFT OUTER JOIN -- dbo.fn_ManagedTypeId_SystemHealthEntityState() = 'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'
			    dbo.MaintenanceMode AS MM WITH (NOLOCK) ON BME.BaseManagedEntityId = MM.BaseManagedEntityId 
--				LEFT OUTER JOIN
--                dbo.Relationship AS R WITH (NOLOCK) ON BME.TopLevelHostEntityId = R.TargetEntityId 
--																AND R.RelationshipTypeId ='E3AB86A1-34FA-35B5-B864-DA4DB993C0F5' AND R.IsDeleted = 0 
--				LEFT OUTER JOIN --dbo.fn_ManagedTypeId_MicrosoftSystemCenterHealthServiceManagesEntity()  'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'
--                dbo.Availability AS A WITH (NOLOCK) ON A.BaseManagedEntityId = R.SourceEntityId

/*
SELECT   
--BaseManagedEntity
B.BaseManagedEntityId AS Id,  
B.FullName, 
B.Name, 
B.Path, 
B.DisplayName, 
B.IsManaged, 
B.IsDeleted, 
B.LastModified, 
--TypedManagedEntity
T.TypedManagedEntityId, 
T.ManagedTypeId AS MonitoringClassId, 
T.IsDeleted AS TypedMonitoringObjectIsDeleted, 
--State
S.HealthState, 
S.LastModified AS StateLastModified, 
--MonitorOperationalState
OS.MonitorOperationalStateId AS OperationalState, 
--Availability
CASE WHEN MAX(CAST(A.[IsAvailable] AS int)) IS NULL THEN CAST(0 AS BIT) ELSE CAST(MAX(CAST(A.[IsAvailable] AS int)) AS BIT) END AS IsAvailable, 
MAX(A.LastModified) AS AvailabilityLastModified, 
--MaintenanceMode
MM.IsInMaintenanceMode AS InMaintenanceMode, 
MM.LastModified AS MaintenanceModeLastModified

FROM      dbo.BaseManagedEntity AS B WITH (NOLOCK) INNER JOIN
                dbo.TypedManagedEntity AS T WITH (NOLOCK) ON B.BaseManagedEntityId = T.BaseManagedEntityId LEFT OUTER JOIN
                dbo.State AS S WITH (NOLOCK) ON B.BaseManagedEntityId = S.BaseManagedEntityId AND S.MonitorId ='E3AB86A1-34FA-35B5-B864-DA4DB993C0F5' LEFT OUTER JOIN -- dbo.fn_ManagedTypeId_SystemHealthEntityState() = 'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'
                dbo.MonitorOperationalState AS OS WITH (NOLOCK) ON OS.MonitorId = S.MonitorId AND OS.HealthState = S.HealthState LEFT OUTER JOIN
                dbo.MaintenanceMode AS MM WITH (NOLOCK) ON B.BaseManagedEntityId = MM.BaseManagedEntityId LEFT OUTER JOIN
                dbo.Relationship AS R WITH (NOLOCK) ON B.TopLevelHostEntityId = R.TargetEntityId AND R.RelationshipTypeId ='E3AB86A1-34FA-35B5-B864-DA4DB993C0F5' AND R.IsDeleted = 0 LEFT OUTER JOIN --dbo.fn_ManagedTypeId_MicrosoftSystemCenterHealthServiceManagesEntity()  'E3AB86A1-34FA-35B5-B864-DA4DB993C0F5'
                dbo.Availability AS A WITH (NOLOCK) ON A.BaseManagedEntityId = R.SourceEntityId
WHERE   (B.IsDeleted = 0) AND (T.IsDeleted = 0)
GROUP BY 
B.BaseManagedEntityId, B.FullName, B.Name, B.Path, B.DisplayName, B.IsManaged, B.IsDeleted, B.LastModified, 
T.TypedManagedEntityId, T.ManagedTypeId, T.IsDeleted, 
S.HealthState, S.LastModified,
OS.MonitorOperationalStateId,  
MM.IsInMaintenanceMode, MM.LastModified
*/