$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}
$hostGroup = GetHostsGroup -s $global:Foglight

# $hostGroup | foreach-Object {$_ } #|format-table hostGroup

SaveResult -d $hostGroup -f "$PSScriptRoot/Exports/hostGroup.json"
# $hostGroup |Convertto-json -dep
# logInfo($hostGroup)
# $hostGroup.GetType()
# $hostGroup.count
#
# ($hostGroup |Get-Member -MemberType Property).Count
#
# GetPropertyCount($hostGroup)
#
# logInfo($hostGroup["458bb5f7-a5c2-46ec-9961-cb977ece40be"])
