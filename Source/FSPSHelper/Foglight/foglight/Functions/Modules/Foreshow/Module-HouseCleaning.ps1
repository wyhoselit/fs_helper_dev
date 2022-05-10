
logging -m "$($PSCommandPath) version: 2020.0506.0917.020"



Function CleanDir(
      [Parameter(Mandatory=$true)]
          [Alias('d')]
          [string] $dir = "$($PSScriptRoot)\..\..\",
          [Parameter(Mandatory=$false)]
            [Alias('f')]
            [string] $filter = "*.log$",
          [Parameter(Mandatory=$false)]
          [Alias('a')]
          [int] $age = 15
){
    try{
      # return $null
        if(($dir -ne $null ) -and (test-path($dir)))
        {
          logDebug("CleanDir: [$($dir)] Include:$($filter) age:$($age)")
            #logging -m  "CleanDir: Delete Old Files $($global:ResultData.Value.ScriptInfo.Dir)\Log\*.log"
        #Deleting old files
           # $oldFiles = Get-ChildItem "$($dir)\$($filter))" |
              # Where LastWriteTime -LT (Get-Date).AddDays(-1 * $day)
            # $oldFiles =  Get-ChildItem -Path $dir -Include $filter -Recurse -Force |
               # Where LastWriteTime -LT (Get-Date).AddDays(-1 * $age)
            $oldFiles =  (Get-ChildItem -Path "D:\Foglight" -recurse -Attributes !Hidden, !System, !ReparsePoint)| where { ($_.lastwritetime -lt (Get-Date).AddDays(-1 * $age) -and $_.name -match ".log$")}

           foreach ($f in $oldFiles){
            try{
                LogInfo( "CleanDir: $($f.FullName)")
                Remove-Item -path $f.FullName
                }
                catch{
                     LogErr ("CleanDir: $($f.FullName) Error" )
                     ExceptionLog($_);
                     logErr("===============CleanDir==================")
                }
           }
        }
    }
    catch{
      #20200917
        logErr("CleanDir: Error")
        ExceptionLog($_)
        LogErr("dir: $dir filter: $filter age: $age")
        logErr("==================CleanDir: Error===============")
    }
}
