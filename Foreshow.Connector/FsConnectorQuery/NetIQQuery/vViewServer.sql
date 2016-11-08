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



	SELECT 
    [Extent1].[ViewID] AS [ViewID], 
    [Extent1].[ServerObjID] AS [ServerObjID], 
    [Extent1].[ObjectName] AS [ObjectName], 
    [Extent1].[TypeID] AS [TypeID], 
    [Extent1].[MachineObjID] AS [MachineObjID], 
    [Extent1].[ParentObjID] AS [ParentObjID], 
    [Extent1].[MachineName] AS [MachineName], 
    [Extent1].[ParentObjectName] AS [ParentObjectName], 
    [Extent2].[ViewID] AS [ViewID1], 
    [Extent2].[Name] AS [Name], 
    [Extent2].[CreateUserID] AS [CreateUserID], 
    [Extent2].[CreateTime] AS [CreateTime], 
    [Extent2].[MapID] AS [MapID], 
    [Extent2].[RootObjID] AS [RootObjID], 
    [Extent2].[ModificationTime] AS [ModificationTime], 
    [Extent2].[ViewType] AS [ViewType], 
    [Extent2].[Status] AS [Status]
    FROM  [dbo].[vViewServer] AS [Extent1]
    INNER JOIN [dbo].[Views] AS [Extent2] ON [Extent1].[ViewID] = [Extent2].[ViewID]
