USE QDBDemo
GO
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER OFF
GO
CREATE VIEW [dbo].[vwVirtualKSReconciled]
AS
SELECT      'Proper KS Name'  = Case When ParentVKSID is not null
                              Then SUBSTRING(Name, LEN(ParentVKSID)+2, LEN(Name))
                              Else Name
                              End,
      [VirtualKSID],
      [Name],
      [ParentVKSID],
      [VersID],
      [LangID],
      [Status],
      [CreateTime],
      [CreateUserID],
      [Comment],
      [IconID],
      [ModificationTime]
FROM  dbo.VirtualKS (NOLOCK)
UNION ALL
SELECT  'Proper KS Name' = CASE WHEN CHARINDEX(':', KPName) != 0
                                THEN SUBSTRING(KPName,
                                               CHARINDEX(':', KPName) + 1,
                                               LEN(KPName) - CHARINDEX(':', KPName))
                                ELSE KPName
                           END,
        [VirtualKSID] = -1,                           
        [Name] = KPName,                                    
        [ParentVKSID] = -1,                           
        [VersID] = 2,                                       
        [LangID] = 1,                                       
        [Status] = 0,                                       
        [CreateTime] = ModificationTime,        
        [CreateUserID] = SUSER_SID(),                 
        [Comment] = '',                                     
        [IconID] = 0,                                       
        [ModificationTime] = ModificationTime   
FROM    dbo.ArchiveDataHeader WITH ( NOLOCK )
WHERE   KPName NOT IN ( SELECT  Name
                        FROM    dbo.VirtualKS WITH ( NOLOCK ) )
GO
