$starttime = (Get-Date)
######## Start Function #####################
$global:debug = $Args[0]
# temporarily change to the correct folder
Push-Location $PSScriptRoot

#include function
. "$($PSScriptRoot)\Functions\Fs-Helper.ps1"


$perfList = Import-Csv -Path $global:Foglight.Metric.Performance # "$($PSScriptRoot)\PerformanceCollect.csv"
$saved =0
$error = 0;
$resultFolder = "$($PSScriptRoot)"

Foreach ($perf in $perfList)
{
  # if($perf.Type -eq $null -or $perf.Metric -eq $null)
  # {
  #   logWarn("UpdateDashboard: config setting not complete")
  #   logWarn($perf)
  #   continue
  # }
  $analysisData =  GetTopNPerformanceAnalysis -s $global:Foglight `
      -c $perf `
      -f $global:Foglight.Result.Folder

  if($analysisData -and (SaveResult -r $analysisData) )
  {
    $saved++
  }else{
    $error++
    logWarn("$($perf.Title) Not Save")
  }
  
}
if($error){

  logWarn("UpdateDashboard: #$($saved)/$($perfList.Count) with #$($error) Error")

}else{
  logInfo("UpdateDashboard: #$($saved)/$($perfList.Count) ")

}

#Save Performance Cache
if($global:Cache.Foglight.Performance -and (SaveResult -r $global:Cache.Foglight.Performance -f "$($global:Foglight.Cache.Performance)")){
  logInfo("UpdateDashboard: Save Performance Cache #$($global:Cache.Foglight.Performance.count) in $($global:Foglight.Cache.Performance)")
}else{
  logWarn("UpdateDashboard: Save Performance Cache $($global:Foglight.Cache.Performance) Error")
  logWarn($global:Cache.Foglight.Performance)
}



# Performance Group Alarm

$dashboardAlert = GetTopNDbAlertAnalysis  `
    -resultFolder $global:Foglight.Result.Folder `
    -size 50 `
    -color $global:AlertColor

if($dashboardAlert -and (SaveResult -r $dashboardAlert) )
{
  logInfo("Saved Current Dashboard Alert")

}else{
  logWarn("GetTopNDbAlertAnalysis: Save Error")
  logWarn($dashboardAlert)
}




$analysisData =  GetTopNAlarmAnalysis -s $global:Foglight `
    -resultFolder $global:Foglight.Result.Folder `
    -size 50 `
    -severityColor  $global:SeverityColor

if($analysisData -and (SaveResult -r $analysisData) )
{
  logInfo("Saved Current Alarm")

}else{
  logWarn("UpdateAlarm: Save Error")
  logWarn($analysisData)
}




$analysisData =  GetTopNTaskAnalysis -s $global:Foglight `
    -resultFolder $global:Foglight.Result.Folder `
    -size 50 `
    -color  $global:AlertColor `
    -monitor $global:monitor

if($analysisData -and (SaveResult -r $analysisData) )
{
  logInfo("Saved Current Task")

}else{
  logWarn("UpdateTask: Save Error")
  logWarn($analysisData)
}



# logInfo("UpdateDashboard: #$($saved)/$($perfList.Count) with #$($error) Error")
CheckRunning($MyInvocation.MyCommand.Name)


$endtime = Get-Date
logInfo( "$($MyInvocation.MyCommand.Name) Total execute time $(($endtime - $starttime).TotalSeconds) sec")


######## End Function #####################
