
Performance Section: 

Performance insertions per day: 

SELECT CASE WHEN(GROUPING(CONVERT(VARCHAR(20), TimeSampled, 102)) = 1) 
THEN 'All Days' ELSE CONVERT(VARCHAR(20), TimeSampled, 102) 
END AS DaySampled, COUNT(*) AS PerfInsertPerDay 
FROM PerformanceDataAllView with (NOLOCK) 
GROUP BY CONVERT(VARCHAR(20), TimeSampled, 102) WITH ROLLUP 
ORDER BY DaySampled DESC

Top 20 performance insertions by perf object and counter name: 

select top 20 pcv.ObjectName, pcv.CounterName, count (pcv.countername) as Total 
from performancedataallview as pdv, performancecounterview as pcv 
where (pdv.performancesourceinternalid = pcv.performancesourceinternalid) 
group by pcv.objectname, pcv.countername 
order by count (pcv.countername) desc

To view all performance insertions for a given computer:

select Path, ObjectName, CounterName, InstanceName, SampleValue, TimeSampled 
from PerformanceDataAllView pdv with (NOLOCK) 
inner join PerformanceCounterView pcv on pdv.performancesourceinternalid = pcv.performancesourceinternalid 
inner join BaseManagedEntity bme on pcv.ManagedEntityId = bme.BaseManagedEntityId 
where path = 'omterm.opsmgr.net' 
order by countername, timesampled

To refine a the above query to pull all perf data for a given computer, object, counter, and instance:

select Path, ObjectName, CounterName, InstanceName, SampleValue, TimeSampled 
from PerformanceDataAllView pdv with (NOLOCK) 
inner join PerformanceCounterView pcv on pdv.performancesourceinternalid = pcv.performancesourceinternalid 
inner join BaseManagedEntity bme on pcv.ManagedEntityId = bme.BaseManagedEntityId 
where path = 'omterm.opsmgr.net' AND 
objectname = 'LogicalDisk' AND 
countername = 'Free Megabytes' 
order by timesampled


Performance Signature Section: 

To find the rules collecting the most Performance Signature data in the database: 

select managementpack.MPName, ruleview.DisplayName, 
count(*) AS TotalPerfSig 
from performancesignaturedata with (nolock) 
inner join performancesignaturehistory with (nolock) 
on performancesignaturedata.performancesignaturehistoryid = performancesignaturehistory.performancesignaturehistoryid 
inner join performancesignature with (nolock) 
on performancesignaturehistory.performancesignatureid = performancesignature.performancesignatureid 
inner join ruleview with (nolock) 
on ruleview.id = performancesignature.learningruleid 
inner join managementpack with(nolock) 
on ruleview.managementpackid = managementpack.managementpackid 
group by managementpack.mpname, ruleview.Displayname 
order by TotalPerfSig DESC, managementpack.mpname, ruleview.DisplayName

To find all Performance Signature Collection rules: 

select managementpack.mpname, rules.rulename 
from performancesignature with (nolock) 
inner join rules with (nolock) 
on rules.ruleid = performancesignature.learningruleid 
inner join managementpack with(nolock) 
on rules.managementpackid = managementpack.managementpackid 
group by managementpack.mpname, rules.rulename 
order by managementpack.mpname, rules.rulename

 