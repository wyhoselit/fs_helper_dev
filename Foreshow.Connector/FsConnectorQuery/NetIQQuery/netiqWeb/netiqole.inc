<!--#include File=netiq_constants.inc-->
<!--#include File=netiqole_errors.inc-->

<%
'### ACTION TYPES
Const TYPE_NewEvt    = 1 'upon a new event(DEFAULT)
Const TYPE_RepeatEvt = 2 'upon a repeat event
Const TYPE_CloseEvt  = 3 'upon event close
Const TYPE_CloseJob  = 4 'upon job close
Const TYPE_StateChange = 5 'upon event state change

'### ACTION LOCATIONS
Const LOC_MS     = 1 'always at MS(DEFAULT)
Const LOC_MC     = 2 'always at MC
Const LOC_PROXY  = 3 'remote MC

'### ACTION CONTROLS
Const CTRL_START = 2 'start action KS(DEFAULT)
Const CTRL_STOP	 = 3 'stop actio KS
Const CTRL_PAUSE = 4 'pause action KS

'### ACTION SCHEDULING
Const SCHED_Always       = 1'(DEFAULT)
Const SCHED_WorkHours    = 2
Const SCHED_NonWorkHours = 3
Const SCHED_Weekdays     = 4
Const SCHED_Weekends     = 5

Dim AppManagerObject, HostAppManagerObject, g_szMachine, g_szRepository
Set AppManagerObject = Nothing
Set HostAppManagerObject = Nothing


function GetAppObject()
	if g_szRepository <> Session("CurrentQDB_RuntimeDatabase") or g_szMachine <> Session("CurrentQDB_MachineName") Then
		CloseAppManagerObject
	End if
	if TypeName(AppManagerObject) <> "Nothing" Then
		Set GetAppObject = AppManagerObject
		Exit Function
	End if 
	Set AppManagerObject = createAppObject
	Set GetAppObject = AppManagerObject
End Function

Function GetHostAppObject()
	if TypeName(HostAppManagerObject) <> "Nothing" Then
		Set GetHostAppObject = HostAppManagerObject
		Exit Function
	End if
	Set HostAppManagerObject = createHostAppObject
	Set GetHostAppObject = HostAppManagerObject
End Function

function CloseAppManagerObject()
	if TypeName(AppManagerObject) = "Object" Then
		AppManagerObject.Logoff
		Set AppManagerObject = Nothing
	End if
End Function

function CloseAppObject()
	if TypeName(AppManagerObject) = "Object" Then
		AppManagerObject.Logoff
		Set AppManagerObject = Nothing
	End if
	if TypeName(HostAppManagerObject) = "Object" Then
		HostAppManagerObject.Logoff
		Set HostAppManagerObject = Nothing
	End if
End Function

' The major version of \winnt\system32\MFC42.dll should be at least 6
Function CheckMFCVersion()
	 Dim fso, SystemFolder, szSystemDir, szFile, szVersion, nMajorVersion, nPos
	 SystemFolder = 1
	 Set fso = CreateObject("Scripting.FileSystemObject")
	 szSystemDir = fso.GetSpecialFolder(SystemFolder)
	 szFile = szSystemDir & "\mfc42.dll"
'	 Set objNetiqAgent = CreateObject("NetiQAgent.NQwin32Ext")
	 Set objNetiqAgent = CreateObject("NetiQAgent.NQWINEXT")
	 objNetiqAgent.nqFileResource szFile, "FileVersion", szVersion
'	 szVersion = fso.GetFileVersion(szFile)
	 nPos = InStr(szVersion, ".")
	 nMajorVersion = Left(szVersion, nPos - 1)
	 if nMajorVersion < 6 Then
' figure out the computer name and netiq directory
	     Set objNet = CreateObject("WScript.NetWork")
	     szComputerName = objNet.ComputerName
	     Set WshShell = CreateObject("WScript.Shell")
	     szInstallPath = WshShell.RegRead("HKLM\SOFTWARE\NetIQ\AppManager\4.0\InstallPath")
	     szNewFile = szInstallPath & "\bin\mfc42.dll"
	     Session("login_error") = "The version of " & szFile & " (" & szVersion & ") on " & szComputerName & " is out of date.  To correct this problem, please rename " & szFile & " to something else, copy " & szNewFile & " to " & szSystemDir & " and restart the web server."
	     Response.redirect("login.asp?DataAction=LoginError")
	 End if
End Function

function createHostAppObject()
	Dim AppObject
	if Len(Session("NTAuthentication")) = 0 Then
	   Session("NTAuthentication") = False
	End if
	if Len(Session("CurrentQDB_MachineName")) = 0 Then
	   Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
	End if
	if Len(Session("CurrentQDB_RuntimeDatabase")) = 0 Then
	   Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
	End if
	On Error Resume Next
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	On Error Goto 0
	if not IsObject(AppObject) Then
	   CheckMFCVersion()
	   ' Don't know what happened.  Just recreate error conditions and
	   ' wait for the tech support call
	   Set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	End if
'	Response.write Err.Number
'	Response.write Err.Description
	AppObject.Component = LICENSE_COMPONENT_NORMAL_WEB_CONSOLE
	AppObject.NTAuthentication = Session("NTAuthentication")
	AppObject.Logon Session("QDB_RuntimeMachineName"), Session("QDB_RuntimeDatabase"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
	if (AppObject.Error) then
		if (appObject.LastError = NETIQOLE_LICENSE_EXPIRE) Then
			Session("login_error") = SC_LICENSE_EXPIRED
		elseif (appObject.LastError = NETIQOLE_LICENSE_INVALID) Then
			Session("login_error") = SC_LICENSE_INVALID
		elseif (appObject.LastError = NETIQOLE_QDB_VERSION_OLD) Then
		   Session("login_error") = SC_NETIQOLE_QDB_VERSION_OLD
		elseif (appObject.LastError = NETIQOLE_QDB_VERSION_NEW) Then
			Session("login_error") = SC_NETIQOLE_QDB_VERSION_NEW
		elseif (appObject.LastError = NETIQOLE_FAILED_LOGON) Then
		   if Session("NTAuthentication") then
		      Session("login_error") = SC_LOGIN_FAILED_GENERIC
		   else
			  Session("login_error") = SC_LOGIN_FAILED
		   end if
		else
		   Session("login_error") = SC_NETIQOLE_ERROR & " " & appObject.LastError
		End if		
'		Session("login_error") = SC_INVALID_LOGIN_CREDENTIALS
%>
<SCRIPT LANGUAGE="javascript">
window.parent.location = "Login.asp?DataAction=LoginError"
</SCRIPT>
<%
		Response.end
	end if
	Set createHostAppObject = AppObject
End Function

Function TestNetiqoleLogin(ByVal szMachine, ByVal szDatabase, ByVal szUser, ByVal szPassword, ByVal bNTAuthentication)
	Dim appObject
	Set appObject = CreateObject("NETIQOLE.APPMANAGER")
	appObject.Component = LICENSE_COMPONENT_NORMAL_WEB_CONSOLE
	appObject.NTAuthentication = bNTAuthentication
	appObject.Logon szMachine, szDatabase, szUser, szPassword
	if (appObject.Error) then
		if (appObject.LastError = NETIQOLE_LICENSE_EXPIRE) Then
			TestNetiqoleLogin = SC_LICENSE_EXPIRED
		elseif (appObject.LastError = NETIQOLE_LICENSE_INVALID) Then
			TestNetiqoleLogin = SC_LICENSE_INVALID
		elseif (appObject.LastError = NETIQOLE_QDB_VERSION_OLD) Then
			TestNetiqoleLogin = SC_NETIQOLE_QDB_VERSION_OLD
		elseif (appObject.LastError = NETIQOLE_QDB_VERSION_NEW) Then
			TestNetiqoleLogin = SC_NETIQOLE_QDB_VERSION_NEW
		elseif (appObject.LastError = NETIQOLE_FAILED_LOGON) Then
			TestNetiqoleLogin = SC_LOGIN_FAILED
		else
		    TestNetiqoleLogin = SC_NETIQOLE_ERROR & " " & appObject.LastError
		End if
	else
		appObject.Logoff
	End if
End Function

function createAppObject()
' multi QDB stuff here
	dim AppObject
	Set AppObject = createHostAppObject()
	if Len(Session("CurrentQDB_MachineName")) = 0 Then
	   Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
	End if
	if Len(Session("CurrentQDB_RuntimeDatabase")) = 0 Then
	   Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
	End if
	if UCase(Session("QDB_RuntimeMachineName")) <> UCase(Session("CurrentQDB_MachineName")) or UCase(Session("QDB_RuntimeDatabase")) <> UCase(Session("CurrentQDB_RuntimeDatabase")) Then
		AppObject.SecureLogon Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase")
	End if
	g_szMachine = Session("CurrentQDB_MachineName")
	g_szRepository = Session("CurrentQDB_RuntimeDatabase")
	set createAppObject = appObject	
End Function

Function GetMachineCount()
	 Dim machine, machineArray, nCount
	 machine = Request("machine")
	 machineArray = split(machine, ",")
	 nCount = UBound(machineArray) + 1
	 GetMachineCount = nCount
End Function

Function GetMachineArray()
	 Dim machine, machineArray
	 machine = Request("machine")
	 machineArray = split(machine, ",")
	 GetMachineArray = machineArray
End Function

Function createKSObject(AppObject)
	 Dim kpid, machine, machineArray
	 kpid = Request("kpid")
	 machine = Request("machine")
	 Set KSObject = AppObject.KS
	 KSObject.SetFilter KSFILTER_KPID, kpid, ""
		if (KSObject.Error) then
			Response.write "Could not locate specified KS from kpid!"
		end if
'KSObject.BeginMultiMachines
KSObject.CommitKS
machineArray = split(machine, ",")
for i = LBound(machineArray) to UBound(machineArray)
'szMachine = left(machine, nPos - 1)
szMachine = machineArray(i)
'Response.write szMachine
'Response.write "<BR>"
machine = right(machine, Len(machine) - nPos)
'Response.write "adding" &szMachine
KSObject.addMachName szMachine
Next
	Set createKSObject = ksObject
End Function

function createProperties(AppObject)
	kpid = Request("kpid")
	machine = Request("machine")
	jobid = Request("jobid")
	name = Request("name") 'The ks action name
	if (jobid = "" and kpid <> "") Then
'		set KSObject = AppObject.KS
'		KSObject.SetFilter KSFILTER_KPID, kpid, ""
'		if (KSObject.Error) then
'			Response.write "Could not locate specified KS from kpid!"
'		end if
'' parse out the comma delimited machine list
'nPos = Instr(machine, ",")
'KSObject.BeginMultiMachines
'while nPos > 0
'szMachine = left(machine, nPos - 1)
'machine = right(machine, Len(machine) - nPos)
'KSObject.addMachName szMachine
'nPos = Instr(machine, ",")
'Wend
		Set KSObject = createKSObject(AppObject)
'Response.write "hi"

		Set KSProperties = KSObject.ParseMultiMachs()'
'		set KSProperties = KSObject.Parse(machine)
'set KSProperties = KSObject.ParseMultiMachs
	Elseif (name = "") Then		
		Set JobObject = AppObject.Jobs
		JobObject.SetFilter JOBFILTER_JOBID, jobid, ""
		set KSProperties = JobObject.Parse
	else
		set KSObject = AppObject.KS
		KSObject.SetFilter KSFILTER_NAME, name, ""
		if (KSObject.Error) then
			Response.write "Could not locate specified name KS!"
		end if		
'		set KSProperties = KSObject.Parse(machine)
		Set KSProperties = KSObject.ParseMultiMachs()
	End if
	Set createProperties = KSProperties
End Function


Function createKSObject2(AppObject, kpid, machine)
	 Dim machineArray
'	kpid = Session("jobprop_ksid")
'	 machine = Request("machine")

	 Set KSObject = AppObject.KS
	 KSObject.SetFilter KSFILTER_KPID, kpid, ""
		if (KSObject.Error) then
			Response.write "Could not locate specified KS from kpid!"
		end if
'KSObject.BeginMultiMachines
if not KSObject.IsKSBag then
	KSObject.CommitKS
end if
machineArray = split(machine, DELIMITER)
for i = LBound(machineArray) to UBound(machineArray)
'szMachine = left(machine, nPos - 1)
szMachine = machineArray(i)
'Response.write szMachine
'Response.write "<BR>"
machine = right(machine, Len(machine) - nPos)
'Response.write "adding" &szMachine
KSObject.addMachName szMachine
Next
	Set createKSObject2 = ksObject
End Function

Function GetItem(object, szItem)
	Dim nIndex
	nIndex = object.Fields.IndexFromName(szItem)
	GetItem = object.GetField(nIndex)
End Function

function createProperties2(AppObject, versid)
	kpid = Session("jobprop_ksid")'Request("kpid")
	machine = Session("jobprop_szMachines")'Request("machine")
	jobid = ""'Request("jobid")
	name = ""'Request("name") 'The ks action name
'Response.write "KPID=" & kpid
'response.write "machine=" & machine

'	if (jobid = "" and kpid <> "") Then

		Set KSObject = createKSObject2(AppObject, kpid, machine)

		Set KSProperties = KSObject.ParseMultiMachs()'
		nVersionCnt = KSProperties.VersionCount

		if versid > 0 then 'need to filter by version
			'check if version is available
			nVersIndex = -1
			for i = 0 to nVersionCnt
				if KSProperties.VersionIDByIndex(i) = versid then
					nVersIndex = i
				end if
			next
			if nVersIndex >= 0 then
'response.write "setting versid="& versid
				KSProperties.VersionID = versid
			end if
		end if

		if (KSObject.Error) then
			'Response.write "Could not locate specified name KS!"
		end if		
		'Set KSProperties = KSObject.ParseMultiMachs()
'	End if
	Set createProperties2 = KSProperties
End Function

Function createKSObject3(AppObject, kpname)
	 Dim machineArray
'	kpid = Session("jobprop_ksid")
'	 machine = Request("machine")

	 Set KSObject = AppObject.KS
	 KSObject.SetFilter KSFILTER_NAME, kpname, ""
		if (KSObject.Error) then
			Response.write "Could not locate specified KS from kpid!"
		end if
'KSObject.BeginMultiMachines
KSObject.CommitKS
machineArray = split(machine, ",")
for i = LBound(machineArray) to UBound(machineArray)
'szMachine = left(machine, nPos - 1)
szMachine = machineArray(i)
'Response.write szMachine
'Response.write "<BR>"
machine = right(machine, Len(machine) - nPos)
'Response.write "adding" &szMachine
KSObject.addMachName szMachine
Next
	Set createKSObject3 = ksObject
End Function

function createProperties3(AppObject, kpname, versid)
	kpid = Session("jobprop_ksid")'Request("kpid")
	machine = ""'Request("machine")
	jobid = ""'Request("jobid")
	name = ""'Request("name") 'The ks action name

		Set KSObject = createKSObject3(AppObject, kpname)

		Set KSProperties = KSObject.ParseMultiMachs()'

		nVersionCnt = KSProperties.VersionCount

		if versid > 0 then 'need to filter by version
			'check if version is available
			nVersIndex = -1
			for i = 0 to nVersionCnt
				if KSProperties.VersionIDByIndex(i) = versid then
					nVersIndex = i
				end if
			next
			if nVersIndex > 0 then
				KSProperties.VersionID = versid
			end if
		end if


		if (KSObject.Error) then
			'Response.write "Could not locate specified name KS!"
		end if		
		'Set KSProperties = KSObject.ParseMultiMachs()

	Set createProperties3 = KSProperties
End Function


' Get rid of this in release
if (Session("QDB_RuntimeMachineName") = "") Then
'	Session("QDB_RuntimeMachineName") = "quoc"
'	Session("QDB_RuntimeDatabase") = "QDB"
'	Session("QDB_RuntimeUserName") = "sa"
'	Session("QDB_RuntimePassword") = "sa"
End if
LICENSE_COMPONENT_NORMAL_WEB_CONSOLE = 34
%>