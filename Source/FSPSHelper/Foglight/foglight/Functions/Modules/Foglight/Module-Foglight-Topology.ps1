
logging -m "$($PSCommandPath) version: 2020.0813-0911.025"


Function getTopologybyIds(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        ,[Parameter(Mandatory=$false)]
        [Alias('i')]
        [object] $include
        ,[Parameter(Mandatory=$false)]
        [Alias('e')]
        [object] $exclude
        , [Parameter(Mandatory=$true)]
        [Alias('t')]
        [array] $topologyIds
        , [Parameter(Mandatory=$false)]
        [string] $localProperty = $null
)
{
Process{

        $error = $false
        if($server.CurrentToken -eq $null){
          $token = getToken -s $server
        }
        else{
          logDebug("getTopologybyIds: reuse Token $($server.CurrentToken)")
          $token = $server.CurrentToken
        }
        if($token){

            try{
              $headers = @{
               'Accept' = 'application/json'
               'Access-Token' = "$token"
               }
               ($topologyIds | get-unique) | foreach{
                 $allTopology += "Id=$($_)&"
               }
               $ids = $allTopology.trim('&')

               if(-not $ids){
                 logWarn("getTopologybyIds: no ids?")
                 logWarn($ids)
                 logWarn($topologyIds)
                 return $null
               }
                $path = "/topology/topologyIds?$ids&maxDepth=2&maxObjectCount=50000&showLinks=true"
                # https://www.quest.com/community/blogs/b/performance-monitoring/posts/foglight-rest-apis---topology-object-query-through-rest-apis

                if($include){
                  $path += "&includePropertyPatterns=$include"
                }
                else{
                  $path += "&includePropertyPatterns=controllingDomainRoot"
                }
                if($exclude){
                  $path += "&excludePropertyPatterns=$exclude"
                }
                else{
                    $path += "&excludePropertyPatterns=.*"
                }
                if($localProperty){
                  $path += "&showTopologyTypeLocalProperties=true"
                }

                $response = WebGet -s $server -h $headers -p $path
                if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 ){
                  logWarn ("getTopologybyIds: Response null?")
                  logWarn($response)
                  return $null

                }
                else{
                    if($response.data -eq 0 ) {
                      logWarn( "getTopologybyIds: No Data")
                      logWarn($response)
                      return $null;
                    }
                    $structureData = @{}  #New-Object System.Collections.ArrayList
                    # LogInfo("getTopology: Return # $($response.data.count)")
                    #
                    Foreach ($item in $response.data)
                    {
                      $thisId = $item
                      if(HaveValue($item.uniqueId)){
                        $thisId = $item.uniqueId
                      }
                      $thisHost = $item #"uniqueId": "2775c4a8-621e-4366-80d1-a9f05db4d7ad",
                                    # "name": "C:\\",

                      if($item.properties.controllingDomainRoot){ #"properties": {
                                                                  # "controllingDomainRoot": {
                        $thisHost = $item.properties.controllingDomainRoot #"uniqueId": "8940643d-0cb8-4523-bab5-2c62321f8107",
                                                                        #     "name": "WINDB"
                                                                        # }
                      }
                      $hostdetail =  GetHostDetail -s $server -h $thisHost
                      if(HaveValue($item.name)){
                        $hostdetail.Name = $item.name
                      }
                      if($hostdetail){
                       # $null = $structureData.Add([PSCustomObject]$hostdetail)
                       $structureData."$thisId" = $hostDetail
                      }
                      else{
                        logWarn("getTopologybyIds: Get Host Detail Error")
                        logWarn($thisHost)
                      }

                    }
                    return $structureData
                  }
              }
              catch{

                logErr($ids)
                logErr($topologyIds)
                ExceptionLog($_)
                return $null
              }
            }

    }
}


Function getTopology(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        ,[Parameter(Mandatory=$false)]
        [Alias('i')]
        [object] $include
        ,[Parameter(Mandatory=$false)]
        [Alias('e')]
        [object] $exclude
        , [Parameter(Mandatory=$true)]
        [Alias('t')]
        [string] $topology
        , [Parameter(Mandatory=$false)]
        [string] $localProperty = $null
)
{
Process{

        $error = $false
        if($server.CurrentToken -eq $null){
          $token = getToken -s $server
        }
        else{
          logDebug("getTopology: reuse Token $($server.CurrentToken)")
          $token = $server.CurrentToken
        }
        if($token){

            try{
              $headers = @{
               'Accept' = 'application/json'
               'Access-Token' = "$token"
               }

                $path = "/topology/$($topology)?maxDepth=2&maxObjectCount=50000&showLinks=true"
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
                  logWarn ("getTopology: Response null?")
                  logWarn($response)
                  return $null

                }
                else{
                    if($response.data -eq 0 ) {
                      logWarn( "getTopology: No Data")
                      logWarn($response)
                      return $null;
                    }
                    # LogInfo("getTopology: Return # $($response.data.count)")
                    return $response.data
                  }
              }
              catch{
                logInfo($item.properties."$topology".getType().fullname)
                logInfo($item.properties."$hostid")
                logINfo($hostUniqueId)
                logInfo($hostname)
                logInfo($hostType)
                exit;
              }
            }

    }
}



Function getTopologyObject(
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
        [string] $topology
        , [Parameter(Mandatory=$false)]
        [string] $localProperty = $null
        , [Parameter(Mandatory=$false)]
        [string] $maxDepth = 0
)
{
Process{

        $error = $false
        if($server.CurrentToken -eq $null){
          $token = getToken -s $server
        }
        else{
          logDebug("getTopologyObject: reuse Token $($server.CurrentToken)")
          $token = $server.CurrentToken
        }
        if($token){

            try{
              $headers = @{
               'Accept' = 'application/json'
               'Access-Token' = "$token"
               }
                $path = "/topology/query?maxDepth=$($maxDepth)&maxObjectCount=50000&showLinks=true"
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
                # https://www.quest.com/community/blogs/b/performance-monitoring/posts/foglight-rest-apis---topology-object-query-through-rest-apis
                # {"queryText":"!Host where name=:name","params":[{"name":"name","value":"zhuvmwerp2571"}]}

                $body = @{
                  queryText ="!TopologyObject"
                  caseSensitive = $false
                  params = @(
                    @{
                      name = "name"
                      value = "%"
                    }
                    , @{
                      name = "type"
                      value = "host"
                    }
                  )
                  queryTopologyObjects= $false
                  requiresCoherentResults= $true
                  scopingTopologyObjectId = $null
                  transactionTimestampMillis = $null
                  timeRangeStartTime = $null
                  timeRangeEndTime = $null
                  timeRangeGranularity = $null
                  timeRangeMaxPoints = $null
                }

                $response = WebPost -s $server -h $headers -p $path -b $body
                if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 ){
                  logWarn ("getTopologyObject: Response null?")
                  logWarn($response)
                  return $null

                }
                else{
                    if($response.data -eq 0 ) {
                      logWarn( "getTopologyObject: No Data")
                      logWarn($response)
                      return $null;
                    }
                    # LogInfo("getTopology: Return # $($response.data.count)")
                    return $response.data
                  }
              }
              catch{
                logErr("getTopologyObject: Error")
                ExceptionLog($_)
                exit;
              }
            }

    }
}
