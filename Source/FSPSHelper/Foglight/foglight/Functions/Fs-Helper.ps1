
$version = "2020.0506.0831.145"
$global:Cache = @{}



Function GetPropertyCount($object){
  if(!$object){
    return 0
  }
  return ($object | Get-Member -MemberType Property).Count
}

Function Logging(
        [Parameter(Mandatory=$true)]
        [Alias('m')]
        [object] $message ,
        [Parameter(Mandatory=$false)]
        [Alias('l')]
        [string]$level = "debug",
        [Parameter(Mandatory=$false)]
        [Alias('p')]
        [string]$prefix = $null
        ){
        try{

          if($message -eq $null){
            write-host "no message $($message)"
            return $false;
          }
          if(-not($message -is [string])){
            $message = "@""`n $($message |convertto-json -compress)`n""@"
          }
        #http://techgenix.com/managing-powershell-script-logging/
        if($prefix -eq $null -or $prefix -eq "" ) {

            if($global:ResultData.Value.ScriptInfo.LogPrefix){
                $prefix = $global:ResultData.Value.ScriptInfo.LogPrefix
            }
            else{
                $prefix =[System.IO.Path]::GetFileNameWithoutExtension(  $PSCommandPath)
            }
        }
            $RootName = "$($prefix)Log_"
            #https://docs.microsoft.com/en-us/previous-versions/windows/it-pro/windows-powershell-1.0/ee692801(v=technet.10)
            $LogDate = Get-Date -Format yyyy_MM_dd;
            $FileName = $RootName + $LogDate + '.log';

            $ErrorFileName = $RootName + $LogDate + '_error.log';
            $savelog = $true
            # Format Date for our Log File
            #https://gallery.technet.microsoft.com/scriptcenter/Write-Log-PowerShell-999c32d0
            $FormattedDate = Get-Date -Format "MM-dd HH:mm:ss"  #yyyy-
             switch ($Level) {
                'Error' {
                    #Write-Error $Message
                    $LevelText = 'ERROR'
                    }
                'Warn' {
                    #Write-Warning $Message
                    $LevelText = 'WARNING'
                    }
                'Info' {
                    #Write-Verbose $Message
                    $LevelText = 'INFO'
                    }

                'debug' {
                    $savelog = $global:debug
                    #Write-Verbose $Message
                    $LevelText = 'DEBUG'
                    }
                }

           # Write-Host "Logging: $($Message)"
            # Write log entry to $Path
            if($global:ResultData.Value.ScriptInfo.Dir){
                $logpath = "$($global:ResultData.Value.ScriptInfo.Dir)\Log"
            }
            else{
                $logpath = "$($PSScriptRoot)\..\Log"
            }
            If(!(test-path $logpath))
            {
                Write-Host "Logging: Create Directory $logpath"
                New-Item -ItemType Directory -Force -Path  $logpath
            }
            Try {
                if($savelog){
                    Write-Host "[$FormattedDate] [$LevelText] $Message"
                    [io.file]::OpenWrite("$($logpath)\$FileName").close()
                    "[$FormattedDate] [$LevelText] $Message" | Out-File  -Encoding "Unicode" -FilePath "$($logpath)\$FileName" -Append
                 }

                }
            Catch { Write-Warning "Unable to write to output file $("$($logpath)\$FileName")" }
            try{

                if($Level -eq "Error"){
                [io.file]::OpenWrite("$($logpath)\$ErrorFileName").close()
                 "[$FormattedDate] $Message" | Out-File  -Encoding "Unicode" -FilePath "$($logpath)\$ErrorFileName" -Append
                }
            }
            Catch { Write-Warning "Unable to write to output file $("$($logpath)\$ErrorFileName")" }

           # if ($global:debug){

           # }
        }
        catch{
          Write-Host "Logging: Error"
          Write-Host $_.Exception

        }
}

function LogERR($message, $exception = $Null){
    if($message){
      logging -m $message -l "Error"
    }
  if($exception){
    ExceptionLog($Exception);
  }
}

function LogWarn($message){
    if($message){
      logging -m $message -l "Warn"
    }
}
function LogInfo($message){
  if($message){
    logging -m $message -l "Info"
  }
}
function LogDebug($message){
  if($message){
      logging -m $message
    }
}

logDebug("$($PSCommandPath) version: $version")





Function CleanLog(){

  CleanDir -d "$PSScriptRoot\.."
    #
    # try{
    #     # $logFolder = "$global:ResultData.Value.ScriptInfo.Dir)"
    #     # if(!(Test-Path($logFolder))){
    #       $logFolder = "$PSScriptRoot\.."
    #     # }

    #     if(Test-Path($logFolder))
    #     {
    #         #logging -m  "CleanLog: Delete Old Logs $($global:ResultData.Value.ScriptInfo.Dir)\Log\*.log"
    #     #Deleting old logs
    #        $oldLogs = (Get-ChildItem -Path "$($logFolder)"  -Recurse -Include "*.log") | Where LastWriteTime -LT (Get-Date).AddDays(-15)
    #
    #        foreach ($f in $oldLogs){
    #         try{
    #             LogInfo("CleanLog: $($f.FullName)")
    #             Remove-Item -path $f.FullName
    #             }
    #             catch{
    #                  Logging -m "CleanLog: $( $_.Exception.Message)" -l "Error"
    #             }
    #        }
    #     }
    #     else{
    #       logInfo("CleanLog: $($logFolder) not found")
    #     }
    # }
    # catch{
    #     logging -m "CleanLog: Error" -l "Error"
    #     Logging -m "CleanLog: $( $_.Exception.Message)" -l "Error"
    #
    #
    # }
}




function ExceptionLog(
 [Parameter(Mandatory=$true)]
        [Alias('e')]
        [object] $ex
){
    logging -m "Message: $($ex.Message)" -l "Error"
    logging -m "InnerError: $($ex.error.InnerError.Message)" -l "Error"
    Logging -m "Exception : $( $ex.Exception.Message)" -l "Error"


    logging -m "Error Message: $($ex.error.Message)" -l "Error"

    logging -m "InnerError Message: $($ex.error.InnerError.Message)" -l "Error"

}
#include all dll
# 2020-10-04
if(Test-Path("$PSScriptRoot\FsLibs")){
  Foreach ($lib in (Get-ChildItem -Path "$PSScriptRoot\FsLibs" -Recurse -Include "*.dll"))
  {
    logDebug($lib.FullName)
    $null = [Reflection.Assembly]::LoadFile($lib.FullName)
  }
}
#include config
if(Test-Path("$PSScriptRoot\Config")){

    foreach ($config in (Get-ChildItem -Path "$PSScriptRoot\Config" -Recurse -Include "Config*.ps1"))
    {
        #logging -m "Load Configs $config"
        . $config
    }
}
if(Test-Path("$PSScriptRoot\..\Config")){
    foreach ($config in (Get-ChildItem -Path "$PSScriptRoot\..\Config" -Recurse -Include "Config*.ps1"))
    {
        #logging -m "Load Configs $config"
        . $config
    }
}
#include Module
if(Test-Path("$PSScriptRoot\Modules")){
    foreach ($module in (Get-ChildItem -Path "$PSScriptRoot\Modules" -Recurse -Include "Module-*.ps1"))
    {
        #logging -m "Load Modules $module"
        . $module
    }
}
