/****** Script for SelectTopNRows command from SSMS  ******/
SELECT TOP 1000 [NodeId]
      ,[BrowseName]
      ,[DisplayName]
      ,[Description]
      ,[AttributeBehaviour]
      ,[ReferenceBehaviour]
      ,[DataType]
      ,[CreateTime]
      ,[CurrentUser]
  FROM [FSDashboard].[dbo].[AttributeTable_1_Current]
  where BrowseName like 'top%'