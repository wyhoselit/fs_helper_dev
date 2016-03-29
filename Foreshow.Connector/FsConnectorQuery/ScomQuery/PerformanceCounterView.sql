SELECT   PS.PerformanceSourceId AS Id, PS.PerformanceSourceInternalId, PS.BaseManagedEntityId AS ManagedEntityId, PS.RuleId, PS.PerfmonInstanceName AS InstanceName, PC.ObjectName, PC.CounterName, PS.LastSampledValue, 
                PC.ScaleFactor, PC.ScaleLegend, PS.LastModified
FROM      dbo.PerformanceSource AS PS WITH (NOLOCK) INNER JOIN
                dbo.PerformanceCounter AS PC WITH (NOLOCK) ON PS.PerformanceCounterId = PC.PerformanceCounterId INNER JOIN
                dbo.BaseManagedEntity AS BME WITH (NOLOCK) ON PS.BaseManagedEntityId = BME.BaseManagedEntityId AND BME.IsDeleted = 0