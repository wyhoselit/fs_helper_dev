
logging -m "$($PSCommandPath) version: 2020.0918.0918.010"

Function GetCurrentTasks(
   [Parameter(Mandatory=$false)]
  [Alias('s')]
  [object] $server = $global:Foglight
  , [Parameter(Mandatory=$false)]
  [string] $timeRangeHour = 24
  , [Parameter(Mandatory=$false)]
  [object] $color = $global:AlertColor
){
  process{
    try{
      $structureData = New-Object System.Collections.ArrayList
      $serverData = New-Object System.Collections.ArrayList
      $error = $false
      if($server.CurrentToken -eq $null){
        $token = getToken -s $server
      }
      else{
        logDebug("GetCurrentTasks: reuse Token $($server.CurrentToken)")
        $token = $server.CurrentToken
      }
      if($token){
        try{
          $headers = @{
           'Accept' = 'application/json'
           'Access-Token' = "$token"
           }
           $topologyData = getTypes -s $server -t "RRCore" -h "host" -getRaw $true

           # if($global:hostsGroupChanged)
           # {
           #   SaveResult -r $global:hostsGroup -f $global:hostGroupJson
           #   $global:hostsGroupChanged = $false
           # }
           if(!$topologyData.count)
           {
             logWarn("GetCurrentTasks: cannot get topologyData? $($topologyData.count)")
             logWarn($topologyData)
              return $structureData
           }

           Foreach ($item in $topologyData)
           {
             $id = $item.uniqueId
             $name = $item.name

             $path = "/topology/$($id)/jobs/latest?maxObjectCount=10000&maxDepth=2"
             # call last task
             $response = WebGet -s $server -h $headers -p $path

             if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 ){

               logWarn ("GetCurrentTasks: Response null?")
                 logErr($response)
                 return $null

             }
             $taskRaw = $response.data.properties.value

             $thisday = (Get-Date).AddHours(-1* $timeRangeHour)
             # $thisday
             $failedList = $taskRaw | where {($_.properties.status -eq "Failed" -and ([datetime]$_.properties.endtime -ge $thisday) ) }

             $thiscolor = $color.OnLine
             $thisFailed = $failedList.Count
             if($thisFailed -gt 0){
               $thiscolor = $color.Critical
             }
              LogInfo("GetCurrentTasks: Return # $($taskRaw.count) failedList in $($timeRangeHour)H #$($failedList.count)")
             #2020-09-21
             $null = $serverData.Add([PSCustomObject]@{
                Id = $item.uniqueId
                Name = $Item.Name
                Failed = $thisFailed
                AlertColor =  $thiscolor.Color
                Alert = $thiscolor.Name
                IsAlert = $thisFailed
               })

             Foreach ($item in $failedList)
             {
               # [datetime]$item.properties.endtime
               $null = $structureData.Add([PSCustomObject]@{
                  Name = $name
                  Id = $id
                  StarTime = [datetime]$item.properties.startTime #"startTime": "2020-09-14 17:02:19.18",
                  EndTime = [datetime]$item.properties.endtime  #"endTime": "2020-09-14 17:02:19.18",
                  Summary = $item.properties.summary # "summary": "Persist deduplication cache for WIN-VUC6CDRGGLR",
                  JobType = $Item.properties.JobType  # "jobType": "PersistDedupeCacheJob",
                  Status = $item.properties.status # "status": "Succeeded",
                  AlertColor =  $color.Critical.Color
                  Alert = $color.Critical.Name
                  IsAlert = $color.Critical.IsAlert
                  # "workUnit": "none",
                  # "searchEndTime": "2020-09-14 23:51:16.705",
                  # "totalWork": "0.0",
                  # "jobId": "f31f80dc-60d2-4ff7-89cb-0fccc3fc2a19",
                  # "core": {
                  #     "uniqueId": "6007288b-5005-4df8-9680-e308a1f94565",
                  #     "name": "WIN-VUC6CDRGGLR"
                  # },
                  # "searchBeginTime": "2020-09-14 00:00:00.0",
                  # "uniqueId": "/anonymous/aad279a7-4288-491d-b275-07a9001256d4",
                  # "elapsedTime": "0.0"
                 })
             }
           }
           # $structureData
           #2020-09-21
            return @{
                ServerList = (GetArrayFromQuery -d $serverData)
                FailedList = (GetArrayFromQuery -d $structureData)
              }
          }
            catch{
              logErr( "GetCurrentTasks: Convert structureData Error" )

              ExceptionLog($_);
              logErr( "===================GetCurrentTasks: Convert structureData Error=====================" )
              # break;
              # exit
            }

      }

    }
    catch
     {
        logErr( "GetCurrentAlarms: Error" )
        ExceptionLog($_)
        logErr( "=====================GetCurrentAlarms: Error=====================" )
     }
  }
}
