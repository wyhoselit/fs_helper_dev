
logging -m "$($PSCommandPath) version: 2020.0506-0831.010"


<#
	https://docs.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/import-csv?view=powershell-6
	https://powershell.org/forums/topic/simple-powershell-text-to-csv-convert-issue/
	https://stackoverflow.com/questions/4724290/powershell-run-command-from-scripts-directory
#>
Function GetReturnFormat(
	[Parameter(Mandatory=$true)]
	[Alias('p')]
	[string] $path ,
	[Parameter(Mandatory=$true)]
	[Alias('f')]
	[string]$folder,
	[Parameter(Mandatory=$true)]
	[Alias('v')]
	[string]$version,
	[Parameter(Mandatory=$false)]
	[Alias('s')]
    [string]$saveFile = "Data.json",
    [Parameter(Mandatory=$false)]
    [Alias('l')]
    [string]$logprefix = $null
){
    logging -m "$($path) version: $($version)"
    if($logprefix -eq $null -or $logprefix -eq ""){
        $logprefix = "$([System.IO.Path]::GetFileNameWithoutExtension($path))_";

    }
  $folder = $folder.TrimEnd('/').TrimEnd('\')
	$resultData = @{
		TimeStamp =  Get-Date -format "yyyy/MM/dd HH:mm:ss"
		Value =@{
				ScriptInfo = @{
					Dir = $folder
					Path = $path
					Version = $version
                    SaveFolder = "$folder\Result"
                    ResultFile = "$folder\Result\$($saveFile)"
                    LogPrefix = $logprefix
                    CurrentTime = Get-Date -format "yyyy/MM/dd HH:mm:ss"
                    RunTime =  Get-Date
				}
			}
	}
	try{
         If(!(test-path $ResultData.Value.ScriptInfo.SaveFolder))
	    {
		    logging -m "GetReturnFormat: SaveFolder: Create Directory $($ResultData.Value.ScriptInfo.SaveFolder)"
		    $null = New-Item -ItemType Directory -Force -Path  $ResultData.Value.ScriptInfo.SaveFolder
	    }
    }
    catch {
     logging -m "GetReturnFormat: Error" -l "Error"
     Logging -m "GetReturnFormat: $( $_.Exception.Message)" -l "Error"

    }
    return $resultData;

}


Function SaveResult(
	[Parameter(Mandatory=$true)]
	[Alias('r')]
	[object] $resultData
	,[Parameter(Mandatory=$false)]
	[Alias('f')]
	[string] $file
	)
{

   # logging -m "SaveResult: $($resultData.Value.ScriptInfo.ResultFile)"
	try{
			if($file){
				$resultFile = $file
			}else{
				$resultFile = $resultData.Value.ScriptInfo.ResultFile
			}

			if(!$resultFile){
				logWarn("SaveResult: not seting Value.ScriptInfo.ResultFile")
				logWarn($resultData)
				exit
				return $false
			}
			$folder = Split-Path -parent $resultFile
			If(!(test-path $folder))
			{
					logInfo("SaveResult: Create Directory  $folder")
					New-Item -ItemType Directory -Force -Path  $folder
			}

			[io.file]::OpenWrite($resultFile).close()
			#logging -m "SaveResult: File can wirte."
			$resultData |ConvertTo-Json -Depth 10 -Compress | Set-Content -Encoding UTF8 $resultFile
			logInfo( "SaveResult: $($resultFile) saved")


	}
	catch{
		logErr ("SaveResult:  $($resultData.Value.ScriptInfo.ResultFile)  Error" )
		logErr($resultData.Value.Script)
    ExceptionLog($_);
        return $false;
	}

	CleanLog;

    return $true

}
