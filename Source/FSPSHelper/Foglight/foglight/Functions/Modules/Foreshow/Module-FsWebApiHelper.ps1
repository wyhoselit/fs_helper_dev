
logging -m "$($PSCommandPath) version: 2020.0721.0721.006"


Function WebGet(
        [Parameter(Mandatory=$false)]
       [Alias('s')]
       [object] $server = $global:Foglight
       ,[Parameter(Mandatory=$false)]
       [Alias('h')]
       [object] $headers = $null
       ,[Parameter(Mandatory=$true)]
       [Alias('p')]
       [string] $path
)
{
  return WebApiHelper -s $server -h $headers -p $path
}

Function WebPost(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        ,[Parameter(Mandatory=$false)]
        [Alias('h')]
        [object] $headers = $null
        ,[Parameter(Mandatory=$true)]
        [Alias('p')]
        [string] $path
        ,[Parameter(Mandatory=$false)]
        [Alias('t')]
        [string] $contentType = 'application/json; charset=utf-8'
        ,[Parameter(Mandatory=$false)]
        [Alias('b')]
        [PSObject] $body
)
{
  return WebApiHelper -s $server -h $headers -m "POST" -p $path -t $contentType -b $body
}

Function WebApiHelper(
         [Parameter(Mandatory=$false)]
        [Alias('s')]
        [object] $server = $global:Foglight
        ,[Parameter(Mandatory=$false)]
        [Alias('h')]
        [object] $headers = $null
        ,[Parameter(Mandatory=$false)]
        [Alias('m')]
        [string] $method = "GET"
        ,[Parameter(Mandatory=$true)]
        [Alias('p')]
        [string] $path
        ,[Parameter(Mandatory=$false)]
        [Alias('t')]
        [string] $contentType = 'application/json; charset=utf-8'
        ,[Parameter(Mandatory=$false)]
        [Alias('b')]
        [object] $body
)
{
  Process{

    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true} ;
    $starttime = (Get-Date)
    # https://lukemerrett.com/getting-started-with-elasticsearch/
    # https://qbox.io/blog/elasticsearch-aggregations
# https://n3wjack.net/2018/09/30/querying-elasticsearch-with-powershell-with-a-little-help-from-kibana/
    # https://talkcloudlytome.com/posting-metrics-to-the-elk-stack-via-rest-api/
    # https://stackoverflow.com/questions/29545025/whats-the-best-way-to-post-data-to-elastic-search-using-powershell
    try{
      if(!$server.Server){
        logWarn("WebApiHelper: no server setting Passed")
        if($server){
          logWarn($server)
        }
        return $null
      }
      if($headers -eq $null)
      {
        $headers = @{
        'Content-Type' = $contentType;
      }

      }
      # write-host "$($body.getType())"
      if($body -and $contentType -eq "application/json; charset=utf-8"){
        # $body -is [string]
        # $post_body_json = ""
          if($body -is [string]){
            $post_body_json = $body
          }else{
            $post_body_json = [PSObject]$body | ConvertTo-Json  -Compress -depth 20
          }
          # https://github.com/itglue/powershellwrapper/issues/12
          # fixed utf-8
          logDebug("fixed utf8 $post_body_json")
          $post_body_json = [System.Text.Encoding]::UTF8.GetBytes($post_body_json)
      }
      else{

        $post_body_json = ""
        if($body){
          $post_body_json = $body
        }
      }

        $requestUrl = "$($server.Server)/$($path.TrimStart('/'))"
        logInfo( "WebApiHelper: $($method) $($requestUrl)")

      if($method -eq "GET"){
        $response = Invoke-RestMethod $requestUrl -Method $method -Headers $headers

      }else{
        # logInfo("requestUrl: $requestUrl")
        # logInfo($post_body_json)
        # logInfo("contentType: $contentType")
        $response = Invoke-RestMethod $requestUrl -Method $method -Headers $headers -Body $post_body_json  -ContentType $contentType
      }
      $endtime = Get-Date
      $executetime = ($endtime - $starttime).TotalSeconds
      if($executetime -gt 1){
        logInfo("WebApiHelper: $($requestUrl) $($method) response time $($executetime) sec")
      }

      if($response){
        return $response
      }
    }
    catch{
      logErr("WebApiHelper: Error")
      logErr($server)
      logErr( "path: $path" )
      logErr("method: $method")
      logErr("contentType: $contentType")
      # if($body -is [string]){

        logErr($body)
      # }else{
      #   logging -m "body: $($body|convertto-json)" -l "Error"
      # }
      ExceptionLog($_);
      logErr("=============================WebApiHerlper==========================")
    }
    return $null
  }
}
