--Alerts Section:


SELECT  A.[AlertId] AS Id, 
           A.[BaseManagedEntityId] AS MonitoringObjectId, 
           BME.[BaseManagedTypeId] AS ClassId,
           BME.[DisplayName] AS MonitoringObjectDisplayName,
           BME.Name as MonitoringObjectName,
           BME.Path as MonitoringObjectPath,
           BME.FullName as MonitoringObjectFullName,
           A.[IsMonitorAlert],
           A.[ProblemId],     
           A.[RuleId] AS RuleId,           
           A.[ResolutionState],           
           A.[Priority],
           A.[Severity],
           A.[Category],           
           A.[Owner],           
           A.[ResolvedBy],
           A.[TimeRaised],
           A.[TimeAdded],
           A.[LastModified],
           A.[LastModifiedBy],         
           A.[TimeResolved],         
           A.[TimeResolutionStateLastModified],
           A.[CustomField1],
           A.[CustomField2],
           A.[CustomField3],
           A.[CustomField4],
           A.[CustomField5],
           A.[CustomField6],
           A.[CustomField7],
           A.[CustomField8],
           A.[CustomField9],
           A.[CustomField10],
           A.[TicketId],
           A.[Context],
           A.[ConnectorId],
           A.[LastModifiedByNonConnector],
           (CASE WHEN MM.[IsInMaintenanceMode] IS NULL THEN cast(0 as bit)
                ELSE MM.[IsInMaintenanceMode]
           END) AS [MonitoringObjectInMaintenanceMode],
           (CASE WHEN MM.[LastModified] IS NULL THEN cast(0 as datetime)
                ELSE MM.[LastModified]
           END) AS [MaintenanceModeLastModified],
           S.[HealthState] AS [MonitoringObjectHealthState],
           (CASE WHEN S.[LastModified] IS NULL THEN cast(0 as datetime)
                ELSE S.[LastModified]
           END) AS [StateLastModified],
           CASE WHEN A.ConnectorId IS NULL THEN 0
                WHEN (A.LastModifiedByNonConnector > C.CurrentBookmark) THEN 1
                ELSE 2
           END AS ConnectorStatus,
           BME.TopLevelHostEntityId,
           A.[RepeatCount],
           A.[AlertStringId],
           CASE WHEN A.[AlertStringId] IS NULL THEN A.[AlertName] 
                ELSE 
                    CASE COALESCE(DS1.LanguageCode, DS2.LanguageCode) 
                        WHEN DS1.LanguageCode THEN DS1.DisplayName 
                        ELSE DS2.DisplayName 
                      END 
             END AS [Name],
           CASE WHEN A.[AlertStringId] IS NULL THEN NULL 
                ELSE COALESCE(DS1.LanguageCode, DS2.LanguageCode) 
             END AS LanguageCode,
           CASE WHEN A.[AlertStringId] IS NULL THEN A.[AlertDescription] 
                ELSE 
                    CASE COALESCE(DS1.LanguageCode, DS2.LanguageCode) 
                        WHEN DS1.LanguageCode THEN DS1.Description 
                        ELSE DS2.Description 
                      END 
             END AS Description,
           A.[AlertParams],
           A.[SiteName],
           A.[TfsWorkItemId],
           A.[TfsWorkItemOwner]
        FROM dbo.Alert AS A WITH (NOLOCK)
        JOIN dbo.BaseManagedEntity AS BME WITH (NOLOCK)
            ON BME.BaseManagedEntityId = A.BaseManagedEntityId
            AND BME.IsDeleted = 0   
        LEFT OUTER JOIN dbo.[State] S WITH (NOLOCK)
            ON A.[BaseManagedEntityId] = S.[BaseManagedEntityId] 
            AND S.[MonitorId] = dbo.fn_ManagedTypeId_SystemHealthEntityState()
        LEFT OUTER JOIN DisplayStringView DS1 
            ON DS1.LTStringId = A.[AlertStringId] 
            AND DS1.LanguageCode = 'CHT'
        LEFT OUTER JOIN DisplayStringView DS2 
            ON DS2.LTStringId = A.[AlertStringId] 
            AND DS2.LanguageCode = 'ENU'
        LEFT OUTER JOIN dbo.MaintenanceMode AS MM
            ON A.BaseManagedEntityId = MM.BaseManagedEntityId
        LEFT OUTER JOIN dbo.Connector AS C WITH (NOLOCK)
            ON A.ConnectorId = C.ConnectorId
        WHERE A.[TimeRaised] IS NOT NULL


--Number of console Alerts per Day:

SELECT CONVERT(VARCHAR(20), TimeAdded, 102) AS DayAdded, COUNT(*) AS NumAlertsPerDay 
FROM Alert WITH (NOLOCK) 
WHERE TimeRaised is not NULL 
GROUP BY CONVERT(VARCHAR(20), TimeAdded, 102) 
ORDER BY DayAdded DESC

--Top 20 Alerts in an Operational Database, by Alert Count

SELECT TOP 20 SUM(1) AS AlertCount, AlertStringName, AlertStringDescription, MonitoringRuleId, Name 
FROM Alertview WITH (NOLOCK) 
WHERE TimeRaised is not NULL 
GROUP BY AlertStringName, AlertStringDescription, MonitoringRuleId, Name 
ORDER BY AlertCount DESC

--Top 20 Alerts in an Operational Database, by Repeat Count

SELECT TOP 20 SUM(RepeatCount+1) AS RepeatCount, AlertStringName, AlertStringDescription, MonitoringRuleId, Name 
FROM Alertview WITH (NOLOCK) 
WHERE Timeraised is not NULL 
GROUP BY AlertStringName, AlertStringDescription, MonitoringRuleId, Name 
ORDER BY RepeatCount DESC

--Number of console Alerts per Day by Resolution State:

SELECT 
CASE WHEN(GROUPING(CONVERT(VARCHAR(20), TimeAdded, 102)) = 1) THEN 'All Days' ELSE CONVERT(VARCHAR(20), TimeAdded, 102) END AS [Date], 
CASE WHEN(GROUPING(ResolutionState) = 1) THEN 'All Resolution States' ELSE CAST(ResolutionState AS VARCHAR(5)) END AS [ResolutionState], 
COUNT(*) AS NumAlerts 
FROM Alert WITH (NOLOCK) 
WHERE TimeRaised is not NULL 
GROUP BY CONVERT(VARCHAR(20), TimeAdded, 102), ResolutionState WITH ROLLUP 
ORDER BY DATE DESC

 
  SELECT Severity FROM [fn_AlertView] ('CHT','ENU')  Group by Severity


--(Note:  There will be more alerts in the "Alert" table in the form of rows, than exist in the console.  This is because there are non-console alerts where TimeRaised is NULL - these have to do with driving state change records, and are not included in the above queries by design)

 SELECT * FROM [fn_AlertView] ('CHT','ENU')  as [AlertView]

	where [AlertView].ResolutionState<254 and not [AlertView].ResolutionState is null