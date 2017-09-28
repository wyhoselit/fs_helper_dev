DllCall("kernel32.dll", "int", "Wow64DisableWow64FsRedirection", "int", 1)
#include <MsgBoxConstants.au3>
#include <Array.au3>
#include <File.au3>

$sLogFile = @ScriptDir & "\CheckLog_" & @YEAR & @MON & @MDAY & ".log"

Local $hFile = FileOpen($sLogFile , 1)
	  ConsoleWrite("User is admin? " & IsAdmin()& @CRLF)
     _FileWriteLog($sLogFile, "User is admin? " & IsAdmin() )
IsAdmin()


CheckFSWebHost()

Func CheckFSWebHost()
$processname="fsWeb.WebApp.exe"
$serviceName="FSWebHost"
$maxMemMB = 2000
   if($CmdLine[0]) Then
	  ;_ArrayDisplay($CmdLine)
	  $maxMemMB = $CmdLine[1]
   EndIf
   ConsoleWrite("Max Memory: " &  $maxMemMB & @CRLF)
   _FileWriteLog($sLogFile, "Max Memory: " &  $maxMemMB )
If ProcessExists($processname) Then ; Check if the process is running.
   ConsoleWrite($processname & " is running check memory" & @CRLF)

   _FileWriteLog($sLogFile, $processname & " is running check memory" )
   $wbemFlagReturnImmediately = 0x10
   $wbemFlagForwardOnly = 0x20
   $colItems = ""
   $strComputer = "localhost"
   $pid = Run($servicename)
   $objWMIService = ObjGet("winmgmts:\\.\root\CIMV2")
   $colItems = $objWMIService.ExecQuery("SELECT * FROM Win32_Process WHERE name = '" & $processname &"'", "WQL", _
				   $wbemFlagReturnImmediately + $wbemFlagForwardOnly)
   $totalMem = 0;
   If IsObj($colItems) Then
	  For $objItem In $colItems
		 ;_ArrayDisplay($objItem)
		 $totalMem = $totalMem + ($objItem.WorkingSetSize/1048576)
		 ConsoleWrite(" WorkingSetSize: " & $objItem.WorkingSetSize & @CRLF)

		 _FileWriteLog($sLogFile, " WorkingSetSize: " & $objItem.WorkingSetSize)
		  ;MsgBox($MB_SYSTEMMODAL, "", "WorkingSetSize: " & $objItem.WorkingSetSize)
	   Next

   ConsoleWrite(" Total Memory: " & $totalMem & @CRLF)
   _FileWriteLog($sLogFile, " Total Memory: " & $totalMem)
	  if $totalMem > $maxMemMB Then

			$iReturn = RunWait(@ComSpec & " /c " & 'sc stop ' & $serviceName , "", @SW_HIDE)
			ConsoleWrite("Stop Service: " & $serviceName & @CRLF & "Returncode: " & $iReturn )
			 _FileWriteLog($sLogFile, "Stop Service: " & $serviceName & " Returncode: " & $iReturn )


			$iReturn = RunWait(@ComSpec & " /c " & 'sc start ' & $serviceName , "", @SW_HIDE)
			ConsoleWrite("Start Service: " & $serviceName & @CRLF & " Returncode: " & $iReturn )
			 _FileWriteLog($sLogFile, "Start Service: " & $serviceName & " Returncode: " & $iReturn )

		 Else
			 _FileWriteLog($sLogFile, " Total Memory: " & $totalMem &' is safed. ')
			ConsoleWrite(" Total Memory: " & $totalMem &' is safed. '& @CRLF)
		 EndIf
   Else

	  ;MsgBox($MB_SYSTEMMODAL, "","No WMI Objects Found for class 'Win32_Process' with ProcessId = " & $pid & @CRLF)
   EndIf
Else

   $iReturn =  RunWait(@ComSpec & " /c " & 'net start ' & $serviceName , "", @SW_HIDE)

   ConsoleWrite($processname & " is not running, start service " & @CRLF & " Returncode: " & $iReturn)
   _FileWriteLog($sLogFile, $processname & " is not running, start service "  )
 EndIf





EndFunc   ;==>Example