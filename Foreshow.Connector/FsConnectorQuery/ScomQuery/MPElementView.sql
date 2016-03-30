SELECT   
dbo.MPElementViewInternal.MPElementId
, dbo.MPElementViewInternal.MPElementName
, dbo.MPElementViewInternal.MPElementType
, dbo.MPElementViewInternal.ManagementPackId
FROM      dbo.MPElementViewInternal 
INNER JOIN
                dbo.ManagementPack 
				ON 
				dbo.ManagementPack.ManagementPackId = dbo.MPElementViewInternal.ManagementPackId AND dbo.ManagementPack.ContentReadable = 1