USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vData2]
as
	SELECT DataID, Value, 
		dbo.fnSQLDateTime(BiasedTime) AgentTime,
		CASE DATEPART(weekday, dbo.fnSQLDateTime(BiasedTime)) 
			WHEN 1 THEN 'Sunday'
			WHEN 2 THEN 'Monday'
			WHEN 3 THEN 'Tuesday'
			WHEN 4 THEN 'Wednesday'
			WHEN 5 THEN 'Thursday'
			WHEN 6 THEN 'Friday'
			WHEN 7 THEN 'Saturday'
		END as DayOfWeek,
		DATEPART(hour, dbo.fnSQLDateTime(BiasedTime)) Hour,
		DATEPART(week, dbo.fnSQLDateTime(BiasedTime)) Week,
		DATEPART(dayofyear, dbo.fnSQLDateTime(BiasedTime)) DayOfYear,
		DATEPART(year, dbo.fnSQLDateTime(BiasedTime)) Year
		FROM dbo.ArchiveData (NOLOCK)
GO
