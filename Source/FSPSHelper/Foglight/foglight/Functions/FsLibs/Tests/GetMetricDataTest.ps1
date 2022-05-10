$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logDebug( "Load $module")
}


try{


  $foglightHelper = new-object FoglightHelper.FoglightHelper($global:Foglight.Server, $global:Foglight.AuthToken)
  $setting = @{
                  # Type = "Memory"
                  # metric = "utilization"
              Type = "VMWDatastore"
               metric = "spaceUsed"
               host = "virtualCenter"
               formula = "Val/1024"

              };
              $response = [FoglightHelper.FoglightExtensions]::GetMetricData($foglightHelper, $setting);

              if($response.Status){
                $data = $response.Data;
                $data |select AllGroups, Host, Name, {$_.LastValues.Max}, {$_.LastValues.Avg}
              }else{

                logInfo($response.Message);
                logInfo($response.TraceLog);
                logInfo($foglightHelper.OperationStatus)
              }
              #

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
