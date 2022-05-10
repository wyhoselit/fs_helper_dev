logging -m "$($PSCommandPath) version: 2020.0717-0831.020"


#acercsi account
$global:Foglight = @{
    Server = "https://localhost:8443/api/v1" # Enter Server Address
    AuthToken = "00f66b8d698ae4:d8a97f4b28673712ed5b4449" # Enter authToken.
    # https://localhost:58443/console/page/dbfpvxvxlm
    CurrentToken = $null
    History = @{
            Dir = "History"
            CleanDay = 30
        }
    Grouping = @{
        DailyByMin = 5
        DailyByHour = 4
        WeeklyByHour = 1
    }
    OutdateDay = 7
    Cache = @{
      default = 3600 # cache in seconds
      Performance = "$($global:Env.Cache)FoglightPerformance.json"
    }
    Metric = @{
        Performance = "$($global:Env.Root)\PerformanceCollect.csv"
    }
    Result = @{
      Folder = "$($global:Env.Root)"
    }
}
