$version = "2020.0831-0831.050"
$path = $PSCommandPath
logging -m "$path version: $version"

Function ParseHostDetail(
  $rawData
){
  if($rawData){
    # combine logicaldisk
    $thisDetail = $rawData |select -Property Type, Metric,`
          Name, Opacity,IsAlert,IsMonitor,UpdateTime,Count,`
          StartTime,HistoryStartTime,EndTime,HistoryEndTime,`
          Alert,AlertColor,HistoryAlert,HistoryAlertColor,`
           Value,HistoryValue

    return @{
        DetailId = $rawData[0].DetailId
        DetailName = $rawData[0].DetailName
        Host = $rawData[0].Host
        HostId = $rawData[0].HostId
        HostType = $rawData[0].HostType
        HostGroup = $rawData[0].HostGroup
        MEMUsage = GetArrayFromQuery -d ($thisDetail |where {($_.Type -eq "Memory") -and ($_.Metric -eq "utilization")} |sort EndTime -desc)
        CPUUsage = GetArrayFromQuery -d ($thisDetail |where {($_.Type -eq "HostCPUs") -and ($_.Metric -eq "utilization")} |sort EndTime -desc)
        DiskLatency = GetArrayFromQuery -d ($thisDetail |where {($_.Type -eq "VMWDatastoreUsage") -and ($_.Metric -eq "averageLatency")} |sort EndTime -desc)
        LogicalDisk = GetArrayFromQuery -d ($thisDetail |where {($_.Type -eq "LogicalDisk") -and ($_.Metric -eq "capacityUsed")} |sort Name)
      }
  }else{
    return $null
  }
}

Function GetDashboardHostDetail(
){
  $allMetrics =( Get-Content  -Raw -Path $global:Foglight.Cache.Performance | ConvertFrom-Json) |
            where {($_.Type -match "Memory" -or $_.Type -match "HostCPUs" -or $_.type -match "VMWDatastoreUsage" -or $_.type -match "LogicalDisk")  }
          # where {($_.HostType -eq "VMWVirtualMachine") -and ($_.HostGroup -match "Dashboard_.*") }
          # where {($_.HostGroup -match "Dashboard_.*")}
          # where {( $_.HostType -eq "VMWVirtualMachine")}
  # logInfo($allMetrics.Count)
  # $perfList = Import-Csv -Path $global:Foglight.Metric.Performance

  Foreach ($g in  ($allMetrics |where {($_.HostGroup -match "Dashboard_.*")}  | Group-object -Property "HostGroup" ) )
  {

    # todo: may be in more group need split

    $filename = "HostDetail-$($g.name).json"

    $result = GetReturnFormat -s $filename -p $PSCommandPath -f $global:Foglight.Result.Folder -v $version;
    #
    $result.Value.HostDetail = New-Object System.Collections.ArrayList

    # $currentId = 1
    foreach($h in ($g.Group | Group-object -Property "DetailName"| sort-object Name)){

      $thisDetail = ParseHostDetail($h.group)
      if($thisDetail)
      {
        $null = $result.Value.HostDetail.add($thisDetail)
      }
      else{
        logWarn("GetDashboardHostDetail: Convert Error")
        logWarn($h.group)
      }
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
    if($result.Value.HostDetail.count -gt 0){
      if(SaveResult -r $result){
        logInfo("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) saved ")
      }else{
          logWarn("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) not save.")
      }
    }
    else{
      logWarn("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) not data?")
    }
  }

  Foreach ($g in  ($allMetrics  | Group-object -Property "HostType" ) )
  {

    # todo: may be in more group need split

    $filename = "HostDetail-$($g.name).json"

    $result = GetReturnFormat -s $filename -p $PSCommandPath -f $global:Foglight.Result.Folder -v $version;
    #
    $result.Value.HostDetail = New-Object System.Collections.ArrayList

    # $currentId = 1
    foreach($h in ($g.Group | Group-object -Property "DetailName"| sort-object Name)){

      $thisDetail = ParseHostDetail($h.group)
      if($thisDetail)
      {
        $null = $result.Value.HostDetail.add($thisDetail)
      }
      else{
        logWarn("GetDashboardHostDetail: Convert Error")
        logWarn($h.group)
      }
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
    if($result.Value.HostDetail.count -gt 0){
      if(SaveResult -r $result){
        logInfo("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) saved ")
      }else{
          logWarn("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) not save.")
      }
    }
    else{
      logWarn("GetDashboardHostDetail: $($result.ScriptInfo.ResultFile ) not data?")
    }
  }

  # $result | convertto-Json
  # return $result
}
