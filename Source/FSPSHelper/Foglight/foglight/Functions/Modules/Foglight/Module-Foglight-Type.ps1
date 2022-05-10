
logging -m "$($PSCommandPath) version: 2020.0724.0916.080"

Function getTypes(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        ,[Parameter(Mandatory=$false)]
        [Alias('i')]
        [object] $include
        ,[Parameter(Mandatory=$false)]
        [Alias('e')]
        [object] $exclude
        , [Parameter(Mandatory=$false)]
        [Alias('t')]
        [object] $type = "Host"
        , [Parameter(Mandatory=$false)]
        [Alias('h')]
          [string] $getHostPropertyName= "Host"
        , [Parameter(Mandatory=$false)]
        [bool] $getraw = $false
        , [Parameter(Mandatory=$false)]
        [string] $localProperty = $null
)
{
Process{
        #logging -m "getAcercsiVPN: starttime=$($lasttime)"
        $structureData = New-Object System.Collections.ArrayList

        $error = $false
        if($server.CurrentToken -eq $null){
          $token = getToken -s $server
        }
        else{
          logDebug("getTypes: reuse Token $($server.CurrentToken)")
          $token = $server.CurrentToken
        }
        if($token){

            try{
              $headers = @{
               'Accept' = 'application/json'
               'Access-Token' = "$token"
               }

                $path = "/type/$($type)/instances?maxDepth=2&maxObjectCount=50000&showLinks=true"
                # https://www.quest.com/community/blogs/b/performance-monitoring/posts/foglight-rest-apis---topology-object-query-through-rest-apis
                if($include){
                  $path += "&includePropertyPatterns=controllingDomainRoot,detail,alarm.*,$include"
                }
                if($exclude){
                  $path += "&excludePropertyPatterns=$exclude"
                }
                if($localProperty){
                  $path += "&showTopologyTypeLocalProperties=true"
                }
                $response = WebGet -s $server -h $headers -p $path
                if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 ){

                  logWarn ("getTypes: Response null?")
                    logWarn($response)
                    return $null

                }
                else{
                    if($response.data -eq 0 ) {
                      logWarn( "getTypes: No Data")
                      logWarn($response)
                      return $null;
                    }
                    LogInfo("getTypes: Return # $($response.data.count)")
                    if($getraw) {
                      LogInfo("getTypes: Return Raw")
                      #2020-09-18
                      return GetArrayFromQuery($response.data)
                    }
                    if( IsNullOrWhiteSpace($getHostPropertyName)){
                      $getHostPropertyName = "controllingDomainRoot"
                    }

                    $allHosts = $response.data | select {$_.properties."$getHostPropertyName"} |sort-object


                    Foreach ($item in $response.data)
                    {

                      try{
                          if($item -eq $null -or $item.properties -eq $null){
                            continue;
                          }
                          $hostTopology = $item.properties."$getHostPropertyName"
                          if($item.properties.controllingDomainRoot -and $item.properties.controllingDomainRoot -is [object]){
                            if($item.properties.controllingDomainRoot.uniqueId -eq $hostTopology){
                              $hostTopology = $item.properties.controllingDomainRoot
                            }
                          }
                          $hostDetail = GetHostDetail -s $global:Foglight -h $hostTopology

                          $thisGroup = $hostDetail.hostGroup
                          if($global:hostsGroup[$item.uniqueId]){
                            # check item group and add to hostgroup
                            $thisGroup += ",$($global:hostsGroup[$item.uniqueId].HostGroup)"
                            $thisGroup  = ($thisGroup.Split(",",[System.StringSplitOptions]::RemoveEmptyEntries) |select -unique) -join ","
                          }

                          if($hostDetail){
                            $null = $structureData.Add(@{
                                Id =  $item.uniqueId
                                Name = $item.Name
                                DetailId = $hostDetail.DetailId
                                DetailName = $hostDetail.detailName
                                Type = $hostDetail.Type
                                HostId= $hostDetail.HostId
                                Host= $hostDetail.Host
                                HostType= $hostDetail.HostType
                                HostGroup = $thisGroup
                                alarmTotalCount = $hostDetail.alarmTotalCount
                                alarmFatalCount = $hostDetail.alarmFatalCount
                                alarmCriticalCount = $hostDetail.alarmCriticalCount
                                alarmWarningCount = $hostDetail.alarmWarningCount
                                alarmAggregateFatalCount = $hostDetail.alarmAggregateFatalCount
                                alarmAggregateTotalCount = $hostDetail.alarmAggregateTotalCount
                                alarmAggregateCriticalCount = $hostDetail.alarmAggregateCriticalCount
                                alarmAggregateWarningCount = $hostDetail.alarmAggregateWarningCount
                              });
                          }
                          else{
                            //need to check
                            $hostDetail =  ParseHostType -t $item
                            $null = $structureData.Add(@{
                                Id =  $item.uniqueId
                                Name = $item.Name
                                DetailId = $hostDetail.DetailId
                                DetailName = $hostDetail.detailName
                                Type = $hostDetail.Type
                                HostId= $hostDetail.HostId
                                Host= $hostDetail.Host
                                HostType= $hostDetail.HostType
                                HostGroup = $hostDetail.hostGroup
                                alarmTotalCount = $hostDetail.alarmTotalCount
                                alarmFatalCount = $hostDetail.alarmFatalCount
                                alarmCriticalCount = $hostDetail.alarmCriticalCount
                                alarmWarningCount = $hostDetail.alarmWarningCount
                                alarmAggregateFatalCount = $hostDetail.alarmAggregateFatalCount
                                alarmAggregateTotalCount = $hostDetail.alarmAggregateTotalCount
                                alarmAggregateCriticalCount = $hostDetail.alarmAggregateCriticalCount
                                alarmAggregateWarningCount = $hostDetail.alarmAggregateWarningCount

                              });
                          }
                      }
                      catch{
                        logErr( "getTypes: $($type)/Hostid: $($getHostPropertyName) Convert structureData Error" )
                        # logErr($item.getType().fullname)
                        # logErr( $item -isnot [System.Object] )
                        logErr($item)
                        logErr($hostDetail)
                        ExceptionLog($_);
                        #2020-09-21
                          logErr( "==============================getTypes:==============================")
                        # break;
                        # exit
                      }


                    }
                    if($structureData.Count -eq 0){
                      logWarn("getTypes: convert to structureData error? $($getHostPropertyName)")
                      logWarn($response.data)
                       # exit
                    }
                 logInfo("getTypes: return structureData $($structureData.Count)")

                 return (GetArrayFromQuery -d $structureData) # | ConvertFrom-Json
               }
            }
            catch
             {
               $error = $true

               # Write-Host "Catch End"
                logErr( "getTypes: $($type) Error" )
                logErr("token[$token]")
                ExceptionLog($_)
                 # exit
             }


        }
        else
        {
          logErr( "getMetric: token Empty? [$token]")
        }
        return $structureData;
    }
}
