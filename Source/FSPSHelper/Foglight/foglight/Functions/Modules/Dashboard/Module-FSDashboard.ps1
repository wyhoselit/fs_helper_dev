logging -m "$($PSCommandPath) version: 2020.0423.0810.042"


function GetAlertColor(
    [Parameter(Mandatory=$true)]
        [Alias('v')]
        [double] $value,
    [Parameter(Mandatory=$true)]
        [Alias('a')]
        [object] $alert,
    [Parameter(Mandatory=$false)]
        [Alias('c')]
        [object] $color = $Global:AlertColor
)
{
process{
    try{
        $result = $color.Unknown
        $thisV = [double] $value
        #logging -m "GetAlertColor: $thisV "
        if($alert.Critical -eq 0 -and $alert.Warning -eq 0 ){
          return @{
            IsAlert = $color.Info.isAlert
            IsMonitor = 1
            Alert = $color.Info.Name
            Color = $color.Info.Color
          }
        }
        if($thisV -gt $alert.Critical) {
          return @{
            IsAlert = $color.Critical.isAlert
            IsMonitor = 1
            Alert = $color.Critical.Name
            Color = $color.Critical.Color
          }}
        if($thisV -gt $alert.Warning) {
          return @{
            IsAlert = $color.Warning.isAlert
            IsMonitor = 1
            Alert = $color.Warning.Name
            Color = $color.Warning.Color
          } }
        # if($thisV -gt $alert.Info) {
        #   return @{
        #     Alert = "Info"
        #     Color = $color.Info
        #   }
        # }
        return @{
          IsAlert = $color.Info.isAlert
          IsMonitor = 1
          Alert = $color.Info.Name
          Color = $color.Info.Color
        }

       }
     catch
     {

        logErr( "GetAlertColor:" )
        logErr($value)
        logErr($alert)
        logErr($color)

     }
     return @{
       IsAlert = $color.Unknown.isAlert
       IsMonitor = 0
       Alert = $color.Unknown.Name
       Color = $color.Unknown.Color
     }
    }
}
