--Rules section:

--To find a common rule name given a Rule ID name:

SELECT *  FROM [fn_RuleView] ('CHT','ENU') 


SELECT DisplayName from RuleView 
where name = 'Microsoft.SystemCenter.GenericNTPerfMapperModule.FailedExecution.Alert' 
-- change the 'name' value above to the Rule ID shown in an alert

--Rules per MP:

SELECT mp.MPName, COUNT(*) As RulesPerMP 
FROM Rules r 
INNER JOIN ManagementPack mp ON mp.ManagementPackID = r.ManagementPackID 
GROUP BY mp.MPName 
ORDER BY RulesPerMP DESC

--Rules per MP by category:

SELECT mp.MPName, r.RuleCategory, COUNT(*) As RulesPerMPPerCategory 
FROM Rules r 
INNER JOIN ManagementPack mp ON mp.ManagementPackID = r.ManagementPackID 
GROUP BY mp.MPName, r.RuleCategory 
ORDER BY RulesPerMPPerCategory DESC 

--To find all Rules per MP that generate an alert: 

declare @mpid as varchar(50) 
select @mpid= managementpackid from managementpack where 
mpName='Microsoft.Exchange.2007' 
select rl.rulename,rl.ruleid,md.modulename from rules rl, module md 
where md.managementpackid = @mpid 
and rl.ruleid=md.parentid 
and moduleconfiguration like '%<AlertLevel>50</AlertLevel>%'

--To find all rules per MP with a given alert severity:

declare @mpid as varchar(50) 
select @mpid= managementpackid from managementpack where 
mpName='Microsoft.Exchange.Server.2003.Monitoring' 
select rl.rulename,rl.ruleid,md.modulename from rules rl, module md 
where md.managementpackid = @mpid 
and rl.ruleid=md.parentid 
and moduleconfiguration like '%<Severity>2</Severity>%'

--Rules are stored in a table named Rules. This table has columns linking rules to classes and Management Packs. To find all rules in a Management Pack use the following query and substitute in the required Management Pack name:

SELECT * FROM Rules WHERE ManagementPackID = (SELECT ManagementPackID from ManagementPack WHERE MPName = 'Microsoft.Windows.Server.2003') 

--To find all rules targeted at a given class use the following query and substitute in the required class name:

SELECT * FROM Rules WHERE TargetManagedEntityType = (SELECT ManagedTypeId FROM ManagedType WHERE TypeName = 'Microsoft.Windows.Computer') 
