$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}

$kpiTypes =

$types = getTypes -s $global:Foglight -t "Memory"
$types.count
# 
# $types |where Host -Match "^192.168.*" |convertTo-Json
# # $global:hostGroup |convertto-Json
#
# $global:hostGroup["f93a4d7a-bdd6-4ff5-9311-705aedb7e414"]
