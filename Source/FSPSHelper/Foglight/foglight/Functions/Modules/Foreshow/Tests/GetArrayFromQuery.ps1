$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}
$data = $Null
$dataArrayList = $Null
$data = @{
  Test = "Test"
}
$t = (GetArrayFromQuery -d ($data)  -rowidAdd $true -trace $true )
$t.getType().fullname

logInfo(@{Value = $t})



$dataArrayList = New-Object System.Collections.ArrayList;
$null = $dataArrayList.Add(@{
  Arraylist = "ArrayList"
  })
  LogInfo($dataArrayList)

  $null = $dataArrayList.Add(@{
    Arraylist = "ArrayList2"
    })

    LogInfo($dataArrayList)

$t = (GetArrayFromQuery -d ($dataArrayList |Select -first 1) -rowidAdd $true  -trace $true )
$t.getType().fullname

logInfo(@{Value = $t})
$t = (GetArrayFromQuery -d ($dataArrayList ) -rowidAdd $true -trace $true )
$t.getType().fullname

logInfo(@{Value = $t})
