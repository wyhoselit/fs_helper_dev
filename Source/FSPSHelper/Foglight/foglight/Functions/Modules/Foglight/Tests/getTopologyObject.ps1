$global:debug = $Args[0]
foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\..\..\..\..\" -Recurse -Include "Fs-Helper.ps1"))
{

    . $module
    logInfo( "Load $module")
}


$object = getTopologyObject -s $global:Foglight
SaveResult -r $object -f "$PSScriptRoot/TopologyObject.json"

$object.count


    Get-ChildItem -Path "$PSScriptRoot/Objects" -Include * -File -Recurse | foreach { $_.Delete()}

#
# foreach($o in ($object|select -First 10)){
#   logInfo($o)
# }
# Foreach ($o in ($object|select -First 10))
# Foreach ($type in $object | group-object -Property {$_.links._link_to_type_} )
# {
# $type
# }
# foreach ($type in $object | group-object -Property {$_.links._link_to_type_} ){
#   $firstId = $type.Group[0].uniqueId
#   "$($type.Name), $($type.Count), $($firstId)" |   Out-FileUtf8NoBom "Objects/ToplogyObject-AllType.csv" -Append
# }

Foreach ($o in ($object | sort -Property {$_.links._link_to_type_}))
{
  try{

    if($o.links._link_to_type_){
      $type = $o.links._link_to_type_.replace("/type/","")
      if($lastType -ne $type){
        write-host $type
          "$($type)|$($o.uniqueId)|$($o.name)" |   Out-FileUtf8NoBom "Objects/AllTypeIndex.csv" -Append
      }

      $lastType = $type
      "$($o.uniqueId),$($o.name),$($type)" |   Out-FileUtf8NoBom "Objects/ToplogyObject-$($type).csv" -Append
    }
    else{
      "$o" |   Out-FileUtf8NoBom "Objects/ToplogyObject-Empty.csv" -Append
  #     # logErr($o)
  #     # exit
    }
  }
  catch{
    # logErr($o)
    logErr($_)
    exit
  }

}
#
# $types |where Host -Match "^192.168.*" |convertTo-Json
# # $global:hostGroup |convertto-Json
#
# $global:hostGroup["f93a4d7a-bdd6-4ff5-9311-705aedb7e414"]
write-host "Done"
exit
