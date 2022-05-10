
$version = "2020.0901-0915.040"
logDebug( "$($PSCommandPath) version: $version")


function GetAlarmSummary(
   [Parameter(Mandatory=$true)]
  [Alias('d')]
  [object] $data,
  [Parameter(Mandatory=$false)]
    [int] $size = 50,
  [Parameter(Mandatory=$false)]
    [object] $severityColor = $global:SeverityColor,
  [Parameter(Mandatory=$false)]
    [object] $desc = $true
)
{
  process{
    try{
      if($data.count)
      {
        $createdTimeList = $data|where createdTimeOrg -ne $null | Sort-Object {[DateTime]$_."createdTimeOrg"}

        if($createdTimeList){
          $from = ($createdTimeList | select -first 1).createdTimeOrg
          $to =  ($createdTimeList | select -last 1).createdTimeOrg
        }
        $summary = @{
          }


          $summary.AnalysisValue = @{
              Total = $data.Count
              IsAlert = (GetArrayFromQuery($data |where severity -gt 2)).count
              SeveritySummary = @{
                Fatal =  (GetArrayFromQuery($data |where severity -eq 4)).count
                Critical =  (GetArrayFromQuery($data |where severity -eq 3 )).count
                Warning = (GetArrayFromQuery($data |where severity -eq 2)).count
                Unknown =  (GetArrayFromQuery($data |where severityAlert -eq "Unknown")).count
              }
              CreatedTime = @{
                  From = $from
                  To = $to
                }
              Color = @{
                Fatal = $severityColor.Fatal.Color
                Critical = $severityColor.Critical.Color
                Warning = $severityColor.Warning.Color
                Unknown = $severityColor.Unknown.Color
              }
            }

        logDebug("GetAlarmSummary: Count $($data.count)")

          $summary.TopNArray = GetArrayFromQuery -d ($data |
                    Sort-Object -Property @{Expression = "severity"; Descending = $desc} ,@{Expression = "createdTimeOrg"; Descending = $True} |
                    select -first $size) -r $true

            return $summary
      }
    }
    catch{
        LogErr("GetAlarmSummary: Error")
        logErr($data)
        ExceptionLog($_)
        exit
    }

    $defaultAnalysisValue = @{
      SeveritySummary = @{
        Fatal =  0
        Critical = 0
        Warning = 0
        Unknown =  0
     }
     EndTime = @{
         From = $null
         To = $null
       }
     Color = @{
       Fatal = $severityColor.Unknown.Color
       Critical = $severityColor.Unknown.Color
       Warning = $severityColor.Unknown.Color
       Unknown = $severityColor.Unknown.Color
     }
    }
    if($data.Count -gt 0 ){
      logInfo("GetAlarmSummary: Return Default")
    }
    return @{
      AnalysisValue = $defaultAnalysisValue
      HistoryAnalysisValue = $defaultAnalysisValue
      TopNArray = @()
    }
  }

}
function GetTopNAlarmAnalysis(
       [Parameter(Mandatory=$false)]
      [Alias('s')]
      [object] $server = $global:Foglight
      , [Parameter(Mandatory=$true)]
      [string] $resultFolder = $global:Foglight.Result.Folder
      , [Parameter(Mandatory=$false)]
      [int] $size = 50
      , [Parameter(Mandatory=$false)]
      [object] $severityColor = $global:SeverityColor
){
process{

  $filename = "CurrentAlarms.json"
  logInfo("GetTopNAlarmAnalysis: Get - $filename")
  $result = GetReturnFormat -s $filename -p $PSCommandPath -f $resultFolder -v "2020.0901-0911.030" ;

  $result.Value.ApiInfo = @{
  }
  try{
    $currentAlarms = (GetCurrentAlarms -s $global:Foglight) | where sourceName -notmatch "ServiceLevelEvaluation"

    $summary = GetAlarmSummary -d $currentAlarms -size $size -severityColor $severityColor
    $result.Value.All = $summary

    $severityGroup = $currentAlarms | Group-object -Property severityAlert
    Foreach ($item in $severityGroup)
    {
      $thisGroup =  $item.Group
      $thisName = $item.Name
      $thisCount = $item.count
      $result.Value.$thisName = @{}

      logDebug("$thisName = $thisCount")
      $summary = GetAlarmSummary -d $thisGroup -size $size -severityColor $severityColor
      $result.Value.$thisName = $summary

      # logInfo("after $($thisName) all datacount : $($data.count)")
    }

    $hostGroup = $currentAlarms | where HostGroup -like "Dashboard*" | Group-object -Property HostGroup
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
      # LogInfo("$thisName = $($g.Value.Count)")
      # $g.Value.Count
      # # $g.Value
       $summary = GetAlarmSummary -d $g.Value -size $size -severityColor $severityColor
       $result.Value[$thisName] = $summary
    }


  }
  catch{
    logErr("currentAlarms: Error")
    logErr($result)
    ExceptionLog($_)
  }

  return $result;
}
}
