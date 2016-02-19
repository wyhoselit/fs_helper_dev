USE QDBDemo
GO
SET ANSI_NULLS, QUOTED_IDENTIFIER ON
GO
CREATE view [dbo].[vtimezone]
as
	SELECT A.id, A.objid, A.time, A.bias, A.activebias, A.mt
		FROM timezone A, (select objid, max(mt) mt from timezone group by objid) B
		WHERE A.objid = B.objid
		AND A.mt = B.mt
GO
