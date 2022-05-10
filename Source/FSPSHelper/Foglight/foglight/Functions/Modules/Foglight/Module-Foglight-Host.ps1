
logging -m "$($PSCommandPath) version: 2020.08.28-0911.022"

Function GetHostbyIds(
   [Parameter(Mandatory=$false)]
  [Alias('s')]
  [object] $server = $global:Foglight,
  [Parameter(Mandatory=$true)]
  [Alias('h')]
  [array] $allHosts
)
{
  $allHosts.getType()
 $allHosts.Count
 $t = GethostsGroup -s $server
 # $t.keys
 # $t.keys.Count
 # $currentHosts = $t.keys
 # $needGet = $allHosts | $currentHosts where { -notcontains $_}
 # $needGet.Count
 #
 # $needGet
 # ($t.keys).getTsype()
 $currentHosts = ($t.Keys | % ToString)
 $currentHosts.count

 # $compare = Compare-Object -ReferenceObject $currentHosts -DifferenceObject $allHosts -PassThru
 # https://stackoverflow.com/questions/6368386/comparing-two-arrays-get-the-values-which-are-not-common/35872835
 $compare = [string[]][Linq.Enumerable]::Except($allHosts, $currentHosts)

 $compare.Count
 $compare
 exit
}
Function GetHostDetail(
   [Parameter(Mandatory=$false)]
  [Alias('s')]
  [object] $server = $global:Foglight,
  [Parameter(Mandatory=$true)]
  [Alias('h')]
  [object] $hosttopology
){
  process{
    try{
      if($hosttopology -is [string]){
        #host is string already have or need to get again
        $hostUniqueId = $hosttopology

      }
      else{
        $hostUniqueId = $hosttopology.uniqueId
      }
      $hostsGroup = GethostsGroup -s $server

      # logInfo("GetHostDetail: hostsGroup #$(GetPropertyCount($hostsGroup))" )

      if($hostsGroup[$hostUniqueId]){
        return $global:hostsGroup[$hostUniqueId]
      }else{


        if($hosttopology -is [string]){
          $hostUniqueId =  $hosttopology

          #call topology detail
          # must call multiid
           $topology = getTopology -s $server -t $hostUniqueId
           if($topology -eq $null){
             logWarn("GetHostDetail: cannot get $hostUniqueId")
             # exit
             return [PSCustomObject]@{
                Type = "NA"
                Host = $hostUniqueId
                HostId = $hostUniqueId
                DetailId = "NA"
                DetailName = $host
                HostGroup = ""
                HostType = "NA"
                Name = $hostUniqueId
                alarmTotalCount = 0
                alarmFatalCount = 0
                alarmCriticalCount = 0
                alarmWarningCount = 0
                alarmAggregateFatalCount = 0
                alarmAggregateTotalCount = 0
                alarmAggregateCriticalCount = 0
                alarmAggregateWarningCount = 0
                # Id = $hostUniqueId
             }
           }
        }
        else{
          # Get from call object? or recall getTopology??
          $topology = $hosttopology
          $hostUniqueId = $topology.uniqueId
        }
        if($topology -is [string]){
          logWarn("GetHostDetail: $topology is string")
          exit
        }
        #Get Info from $topology object
        $thisHost =  ParseHostType -t $topology
        # logInfo("GetHostDetail: Add $($thisHost.hostname)")
        #save in cache
        $global:hostsGroup[$hostUniqueId] = $thisHost
        if($detailId){
          $global:hostsGroup[$detailId] = $thisHost
        }

        # //save current hostsGroup
        # $global:hostsGroupChanged = $true;
        return [PSCustomObject] $thisHost
      }


    }
    catch
     {
        logErr( "GetHostDetail: $($type) Error" )
        logErr("token[$token]")
        ExceptionLog($_)
        exit
     }
  }
}

function ParseHostType(
 [Parameter(Mandatory=$true)]
  [object] $topology
)
{
  try{

    if($topology -is [string]){
      # logWarn("ParseHostType: string ??")
      # logWarn($topology)
      if($global:hostsGroup[$topology]){

        return $global:hostsGroup[$topology]
      }else{
        logWarn("ParseHostType: $topology is string and need to call api")
        exit
      }

    }
    $hostUniqueId = $topology.uniqueId
    # logInfo("ParseHostType: for $hostUniqueId")

    $name = $topology.Name
    $hostname = $name
    $detailName = $name
    #current object type
    $hostType = $topology.links."_link_to_type_"

    $detailId = $null
    <#  {
      "properties": {
    #>
    if($topology.properties.detail){
      <#
      "detail": [
              {
                  "uniqueId": "c67d6ce7-dbdd-4009-85d6-a11ebe4cb49a",
                  "name": "CV_Index_Node2",
                  "links": {
                      "_link_to_type_": "/type/ChargebackDeletedHost",
                      "_link_to_self_": "/topology/c67d6ce7-dbdd-4009-85d6-a11ebe4cb49a"
                  }
              }
          ]
      #>

      # logInfo($topology.properties.detail[0])
      if($topology.properties.detail[0] -is [string])
      {
        $detailHost=  GetHostDetail -s $server -h $topology.properties.detail[0]
        $hostType = $detailHost.hostType
        $detailId = $detailHost.Id
        $detailName = $detailHost.Name
      }
      else{

        $hostType = $topology.properties.detail[0].links."_link_to_type_"

        $detailId = $topology.properties.detail[0].uniqueId
        $detailName = $topology.properties.detail[0].Name
      }
    }

    $hostType = $hostType.Replace("/type/","")
    return  @{
      Type = $topology.links."_link_to_type_"
      HostId = $hostUniqueId
      Host = $hostname
      DetailId = $detailId
      DetailName = $detailName
      HostGroup = $thisGroup
      HostType = $hostType
      Name = $name
      alarmTotalCount = $topology.properties.alarmTotalCount  # "alarmTotalCount": "0",
      alarmFatalCount = $topology.properties.alarmFatalCount  # "alarmFatalCount": "0",
      alarmCriticalCount = $topology.properties.alarmCriticalCount  # "alarmCriticalCount": "0",
      alarmWarningCount = $topology.properties.alarmWarningCount # "alarmWarningCount": "0"
      alarmAggregateFatalCount = $topology.properties.alarmAggregateFatalCount  # "alarmAggregateFatalCount": "0",
      alarmAggregateTotalCount = $topology.properties.alarmAggregateTotalCount  # "alarmAggregateTotalCount": "0",
      alarmAggregateCriticalCount = $topology.properties.alarmAggregateCriticalCount  # "alarmAggregateCriticalCount": "0",
      alarmAggregateWarningCount = $topology.properties.alarmAggregateWarningCount  # "alarmAggregateWarningCount": "0",
      # Id = $hostUniqueId
    }

  }
  catch
   {
      logErr( "ParseHostType: Error" )
      logErr($topology)
      ExceptionLog($_)
      exit
   }
  return @{
       Type = "NA"
       Host = $hostUniqueId
       DetailId = "NA"
       DetailName = $host
       HostGroup = ""
       HostType = "NA"
       Name = $hostUniqueId
       HostId = $hostUniqueId
       # Id = $hostUniqueId
  }

}
