
logDebug( "$($PSCommandPath) version: v20200921-0921.010")


function GetTopNTaskAnalysis(
       [Parameter(Mandatory=$false)]
      [Alias('s')]
      [object] $server = $global:Foglight
      , [Parameter(Mandatory=$true)]
      [string] $resultFolder = $global:Foglight.Result.Folder
      , [Parameter(Mandatory=$false)]
      [int] $size = 50
      , [Parameter(Mandatory=$false)]
       $color = $global:AlertColor
      , [Parameter(Mandatory=$false)]
      [object] $monitor = $global:Monitor
){
process{

  $filename = "CurrentTasks.json"
  logInfo("GetTopNTaskAnalysis: Get - $filename")
  $result = GetReturnFormat -s $filename -p $PSCommandPath -f $resultFolder -v "v20200921-0921.010" ;

  $result.Value.ApiInfo = @{
      Monitor = $monitor
      Color = $color
  }
  try{
    $currentTasks = (GetCurrentTasks -s $server -timeRangeHour $monitor.Task.AgeInHours -color $color )

    # $currentTasks |convertto-Json -depth 4
    # exit
    #cure
    $result.Value.Failed = $currentTasks.FailedList
    $result.Value.Server = $currentTasks.ServerList
    return $result
  }
  catch{
    logErr("GetTopNTaskAnalysis: Error")
    logErr($result)
    ExceptionLog($_)
    logErr("===============GetTopNTaskAnalysis========================")
  }

  return $null;
}
}
