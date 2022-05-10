$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logDebug( "Load $module")
}

$allHostsDetail = GetDashboardHostDetail

$allHostsDetail |COnvertto-json -depth 5
