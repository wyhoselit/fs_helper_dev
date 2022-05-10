logging -m "$($PSCommandPath) version: 2020.04.16.001"


#Elastic Setting
$global:ElasticSearch = @{
    Server = "http://localhost:9200" # Enter Server Address
    Index = @{
        History = @{
            prefix = "acercsihistory-" #only low char
            keepDays = 30
          }
        Raw = @{
            prefix = "acercsiraw-" #only low char
            keepDays = 1
          }
    }
}
