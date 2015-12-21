 select * FROM Relationship 
inner join 
dbo.ManagedEntityGenericView vME2 on vME2.Id= TargetEntityId
where sourceentityid in (
										Select id
										From ManagedEntityGenericView
										
)
and FullName like 'Microsoft.Windows.Computer%'
