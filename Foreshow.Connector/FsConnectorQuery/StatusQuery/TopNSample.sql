

IF NOT EXISTS (SELECT * FROM sysobjects WHERE type = 'V' AND name = 'GetNewID')
	BEGIN
		EXECUTE ('CREATE VIEW dbo.[GetNewID] AS SELECT NewId() AS [NewID]')
	END
GO

ALTER VIEW dbo.[GetNewID]
AS
SELECT NewId() AS [NewID]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Slowhand
-- Create date: 2016/8/29
-- SELECT * FROM [dbo].[TOPNSample](100,'Test.')
-- Description:	return random top table
-- =============================================
IF OBJECT_ID ( N'dbo.TOPNSample', N'TF' ) IS NOT NULL 
    DROP Function dbo.TOPNSample;
GO


CREATE FUNCTION [TOPNSample]
(	
	-- Add the parameters for the function here
	@samplenumber int =100, 
	@title nvarchar(10) = 'Server-'
)
RETURNS  @rtnTable TABLE 
(
	[ROWID] int,
	[Server] nvarchar(100),
	[SubTitle] nvarchar(max),
	[PercentValue] decimal,
	[LargeValue] decimal,
	[BinaryValue] tinyint,
	[DateTime] datetime
)
AS
BEGIN
	if @samplenumber < 1 
		set @samplenumber = 1
	
	Declare @TOPN TABLE
	(
	[Server] nvarchar(100),
	[SubTitle] nvarchar(max),
	[PercentValue] decimal,
	[LargeValue] decimal,
	[BinaryValue] tinyint
	)

	declare @i int;
		set @i = 0
		while @i < @samplenumber
		begin
		  set @i = @i + 1
		 insert into @TOPN
	 		SELECT
		@title+SUBSTRING(CONVERT(varchar(40), (select newid from GetNewID) ),0,LEN(@samplenumber)+3) ,
		(select newid from GetNewID),
		ABS(CAST(CAST((select newid from GetNewID) AS VARBINARY) AS int)) % 100,
		ABS(CAST(CAST((select newid from GetNewID) AS VARBINARY) AS int)) %100000000,
		case ( CAST(CAST((select newid from GetNewID) AS VARBINARY) AS int) % 2) when 0  then 0 else 1 end
		end
	insert into @rtnTable
		select ROW=ROW_NUMBER() over(ORDER BY server) , * ,GETDATE() from @TOPN
	RETURN 
END

GO