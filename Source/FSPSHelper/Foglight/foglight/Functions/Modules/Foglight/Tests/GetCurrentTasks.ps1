$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}


  $current = GetCurrentTasks -s $global:Foglight

$current |convertto-Json
# $currentAlarms |select  createdTime,SeverityColor,severityAlert, Name, DetailName, HostGroup,message | format-table -auto
