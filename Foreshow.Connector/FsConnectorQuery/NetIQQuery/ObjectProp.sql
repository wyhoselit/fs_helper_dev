USE QDBDemo
GO
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER OFF
GO
CREATE VIEW dbo.ObjectProp 
AS
SELECT C.PropEntityID AS 'ObjID' , CONVERT(VARCHAR(40),A.PropName) AS Name,'Integer' AS Format ,
		NULL AS 'ValueStr', C.PropValue AS 'ValueInt' , NULL AS 'ValueFloat',
		NULL As 'ValueDatetime' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 2
			WHEN 1 THEN 1
			ELSE 1
		END AS 'Status' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 0
			WHEN 1 THEN NULL
			ELSE NULL
		END AS 'ViewID' ,dbo.MetaD_fnGetMachineIDFromObjID(C.PropEntityID) AS 'MachineObjID'
FROM MProperty AS A 
	INNER JOIN MPropertyEntityType AS B
		ON	A.PropEntityType = B.PropEntityType
			AND UPPER(B.PropEntityName) = N'COMPUTER'
	INNER JOIN MPropertyValueInt AS C
		ON A.PropID = C.PropID
WHERE
	C.Status & dbo.MetaD_fnGetMPropertyValueStatusFromName(N'PROPVALUE_STATUS_DELETED') = 0 AND
	(A.Status & dbo.MetaD_fnGetMPropertyStatusFromName(N'PROP_STATUS_HIDDEN') = 0)
UNION ALL
SELECT C.PropEntityID AS 'ObjID' , CONVERT(VARCHAR(40),A.PropName) AS Name,'String' AS Format ,
		CONVERT(VARCHAR(3000),C.PropValue) AS 'ValueStr', NULL AS 'ValueInt' , NULL AS 'ValueFloat',
		NULL As 'ValueDatetime' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 2
			WHEN 1 THEN 1
			ELSE 1
		END AS 'Status' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 0
			WHEN 1 THEN NULL
			ELSE NULL
		END AS 'ViewID' ,dbo.MetaD_fnGetMachineIDFromObjID(C.PropEntityID) AS 'MachineObjID'
FROM MProperty AS A 
	INNER JOIN MPropertyEntityType AS B
		ON	A.PropEntityType = B.PropEntityType
			AND UPPER(B.PropEntityName) = N'COMPUTER'
	INNER JOIN MPropertyValueString AS C
		ON A.PropID = C.PropID
WHERE
	C.Status & dbo.MetaD_fnGetMPropertyValueStatusFromName(N'PROPVALUE_STATUS_DELETED') = 0 AND
	(A.Status & dbo.MetaD_fnGetMPropertyStatusFromName(N'PROP_STATUS_HIDDEN') = 0)
UNION ALL
SELECT C.PropEntityID AS 'ObjID' , CONVERT(VARCHAR(40),A.PropName) AS Name,'Float' AS Format ,
		NULL AS 'ValueStr', NULL AS 'ValueInt' , C.PropValue AS 'ValueFloat',
		NULL As 'ValueDatetime' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 2
			WHEN 1 THEN 1
			ELSE 1
		END AS 'Status' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 0
			WHEN 1 THEN NULL
			ELSE NULL
		END AS 'ViewID' ,dbo.MetaD_fnGetMachineIDFromObjID(C.PropEntityID) AS 'MachineObjID'
FROM MProperty AS A 
	INNER JOIN MPropertyEntityType AS B
		ON	A.PropEntityType = B.PropEntityType
			AND UPPER(B.PropEntityName) = N'COMPUTER'
	INNER JOIN MPropertyValueFloat AS C
		ON A.PropID = C.PropID
WHERE
	C.Status & dbo.MetaD_fnGetMPropertyValueStatusFromName(N'PROPVALUE_STATUS_DELETED') = 0 AND
	(A.Status & dbo.MetaD_fnGetMPropertyStatusFromName(N'PROP_STATUS_HIDDEN') = 0)
UNION ALL
SELECT C.PropEntityID AS 'ObjID' , CONVERT(VARCHAR(40),A.PropName) AS Name,'Datetime' AS Format ,
		NULL AS 'ValueStr', NULL AS 'ValueInt' , NULL AS 'ValueFloat',
		DATEDIFF(second,CONVERT(Datetime,'1/1/1970'),C.PropValue) As 'ValueDatetime' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 2
			WHEN 1 THEN 1
			ELSE 1
		END AS 'Status' , 
		CASE dbo.MetaD_fnIsSystemMProperty(A.Status) 
			WHEN 0 THEN 0
			WHEN 1 THEN NULL
			ELSE NULL
		END AS 'ViewID' ,dbo.MetaD_fnGetMachineIDFromObjID(C.PropEntityID) AS 'MachineObjID'
FROM MProperty AS A 
	INNER JOIN MPropertyEntityType AS B
		ON	A.PropEntityType = B.PropEntityType
			AND UPPER(B.PropEntityName) = N'COMPUTER'
	INNER JOIN MPropertyValueDatetime AS C
		ON A.PropID = C.PropID
WHERE
	C.Status & dbo.MetaD_fnGetMPropertyValueStatusFromName(N'PROPVALUE_STATUS_DELETED') = 0 AND
	(A.Status & dbo.MetaD_fnGetMPropertyStatusFromName(N'PROP_STATUS_HIDDEN') = 0)
GO
