	SELECT 
	   [Legend]
      ,[MachineName]
      ,[LastVal]
	  ,CAST(DATEADD(s, ModificationTime + 28800, '1970-01-01 00:00:00') AS smalldatetime)as ModificationTime
  FROM [DataHeader]
	where status=0  
	and (
		LastVal is not null 
		and LastVal >= 0
		) 

	--$filter
	/*and
	(
	[Legend] like 'Ping%'
	or [Legend] like 'Ping Device%'
	)
	*/
	order by lastval 
	--$order
	,modificationTime desc