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

$config = @{
  Type = "HostCPUs"
  metric = "utilization"
  host = "host"
}
# $analysisData =  GetTopNPerformanceAnalysis  -s $global:Foglight -h "host" -t "Memory" -m "utilization" -f $exportDir
$analysisData =  GetTopNPerformanceAnalysis  -s $global:Foglight -c $config   -f $exportDir

$analysisData;

# if($analysisData){

  # SaveResult -r $analysisData

# }


[DateTimeOffset]::Now.AddHours(8).ToUnixTimeMilliseconds()
