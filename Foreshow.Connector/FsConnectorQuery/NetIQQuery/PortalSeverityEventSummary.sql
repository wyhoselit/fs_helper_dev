USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[PortalSeverityEventSummary]
--WITH ENCRYPTION
AS 
	SELECT VSO.SrvObjID AS RootSrvObjID, Severity AS SeverityLevel, Count(Severity) AS SeverityCount
	  FROM dbo.Event E RIGHT JOIN dbo.ViewServerObject VSO
	  ON VSO.SrvObjID = E.RootSrvObjID AND E.ParentEventID IS NOT NULL 
	   WHERE VSO.Status & 0x08000000 = 0 
	   AND VSO.ViewID = 0
	   AND VSO.MachObjID IS NOT NULL AND E.Status&0xFF=0
	   GROUP BY  VSO.SrvObjID, Severity
GO
