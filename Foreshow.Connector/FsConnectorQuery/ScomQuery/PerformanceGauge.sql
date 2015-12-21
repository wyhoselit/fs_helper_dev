
declare  @result table ( 
[Legend]  nvarchar(max),
[Server] varchar(max),
[LastVal]  float,
[ModificationTime]  datetime
)
declare  @performance table ( 
[ObjectName]  varchar(max),
[Countername]  varchar(max),
[InstanceName]  varchar(max),
[Server] varchar(max),
[LastVal]  float,
[ModificationTime]  datetime,
[Path]  nvarchar(max),
[DisplayName]  nvarchar(max),
[RuleDisplayName]  nvarchar(max)
)

insert into @performance ( ObjectName,CounterName,InstanceName, LastVal,ModificationTime,server, Path, DisplayName,RuleDisplayName)
(
SELECT     dbo.PerformanceCounterView.ObjectName, dbo.PerformanceCounterView.CounterName, dbo.PerformanceCounterView.InstanceName,
                          (SELECT     TOP (1) SampleValue
                            FROM          dbo.PerformanceDataInsertView
                            WHERE      (PerformanceSourceInternalId = dbo.PerformanceCounterView.PerformanceSourceInternalId)
                            ORDER BY TimeAdded DESC) AS LastSampledValue,
                          (SELECT     TOP (1)  Dateadd(hour,8,TimeAdded) 
                            FROM          dbo.PerformanceDataInsertView AS PerformanceDataInsertView_1
                            WHERE      (PerformanceSourceInternalId = dbo.PerformanceCounterView.PerformanceSourceInternalId)
                            ORDER BY TimeAdded DESC) AS TimeAdded
							,[Server] = REPLACE( isnull(megv.Path,megv.Displayname) , '.' + SUBSTRING( isnull(megv.Path,megv.Displayname) , CHARINDEX('.',  isnull(megv.Path,megv.Displayname) ) + 1, LEN( isnull(megv.Path,megv.Displayname) )), '')

                           ,isnull(megv.Path,megv.Displayname) AS Path
                          ,REPLACE( megv.Displayname , '.' + SUBSTRING( megv.Displayname , CHARINDEX('.',  megv.Displayname ) + 1, LEN( megv.Displayname )), '')  
                      ,dbo.RuleView.DisplayName AS RuleDisplayName
FROM         dbo.PerformanceCounterView INNER JOIN
                      dbo.RuleView ON dbo.RuleView.Id = dbo.PerformanceCounterView.RuleId
             inner join 
                   dbo.ManagedEntityGenericView  megv ON megv.id = dbo.PerformanceCounterView.ManagedEntityId
where 1=1
 --$filter 
)
declare @avgVal as Float
declare @maxVal as Float
declare @minVal as Float

select @avgVal = avg(LastVal), @maxVal = max(LastVal), @minVal = min(LastVal) from @performance

SELECT  
--$limit
  Path,max(Server) as Server , max(Displayname) + '@' + ObjectName + ':' + CounterName + ':' + InstanceName AS Legend, avg([LastVal]) as LastVal , @avgVal as avgVal,@minVal as minVal,@maxVal as maxVal,  max([ModificationTime]) as ModificationTime
FROM    (select * From @performance ) as Performance
where LastVal is not null
group by Path,ObjectName,CounterName,InstanceName
order  by LastVal 
--$order
DESC
 , modificationTime Desc