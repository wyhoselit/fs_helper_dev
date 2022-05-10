
logging -m "$($PSCommandPath) version: 2020.0717.0916.090"

$global:hostsGroup = $null
$global:hostsGroupChanged = $false
$global:hostGroupJson = $global:Env.Cache +"hostsGroup.json"

Function GethostsGroup(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight

){
  process{

    # logInfo(GetFileAgeInSec($global:hostGroupJson))
    # exit

    if($global:hostsGroup -ne $null)
    {
       # logInfo("GethostsGroup: hostsGroup already have")
      return $global:hostsGroup
    }

    try{

      # $cacheAge = GetFileAgeInSec($global:hostGroupJson)
      #   if($cacheAge -lt $server.Cache ){
      #     # logInfo($cacheAge.getType().fullname)
      #       logInfo("GethostsGroup: hostsGroup return from cache $($cacheAge) <$($server.Cache)")
      #     $cache =  (Get-Content $global:hostGroupJson -Raw) | ConvertFrom-Json
      #     # Convert the PSCustomObject back to a hashtable
      #     $hostsGroup = @{}
      #     # https://stackoverflow.com/questions/3740128/pscustomobject-to-hashtable
      #     $cache.psobject.properties | Foreach { $hostsGroup[$_.Name] = $_.Value }
      #
      #     # logInfo($hostsGroup)
      #     # logInfo("$($hostsGroup.getType())")
      #     # logInfo($hostsGroup["458bb5f7-a5c2-46ec-9961-cb977ece40be"])
      #       $global:hostsGroup = $hostsGroup
      #      return $hostsGroup
      #    }
         # ,alarm.*
         $allCategory = getTypes -s $server -t "FSMCategory" -getraw $true -i "applicationComponents,detail,alarm.*" -e ".*"
        $category = GetArrayFromQuery -d ( $allCategory | where-Object {$_.Name -Match "Dashboard_.*"})
        $global:hostsGroup = @{}
        # logINfo($hostsGroup.getType().fullname)
        Foreach ($item in $category)
        {
          # get alarm

          # logInfo($item.name)
          Foreach ($thishost in $item.properties.applicationComponents)
          {
            try{
              if($thisHost -is [string]){
                if($global:hostsGroup[$thisHost]) {
                  $global:hostsGroup[$thisHost].HostGroup += ",$($item.name)"
                  $global:hostsGroup[$thisHost].HostGroup = ($global:hostsGroup[$thisHost].HostGroup.Split(",",[System.StringSplitOptions]::RemoveEmptyEntries) |select -unique) -join ","

                }else{
                  logInfo("GethostsGroup: $($thisHost) is string?? and skip")

                }
                continue
              }

              $thisGroup = $item.name

              # logInfo("GethostsGroup: type =$($thisHost.getType().fullname )")
              $thisDetail =  ParseHostType -t $thishost

              # logInfo($thisDetail)
              # exit
              if($global:hostsGroup["$($thisDetail.Id)"] ){
                $thisGroup += "," + $global:hostsGroup["$($thisDetail.Id)"].HostGroup
              }
              if($global:hostsGroup["$($thisDetail.DetailId)"]){
                  $thisGroup += "," + $global:hostsGroup["$($thisDetail.DetailId)"].HostGroup
              }

              $thisDetail.HostGroup = ($thisGroup.Split(",",[System.StringSplitOptions]::RemoveEmptyEntries) |select -unique) -join ","

              $global:hostsGroup["$($thishost.uniqueId)"] = $thisDetail
              if($thisDetail.DetailId){
                $global:hostsGroup["$($thisDetail.DetailId)"] = $thisDetail
              }
            }
            catch{
              logErr("GethostsGroup: Error")
              logErr($item.properties.hosts)
              logErr($thishost)
              ExceptionLog($_)
              exit
            }

          }
        }

        # logINfo($hostsGroup.getType().fullname)

        # $global:hostsGroup =$hostsGroup

        # logInfo($global:hostsGroup["458bb5f7-a5c2-46ec-9961-cb977ece40be"])
        # logInfo("$($hostsGroup.getType().fullname)")

        # logInfo("$($hostsGroup| convertto-json)")
        # SaveResult -r $hostsGroup -f $global:hostGroupJson
        return $global:hostsGroup
        # logInfo($hostsGroup)
    }
    catch{
      logErr("GethostsGroup: Error")
      ExceptionLog($_)
      exit
    }
    logInfo("GetHostsGroup: End")
    exit
  }
}
