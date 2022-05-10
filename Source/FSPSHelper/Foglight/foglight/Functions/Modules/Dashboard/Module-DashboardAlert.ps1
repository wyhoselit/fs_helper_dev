
$version = "2020.0911-0911.015"
logDebug( "$($PSCommandPath) version: $version")

# get All Performance alert
function GetTopNDbAlertAnalysis(
    [Parameter(Mandatory=$true)]
      [string] $resultFolder = $global:Foglight.Result.Folder
    , [Parameter(Mandatory=$false)]
      [int] $size = 50
    , [Parameter(Mandatory=$false)]
      [object] $color = $global:AlertColor

){
process{

  $filename = "DashboardAlert.json"
  logInfo("GetTopNDbAlertAnalysis: Get - $filename")
  $result = GetReturnFormat -s $filename -p $PSCommandPath -f $resultFolder -v "2020.0911-0911.010" ;

  $result.Value.ApiInfo = @{
  }
  try{
    $allPerformance = GetAllPerformance
    $allGroup = @{} #New-Object System.Collections.ArrayList
    $hostGroup = $allPerformance | where HostGroup -like "Dashboard*" | Group-object -Property HostGroup
    Foreach ($item in $hostGroup)
    {
      $thisGroup = @{
        HostGroup = $item.name
        Alert = $color.OnLine
        AlertCount = 0
        Total = $item.count
      }
      # $item.name
      $alert = ($item.Group | where IsAlert -gt 0 | sort-object -Property @{Expression = "IsAlert"; Descending = $True})
      if($alert){
        $thisGroup.Alert = @{
          Name = $alert[0].Alert
          Color = $alert[0].AlertColor
          IsAlert = $alert[0].IsAlert
        }
        $thisGroup.AlertCount = $alert.count
      }
      $allGroup[$item.Name] = $thisGroup
    }
    $result.Value.Group = $allGroup


  }
  catch{
    logErr("GetTopNDbAlertAnalysis: Error")
    logErr($result)
    ExceptionLog($_)
    #2020-09-21
    logErr("==================GetTopNDbAlertAnalysis=======================")
  }

  return $result;
}
}
