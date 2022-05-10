$version = "2020.0831-0831.030"
$path = $PSCommandPath
logging -m "$path version: $version"

Function ParseRRRepositoryDetail(
  [Parameter(Mandatory=$true)]
 [Alias('d')]
 [object] $rawData,
  [Parameter(Mandatory=$false)]
  [object] $alert = $global:Monitor.Performance.Default,
  [Parameter(Mandatory=$false)]
  [object] $alertColor = $global:alertColor
){
  if($rawData){

    $totalAvailable = ($rawData | where {($_.Type -eq "RRRepository") -and ($_.Metric -eq "totalAvailable") } |select -first 1)
    $usedCapacity = ($rawData | where {($_.Type -eq "RRRepository") -and ($_.Metric -eq "usedCapacity") } |select -first 1)
    $usagePercent = 0
    if($totalAvailable -and $totalAvailable.ValueOrg -gt 0){
      $usagePercent =  $usedCapacity.ValueOrg*100/$totalAvailable.ValueOrg
    }

    $thisAlarm = GetAlertColor -v $usagePercent -a $alert -c $alertColor


    return [PSCustomObject]  @{
        DetailId = $rawData[0].DetailId
        DetailName = $rawData[0].DetailName
        Host = $rawData[0].Host
        HostId = $rawData[0].HostId
        HostType = $rawData[0].HostType
        HostGroup = $rawData[0].HostGroup

        alarmTotalCount = $rawData[0].alarmTotalCount
        alarmFatalCount = $rawData[0].alarmFatalCount
        alarmCriticalCount = $rawData[0].alarmCriticalCount
        alarmWarningCount = $rawData[0].alarmWarningCount
        alarmAggregateFatalCount = $rawData[0].alarmAggregateFatalCount
        alarmAggregateTotalCount = $rawData[0].alarmAggregateTotalCount
        alarmAggregateCriticalCount = $rawData[0].alarmAggregateCriticalCount
        alarmAggregateWarningCount = $rawData[0].alarmAggregateWarningCount

        IsAlert = $thisAlarm.isAlert
        IsMonitor = $thisAlarm.isMonitor
        Alert = $thisAlarm.Alert
        AlertColor = $thisAlarm.Color

        totalAvailable = $totalAvailable.Value
        usedCapacity = $usedCapacity.Value
        usagePercent = $usagePercent
        Value = $usagePercent.toString("0.0")
        EndTime = $rawData[0].EndTime
        State = $rawData[0].State
      }
  }else{
    logWarn("ParseRRRepositoryDetail: no value?")
    logWarn($rawData)
    return $null
  }
}

Function GetDashboardRRRepositoryDetail(

  [Parameter(Mandatory=$false)]
    [object] $alert = $global:Monitor.Performance.Default,
  [Parameter(Mandatory=$false)]
    [object] $alertColor = $global:alertColor
){

  $alert =  @{
    Critical = 80
    Warning = 70
  }

  $allMetrics =( Get-Content  -Raw -Path $global:Foglight.Cache.Performance | ConvertFrom-Json) |
            where {($_.Type -match "RRRepository")  }
          # where {($_.HostType -eq "VMWVirtualMachine") -and ($_.HostGroup -match "Dashboard_.*") }
          # where {($_.HostGroup -match "Dashboard_.*")}
          # where {( $_.HostType -eq "VMWVirtualMachine")}
  # logInfo($allMetrics.Count)
  # $perfList = Import-Csv -Path $global:Foglight.Metric.Performance

  if(-not $allMetrics)
  {
    logWarn("GetDashboardRRRepositoryDetail: no data?")
    logWarn($allMetrics)
    return $Null
  }

  Foreach ($g in  ($allMetrics  | Group-object -Property "HostType" ) )
  {

    # todo: may be in more group need split

    $filename = "RRRepository-$($g.name).json"

    $result = GetReturnFormat -s $filename -p $PSCommandPath -f $global:Foglight.Result.Folder -v $version;
    #
    $RRRepository = New-Object System.Collections.ArrayList

    # $currentId = 1
    foreach($rr in ($g.Group | Group-object -Property "Name"| sort-object Name)){

      $thisDetail = ParseRRRepositoryDetail -d $rr.group -alert $alert  -alertColor $alertColor
      if($thisDetail)
      {

        $null = $RRRepository.add($thisDetail)
      }
      else{
        logWarn("GetDashboardRRRepositoryDetail: Convert Error")
        logWarn($rr.group)
      }

      $summary = GetPerformanceSummary -d (GetArrayFromQuery -d $RRRepository) -size 20 -desc $true -sortby "Value" # -alertColor $alertColor
      $result.Value.RRRepository = $summary


      # $currentIndex = "Host_$($currentId.toString("000"))"
      # "$($currentIndex): $($h.Name) "
      # Foreach ($item in $h.Group)
      # {
      #
      #   $thisMetric =  "$($item.Type)-$($item.Metric)"
      #   "`t$($item.hostGroup) $($item.Name):$thisMetric = $($item.Value) $($item.AlertColor) $($item.HistoryValue) $($item.HistoryAlertColor)"
      # }
      # $i++;
    }
    if($RRRepository.count -gt 0){
      if(SaveResult -r $result){
        logInfo("GetDashboardRRRepositoryDetail: $($result.Value.ScriptInfo.ResultFile ) saved ")
      }else{
          logWarn("GetDashboardRRRepositoryDetail: $($result.Value.ScriptInfo.ResultFile ) not save.")
      }
    }
    else{
      logWarn("GetDashboardRRRepositoryDetail: $($result.Value.ScriptInfo.ResultFile ) not data?")
    }
  }

  # $result | convertto-Json
  # return $result
}
