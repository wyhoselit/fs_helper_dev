
logging -m "$($PSCommandPath) version: 2020.0717.0812.061"

try{

  if(-not $global:Cache.Foglight){
    $global:Cache.Foglight = @{}
  }
  $global:Cache.Foglight.Performance = New-Object System.Collections.ArrayList
  # logInfo($global:Cache)
  # exit
}
catch{
  logErr($global:Cache)
  logErr("create Foglight Performance Error")
  exit
}
Function getMetric(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        , [Parameter(Mandatory=$false)]
        [Alias('h')]
        [String] $hostid = "host"
        , [Parameter(Mandatory=$true)]
        [Alias('t')]
        [String] $type
        , [Parameter(Mandatory=$true)]
        [Alias('m')]
        [string] $metric
        , [Parameter(Mandatory=$false)]
        [Alias('c')]
        [object] $AlertColor = $global:AlertColor
        , [Parameter(Mandatory=$false)]
        [Alias('a')]
        [object] $alert = $global:Monitor.Performance.Default
        , [Parameter(Mandatory=$false)]
        [object] $healthBeat = $global:Monitor.HealthBeat
        , [Parameter(Mandatory=$false)]
        [string] $formula = "val"
        , [Parameter(Mandatory=$false)]
        [string] $timeRangeHour = 5
        ,  [Parameter(Mandatory=$false)]
        [string] $sortby = "Max"
        ,  [Parameter(Mandatory=$false)]
        [string] $valueFormat = "0.0"
)
{
Process{

  $sortby = $sortby.replace("History","")

  if($server.CurrentToken -eq $null){
    $token = getToken -s $server
  }
  else{
    logDebug("getMetric: reuse Token $($server.CurrentToken)")
    $token = $server.CurrentToken
  }
  if($token){
    try{

        $headers = @{
         'Accept' = 'application/json'
         'Access-Token' = "$token"
         }

          $structureData = New-Object System.Collections.ArrayList

         $topologyData = getTypes -s $server -t $type -h $hostid -i $hostid -e ".*"

         # if($global:hostsGroupChanged)
         # {
         #   SaveResult -r $global:hostsGroup -f $global:hostGroupJson
         #   $global:hostsGroupChanged = $false
         # }
         if(!$topologyData.count)
         {
           logWarn("getMetric: cannot get topologyData?")
           logWarn($topologyData)
            return $structureData
         }
          $path = "/topology/batchQuery"
          $body = @{
            includes = @(
              @{
                ids = (GetArrayFromQuery -d $topologyData.Id )
                observationName = $metric
              }

            )
            startTime = [DateTimeOffset]::Now.AddHours(-1*$timeRangeHour).ToUnixTimeMilliseconds()
            endTime = [DateTimeOffset]::Now.AddHours(10).ToUnixTimeMilliseconds()
            granularity = 0
            numberOfValue= 1
            retrievalType =  "AGGREGATE_AND_LAST"

          }
          $outdateTime =  [DateTimeOffset]::Now.AddDays(-1* $server.OutdateDay ).ToUnixTimeMilliseconds()

          # logInfo($body.includes[0].ids.getType().fullname)
          # logInfo($ids.getType().fullname)
          #  # $null = $body.includes[0].ids.AddRange($ids)
          # $body |ConvertTo-Json -depth 5

          $response = WebPost -s $server -h $headers -p $path -b $body
          if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 -or $response.data.lastValues -eq $null ){
              logWarn ("getMetric: Response null?")
              logWarn($response)
              logWarn("topologyData")
              logWarn($topologyData)
              logWarn("Body")
              logWarn($body)
              logWarn ("=======================getMetric====================")
              # exit
              return $null

          }
          else{
              # if($response.data.lastNValues -eq 0 ) {
              #   logWarn( "getMetric: No Data")
              #   logWarn($response)
              #   return $null;
              # }
              LogInfo("getMetric: Return # $($response.data.lastValues.Psobject.Properties.value.count)")
              # LogInfo( $.Psobject.Properties.value.count.Count)

              Foreach ($item in $topologyData)
              {


                $opacity = $healthBeat.Opacity
                $apilink = "$($server.Server)/topology/$($item.Id)/$($metric)/latest?showLinks=true"
                $value = $response.data.lastValues."$($item.Id):$($metric)"

                $aggregateValue = $response.data.aggregateValues."$($item.Id):$($metric)"

                if( $value )
                {

                  if($value.endTime -lt $outdateTime){
                    logDebug("getMetric: $( $item.Host ) outdate [$($value.endTime)] < [$($outdateTime)]")
                    continue
                  }

                  # $endTime =
                  if([DateTimeOffset]::Now.ToUnixTimeMilliseconds() - $value[0].endTime -lt ($healthBeat.AgeInHours *60*60*1000)){
                    $opacity = 1
                  }
                  try{

                    $thisVal = Formula -f $formula -v $value[0].value."$sortby"
                    $thisAlarm = GetAlertColor -v $thisVal -a $alert -c $alertColor
                  }
                  catch{
                    logWarn("getMetric: $( $item.Host ) get Value for $($sortby) error: $($value[0].value|convertto-Json)")
                    # exit
                    continue

                  }
                  # logInfo($thisAlarm)
                  # logInfo($alertColor)
                  # exit
                  $thisHistoryAlarm = $thisAlarm

                  $lastVal = @{

                    StartTime = [datetimeoffset]::FromUnixTimeMilliseconds($value.starttime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss") #"startTime": 1594823095418,
                    EndTime = [datetimeoffset]::FromUnixTimeMilliseconds($value.endTime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss") #"endTime": 1594824900992,
                    StartTimeOrg = $value.starttime
                    EndTimeOrg = $value.endTime
                    IsAlert = $thisAlarm.isAlert
                    IsMonitor = $thisAlarm.isMonitor
                    Alert = $thisAlarm.Alert
                    AlertColor = $thisAlarm.Color
                    Count = $value[0].value.Count #"count": 83,
                    Value = $thisVal.toString($valueFormat)
                    Sum = Formula -f $formula -v $value[0].value.sum #"sum": 3361.36,
                    Min = Formula -f $formula -v $value[0].value.min #"min": 0.0,
                    Max = Formula -f $formula -v $value[0].value.max #"max": 98.99,
                    Avg = Formula -f $formula -v $value[0].value.avg #"avg": 40.49831325301205,
                    ValueOrg = $value[0].value."$sortby"
                    StdDev = Formula -f $formula -v $value[0].value.stdDev #"stdDev": 40.542459694975825
                    sumSquares = Formula -f $formula -v $value[0].value.sumSquares #"sumSquares": 272555.76639999996,
                  }
                  $historyVal = $lastVal
                  if($aggregateValue){

                    $thisHistoryVal = Formula -f $formula -v $aggregateValue[0].value."$sortby"
                    $thisHistoryAlarm = GetAlertColor -v $thisHistoryVal -a $alert -c $alertColor
                    $historyVal = @{
                      StartTime = [datetimeoffset]::FromUnixTimeMilliseconds($aggregateValue.starttime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss")
                      EndTime = [datetimeoffset]::FromUnixTimeMilliseconds($aggregateValue.endTime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss")
                      StartTimeOrg = $aggregateValue.starttime
                      EndTimeOrg = $aggregateValue.endTime
                      IsAlert = $thisHistoryAlarm.isAlert
                      IsMonitor = $thisHistoryAlarm.isMonitor
                      Alert = $thisHistoryAlarm.Alert
                      AlertColor = $thisHistoryAlarm.Color
                      Count = $aggregateValue[0].value.Count
                      Sum = Formula -f $formula -v $aggregateValue[0].value.sum
                      Min = Formula -f $formula -v $aggregateValue[0].value.min
                      Max = Formula -f $formula -v $aggregateValue[0].value.max
                      Avg = Formula -f $formula -v $aggregateValue[0].value.avg
                      Value = $thisHistoryVal.toString($valueFormat)
                      ValueOrg = $aggregateValue[0].value."$sortby"
                      StdDev = Formula -f $formula -v $aggregateValue[0].value.stdDev
                      sumSquares = Formula -f $formula -v $aggregateValue[0].value.sumSquares
                    }
                  }

                  $formatedData = [PSCustomObject] @{
                    Host = $item.Host
                    DetailName = $item.DetailName
                    HostId = $item.Id
                    DetailId = $item.DetailId
                    HostType = $item.HostType
                    HostGroup = $item.HostGroup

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
                    StartTime = $lastVal.StartTime
                    EndTime = $lastVal.EndTime
                    StartTimeOrg = $lastVal.StartTimeOrg
                    EndTimeOrg = $lastVal.EndTimeOrg
                    IsAlert = $lastVal.isAlert
                    IsMonitor = $lastVal.isMonitor
                    Alert = $lastVal.Alert
                    AlertColor = $lastVal.AlertColor
                    Count = $lastVal.Count
                    Value = $lastVal.Value
                    ValueOrg = $lastVal.ValueOrg
                    Sum = $lastVal.sum
                    Min = $lastVal.min
                    Max = $lastVal.max
                    Avg = $lastVal.avg
                    StdDev = $lastVal.stdDev
                    sumSquares = $lastVal.sumSquares

                    HistoryStartTime = $historyVal.StartTime
                    HistoryEndTime = $historyVal.EndTime
                    HistoryStartTimeOrg = $historyVal.StartTimeOrg
                    HistoryEndTimeOrg = $historyVal.EndTimeOrg
                    HistoryIsAlert = $historyVal.isAlert
                    HistoryIsMonitor = $historyVal.isMonitor
                    HistoryAlert = $historyVal.Alert
                    HistoryAlertColor = $historyVal.AlertColor
                    HistoryCount = $historyVal.Count
                    HistoryValue = $historyVal.Value
                    HistoryValueOrg = $historyVal.ValueOrg
                    HistorySum = $historyVal.sum
                    HistoryMin = $historyVal.min
                    HistoryMax = $historyVal.max
                    HistoryAvg = $historyVal.avg
                    HistoryStdDev = $historyVal.stdDev
                    HistorysumSquares = $historyVal.sumSquares
                    Type = $type
                    Metric = $metric
                    ApiLink = $apilink
                    UpdateTime = Get-Date -format "MM/dd HH:mm:ss"
                  }
                  # try{
                    # logInfo($global:Cache)
                    # logInfo($global:Cache.Foglight.Performance.getType().name)
                    $null = $global:Cache.Foglight.Performance.Add($formatedData)
                  #
                  # }catch{
                  #   logErr($global:Cache)
                  #   ExceptionLog($_)
                  #
                  #   # exit
                  # }
                  $null = $structureData.Add($formatedData)

                    #
                    # logInfo("getMetric: value [$($item.Id):$($metric)]")
                    # logInfo($value)
                    # logInfo($aggregateValue)
                    # exit
                }
                else{

                  # no value pass this value
                  logDebug("getMetric: no value [$($item.Id)/$($metric)]")
                  logDebug($value)

                  logDebug($aggregateValue)
                  # logInfo($response.data.lastValues)
                  # exit
                  # $null = $structureData.Add(
                  #   [PSCustomObject]  @{
                  #       Host = $item.Host
                  #       DetailName = $item.DetailName
                  #       DetailId = $item.DetailId
                  #       HostId = $item.HostId
                  #       HostGroup = $item.HostGroup
                  #       HostType = $item.HostType
                  #       Name = $item.Name
                  #       Opacity = $opacity
                  #       IsAlert = 0
                  #       IsMonitor = 0
                  #       Alert = "Unknown"
                  #       AlertColor = $AlertColor.Unknown.Color
                  #       State = $false
                  #       StartTime = $null
                  #       EndTime = $null
                  #       Count = 0
                  #       Sum = 0
                  #       Min = 0
                  #       Max = 0
                  #       Avg = 0
                  #       AvgOrg = 0
                  #       StdDev = 0
                  #       sumSquares = 0
                  #       ApiLink = $apilink
                  #       UpdateTime = Get-Date -format "MM/dd HH:mm:ss"
                  #     }
                  #   )
                }


              }

           return  @{
             Data = $structureData
             Response = @{
               TimeRangeHour = $timeRangeHour
               startTime = [datetimeoffset]::FromUnixTimeMilliseconds($body.startTime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss")
               endTime = [datetimeoffset]::FromUnixTimeMilliseconds($body.endTime).ToLocalTime().toString("yyyy/MM/dd HH:mm:ss")
               Count = $response.data.lastValues.Psobject.Properties.value.count
             }
             body = $body
           }
            # | ConvertFrom-Json
         }

    }
    catch{
      $error = $true
       logErr( "getMetric: $($metric) Error" )
      logErr("token[$token]")
        logErr( "topologyData" )
        logErr($topologyData)
       ExceptionLog($_)
       #2020-09-21
       logErr("========================getMetric======================================")
       # exit
    }
  }
  else{
    logErr( "getMetric: token Empty? [$token]")
  }
  return $null
}
}
