USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vEvent]
as
SELECT A.EventID, A.ParentEventID, A.JobID, 
	dbo.fnGetModKSNames(A.KPName) as ModKSName,
	CASE A.Status&0x800000FF WHEN 0 THEN 'Open' WHEN 1 THEN 'Acknowledged' ELSE 'Closed' END Status,
	dbo.fnGetSeverity (A.Severity) as Severity,
	CASE dbo.fnGetSeverity (A.Severity) 
		WHEN 'Severe' THEN 1
		WHEN 'Warning' THEN 2
		WHEN 'Informational' THEN 3
		ELSE 4
		END as SeverityOrder,
	A.MachineName, 
	dbo.fnGetObjNameFromID(A.RootSrvObjID) as ServerName,
	dbo.fnGetObjNameFromID(A.ObjID) as ObjectName, 
	dbo.fnSQLDateTime(A.LastOccurTime - ISNULL(C.activebias, 0) ) as LastOccurrenceTime, 
	dbo.fnSQLDateTime(B.FirstOccurTime - ISNULL(C.activebias, 0) ) as FirstOccurrenceTime, 
	dbo.fnSQLDateTime(A.LastOccurTime) as LastUTCTime, 
	dbo.fnSQLDateTime(B.FirstOccurTime) as FirstUTCTime, 
	A.LastOccurTime - ISNULL(C.activebias, 0) AS LastOccurrenceSec,
	B.FirstOccurTime - ISNULL(C.activebias, 0) AS FirstOccurrenceSec,
	A.EventMsg as ShortEventMessage,
	CASE WHEN B.AgentMsglong IS NULL THEN B.AgentMsgshort ELSE B.AgentMsglong END as LongEventMessage,
	Comment,
	dbo.fnSQLDateTime (B.AckTime) as AcknowledgeTime,
	dbo.fnLookupUserNameFromSID (B.AckUserID) as UserAcknowledged,
	A.KPName as RawKSName, 
	A.MachineObjID, 
	A.Status RawStatus, 
	A.ObjID, 
	A.Severity as RawSeverity,  
	A.ChildComment,
	A.Occurrence, A.RootSrvObjID, A.IconID, A.ModificationTime, A.QDW_Flag,
	A.LastOccurTime, 
	B.DropKPObjID, B.FirstOccurTime, TypeObjName, 
	B.AckTime, 
	B.AckUserID 
FROM dbo.Event A 
	JOIN dbo.EventDetail B
		ON A.EventID = B.EventID
	LEFT JOIN dbo.vtimezone C
		ON A.MachineObjID = C.objid
WHERE A.Status&0x80000000 = 0
AND A.ParentEventID IS NOT NULL
GO
