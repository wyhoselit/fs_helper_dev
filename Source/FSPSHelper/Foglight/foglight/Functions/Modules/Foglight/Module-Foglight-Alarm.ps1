
logging -m "$($PSCommandPath) version: 2020.0825.0916.050"

Function GetSeverityColor(
  [Alias('s')]
  [int] $severity
  ,[Parameter(Mandatory=$false)]
  [Alias('c')]
  [object] $color = $Global:SeverityColor
){
  switch ($severity)
  {
    4 { #4Fatal
      return $color."$severity"
    }
    3 { #3Critical
      return $color."$severity"
    }
    2 { #2Warning
      return $color."$severity"
    }
    default {
      return @{
        Alert = "Unknown($severity)"
        Color = $color.Unknown
      }
    }
  }
}
Function GetCurrentAlarms(
   [Parameter(Mandatory=$false)]
  [Alias('s')]
  [object] $server = $global:Foglight
){
  process{
    try{
      $structureData = New-Object System.Collections.ArrayList

      $error = $false
      if($server.CurrentToken -eq $null){
        $token = getToken -s $server
      }
      else{
        logDebug("GetCurrentAlarms: reuse Token $($server.CurrentToken)")
        $token = $server.CurrentToken
      }
      if($token){
        try{
          $headers = @{
           'Accept' = 'application/json'
           'Access-Token' = "$token"
           }

            $path = "/alarm/current"
            $response = WebGet -s $server -h $headers -p $path
            if($response -eq $null -or $response -eq "null" -or $response.status -ne 1 ){

              logWarn ("GetCurrentAlarms: Response null?")
                logErr($response)
                return $null

            }
            else{
                if($response.data -eq 0 ) {
                  logWarn( "GetCurrentAlarms: No Data")
                  logWarn($response)
                  return $null;
                }
                LogInfo("GetCurrentAlarms: Return # $($response.data.count)")
                # if($getraw) {
                #   LogInfo("GetCurrentAlarms: Return Raw")
                $alarmHosts = getTopologybyIds -s $server -t $response.data.topologyObjectID
                #
                # $alarmHosts | Convertto-json
                # exit
                foreach($item in $response.data){
                  $itemName = $item.topologyObjectID
                  $itemHost = $item.topologyObjectID
                  $itemHostGroup = ""
                  $thisHost = $alarmHosts."$itemName"
                  if($thisHost){
                    $itemName = $thisHost.Name
                    $itemHost = $thisHost.DetailName
                    $itemHostGroup = $thisHost.HostGroup
                  }
                  if($global:hostsGroup[$item.topologyObjectID]){
                    # check item group and add to hostgroup
                    $itemHostGroup += ",$($global:hostsGroup[$item.topologyObjectID].HostGroup)"
                    $itemHostGroup  = ($itemHostGroup.Split(",",[System.StringSplitOptions]::RemoveEmptyEntries) |select -unique) -join ","
                  }

                  $thisSeverity = GetSeverityColor -s $item.severity
                  $null = $structureData.Add([PSCustomObject] @{

                    acknowledgedTime = $item.acknowledgedTime  # "acknowledgedTime": 0,
                    clearedTime = $item.clearedTime # "clearedTime": 0,
                    createdTime = [datetimeoffset]::FromUnixTimeMilliseconds($item.createdTime).ToLocalTime().toString("MM/dd HH:mm") # "createdTime": 1597938729925,
                    createdTimeOrg = [datetimeoffset]::FromUnixTimeMilliseconds($item.createdTime).ToLocalTime().toString("yyyy/MM/dd HH:mm") # "createdTime": 1597938729925,
                    id= $item.id # "id": "c6f413b2-b25c-4ae7-84b4-3ecd657d362f",
                    message = $item.message # "message": "Missing or Outdated VMware Tools.The VMware tools on virtual machine CDP7_20130809 are either out of date or not running (Not Installed).  It is recommended that the VMware tools be brought up to date to allow the collection of all relevant data.        ",
                    ruleId = $item.ruleId # "ruleId": "3152bcca-d62e-444a-a338-e26fb546e5f6",
                    ruleName = $item.ruleName # "ruleName": "VMW Virtual Machine VMware Tools",
                    severity = $item.severity # "severity": 2,
                    severityColor = $thisSeverity.Color
                    severityAlert = $thisSeverity.Name
                    sourceID = $item.sourceID# "sourceID": "3152bcca-d62e-444a-a338-e26fb546e5f6",
                    sourceName = $item.sourceName # "sourceName": "VMW Virtual Machine VMware Tools",
                    topologyObjectID = $item.topologyObjectID # "topologyObjectID": "9ccad4db-b70d-4349-b2bb-e2b939882476",
                    cleared = $item.cleared # "cleared": false,
                    acknowledged = $item.acknowledged # "acknowledged": false
                    Name = $itemName
                    DetailName = $itemHost
                    HostGroup = $itemHostGroup
                    })
                }

                if($structureData.count -ne $response.data.count){
                  logInf("GetCurrentAlarms: convert issue $($structureData.count) <> $($response.data.count)")
                }
                  return ( $structureData | sort @{Expression="severity";Descending=$true},@{Expression="createdTime";Descending=$true} )
                # }
            }
          }
            catch{
              logErr( "GetCurrentAlarms: Convert structureData Error" )
              # logErr($item.getType().fullname)
              # logErr( $item -isnot [System.Object] )
              logErr($item)
              logErr($hostDetail)
              ExceptionLog($_);
              # break;
              # exit
            }

      }

    }
    catch
     {
        logErr( "GetCurrentAlarms: Error" )
        ExceptionLog($_)
     }
  }
}
