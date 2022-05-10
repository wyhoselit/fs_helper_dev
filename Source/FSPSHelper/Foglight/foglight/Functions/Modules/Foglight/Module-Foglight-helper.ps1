
logging -m "$($PSCommandPath) version: 2020.0717.0911.066"

$global:Cache.Foglight = @{}

$currentToken = $null

Function getUser(
         [Parameter(Mandatory=$true)]
        [Alias('s')]
        [object] $server ,
        [Parameter(Mandatory=$false)]
        [Alias('t')]
        [object] $lasttime
)
{
    Process{
        #logging -m "getAcercsiVPN: starttime=$($lasttime)"
        #$structureData = New-Object System.Collections.ArrayList

        $error = $false
        $token = getToken -s $server
        if($token){

            try{
                $baseApiUri = "{0}/user/current"
                $thisUrl = $baseApiUri -f $server.Server
                if( $token -eq "demo"){
                    $thisUrl = "http://localhost/foglight/demo.json";
                }
                logDebug( "getUser: Call [$thisUrl]")

               $headers = @{
                'Accept' = 'application/json'
                'Access-Token' = "$token"
                }
               logInfo("getUser: request $requestBodyAsQuery")
                $response = Invoke-RestMethod $thisUrl -Headers $headers  -Method Get


                if($response -eq $null -or $response -eq "null"){
                  # $thisRaw = @{
                  #   request = $requestBodyAsQuery
                  #   Response = ($response|Convertto-json -compress -depth 5)
                  # }
                  # if(SaveRawData -d $thisRaw ){
                  #
                  # }else{
                  #   $error = $true;
                  # }
                 logWarn ("getUser: Response null?")
                    logWarn($response)
                    return $null

                }
                else{
                    if($response.data -eq 0 ) {
                      logWarn( "getUser: No Data")
                      logWarn($response)
                      return $null;
                    }
                    # logging -m "getUser: Response #$($response.Count)"  -l "info"
                    # write-host "$($response.data| Convertto-json)"
                    return $response # | ConvertFrom-Json

                 }


            }
            catch
             {
               # $thisRaw = @{
               #   # request = "$()"
               #   Response = " $requestBodyAsQuery $($_| ConvertTo-json -compress -depth 5)"
               # }
               # Write-Host $_
               $error = $true
               # if( SaveRawData -d $thisRaw -t "exception"){
               #
               # }
               # else{
               #
               # }

               # Write-Host "Catch End"
                logging -m "getUser:" -l "Error"
                logging -m "token[$token]"
                ExceptionLog($_)
                exit
             }


        }
        else
        {
            logging -m "getUser: token Error [$token]"  -l "Error"
        }
        return $null;
    }
}


Function getToken(
         [Parameter(Mandatory=$true)]
        [Alias('s')]
        [object] $server
)
{
Process{
#logging -m "GetToken: for $($server.Server)"
    try{
        # construct request body object
        if($server.Demo){
            return "demo";
        }
        if($currentToken -ne $null ) {
          logInfo("getToken: return: CurrentToken $($currentToken)")
          return $currentToken;
        }
        $body = @{
            authToken="$($server.AuthToken)"
            }
        $contentType = 'application/x-www-form-urlencoded'
        $response  = WebPost -s $server -p "/security/login" -t $contentType -b $body

        logDebug("GetToken: Return [$($response)]")

        if($response.status -eq 1){
          # logInfo($response.data."access-token")
            $currentToken = $response.data."access-token"
            $server.CurrentToken =   $currentToken
            return $currentToken;
        }
        else{

            $responseJson = ConvertTo-Json -InputObject $response -Depth 2

            logWarn("getToken: Return [$($responseJson)]")
            exit
            return $null
        }
     }
     catch
     {

        #Write-Host $_


       # Write-Host "Catch End"

        logErr( "GetToken: Error ")
        logErr($server)

        ExceptionLog($_);
        logErr("==============================GetToken=========================================")
        exit
        return $null
     }

 }
}
