logging -m "$($PSCommandPath) version: 2020.0514.0519.120"



function UpdateESSummaryResultFormated(
    [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $Global:Acercsi,
    [Parameter(Mandatory=$false)]
        [Alias('e')]
        [object] $eserver = $global:ElasticSearch
)
{
process{
    try{
      $resultData = GetReturnFormat -p $global:ResultData.Value.ScriptInfo.Path -f $global:ResultData.Value.ScriptInfo.Dir -v $global:ResultData.Value.ScriptInfo.Version;

      $resultData.Value.ScriptInfo.ResultFile = [IO.Path]::Combine($global:ResultData.Value.ScriptInfo.SaveFolder, "Summary_data.json")

      
      $dailyConsulateSummary = GetESAcercsiSummarybyConsulateId -s $server -e $eserver -d 1
      $dailyIPSummary  = GetESAcercsiSummarybyIP -s $server -e $eserver -d 1
      $weeklyConsulateSummary = GetESAcercsiSummarybyConsulateId -s $server -e $eserver -d 7
      $weeklyIPSummary  = GetESAcercsiSummarybyIP -s $server -e $eserver -d 7
      # $server  | convertto-json -compress -depth 2
      # $dailyConsulateSummary.Attack | convertto-json -compress -depth 2
      # $weeklyIPSummary.Attack  | convertto-json -compress -depth 2

      $resultData.Value.Attack = @{
          DailybyConsulate = $dailyConsulateSummary.Attack
          DailyDetail = $dailyIPSummary.Attack
          WeeklybyConsulate = $weeklyConsulateSummary.Attack
          WeeklyDetail =  $weeklyIPSummary.Attack
      }
     #logging -m "SaveSummary: Add Antivirus"
     $resultData.Value.Antivirus = @{
          DailybyConsulate = $dailyConsulateSummary.Antivirus
          DailyDetail =  $dailyIPSummary.Antivirus
          WeeklybyConsulate = $weeklyConsulateSummary.Antivirus
          WeeklyDetail =  $weeklyIPSummary.Antivirus
     }
    # logging -m "SaveSummary: Add Checkpoint"
     $resultData.Value.Checkpoint = @{
          DailybyConsulate = $dailyConsulateSummary.Checkpoint
          DailyDetail = $dailyIPSummary.Checkpoint
          WeeklybyConsulate = $weeklyConsulateSummary.Checkpoint
          WeeklyDetail =  $weeklyIPSummary.Checkpoint
     }

     # $resultData.Value.Attack | convertto-json -compress -depth 2
      return SaveResult -r $resultData

       }
     catch
     {

        logging -m "UpdateESSummaryResultFormated:" -l "Error"
        logging -m "$($server |ConvertTo-Json -compress)"
        logging -m "$($eserver |ConvertTo-Json -compress)"
        ExceptionLog($_)
     }
     return $null
    }
}
