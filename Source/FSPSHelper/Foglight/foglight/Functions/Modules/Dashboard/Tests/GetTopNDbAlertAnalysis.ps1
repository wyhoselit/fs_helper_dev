$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}
$exportDir = "$PSScriptRoot\Exports"
If(!(test-path $exportDir))
{
    Write-Host "Logging: Create Directory $exportDir"
    New-Item -ItemType Directory -Force -Path  $exportDir
}

$analysisData =  GetTopNDbAlertAnalysis -resultFolder $exportDir

$analysisData
 if($analysisData){

  SaveResult -r $analysisData

}


[DateTimeOffset]::Now.AddHours(8).ToUnixTimeMilliseconds()
