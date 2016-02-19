USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vViewServer]
as
	SELECT DISTINCT A.ViewID, A.ObjID ServerObjID, C.RootMachineObjID MachineObjID, A.ParentObjID, C.Name ObjectName, C.TypeID TypeID,
			dbo.fnGetNameFromObjID (C.RootMachineObjID) MachineName, dbo.fnGetNameFromObjID(A.ParentObjID) ParentObjectName
		FROM dbo.ViewHierarchy A, dbo.ViewServerObject B, dbo.Object C
		WHERE A.ObjID = B.SrvObjID
		AND B.SrvObjID = C.ObjID
		AND A.Status & 0x08000000 = 0
		AND B.Status & 0x08000000 = 0
		AND C.Status & 0x08000000 = 0
GO
