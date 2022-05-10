$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logDebug( "Load $module")
}


try{
  $alert = @{
      Critical = " val > 95 "
      Warning = " val > 90 "
    }
    $lastVal = 3.8

    $lastAlert = [FSPSHelper.Helper.StringExtensions]::GetAlert($lastVal, $alert);
            "$($lastVal) = $($lastAlert)"

}
catch{
  ExceptionLog($_)
}


#
# $double = 10,303,3031,303,3033,-1,-100
#
# [Foreshow.Helper.Statistics.AnalysisExtensions]::GetAnalysisData([Collections.Generic.List[double]] $double)
# exit
# [Foreshow.Helper.NumericExtensions]::Round(200.30003,4)
# [Foreshow.Helper.NumericExtensions]::Round($null,4)
# [Foreshow.Helper.StringExtensions]::Extension("sdfe.exxe")
# [Foreshow.Helper.NumericHelper]::GetRandomNumber(0,100)

exit
