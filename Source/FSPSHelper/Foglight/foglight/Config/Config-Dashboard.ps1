# Variables
logging -m "$($PSCommandPath) version: 2020.0724-0901.020"

$global:AlertColor = @{
    Critical = @{
      Name = "Critical"
      Color = "#FF0000"
      IsAlert = 2
      }
    Warning = @{
      Name = "Warning"
      Color = "#FFE400"
      IsAlert = 1
      }
    Info = @{
      Name = "Info"
      Color = "#7CFC00"
      IsAlert = 0
      }
    OnLine = @{
      Name = "OnLine"
      Color = "#7CFC00"
      IsAlert = 0
      }
    Unknown = @{
      Name = "Unknown"
      Color = "#808080"
      IsAlert = 1
      }
}

$global:SeverityColor = @{
    Fatal = @{
      isAlert = 4
      Name = "Fatal"
      Color = "#FF0000" #4
      }
    "4" = @{
      isAlert = 4
      Name = "Fatal"
      Color = "#FF0000" #4
      }
    Critical = @{
      isAlert = 4
      Name = "Critical"
      Color = "#FF5733" #3
      }
    "3" = @{
      isAlert = 4
      Name = "Critical"
      Color = "#FF5733" #3
      }
    Warning = @{
      isAlert = 2
      Name = "Warning"
      Color = "#FFC300" #2
      }
    "2" = @{
      isAlert = 2
      Name = "Warning"
      Color = "#FFC300" #2
      }
    Unknown = @{
      isAlert = 1
      Name = "Unknown"
      Color = "#808080"
      }
}

$global:Monitor = @{
  Performance = @{
    Default = @{
      Critical = " val > 95 "
      Warning = " val > 90 "
    }
  }
  ## 2020-09-21
  Task = @{
    AgeInHours = 24
  }
  HealthBeat = @{
      AgeInHours = 1
      Opacity = 0.6
      Color = "#000000"
      AlertColor = $global:AlertColor.Unknown
  }
}
