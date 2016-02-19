USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vDataHeader]
as
SELECT 	A.DataID, A.JobID, A.KPName RawKSName, 
	dbo.fnGetModKSNames(A.KPName) ModKSName, dbo.fnGetRawLegend(A.Legend) ModLegend, 
	dbo.fnGetModKSNames(A.KPName) + ' <' + dbo.fnGetRawLegend(A.Legend) + '>' KSLegend,
	dbo.fnGetUnitsFromLegend(A.Legend) Units, 
	A.MachineName, dbo.fnGetObjNameFromID(dbo.fnGetServerIDFromJobID(A.JobID)) ServerName, dbo.fnGetObjNameFromID(A.ObjID) ObjectName,
	MCMachineObjID MachineObjID, dbo.fnGetServerIDFromJobID(A.JobID) ServerObjID, ObjID,
	A.ModificationTime
from dbo.DataHeader A
GO
