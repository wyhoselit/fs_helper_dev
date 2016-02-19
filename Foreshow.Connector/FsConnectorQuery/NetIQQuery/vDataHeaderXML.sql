USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vDataHeaderXML]
as
SELECT 	A.DataID, A.JobID, A.KPName RawKSName, 
	dbo.fnGetModKSNames(A.KPName) ModKSName, dbo.fnGetRawLegend(A.Legend) ModLegend, 
	dbo.fnGetModKSNames(A.KPName) + ' <' + dbo.fnGetRawLegend(A.Legend) + '>' KSLegend,
	dbo.fnGetUnitsFromLegend(A.Legend) Units, 
	A.MachineName, dbo.fnGetObjNameFromID(dbo.fnGetServerIDFromJobID(A.JobID)) ServerName, dbo.fnGetObjNameFromID(A.ObjID) ObjectName,
	MCMachineObjID MachineObjID, dbo.fnGetServerIDFromJobID(A.JobID) ServerObjID, ObjID, B.TextField as DynamicLegendXML, C.SchemaXML,
	A.ModificationTime
FROM dbo.DataHeader A LEFT JOIN dbo.TextPt B
	ON A.DynamicLegendXMLPt = B.TextPointerID
	LEFT JOIN dbo.fnGetSchemaSample() C
	ON A.DataID = C.DataID
GO
