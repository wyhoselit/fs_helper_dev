$currentlocation = get-Location
# write-host $currentlocation

$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{
    . $module
    logInfo( "Load $module")
}
Push-Location $PSScriptRoot
$global:ResultData = GetReturnFormat `
                -p $PSCommandPath `
                -f $PSScriptRoot `
                -v "2020.0514.0519.003";
# logging -m "$($query | convertto-json -depth 5)"
$response = UpdateESSummaryResultFormated


 $response |convertto-json
Push-Location $currentlocation
