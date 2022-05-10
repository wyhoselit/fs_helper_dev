logging -m "$($PSCommandPath) version: 2020.0812.0812.001"


$global:Env = @{
  Root = $PSScriptRoot +"\..\"
  Config = $PSScriptRoot +"\"
  Cache = $PSScriptRoot + "\..\Cache\"
  Log =  $PSScriptRoot + "\..\Log\"
}
