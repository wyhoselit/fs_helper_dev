
logging -m "$($PSCommandPath) version: 2020.0506.0724.020"




function IsNullOrWhiteSpace(
  [string] $value
){
  return [string]::IsNullOrWhiteSpace($value)
}

function HaveValue(
  [string] $value
)
{
  return -not [string]::IsNullOrWhiteSpace($value)
}
function Formula(
  [Parameter(Mandatory=$false)]
   [Alias('f')]
   [string] $formula = "val",
   [Parameter(Mandatory=$true)]
    [Alias('v')]
    [string] $val ,
    [Parameter(Mandatory=$false)]
     [string] $replace = "val",
     [Parameter(Mandatory=$false)]
      [string] $round = 2
){
  if($formula -eq $replace) {
    return [math]::round($val,$round );
  }
  try{
    $formulaVal = $formula -ireplace [regex]::Escape($replace), $val
    # logInfo($formula)
    $thisval =  Invoke-Expression $formulaVal
    # if($val -ne $thisval){
    #   logInfo("Formula: formula=$formula, replace= $replace, val=$val  lastval= $thisval")
    # }
    return [math]::round($thisval, $round)
  }
  catch{
    logErr("Formula: Error formula=$formula, replace= $replace, val=$val")
     # exit
    return [match]::round($val, $round)

  }
}

function GetArrayFromQuery(
       [Parameter(Mandatory=$false)]
        [Alias('d')]
        [object] $data ,
        [Parameter(Mandatory=$false)]
        [bool] $trace = $false,
        [Parameter(Mandatory=$false)]
        [Alias('r')]
        [bool] $rowidAdd = $false
){
  process{

    try{
      if($trace){
        logInfo("GetArrayFromQuery: isArray:$($data -is [array]) Type= $($data.GetType()) $($data.Count) rowidAdd:$rowidAdd ")
      }
      $structureData = New-Object System.Collections.ArrayList;

        if($data){
            if($data -is [array] -or $data -is [System.Collections.ArrayList])
            {


              if($data.Count -gt 1){
              #  logging -m "GetArrayFromQuery: add $($data.Count)"

                if($rowidAdd)
                {
                  if($trace){
                    logInfo("array and count<>1" + $data.getType().fullname)
                  }
                  for($i = 0 ; $i -lt $data.Count; $i++)
                  {
                    # $Data.IndexOf($item)
                    $item = [PSCustomObject]$data[$i]
                    $rowid = $i+1;
                    # logInfo("rowId = $rowid")
                    $item | Add-member -MemberType NoteProperty -Name "RowId" -value $rowid  -force
                    if($trace){
                      # logInfo($item)
                    }

                   $null=  $structureData.Add($item)

                  }
                  return $structureData;
                }
                # logInfo("return data")
                return $data;
              }
              else{
                  if($data.Count -eq 1){
                    if($trace){
                      logInfo("Data count ==1")
                    }
                    #20200918
                    $item = [PSCustomObject]$data[0]

                    # logInfo($data)
                  #https://evotec.xyz/powershell-returning-one-object-from-function-as-an-array/
                    if($rowidAdd)
                    {
                        if($trace){
                          logInfo("array and count=1" + $data.getType().fullname)
                        }

                      $item | Add-member -MemberType NoteProperty -Name "RowId" -value 1 -force

                    }

                     $null = $structureData.Add(@($item));
                    # $array =   [array] ($item)
                    # #20200918
                    if($trace){
                      logInfo($item)
                      # logInfo("array type $($array.getType())")
                      logInfo("structure type $($structureData.getType())")
                    }

                    return (, $structureData)
                    #   $null = $structureData.Add(@($data));
                    #   return $structureData;
                  }
              }

            }
            else{
              if($trace){
                logInfo("not array " +$data.getType().fullname)
              }

              if($rowidAdd)
              {

                $data | Add-member -MemberType NoteProperty -Name "RowId" -value 1 -force
              }
              #2020-09-21
              $null = $structureData.Add($data);

              if($trace){
                  logInfo((, $structureData) )
              }
                #2020-09-18
                return (, $structureData);
            }
        }

    }
    catch{
      ##20200918
        logErr( "GetArrayFromQuery: Error")
        ExceptionLog($_)
        logErr($data)
        logErr("==================GetArrayFromQuery====================")
    }

    if($trace){
        Write-Host "GetArrayFromQuery: [$($data)] isnull? [$($data -eq $null)]"
    }
      # write-host $data.GetType()
      #2020-09-21
      # logInfo("Return here")
      return (, $structureData);
   }
}


function CopyObject(
       [Parameter(Mandatory=$false)]
        [Alias('d')]
        [object] $data
){
    try{
        if(! $data ){
            logging -m "CopyObject: no data <$($data)>"
            return $data
        }
        #Write-Host "CopyObject: start"
        $ms = New-Object System.IO.MemoryStream
        $bf = New-Object System.Runtime.Serialization.Formatters.Binary.BinaryFormatter
        $bf.Serialize($ms,$data)
        $ms.Position = 0
        $newData =  $bf.Deserialize($ms)
        $ms.Close()
        #Write-Host "CopyObject: end"
        return $newData
    }
    catch{
        logging -m "CopyObject: Error" -l "Error"
        logging -m "$($_)" -l "Error"
        return $data
    }
}
