USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vData]
as
	SELECT DataID, Value, BiasedTime, Time, CASE WHEN Detaillong IS NULL THEN Detailshort ELSE Detaillong END as Detail,
		dbo.fnSQLDateTime(BiasedTime) AgentTime,
		dbo.fnSQLDateHour(BiasedTime) AgentHour,
		dbo.fnSQLDateDate(BiasedTime) AgentDate,
		dbo.fnSQLDateMonth(BiasedTime) AgentMonth,
		dbo.fnSQLDateYear(BiasedTime) AgentYear
		FROM dbo.ArchiveData (NOLOCK)
GO
