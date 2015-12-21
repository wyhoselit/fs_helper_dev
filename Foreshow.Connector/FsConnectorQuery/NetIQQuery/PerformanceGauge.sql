	declare  @result table ( 
[Legend]  varchar(128),
[MachineName] varchar(128),
[LastVal]  float,
[ModificationTime]  datetime
)

insert into @result ([Legend],[MachineName], [LastVal], [ModificationTime])

	(SELECT [Legend]
      ,[MachineName]
      ,[LastVal]
	  ,CAST(DATEADD(s, ModificationTime + 28800, '1970-01-01 00:00:00') AS smalldatetime)as ModificationTime
  FROM [DataHeader]
	where status=0 and lastVal >= 0
	--$filter
)

select --$limit
	*, (select avg(LastVal) from @result)as avgVal, (select max(Lastval)from @result) as maxVal, (select min(Lastval)from @result) as minVal 
	from @result 
 order  by lastval --$order
 , modificationTime Desc