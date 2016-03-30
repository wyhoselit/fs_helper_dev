
select 
--BaseManged
	BME.BaseManagedEntityId
	,BME.FullName 
	,BME.Name 
	,BME.Path
	,BME.DisplayName
--TopHost
--	,TME.FullName as TopFullName
	,TME.Name as TopName
	--State
		--S.StateId
		,S.HealthState
		, S.LastModified
--Monitor
		, M.MonitorId
		, M.MonitorName
		, TLM.LTValue as MonitorDisplayName
--		, M.MonitorTypeId
--		, M.ParentMonitorId
--		, M.IsDependencyMonitor
--		, M.RelationshipTypeId
--		, M.MemberMonitorId
--		, M.TargetManagedEntityType
		, M.MonitorEnabled
--TypedManagedEntity
--	,TME.*
--Maintenance
,CASE WHEN CAST(MM.IsInMaintenanceMode AS int) IS NULL THEN CAST(0 AS BIT) 
                ELSE CAST(CAST(MM.IsInMaintenanceMode AS int) AS BIT) END AS InMaintenanceMode
,MM.LastModified AS MaintenanceModeLastModified
, CASE WHEN CAST(A.IsAvailable AS int) IS NULL THEN CAST(0 AS BIT) 
                ELSE CAST(CAST(A.[IsAvailable] AS int) AS BIT) END AS IsAvailable
			
,A.LastModified AS AvailabilityLastModified

FROM     
		State AS S WITH (NOLOCK) 
		INNER JOIN
			Monitor AS M WITH (NOLOCK)  
					ON S.MonitorId = M.MonitorId
		INNER JOIN
			BaseManagedEntity AS BME WITH (NOLOCK) ON S.BaseManagedEntityId = BME.BaseManagedEntityId AND BME.IsDeleted = 0 
		INNER JOIN
				BaseManagedEntity AS TME WITH (NOLOCK) ON BME.[TopLevelHostEntityId] = TME.BaseManagedEntityId 
		LEFT OUTER JOIN
			LocalizedText AS TLM ON M.MonitorId = TLM.LTStringId
						AND TLM.LTStringType =1 
						AND TLM.LanguageCode='ENU'
		LEFT OUTER JOIN
			MaintenanceMode AS MM WITH (NOLOCK) ON BME.BaseManagedEntityId = MM.BaseManagedEntityId 
		LEFT OUTER JOIN
			Availability AS A WITH (NOLOCK) ON BME.BaseManagedEntityId = A.BaseManagedEntityId 
--		INNER JOIN
--			ManagedType AS MT WITH (NOLOCK) ON M.TargetManagedEntityType = MT.BaseManagedTypeId
		--INNER JOIN fn_AllDerivedManagedTypes() AS DT 
		--			ON M.TargetManagedEntityType = DT.ManagedTypeId 
--		INNER JOIN
--                TypedManagedEntity AS TME WITH (NOLOCK) 
--					ON TME.ManagedTypeId =M.TargetManagedEntityType 
--							AND TME.BaseManagedEntityId = S.BaseManagedEntityId 
--							AND TME.IsDeleted = 0 
--where MonitorName like '%computerdown%'

/*

select * from State AS S

where S.BaseManagedEntityId = 'EB940E3E-E96E-23DD-EE9D-8D3A776D64CE'
and S.MonitorId = 'A6C69968-61AA-A6B9-DB6E-83A0DA6110EA'

select * from fn_AllDerivedManagedTypes() 

select * from TypedManagedEntity 

--stateView
SELECT DISTINCT 
--State
		S.StateId
		, S.HealthState
		, S.LastModified
--TypedManagedEntity
		, TME.BaseManagedEntityId
--MonitorOperationalState
		, OS.MonitorOperationalStateId AS OperationalState
		, OS.MonitorOperationalStateName AS OperationalStateName
--Monitor
		, M.MonitorId
		, M.MonitorName
		, M.ParentMonitorId
		, M.IsDependencyMonitor
		, M.RelationshipTypeId
		, M.MemberMonitorId, M.TargetManagedEntityType
FROM      Monitor AS M 
				INNER JOIN
                fn_AllDerivedManagedTypes() AS DT 
					ON M.TargetManagedEntityType = DT.ManagedTypeId 
					INNER JOIN
                TypedManagedEntity AS TME WITH (NOLOCK) 
					ON TME.ManagedTypeId = DT.DerivedManagedTypeId AND TME.IsDeleted = 0 
				INNER JOIN
                State AS S WITH (NOLOCK) 
					ON TME.BaseManagedEntityId = S.BaseManagedEntityId AND M.MonitorId = S.MonitorId 
					LEFT OUTER JOIN
                MonitorOperationalState AS OS 
					ON OS.MonitorId = M.MonitorId AND OS.HealthState = S.HealthState
*/