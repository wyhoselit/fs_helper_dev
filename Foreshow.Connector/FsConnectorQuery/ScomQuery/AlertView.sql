DECLARE @result TABLE 
( [Server] nvarchar(max)
,[Path] nvarchar(max)
,[Displayname] nvarchar(max)
,[AlertStringName] nvarchar(max)
, [Severity] float
, [ModificationTime] datetime
, [RepeatCount] int
,[MonitoringObjectFullName] varchar(max)
) 

insert into @result (Server,Path,Displayname,AlertStringName,Severity,ModificationTime,RepeatCount,MonitoringObjectFullName)
SELECT  (select top 1 Name from ManagedEntityGenericView where id = TopLevelHostEntityID group by id,Name )
,isnull([MonitoringObjectPath],[MonitoringObjectDisplayName]) 
,case when MonitoringObjectDisplayName != MonitoringObjectPath Then REPLACE( Replace(MonitoringObjectDisplayName,'Microsoft.SystemCenter.',''), '.' + SUBSTRING( Replace(MonitoringObjectDisplayName,'Microsoft.SystemCenter.','') , CHARINDEX('.',  Replace(MonitoringObjectDisplayName,'Microsoft.SystemCenter.','') ) + 1, LEN( Replace(MonitoringObjectDisplayName,'Microsoft.SystemCenter.','') )), '')   END as DisplayName
      , isnull( CASE WHEN [AlertStringId] IS NULL THEN Description  ELSE [Name] END,[MonitoringObjectFullName])  as AlertStringName
      ,  [Severity]
      , right(convert(varchar,Dateadd(hour,8, [TimeRaised]) ,120),17) as [TimeRaised]
      ,[RepeatCount]
	  ,MonitoringObjectFullName
  FROM (SELECT * FROM [fn_AlertView] ('CHT','ENU') ) as [AlertView]

	where [AlertView].ResolutionState!=255 and not [AlertView].ResolutionState is null
order by Severity DESC, timeRaised DESC

Select REPLACE( Server , '.' + SUBSTRING( Server , CHARINDEX('.',  Server ) + 1, LEN( Server )), '')  + (case when DisplayName is null Then  '' Else '@'+DisplayName End)+'@' + LEFT(AlertStringName,50) as Legend,Server,Path,Severity,max(ModificationTime) as ModificationTime,count(*) as RepeatCount, MonitoringObjectFullName
,Total=(select count(*) from @result r2 where r2.severity = r.severity)
 from @result r
where 1=1
 --$filter
 group by Server,Path,Displayname,AlertStringName,Severity,MonitoringObjectFullName
order by Severity DESC, ModificationTime DESC




