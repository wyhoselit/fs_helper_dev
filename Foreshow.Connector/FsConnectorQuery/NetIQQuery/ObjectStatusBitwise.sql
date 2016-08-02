SELECT TOP 1000
      [Status], [Status] & 0x08000000, [status] & 0x40
  FROM [dbo].[Object]
  group by Status
  /****** Script for SelectTopNRows command from SSMS  ******/
SELECT TOP 1000 [MntHID]
      ,[MCMachineObjID]
      ,[UserID]
      ,[MCMachineName]
      ,[Operation]
      ,[LogTime]
      ,[MntType]
      ,[MntLevel]
  FROM [dbo].[MachineMntHistory] order by LogTime


  select * from Object where ObjID =2433
