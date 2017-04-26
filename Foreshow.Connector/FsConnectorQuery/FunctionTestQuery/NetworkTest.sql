
declare @Network table
(
Id nvarchar(500)
, URL nvarchar(500)
, InboundAvailability int
, InboundKB float
, OutboundAvailability int
, OutboundKb float
, updateTime datetime
);

insert into @Network
select N'User_Coreswitch', 'http://rum/directevent', 100,518.75,100,31.12, GETDATE()
UNION
select N'internet_Coreswitch', 'http://nagios/directevent',100,518.75,100,1040.28, GETDATE()
UNION
select N'Coreswitch_DIC', 'http://rum/directevent',100,104028.5,100,10402.83, GETDATE()


select * from @Network
where Id='coreswitch_DIC'