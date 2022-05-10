
$version = "2020.0724-0915.050"
logDebug( "$($PSCommandPath) version: $version")


function GetAllPerformance(){
  if($global:Cache.Foglight.Performance){
    return $global:Cache.Foglight.Performance
  }
  $global:Cache.Foglight.Performance = ( Get-Content  -Raw -Path $global:Foglight.Cache.Performance | ConvertFrom-Json)
  logInfo("GetAllPerformance: Return from $( $global:Foglight.Cache.Performance ): #$($global:Cache.Foglight.Performance.Count )")
  return $global:Cache.Foglight.Performance
}

function GetPerformanceSummary(
   [Parameter(Mandatory=$true)]
  [Alias('d')]
  [object] $data,
  [Parameter(Mandatory=$false)]
    [int] $size = 50,
  [Parameter(Mandatory=$false)]
    [string] $sortby = "Max",
  [Parameter(Mandatory=$false)]
    [bool] $desc = $true,
  [Parameter(Mandatory=$false)]
    [object] $alert = $global:Monitor.Performance.Default,
  [Parameter(Mandatory=$false)]
    [object] $alertColor = $global:alertColor
)
{
  process{
    try{
      $analysis = GetAnalysisValue -v (GetArrayFromQuery -d ($data |where State)) -p $sortby

      $endTimeList = $data|where EndTime -ne $null | Sort-Object {$_."EndTime"}
      if($endTimeList){
        $from = ($endTimeList | select -first 1).EndTime
        $to =  ($endTimeList | select -last 1).EndTime
      }
      $summary = @{
        }

      if($sortby -match "History"){
        # logInfo("Get HistoryAnalysis ")
            $summary.AnalysisValue = @{
                Total = $data.Count
                completeCase = $analysis.Count
                IsAlert = (GetArrayFromQuery($data |where HistoryIsAlert -gt 0)).count
                AlertSummary = @{
                  Information = (GetArrayFromQuery($data |where HistoryAlert -eq "Info")).count
                  Critical =  (GetArrayFromQuery($data |where HistoryAlert -eq "Critical")).count
                  Warning =  (GetArrayFromQuery($data |where HistoryAlert -eq "Warning")).count
                  Unknown =  (GetArrayFromQuery($data |where HistoryAlert -eq "Unknown")).count
                }
                min = $analysis.Minimum
                max = $analysis.Maximum
                avg = $analysis.Average
                sum = $analysis.sum
                EndTime = @{
                    From = $from
                    To = $to
                  }
                Color = @{
                  min = (GetAlertColor -v $analysis.Minimum -a $alert -c $alertColor).Color
                  max =  (GetAlertColor -v $analysis.Maximum -a $alert -c $alertColor).Color
                  avg = (GetAlertColor -v $analysis.Average -a $alert -c $alertColor).Color
                }
              }
              # $summary.AnalysisValue
              # exit
      }
      else{

        exit
        $summary.AnalysisValue = @{
            Total = $data.Count
            completeCase = $analysis.Count
            IsAlert = (GetArrayFromQuery($data |where isAlert -gt 0)).count
            AlertSummary = @{
              Information = (GetArrayFromQuery($data |where Alert -eq "Info")).count
              Critical =  (GetArrayFromQuery($data |where Alert -eq "Critical")).count
              Warning =  (GetArrayFromQuery($data |where Alert -eq "Warning")).count
              Unknown =  (GetArrayFromQuery($data |where Alert -eq "Unknown")).count
            }
            min = $analysis.Minimum
            max = $analysis.Maximum
            avg = $analysis.Average
            sum = $analysis.sum
            EndTime = @{
                From = $from
                To = $to
              }
            Color = @{
              min = (GetAlertColor -v $analysis.Minimum -a $alert -c $alertColor).Color
              max =  (GetAlertColor -v $analysis.Maximum -a $alert -c $alertColor).Color
              avg = (GetAlertColor -v $analysis.Average -a $alert -c $alertColor).Color
            }
          }
      }

      logDebug("GetPerformanceSummary: Count $($data.count)")
      # if($data.Count -eq 1){
      #     $summary.TopNArray = $data
      # }
      # else{
      # $trace =0
      # if($data.count -eq 1){
      #   $trace = 1
      # }
      # logInfo("GetPerformanceSummary: sortby= $($sortby)")
        $summary.TopNArray = GetArrayFromQuery -d ($data |
                  Sort-Object -Property @{Expression = $sortby; Descending = $desc} ,@{Expression = "EndTime"; Descending = $True} |
                  select -first $size) -r $true
                  # -trace $trace
        # $summary.TopNArray
        # exit
      # }
      # logInfo("GetPerformanceSummary: TopN Count $($summary.TopNArray.count)")
          return $summary
    }
    catch{
        LogErr("GetPerformanceSummary: Error")
        exit
        logErr($data)
        ExceptionLog($_)
    }
    $defaultAnalysisValue = @{
      AlertSummary = @{
       Information = 0
       Critical =  0
       Warning = 0
       Unknown = 0
     }
     min = 0
     max = 0
     avg = 0
     sum = 0
     EndTime = @{
         From = $null
         To = $null
       }
     Color = @{
       min =  $alertColor.Unknown.Color
       max =   $alertColor.Unknown.Color
       avg =  $alertColor.Unknown.Color
     }
    }
    return @{
      AnalysisValue = $defaultAnalysisValue
      HistoryAnalysisValue = $defaultAnalysisValue
      TopNArray = @()
    }
  }

}
function GetTopNPerformanceAnalysis(
       [Parameter(Mandatory=$false)]
      [Alias('s')]
      [object] $server = $global:Foglight
      , [Parameter(Mandatory=$true)]
      [Alias('c')]
      [Object] $config
      , [Parameter(Mandatory=$true)]
      [Alias('f')]
      [string] $resultFolder
      ,[Parameter(Mandatory=$false)]
      [object] $healthBeat = $global:Monitor.HealthBeat
){
process{
  $type = $config.Type.trim()
  $metric = $config.metric.trim()

  if(IsNullOrWhiteSpace($type)  -or IsNullOrWhiteSpace($metric)){
    logWarn("GetTopNPerformanceAnalysis: config setting not complete")
    logInfo($config)
    logInfo("Skip")
    return $null;
  }

  $alert = $global:Monitor.Performance.Default
  if(HaveValue($config.Critical)) {
    $alert.Critical = $config.Critical;
    }

  if(HaveValue($config.Warn)){
    $aler.Warning = $config.Warn;
  }
  $alertColor = $global:AlertColor
  if(HaveValue($config.CriticalColor)){
    $alertColor.Critical.Color = $config.CriticalColor.trim()
  }
  if(HaveValue($config.WarningColor)){
    $alertColor.Warning.Color = $config.WarningColor.trim()
  }
  if(HaveValue($config.InfoColor)){
    $alertColor.Info.Color = $config.InfoColor.trim()
  }

  $formula = "val"
  if(HaveValue($config.Formula)){
    $formula = $config.formula.tolower().trim()
  }
  $valueFormat = "0.0"
  if(HaveValue($config.valueFormat)){
    $valueFormat = $config.valueFormat.trim()
  }

  $size = 20
  if([int]$perf.Size -gt 0){
    $size = [int]$perf.Size
  }
  $descending = $false
  if( [int] $perf.Descending){
    $descending = $true
  }
  $timeRangeHour = 5
  if([int]$config.timeRangeHour -gt 0){
    $timeRangeHour = $config.timeRangeHour
  }
  $sortby = "Max"
  if($config.sortby){
    $sortby = $config.sortby
  }
  if($config.host){

    $hostid = $config.Host.trim()
  }
  else{
    $hostid = $null
  }

  $filename = "$($type)-$($metric).json"
  logInfo("GetTopNPerformanceAnalysis: Get - $filename")
  $path = $PSCommandPath
  $metric = $metric.trim()
  $type = $type.trim()

  $result = GetReturnFormat -s $filename -p $path -f $resultFolder -v $version ;

  $result.Value.ApiInfo = @{
    Config = $Config
    Server = $Server
  }
  try{
# 2020-10-04
    $response = [FoglightHelper.FoglightExtensions]::GetMetricData($foglightHelper, $config);

    if($response.Status){

      $structureData = New-Object System.Collections.ArrayList
      $outdateTime =  [DateTimeOffset]::Now.AddDays(-1* $server.OutdateDay ).ToUnixTimeMilliseconds()
      $currentms = [DateTimeOffset]::Now.ToUnixTimeMilliseconds();

      $valueProperty = $sortby.replace("History","")
      logInfo("GetMetricData: Return $($response.Data.Count)")
      # logInfo($response)
      Foreach ($item in $response.Data)
      {

        $apilink = "$($server.Server)/topology/$($item.Id)/$($metric)/latest?showLinks=true"
        $ApiLink;
        $opacity = $healthBeat.Opacity
        if($item.LastValues.endTimeRaw -lt $outdateTime){

            logDebug("GetTopNPerformanceAnalysis: $( $item.Host ) outdate($($item.LastValues.endTime)) [$($item.LastValues.endTimeRaw)] < [$($outdateTime)]")
            continue
        }
        if(($currentms - $item.LastValues.endtimeRaw) -lt ($healthBeat.AgeInHours *60*60*1000)){
          $opacity = 1;
        }
        try{
          "$($lastVal) = $($lastAlert)"

          $lastVal = $item.LastValues."$valueProperty"
          $lastAlert = [FSPSHelper.Helper.StringExtensions]::GetAlert($lastVal, $alert);
          "$($lastVal) = $($lastAlert)"
          $alert |convertto-json
          exit

          # $lastAlarm = GetAlertColor -v $thisVal -a $alert -c $alertColor

        }
        catch{
          ExceptionLog($_)
          logWarn("getMetric: $( $item.Host ) get Value for $($sortby) error: $($item.LastValues|convertto-Json)")
          exit
          continue

        }
        exit
        $thisHistoryVal = $lastVal
        $thisHistoryAlarm = $lastAlarm

        if($item.aggregateValues){
          $thisHistoryVal = $item.aggregateValues."$valueProperty"
          $thisHistoryAlarm = GetAlertColor -v $thisHistoryVal -a $alert -c $alertColor
        }
        $formatedData = [PSCustomObject] @{
          Host = $item.Host
          DetailName = $item.DetailName
          HostId = $item.Id
          DetailId = $item.DetailId
          HostType = $item.HostType
          HostGroup = $item.allGroups

          alarmTotalCount = $item.alarmTotalCount
          alarmFatalCount = $item.alarmFatalCount
          alarmCriticalCount = $item.alarmCriticalCount
          alarmWarningCount = $item.alarmWarningCount
          alarmAggregateFatalCount = $item.alarmAggregateFatalCount
          alarmAggregateTotalCount = $item.alarmAggregateTotalCount
          alarmAggregateCriticalCount = $item.alarmAggregateCriticalCount
          alarmAggregateWarningCount = $item.alarmAggregateWarningCount

          Name = $item.Name
          Opacity = $opacity
          State = $true
          StartTime = $item.LastValues.StartTime
          EndTime = $item.LastValues.EndTime
          StartTimeRaw = $item.LastValues.StartTimeRaw
          EndTimeRaw = $item.LastValues.EndTimeRaw
          IsAlert = $lastAlarm.isAlert
          IsMonitor = $lastAlarm.isMonitor
          Alert = $lastAlarm.Alert
          AlertColor = $lastAlarm.Color
          Count = $item.LastValues.Count
          Value = $lastVal
          ValueRaw = $item.LastValues."$($valueProperty)Raw"
          Sum = $item.LastValues.sum
          Min = $item.LastValues.min
          Max = $item.LastValues.max
          Avg = $item.LastValues.avg
          StdDev = $item.LastValues.stdDev
          sumSquares = $item.LastValues.sumSquares

          HistoryStartTime = $item.aggregateValues.StartTime
          HistoryEndTime = $item.aggregateValues.EndTime
          HistoryStartTimeRaw = $item.aggregateValues.StartTimeRaw
          HistoryEndTimeRaw = $item.aggregateValues.EndTimeRaw
          HistoryIsAlert = $thisHistoryAlarm.isAlert
          HistoryIsMonitor = $thisHistoryAlarm.isMonitor
          HistoryAlert = $thisHistoryAlarm.Alert
          HistoryAlertColor = $thisHistoryAlarm.Color
          HistoryCount = $item.aggregateValues.Count
          HistoryValue = $thisHistoryVal
          HistoryValueRaw = $item.aggregateValues."$($valueProperty)Raw"
          HistorySum = $item.aggregateValues.sum
          HistoryMin = $item.aggregateValues.min
          HistoryMax = $item.aggregateValues.max
          HistoryAvg = $item.aggregateValues.avg
          HistoryStdDev = $item.aggregateValues.stdDev
          HistorysumSquares = $item.aggregateValues.sumSquares
          Type = $type
          Metric = $metric
          ApiLink = $apilink
          UpdateTime = Get-Date -format "MM/dd HH:mm:ss"
        }
        $null = $global:Cache.Foglight.Performance.Add($formatedData)
        $null = $structureData.Add($formatedData)

      }
      $summary = GetPerformanceSummary -d $structureData -size $size -desc $descending -sortby $config.sortby -alert $alert -alertColor $alertColor

      $summary
      exit

      $result.Value.All = $summary

      exit;
    }
    else{
      logInfo($response.TraceLog)
      exit;
    }

    $metricData = getMetric  -h $hostid -t $type -m $metric -f $formula -a $alert -c $alertColor -timeRangeHour $timeRangeHour -sortby $sortby -valueFormat $valueFormat

    if($metricData){
      try{
        # logInfo("datacount : ($data.count)")
          $data = $metricData.data
          $result.Value.ApiCall = @{
              Body = $metricData.body
              Response = $metricData.Response
            }



            # logInfo("after all datacount : ($$data.count)")
          # $result.Value.AnalysisValue = $summary.AnalysisValue
          # $result.Value.TopNArray = $summary.TopNArray

          $hostTypeGroup = $data | Group-object -Property HostType
          Foreach ($item in $hostTypeGroup)
          {
            $thisGroup =  $item.Group
            $thisName = $item.Name
            $thisCount = $item.count
            $result.Value.$thisName = @{}

            logDebug("$thisName = $thisCount")
            $summary = GetPerformanceSummary -d $thisGroup -size $size -desc $descending -sortby $config.sortby -alert $alert -alertColor $alertColor
            $result.Value.$thisName = $summary

            # logInfo("after $($thisName) all datacount : $($data.count)")
          }
          $hostGroup = $data | where HostGroup -like "Dashboard*" | Group-object -Property HostGroup
          $groupData = @{}

          Foreach ($item in $hostGroup)
          {
            foreach($thisName in $item.Name.split(",")){
              # LogInfo("$thisName = $thisCount")
              # logInfo("after $($thisName) all datacount : $($data.count)")
              if($groupData[$thisName])
              {
                $null = $groupData[$thisName].AddRange([Array] $item.Group)
              }
              else{
                $groupData[$thisName] = New-Object System.Collections.ArrayList
                $null = $groupData[$thisName].AddRange([Array] $item.Group)
              }
            }
          }

          foreach ($g in $groupData.GetEnumerator() ){
            $thisName = $g.Name

            LogInfo("$thisName = $($g.Value.Count)")
            # $g.Value.Count
            # # $g.Value
             $summary = GetPerformanceSummary -d $g.Value -size $size -desc $descending -sortby $config.sortby -alert $alert -alertColor $alertColor
             $result.Value[$thisName] = $summary
          }


      }
      catch{
        logWarn("GetTopNPerformanceAnalysis: Error")
        logWarn($metricData)
        ExceptionLog($_)
      }

    }
    else{
      logWarn("GetTopNPerformanceAnalysis: No Data")
      logWarn($metricData)
      return $null
      $result.Value.AnalysisValue = @{
            Total = 0
            completeCase = 0
            min = 0
            max =0
            avg = 0
            sum = 0
            EndTime = @{
                From = $null
                To = $null
              }
            Color = @{
              min = $alertColor.Unknown.color
              max =  $alertColor.Unknown.color
              avg = $alertColor.Unknown.color
            }
            AlertSummary = @{
              Information = 0
              Critical =  0
              Warning =  0
              Unknown =  0
            }

          }

        $result.Value.TopNArray = @()
    }
  }
  catch{
    logErr("GetTopNPerformanceAnalysis: Error")
    logErr($result)
    ExceptionLog($_)
  }

  return $result;
}
}


function GetAnalysisValue(
      [Parameter(Mandatory=$false)]
          [Alias('v')]
          [Array] $values,
      [Parameter(Mandatory=$true)]
          [Alias('p')]
          [Array] $property,
      [Parameter(Mandatory=$false)]
          [int] $round = 2
)
{
  if($values){

    try{

          $measure = $values | Measure-Object -Property $property -Maximum -Sum -Minimum -Average

          # if($property -match "History"){
          #   $values
          #   $measure
          #   exit
          # }
          return @{
            Count =  $measure.Count
            Average =  [math]::round($measure.Average, $round)
            Sum =  [math]::round($measure.Sum, $round)
            Maximum =  [math]::round($measure.Maximum, $round)
            Minimum =  [math]::round($measure.Minimum, $round)
          }

        }
        catch{
          logWarn("GetAnalysisValue: Error get $property ")
          logWarn($values)
        }
  }
  return @{
    Count =  0
    Average =  0
    Sum =  0
    Maximum = 0
    Minimum = 0
  }
}
