select 
MT.ManagedTypeId
,MT.TypeName 
,LT.LTValue
From 
	ManagedType AS MT
	LEFT OUTER JOIN
	LocalizedText AS LT On LT.LTStringId = MT.ManagedTypeId
			AND LT.LTStringType =1 
			AND LT.LanguageCode='ENU'
where 
MT.ManagedTypeId = '5AD70BE0-9790-6AD5-8705-FAED29B2115D'


select * from LocalizedText
	WHERE LTStringId = '74CD5E11-1687-A098-A660-4967F57BB63F'


/*


SELECT   
dbo.ManagedType.ManagedTypeId AS Id
, dbo.ManagedType.TypeName AS Name
, dbo.ManagedType.BaseManagedTypeId AS BaseMonitoringClassId
, dbo.ManagedType.ManagementPackId
, dbo.ManagedType.IsHosted AS Hosted
, dbo.ManagedType.IsAbstract AS Abstract
, dbo.ManagedType.Accessibility
, dbo.ManagedType.IsSingleton AS Singleton
, dbo.ManagedType.IsSealed AS Sealed
, dbo.ManagedType.ManagedTypeTableName
, dbo.ManagedType.ManagedTypeViewName
, dbo.ManagedType.ParentFolderId
, dbo.ManagedType.TimeAdded
, dbo.ManagedType.LastModified
, dbo.ManagedType.ModifiedBy
, LT1.LTValue AS DisplayName
, LT1.LanguageCode, 
                LT2.LTValue AS Description
FROM      dbo.ManagedType LEFT OUTER JOIN
                dbo.LocalizedText AS LT1 ON LT1.LTStringId = dbo.ManagedType.ManagedTypeId AND LT1.LTStringType = 1 LEFT OUTER JOIN
                dbo.LocalizedText AS LT2 ON LT2.LTStringId = dbo.ManagedType.ManagedTypeId AND LT2.LanguageCode = LT1.LanguageCode AND LT2.LTStringType = 2 INNER JOIN
                dbo.ManagementPack ON dbo.ManagementPack.ManagementPackId = dbo.ManagedType.ManagementPackId AND dbo.ManagementPack.ContentReadable = 1

				*/