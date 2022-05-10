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
#
$data = getMetric  -h "host" -t "Memory" -m "utilization"
$data.Data | Export-Csv -Path $exportDir\Memory-utilization.csv -NoTypeInformation
# $data = getMetric  -h "host" -t "HostCPUs" -m "utilization"
# $data | Export-Csv -Path $exportDir\HostCPUs-utilization.csv -NoTypeInformation
# $data = getMetric  -h "host" -t "LogicalDisk" -m "spaceAvailable"
# $data | Export-Csv -Path $exportDir\LogicalDisk-spaceAvailable.csv -NoTypeInformation
# $data = getMetric  -h "host" -t "LogicalDisk" -m "capacityAvailable" -f "100-val"
# $data | Export-Csv -Path $exportDir\LogicalDisk-capacityAvailable.csv -NoTypeInformation
# $data = getMetric  -h "host" -t "LogicalDisk" -m "capacityUsed"
# $data | Export-Csv -Path $exportDir\LogicalDisk-capacityUsed.csv -NoTypeInformation
# $data = getMetric  -h "host" -t "LogicalDisk" -m "growthRate"
# $data | Export-Csv -Path $exportDir\LogicalDisk-growthRate.csv -NoTypeInformation
# $data = getMetric  -h "virtualCenter" -t "VMWDatacenter" -m "cpuUtilization"
# $data | Export-Csv -Path $exportDir\VMWDatacenter-cpuUtilization.csv -NoTypeInformation
#
# $data = getMetric  -h $null -t "VMWResourcePool" -m "networkUsagebps" -f "val/1000"
# $data | Export-Csv -Path $exportDir\VMWResourcePool-networkUsagebps.csv -NoTypeInformation
# #
# $data  |select Host,Name,Opacity,EndTime,Alert,Avg, Count,ApiLink |select -first 10 | format-table -autosize
# $data.getType()

# GetTopNPerformanceAnalysis -d $Data |ConvertTo-json

# GetAnalysisValue -v $data  -p "EndTime"
# $formula = "val/1000"
# Formula -f $formula -v 10
#
$PSCOmmandPath
CheckRunning("UpdateDashboard")
# [DateTimeOffset]::Now.AddHours(8).ToUnixTimeMilliseconds()
