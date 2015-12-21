declare  @result table ( 
[Legend]  nvarchar(max),
[Server] nvarchar(max),
[LastVal]  float,
[ModificationTime]  datetime
)
declare  @performance table ( 
[ObjectName]  nvarchar(max),
[Countername]  nvarchar(max),
[InstanceName]  nvarchar(max),
[Server] nvarchar(max),
[LastVal]  float,
[ModificationTime]  datetime,
[Path]  nvarchar(max),
[DisplayName]  nvarchar(max),
[RuleDisplayName]  nvarchar(max)
)

insert into @performance ( ObjectName,CounterName,InstanceName, LastVal,ModificationTime, Path, DisplayName,RuleDisplayName)

(

SELECT     dbo.PerformanceCounterView.ObjectName, dbo.PerformanceCounterView.CounterName, dbo.PerformanceCounterView.InstanceName,
                          (SELECT     TOP (1) SampleValue
                            FROM          dbo.PerformanceDataInsertView
                            WHERE      (PerformanceSourceInternalId = dbo.PerformanceCounterView.PerformanceSourceInternalId)
                            ORDER BY TimeAdded DESC) AS LastSampledValue,
                          (SELECT     TOP (1)  Dateadd(hour,8,TimeAdded) 
                            FROM          dbo.PerformanceDataInsertView AS PerformanceDataInsertView_1
                            WHERE      (PerformanceSourceInternalId = dbo.PerformanceCounterView.PerformanceSourceInternalId)
                            ORDER BY TimeAdded DESC) AS TimeAdded,
                           isnull(megv.Path,megv.Displayname) AS Path,
                          megv.Displayname 
                      ,dbo.RuleView.DisplayName AS RuleDisplayName
FROM         dbo.PerformanceCounterView INNER JOIN
                      dbo.RuleView ON dbo.RuleView.Id = dbo.PerformanceCounterView.RuleId
             inner join 
                   dbo.ManagedEntityGenericView  megv ON megv.id = dbo.PerformanceCounterView.ManagedEntityId
)

select * From @performance 