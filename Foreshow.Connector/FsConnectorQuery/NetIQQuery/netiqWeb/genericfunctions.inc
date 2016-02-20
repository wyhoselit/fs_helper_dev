<%
Const MODE_PARENT=0
Const MODE_CHILDREN=1
Const MODE_PORTALCHILDREN=2
Const WEB_PREFERENCES = "Web Preferences"

Function UTCToDate(ByVal utcTime)
	Dim appObject, dtemp, retValue
	if len(utcTime) > 0 then
		Set appObject = GetHostAppObject()
		dtemp = appObject.misc.UTCtoDate(utcTime)
		retValue = dtemp
	else
		retValue = Server.HTMLEncode(SC_NOT_APPLICABLE)
	end if
	UTCToDate = retValue
End Function

'ENG160389  [Diwakar]: Encrypt string
Function Enc_str(ByVal to_enc)
	dim xor_key
	xor_key=6
	Enc_str="" 'the result will be here
	for i= 1 to len(to_enc)
		''the_res+=String.fromCharCode(xor_key^to_enc.charCodeAt(i));
		Enc_str = Enc_str & Chr(6 xor AscW(Mid(to_enc, i, 1)))
	next
End Function

'ENG160389 [Diwakar]: Decrypt string
Function DecryptString(byval enc_str)
	if Len(enc_str) > 0 then					
		for i=1 to Len(enc_str)
			DecryptString = DecryptString & Chr(6 xor AscW(mid(enc_str, i, 1)))
		next			
	end if 
End function

function CreateSpaces(ByVal n)
	dim i
	for i = 1 to n
		Response.write "&nbsp;"
	Next
End function

Function Close
	CloseConnection
	CloseAppObject
End Function

Function OldGetEventStatusGraphic(ByVal nSeverity)
	Dim nIcon, szStatusGraphic
	nIcon = SeverityToIcon(nSeverity)
	select case nIcon
		case 1
			szStatusGraphic = "images/sev-red.gif"
		case 2
			szStatusGraphic = "images/sev-yellow.gif"
		case 3
			szStatusGraphic = "images/sev-blue.gif"
		case 4
			szStatusGraphic = "images/sev-magenta.gif"
		case else
			szStatusGraphic = "images/icon4.gif"
	End Select
	GetEventStatusGraphic = szStatusGraphic
End Function

Function SeverityToIcon (ByVal severity)
	if (severity >= Session("GPREF_C1SEVERITY_MIN") and severity <= Session("GPREF_C1SEVERITY_MAX")) Then
		SeverityToIcon = 1
	elseif (severity >= Session("GPREF_C2SEVERITY_MIN") and severity <= Session("GPREF_C2SEVERITY_MAX")) Then
		SeverityToIcon = 2
	elseif (severity >= Session("GPREF_C3SEVERITY_MIN") and severity <= Session("GPREF_C3SEVERITY_MAX")) Then
		SeverityToIcon = 3
	elseif (severity >= Session("GPREF_C4SEVERITY_MIN") and severity <= Session("GPREF_C4SEVERITY_MAX")) Then
		SeverityToIcon = 4
	End if
End Function

Function GetEventSeverityString(ByVal nSeverity)
	Dim nIcon, szSeverity
	nIcon = SeverityToIcon(nSeverity)
	select case nIcon
		case 1
			szSeverity = SC_SEVERE
		case 2
			szSeverity = SC_WARNING
		case 3
			szSeverity = SC_INFORMATIONAL
		case 4
			szSeverity = SC_DIAGNOSTIC
	End Select
	GetEventSeverityString = szSeverity
End Function

Function GetEventStatusGraphic(ByVal nStatus, ByVal nSeverity)
	Dim nIcon, szStatusGraphic
	nIcon = SeverityToIcon(nSeverity)
	select case nIcon
		case 1
			szStatusGraphic = "alert"
		case 2
			szStatusGraphic = "warn"
		case 3
			szStatusGraphic = "info"
		case 4
			szStatusGraphic = "diag"
	End Select
	if (nStatus and 15) <> 0 Then
		szStatusGraphic = szStatusGraphic & "_off"
	End if
	szStatusGraphic = "images/ic_" & szStatusGraphic & ".gif"
	GetEventStatusGraphic = szStatusGraphic
End Function

Function GetBigEventStatusGraphic(ByVal nStatus, ByVal nSeverity)
	Dim nIcon, szStatusGraphic
	nIcon = SeverityToIcon(nSeverity)
	select case nIcon
		case 1
			szStatusGraphic = "alert"
		case 2
			szStatusGraphic = "warn"
		case 3
			szStatusGraphic = "info"
		case 4
			szStatusGraphic = "diag"
	End Select
	if (nStatus and 15) <> 0 Then
		szStatusGraphic = szStatusGraphic & "_off"
	End if
	szStatusGraphic = "images/big_" & szStatusGraphic & ".gif"
	if szStatusGraphic = "images/big_warn_off.gif" Then
	   szStatusGraphic = "images/big_wanr_off.gif"
	End if
	GetBigEventStatusGraphic = szStatusGraphic
End Function

Function GetEventStatusString(nStatus)
	Dim szStatusString
	szStatusString = ""
	select case nStatus and 15
		case 0
			szStatusString = SC_OPEN
		case 1
			szStatusString = SC_ACKNOWLEDGED
		case 2
			szStatusString = SC_CLOSED
	End Select
	GetEventStatusString = szStatusString
End Function

Function OldGetJobStatusGraphic(nStatus)
	Dim szStatusGraphic
	select case nStatus and 255
		case 0
			szStatusGraphic = "images/red.gif"
		case 1
			szStatusGraphic = "images/green.gif"
		case 2
			szStatusGraphic = "images/yellow.gif"
		case 4
			szStatusGraphic = "images/red.gif"
		case 8
			szStatusGraphic = "images/yellow.gif"
		case 16
			szStatusGraphic = "images/ico00002.gif"
		case 32
			szStatusGraphic = "images/yellow.gif"
		case 64
			szStatusGraphic = "images/red.gif"
		case 128
			szStatusGraphic = "images/red.gif"
		case else
			szStatusGraphic = "images/red.gif"
	End Select
	OldGetJobStatusGraphic = szStatusGraphic
End Function

Function IsJobRunnable(ByVal nStatus)
	Dim bIsRunnable
	bIsRunnable = False
	nStatus = nStatus and 255
	if nStatus = 0 or nStatus = 4 or nStatus = 16 or nStatus = 64 or nStatus = 128 Then
		bIsRunnable = True
	End if
	IsJobRunnable = bIsRunnable
End Function

Function IsJobStoppable(ByVal nStatus)
	Dim bIsStoppable
	bIsStoppable = False
	nStatus = nStatus and 255
	if nStatus = 1 Then
		bIsStoppable = True
	End if
	IsJobStoppable = bIsStoppable
End Function

Function GetJobStatusGraphic(ByVal nStatus)
	Dim szStatusGraphic
	select case nStatus and 255
		case 0
			szStatusGraphic = "images/ic_stopped.gif"
		case 1
			szStatusGraphic = "images/ic_running.gif"
		case 2
			szStatusGraphic = "images/ic_pending.gif"
		case 4
			szStatusGraphic = "images/ic_stopped.gif"
		case 8
			szStatusGraphic = "images/ic_pending.gif"
		case 16
			szStatusGraphic = "images/ico00002.gif"
		case 32
			szStatusGraphic = "images/ic_pending.gif"
		case 64
			szStatusGraphic = "images/ic_stopped.gif"
		case 128
			szStatusGraphic = "images/ic_stopped.gif"
		case else
			szStatusGraphic = "images/ic_stopped.gif"
	End Select
	GetJobStatusGraphic = szStatusGraphic
End Function

Function GetRunningJobStatusGraphic(ByVal nStatus)
	Dim szStatusGraphic
	if ((nStatus and 1536) = 1536)  then   'RUNNING INACTIVE
			szStatusGraphic = "images/ic_running_inactive.gif"
	elseif (nStatus and 1024) then         'RUNNING SCHEDULED
			szStatusGraphic = "images/ic_running_scheduled.gif"
	elseif (nStatus and 512) then          'RUNNING ACTIVE
			szStatusGraphic = "images/ic_running_active.gif"
	end if
	GetRunningJobStatusGraphic = szStatusGraphic
End Function

Function GetBigJobStatusGraphic(ByVal nStatus)
	Dim szStatusGraphic
	select case nStatus and 255
		case 0
			szStatusGraphic = "images/big_stopped.gif"
		case 1
			szStatusGraphic = "images/big_running.gif"
		case 2
			szStatusGraphic = "images/big_pending.gif"
		case 4
			szStatusGraphic = "images/big_stopped.gif"
		case 8
			szStatusGraphic = "images/big_pending.gif"
		case 16
			szStatusGraphic = "images/ico00002.gif"
		case 32
			szStatusGraphic = "images/big_pending.gif"
		case 64
			szStatusGraphic = "images/big_stopped.gif"
		case 128
			szStatusGraphic = "images/big_stopped.gif"
		case else
			szStatusGraphic = "images/big_stopped.gif"
	End Select
	GetBigJobStatusGraphic = szStatusGraphic
End Function

Function GetJobStatusString(ByVal nStatus)
	Dim szStatusString
	szStatusString = ""
	select case nStatus and 255
		case 0
			szStatusString = SC_READY
		case 1
			if ((nStatus and 1536) = 1536)  then
				szStatusString = SC_RUNNING_INACTIVE
			elseif (nStatus and 1024) then
				szStatusString = SC_RUNNING_SCHEDULED
			elseif (nStatus and 512) then
				szStatusString = SC_RUNNING_ACTIVE
			else
				szStatusString = SC_RUNNING
			end if
		case 2
			szStatusString = SC_PENDING_START
		case 4
			szStatusString = SC_STOPPED
		case 8
			szStatusString = SC_PENDING_STOP
		case 16
			szStatusString = SC_CLOSED
		case 32
			szStatusString = SC_PENDING
		case 64
			szStatusString = SC_STOPPED
		case 128 
			szStatusString = SC_ERROR
		case else
			szStatusString = SC_UNKNOWN
	End Select
	GetJobStatusString = szStatusString
End Function

Function GetJobActionString(nStatus)
	Dim szActionString
	szActionString = ""
	select case nStatus and 255
		case 0
			szActionString = SC_START_JOB
		case 1
			szActionString = SC_STOP_JOB
		case 2
			szActionString = ""
		case 4
			szActionString = SC_START_JOB
		case 8
			szActionString = ""
		case 16
			szActionString = SC_START_JOB
		case 32
			szActionString = ""
		case 64
			szActionString = SC_START_JOB
		case 128 
			szActionString = SC_START_JOB
		case else
			szActionString = ""
	End Select
	GetJobActionString = szActionString
End Function

Function FormatTime(rawTime)
	if rawTime = 999999 Then
		exit Function
	End if
	length = Len(rawTime)
	while(length < 6)
		rawTime = "0" & rawTime
		length = Len(rawTime)
	Wend

	if length > 4 then
		seconds = Right(rawTime, 2)
		minutes = Mid(rawTime, length-3, 2)
		hours = Left(rawTime, length-4)
		unFormattedTime = hours&":"&minutes&":"&seconds
		FormatTime = FormatDateTime(unFormattedTime)
	else
		FormatTime = rawTime
	end if
End Function

Function ParseHour(rawTime)
	length = Len(rawTime)
	while(length < 6)
		rawTime = "0" & rawTime
		length = Len(rawTime)
	Wend

	hours = Left(rawTime, 2)
	if Left(hours, 1) = "0" then
		ParseHour = Right(hours, 1)
	else
		ParseHour = hours
	end if
End Function

Function ParseSecond(rawTime)
	length = Len(rawTime)
	while(length < 6)
		rawTime = "0" & rawTime
		length = Len(rawTime)
	Wend

	seconds = Right(rawTime, 2)
	'drop first 0
	if Left(seconds, 1) = "0" then
		ParseSecond = Right(seconds, 1)
	else
		ParseSecond = seconds
	end if
End Function

Function ParseMinute(rawTime)
	length = Len(rawTime)
	while(length < 6)
		rawTime = "0" & rawTime
		length = Len(rawTime)
	Wend
	minutes = Mid(rawTime, 3, 2)
	if Left(minutes, 1) = "0" then
		ParseMinute = Right(minutes, 1)
	else
		ParseMinute = minutes
	end if
End Function

Function FormatDate(rawDate)
	Dim years, months, days, date_string
  years = Left(rawDate, 4)
  months = Mid(rawDate, 5, 2)
  days = Right(rawDate, 2)
  date_string = months&"/"&days&"/"&years
	if rawDate > 0 Then
	  date_string = FormatDateTime(date_string)
	else
		date_string = rawDate
	End if
  FormatDate = date_string
End Function

Function ParseDay(rawDate)
	days = Right(rawDate, 2)
	if Left(days, 1) = "0" then
		ParseDay = Right(days, 1)
	else
		ParseDay = days
	end if
End Function

Function ParseMonth(rawDate)
	months = Mid(rawDate, 5, 2)
	'drop first 0
	if Left(months, 1) = "0" then
		ParseMonth = Right(months, 1)
	else
		ParseMonth = months
	end if
End Function

Function ParseYear(rawDate)
  ParseYear = Left(rawDate, 4)
End Function

Function PadZero(szNum)
	if len(szNum) = 1 then
		PadZero = "0" & szNum
	else
		PadZero = szNum
	end if

End Function

Function PadCentury(szNum)
	if len(szNum) = 2 then
		if Cint(szNum) > 70 then
			PadCentury = "19" & szNum
		else
			PadCentury = "20" & szNum
		end if
	else
		PadCentury = szNum
	end if

End Function

Function MakeNetiqDate(mm, dd, yy)
	szmonth = PadZero(mm)
	szday = PadZero(dd)
	szyear = PadCentury(yy)
	MakeNetiqDate = szyear & szmonth & szday
End Function

Function MakeNetiqTime(hh, mm, ss, bPM)
	nHour = Cint(hh)
	if bPM then
		if nHour < 12 then
			nHour = nHour + 12
		end if
		szhour = CStr(nHour)
	else
		if nHour = 12 then '12am = 0
			nHour = 0
		end if
		szhour = PadZero(CStr(nHour))
	end if

	szmin = PadZero(mm)
	szsec = PadZero(ss)
	
	MakeNetiqTime = szhour & szmin & szsec
End Function

' Converts vitvit\sql2000;QDB;1szServer
Function ParseRepositoryKey(ByVal szKeyName, ByRef szServer, ByRef szRepository)
	Dim nPos, nRightPos
	nPos = InStr(szKeyName, ";") 
	szServer = Left(szKeyName, nPos - 1)
	nRightPos = InStr(nPos + 1, szKeyName, ";")
	szRepository = Mid(szKeyName, nPos + 1, nRightPos - (nPos + 1))
End Function

' used by netscape charts (and maybe 
Function FullParseRepositoryKey(ByVal szKeyName, ByRef szServer, ByRef szRepository, ByRef nIntegrated)
	Dim nPos, nRightPos
	nPos = InStr(szKeyName, ";") 
	szServer = Left(szKeyName, nPos - 1)
	nRightPos = InStr(nPos + 1, szKeyName, ";")
	szRepository = Mid(szKeyName, nPos + 1, nRightPos - (nPos + 1))
	nIntegrated = Right(szKeyName, Len(szKeyName) - nRightPos)
End Function

' converts either vitvit\sql2000:QDB or \\vitvit\sql2000\QDB
Function ParseRepositoryPath(ByVal szRepositoryPath, ByRef szServer, ByRef szRepository)
	Dim nPos, szDelimiter
	nPos = InStr(szRepositoryPath, "\\")
	if nPos > 0 Then
' "\\server\repository"
		szRepositoryPath = Trim(szRepositoryPath)
		szRepositoryPath = Right(szRepositoryPath, Len(szRepositoryPath) - 2)
		szDelimiter = "\"		
	else
' "server:repository"
		szDelimiter = ":"
	End if
	nPos = InStrRev(szRepositoryPath, szDelimiter)
	szServer = Left(szRepositoryPath, nPos - 1)
	szRepository = Right(szRepositoryPath, Len(szRepositoryPath) - nPos)
End Function

Function SpecialCharactersHandler(ByVal strIn)
	Dim iQuote1, iQuote2, iSemiColon

	'If there is a leading quote or a double quote, we should bracket the string within squiggly brackets
	'Also the case if there is a semicolon anywhere in the string.
	iQuote1 = InStr(strIn, "'")
	iQuote2 = InStr(strIn, """")
	iSemiColon = InStr(strIn, ";")
	
	If (Len(strIn) < 1) Then
		SpecialCharactersHandler = strIn
	ElseIf (iQuote1 = 1) Or (iQuote2 = 1) Or (iSemiColon > 0) Then
		SpecialCharactersHandler = "{" & strIn & "}"
	Else
		SpecialCharactersHandler = strIn
	End If
End Function

' returns a connection string
Function CreateConnectionString(ByVal userName, ByVal passWord, ByVal machine, ByVal database, ByVal nUseNTAuthentication)
	Dim strConnection, strModUsername, strModPassword

	' Check for special characters in the username or password
	strModUsername = SpecialCharactersHandler(userName)
	strModPassword = SpecialCharactersHandler(passWord)

	' fill out the connection string and do not use a dsn
	strConnection = "Provider=SQLOLEDB;SERVER=" & machine & ";UID=" & strModUsername & ";PWD=" & strModPassword & ";APP=WebConsole;LANGUAGE=us_english;DATABASE=" & database
'	strConnection = "Provider=SQLOLEDB;SERVER=" & machine & ";UID=" & userName & ";PWD=" & passWord & ";APP=WebConsole;LANGUAGE=us_english;DATABASE=" & database
' trusted connections in SQL mixed mode
	If nUseNTAuthentication = 1 or nUseNTAuthentication = True or nUseNTAuthentication = "True" Then
'		strConnection = strConnection & ";Trusted_Connection=yes;Integrated Security=SSPI;"
		strConnection = strConnection & ";Integrated Security=SSPI;"
'		strConnection = strConnection & ";Trusted_Connection=yes;"
'		strConnection = strConnection & ";Trusted_Connection=no;"
	End if
' uncomment to do sql connectio testing
'	strConnection = strConnection & ";OLE DB Services=-2"
	CreateConnectionString = strConnection
End Function

Function VerifyConnectionString(ByVal szConnectionString)
	Dim connection, bRealError, error_message, oRecordset
    Set connection = Server.CreateObject("ADODB.Connection")
'    connection.ConnectionTimeout = Session("QDB_ConnectionTimeout")
    connection.ConnectionTimeout = 2
    connection.CommandTimeout = Session("QDB_CommandTimeout")
    On Error Resume Next
	connection.Open szConnectionString
	If (connection.Errors.Count > 0) Then
'Response.write "<BR> Error detected"
		error_message = ""
		bRealError = False
		for i = 0 to connection.Errors.Count - 1
			if (connection.Errors(i).Number <> 0) Then
				bRealError = True
			End if
		next
		error_message = error_message & connection.Errors(0).Description
'Response.write "<BR>error_message: "&error_message
		If (bRealError = True) Then
			connection.Errors.Clear
			connection.Close
			VerifyConnectionString = error_message
			Exit Function
		End if
    End If
'Check that the specified database is a QDB
'	stat = GetPref2(QDB, "machinelist_jobcount")
	Err.Clear
	Set oRecordset = connection.Execute("SELECT COUNT(*) FROM blob")
	connection.Close
	If (Err.Number <> 0 and Err.Number <> -2147217911) Then
' -2147217911 means no permission
		VerifyConnectionString = SC_INVALID_DATABASE
		Exit Function
	End If
	If Err.Number = -2147217911 Then
		VerifyConnectionString = SC_NO_PERMISSION
		Exit Function
	End if
	VerifyConnectionString = ""
End Function

' Returns an error message if the connection failed
Function VerifyConnection(ByVal userName, ByVal password, ByVal machine, ByVal database, ByVal nUseNTAuthentication)
	Dim szConnectionString, szError
	if UCase(TypeName(nUseNTAuthentication)) = "BOOLEAN" Then
		if nUseNTAuthentication = True then
			nUseNTAuthentication = 1
		else
			nUseNTAuthentication = 0
		End if
	End if
	szConnectionString = CreateConnectionString(userName, password, machine, database, nUseNTAuthentication)
	szError = VerifyConnectionString(szConnectionString)
	if Len(szError) > 0 Then
		VerifyConnection = szError
		Exit Function
	End if
	szError = TestNetiqoleLogin(machine, database, userName, password, nUseNTAuthentication > 0)
	VerifyConnection = szError
End Function

Function CloseWizardWindow()
'todo: need to change this to strip out anything after the question mark
%>
<SCRIPT LANGUAGE="javascript">
<!--
	var szLocation;
	szLocation = new String(window.parent.window.opener.location);
	szLocation = szLocation.replace(/#/, "");
	szLocation = szLocation.replace(/\?.*/, "");

//	window.parent.window.opener.location.replace(window.parent.window.opener.location.pathname);


//window.parent.window.opener.location.replace("../portal.asp");
	window.parent.window.opener.location.replace(new String(szLocation));
	parent.close();
//parent.window.opener.location = parent.window.opener.location;
//parent.close()
//-->
</SCRIPT>

<%
	Response.End
End Function

Function CreateCleanURL(ByVal szURL)
	Dim oRegExp, sz
	Set oRegExp = New RegExp
	sz = "http://nodoubt/foo.asp#sdgs"
	oRegExp.pattern = "#.*"
	sz = oRegExp.Replace(sz, "")
	CreateCleanURL = sz
End Function

Function CheckLoginStatus()
	Dim oRecordset, bExit
	bExit = False
	If CInt(Session("loginStatus")) = 0 Then
		Session.abandon
		bExit = True
	End if
	if bExit = False Then
' check that the current repository is valid just in case a different user
' erased this registered repository, or the repository was uninstalled
		Set oRecordset = GetUncachedRecordset("SELECT 1")
		if TypeName(oRecordset) = "Nothing" Then
' respository doesn't exist, log off
			bExit = True
		Else
			oRecordset.Close
		End if
	End if
	if bExit Then
%>
<SCRIPT LANGUAGE="javascript">
szLocation = window.parent.location.toString().toUpperCase();
if (szLocation.indexOf("PORTAL") > 0)
{
	window.location = "Login.asp";
}
else if (szLocation.indexOf("REPOSITORYFRAME") > 0)
{
	window.parent.location = "Login.asp";
}
else
{
	window.parent.parent.location = "Login.asp";
}
//window.top.location="Login.asp";
</SCRIPT>
<%
		Response.End
	End if
End Function

Function CheckLoginStatusFromPortal()
	Dim oRecordset, bExit
	bExit = False
	If CInt(Session("loginStatus")) = 0 Then
		Session.abandon
		bExit = True
	End if

' do no check whether the current repository is valid just in case a different user
' erased this registered repository, or the repository was uninstalled.
' because at portal page, the web console is not associated with
' a specific repository

	if bExit Then
%>
<SCRIPT LANGUAGE="javascript">
szLocation = window.parent.location.toString().toUpperCase();
if (szLocation.indexOf("PORTAL") > 0)
{
	window.location = "Login.asp";
}
else if (szLocation.indexOf("REPOSITORYFRAME") > 0)
{
	window.parent.location = "Login.asp";
}
else
{
	window.parent.parent.location = "Login.asp";
}
//window.top.location="Login.asp";
</SCRIPT>
<%
		Response.End
	End if
End Function

Function SwitchViewByID(nViewID)
	Dim recordset, szView	
	
	szView = ""
	Set recordset = ViewNameFromViewIDRecordset(nViewID)	
	
	if recordset.EOF Then
		recordset.Close			
	else
		szView = recordset("Name")
		recordset.Close
	End if
	SwitchView(szView)
End Function

' this needs to be changed so that if szViewName = "" Then
' switch to the first available view
' We need to change this so that it checks security 
' before it switches
Function SwitchView(szViewName)
	Dim recordset, nViewID, allowedViewsArray
	if Len(szViewName) > 0 Then
		Session("currentViewName") = szViewName
	End if
	allowedViewsArray = Session("AllowedViewsArray")
	if Len(szViewName) = 0 and isArray(allowedViewsArray) Then
		'nViewID = allowedViewsArray(0)
		nViewID = FindFirstAllowedView()
		'What should we do if no rights to any view,
		'simply logout for now
		if nViewID = -1 Then
			Session("loginStatus") = 0
			CheckLoginStatus()
		End if
	else
		Set recordset = ViewIDFromViewNameRecordset(szViewName)
		if recordset.EOF Then
			recordset.Close
			Set recordset = ViewsRecordset()
		End if
		nViewID = recordset("ViewID")
		recordset.close
	End if
	Session("currentViewID") = nViewID
' when we change the viewid, we also need to change the rootid
	Set recordset = RootIDRecordset(nViewID)
	nRootID = recordset("ObjID")
	Session("topLevel_rootID") = nRootID
	Session("RootID") = nRootID
	recordset.close
	Session("EventList_Mode") = MODE_PARENT
	Session("JobList_Mode") = MODE_PARENT
	
	'Set the OverWrite Rights
	SetOverWriteRightsForView(nViewID)
End Function

'ENG180104
Function SetOverWriteRightsForView(nViewID)

if not ( (IsNull(Session("OverWriteRights")) or isEmpty(Session("OverWriteRights")))  ) then
	overWriteRolesArray = Session("OverWriteRights")
	NumRows = ubound(overWriteRolesArray, 1)
	NumCols = Ubound(overWriteRolesArray, 2)
	bViewFound = false
		
	for nRow = 0 to NumRows - 1
		if overWriteRolesArray(nRow, 0) = nViewID then
			
			'Set the Over write rights
			for nCol = 1 to NumCols - 1
				szRight = overWriteRolesArray(nRow, nCol)
				if InStr(szRight, "|") > 0 then
					nRightID = CInt(Mid(szRight, 1, InStr(szRight, "|")-1))
					nValue = CInt(Mid(szRight, InStr(szRight, "|") + 1))
					select case nRightID
						case SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE
							Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = nValue
						case SECRIGHT_JOBSEXISTING_DELETE
							Session("SECRIGHT_JOBSEXISTING_DELETE") = nValue
						case SECRIGHT_JOBSNEW_START
							Session("SECRIGHT_JOBSNEW_START") = nValue
						case SECRIGHT_EVENT_ACKCLOSE
							Session("SECRIGHT_EVENT_ACKCLOSE") = nValue
						case SECRIGHT_EVENT_COMMENTS
							Session("SECRIGHT_EVENT_COMMENTS") = nValue
						case SECRIGHT_EVENT_DELETE
							Session("SECRIGHT_EVENT_DELETE") = nValue
						case SECRIGHT_TREEVIEW_ADDMACHINE
							Session("SECRIGHT_TREEVIEW_ADDMACHINE") = nValue
						case SECRIGHT_TREEVIEW_DELETEMACHINE
							Session("SECRIGHT_TREEVIEW_DELETEMACHINE") = nValue
						case SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP
							Session("SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP") = nValue
						case SECRIGHT_TREEVIEW_DELETEMACHINEGROUP
							Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP") = nValue
						case SECRIGHT_TREEVIEW_MAINTENANCEMODE
							Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = nValue
						case SECRIGHT_CHARTCONSOLE_RUN
							Session("SECRIGHT_CHARTCONSOLE_RUN") = nValue
						case SECRIGHT_CHARTCONSOLE_PUBLIC
							Session("SECRIGHT_CHARTCONSOLE_PUBLIC") = nValue						
					end select
				end if
			next
			
			bViewFound = true
			Exit For 'Break the For loop
		end if 
	next
	
	'Set Default Rights for a selected view
	if not bViewFound then
		SetDefaultRights(Session("RoleID"))
	end if
end if
End Function

Function FindFirstAllowedView()
	Dim recordset, nViewID, allowedViewsArray, bFound, bEOF
	bFound  = FALSE
	nViewID = -1
	allowedViewsArray = Session("AllowedViewsArray")	

	'### make sure we select a view that still exist
	for ix = lbound(allowedViewsArray) to ubound(allowedViewsArray)
		nViewID = allowedViewsArray(ix)
		Set recordset = ViewRecordset(nViewID)
		bEOF = recordset.EOF
		recordset.Close
		Set recordset = NOTHING
		if NOT bEOF Then				
			bFound = TRUE
			exit for
		End if
	next
	If bFound Then
		FindFirstAllowedView = nViewID
	Else
		FindFirstAllowedView = -1
	End if

End Function

Function GetSortImage()
	Dim szSortImage
	if Session("lastSortDir") = "DESC" Then
		szSortImage = "down"
	Else
		szSortImage = "up"
	End if
	szSortImage = "images/sort_" & szSortImage & "_bl.gif"
	GetSortImage = szSortImage
End Function

Function CreateColumnHeaderLink(szSortName, szSortBy, szDisplayedName)
	Dim szClass, szSortImage, szDestURL
    Dim szDisplayedName2
	szDestURL = Request.ServerVariables("PATH_INFO")
	szSortImage = ""
' to sort by status, we need to do a little hard coding
	if Session(szSortName) = szSortBy or (Len(Session(szSortName)) > 100 and szDisplayedName = SC_STATUS) Then
		szClass = "black"
		if Session("lastSortDir" & szSortBy) = "DESC" Then
			szSortImage = "sort_up_bl.gif"
		else
			szSortImage = "sort_down_bl.gif"
		End if
		szSortImage = "<IMG SRC=""images/" & szSortImage & """ BORDER=""0"">"
	else
		szClass = "white"
	End if
    szDisplayedName2 = Replace( szDisplayedName, "<nobr>", "" )
    szDisplayedName2 = Replace( szDisplayedName2, "</nobr>", "" )
%>
	<A HREF="<%=szDestURL%>?sortby=<%=szSortBy%>" class="<%=szClass%>" TITLE="<%=SC_SORT_BY%>&nbsp;<%=szDisplayedName2%>"><B CLASS="<%=szClass%>"><%=szDisplayedName%></B><%=szSortImage%></A>
<%
End Function

Function CreateImageColumnHeaderLink(ByVal szSortName, ByVal szSortBy, ByVal szDisplayedName, ByVal szImageURL)
	Dim szClass, szSortImage, szDestURL
	szDestURL = Request.ServerVariables("PATH_INFO")
	szSortImage = ""
	if Session(szSortName) = szSortBy Then
		szClass = "black"
		if Session("lastSortDir" & szSortBy) = "DESC" Then
			szSortImage = "sort_up_bl.gif"
		else
			szSortImage = "sort_down_bl.gif"
		End if
		szSortImage = "<IMG SRC=""images/" & szSortImage & """ BORDER=""0"">"
	else
		szClass = "white"
	End if
	szSortBy = Server.URLEncode(szSortBy)
    szDisplayedName = Replace( szDisplayedName, "<nobr>", "" )
    szDisplayedName = Replace( szDisplayedName, "</nobr>", "" )
%>
	<A HREF="<%=szDestURL%>?sortby=<%=szSortBy%>" class="<%=szClass%>" TITLE="<%=SC_SORT_BY%>&nbsp;<%=szDisplayedName%>"><B CLASS="<%=szClass%>"><%=szImageURL%></B><%=szSortImage%></A>
<%
End Function

' only supports javascript links
Function CreateCrossSectionHTMLWithSeverityLinks(ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic, ByVal szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic, szBase)
	Dim szFirstGif, szLastGif, nPos
	szFirstGif = ""
	szLastGif = ""
	if nSevere > 0 Then
		szFirstGif = "images/ecs_r_left.gif"
	elseif nWarning > 0 Then
		szFirstGif = "images/ecs_y_left.gif"
	elseif nInformational > 0 Then
		szFirstGif = "images/ecs_g_left.gif"
	elseif nDiagnostic > 0 Then
		szFirstGif = "images/ecs_b_left.gif"
	End if
	if nDiagnostic > 0 Then
		szLastGif = "images/ecs_b_right.gif"
	elseif nInformational > 0 Then
		szLastGif = "images/ecs_g_right.gif"
	elseif nWarning > 0 Then
		szLastGif = "images/ecs_y_right.gif"
	elseif nSevere > 0 Then
		szLastGif = "images/ecs_r_right.gif"
	End if
	szLinkSevere1 = szLinkSevere
	nPos = InStr(szLinkSevere, "JavaScript")
	if nPos <= 0 Then
		szLinkSevere1 = "JavaScript:location.replace(new String('" & szLinkSevere & "'))"
		szLinkSevere1 = Replace(szLinkSevere1, "\", "\\")	
	End if
	szLinkWarning1 = szLinkWarning
	nPos = InStr(szLinkWarning, "JavaScript")
	if nPos <= 0 Then
		szLinkWarning1 = "JavaScript:location.replace(new String('" & szLinkWarning & "'))"
		szLinkWarning1 = Replace(szLinkWarning1, "\", "\\")
	End if
	
	szLinkInformational1 = szLinkInformational
	nPos = InStr(szLinkInformational, "JavaScript")
	if nPos <= 0 Then
		szLinkInformational1 = "JavaScript:location.replace(new String('" & szLinkInformational & "'))"
		szLinkInformational1 = Replace(szLinkInformational1, "\", "\\")
	End if
	
	szLinkDiagnostic1 = szLinkDiagnostic
	nPos = InStr(szLinkDiagnostic, "JavaScript")
	if nPos <= 0 Then
		szLinkDiagnostic1 = "JavaScript:location.replace(new String('" & szLinkDiagnostic & "'))"
		szLinkDiagnostic1 = Replace(szLinkDiagnostic1, "\", "\\")
	End if

	if Len(szFirstGif) > 0 Then
%>
			<TABLE CELLPADDING="0" CELLSPACING="0" HEIGHT="16">
			<TR>
				<TD WIDTH="5" VALIGN="middle" ALIGN="left"><IMG SRC="<%=szFirstGif%>" WIDTH="5" HEIGHT="16" BORDER="0"></tD>
<%
	if nSevere > 0 Then
	
%>
				<TD TITLE="<%=SC_VIEW_OPEN_SEVERE_EVENTS_ON & " " & szBase%>"  onclick="<%=szLinkSevere1%>" ID="tdSevere" NAME="tdSevere" class="ecs_red" WIDTH="<%=nSevere%>" VALIGN="middle"><A HREF="<%=szLinkSevere%>" CLASS="white"><%=nSevere%></A></tD>
<%
	End if
	If nWarning > 0 Then
%>
				<TD TITLE="<%=SC_VIEW_OPEN_WARNING_EVENTS_ON & " " & szBase%>" onclick="<%=szLinkWarning1%>" ID="tdWarning" NAME="tdWarning" class="ecs_yellow" WIDTH="<%=nWarning%>" VALIGN="middle"><A HREF="<%=szLinkWarning%>" CLASS="white"><%=nWarning%></A></tD>
<%
	End if
	If nInformational > 0 Then
%>
				<TD TITLE="<%=SC_VIEW_OPEN_INFORMATIONAL_EVENTS_ON & " " & szBase%>" onclick="<%=szLinkInformational1%>" ID="tdInformational" NAME="tdInformational" class="ecs_green" WIDTH="<%=nInformational%>" VALIGN="middle"><A HREF="<%=szLinkInformational%>" CLASS="white"><%=nInformational%></A></tD>
<%
	End if
	If nDiagnostic > 0 Then
%>
				<TD TITLE="<%=SC_VIEW_OPEN_DIAGNOSTIC_EVENTS_ON & " " & szBase%>" onclick="<%=szLinkDiagnostic1%>" ID="tdDiagnostic" NAME="tdDiagnostic" class="ecs_blue" WIDTH="<%=nDiagnostic%>" VALIGN="middle"><A HREF="<%=szLinkDiagnostic%>" CLASS="white"><%=nDiagnostic%></A></tD>
<%
	End if
%>
				<TD WIDTH="5" VALIGN="middle" ALIGN="right"><IMG SRC="<%=szLastGif%>" WIDTH="5" HEIGHT="16" BORDER="0"></tD>
				<TD WIDTH="100%">&nbsp;</tD>
			</TR>
			</tABLE>
<%
	Else
		Response.Write "&nbsp;"
	End if
End Function


' to be replaced with CreateCrossSectionHTMLWithSeverityLinks
' szLink is either something like "ParentEventList.asp" or "JavaScript:foo()"
Function CreateCrossSectionHTML(ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic, ByVal szLink)
	Dim szFirstGif, szLastGif, szLinkJS, nPos
	szFirstGif = ""
	szLastGif = ""
	if nSevere > 0 Then
		szFirstGif = "images/ecs_r_left.gif"
	elseif nWarning > 0 Then
		szFirstGif = "images/ecs_y_left.gif"
	elseif nInformational > 0 Then
		szFirstGif = "images/ecs_g_left.gif"
	elseif nDiagnostic > 0 Then
		szFirstGif = "images/ecs_b_left.gif"
	End if
	if nDiagnostic > 0 Then
		szLastGif = "images/ecs_b_right.gif"
	elseif nInformational > 0 Then
		szLastGif = "images/ecs_g_right.gif"
	elseif nWarning > 0 Then
		szLastGif = "images/ecs_y_right.gif"
	elseif nSevere > 0 Then
		szLastGif = "images/ecs_r_right.gif"
	End if
	nPos = InStr(szLink, "JavaScript")
	if nPos > 0 Then
		szLinkJS = szLink
	else
		szLinkJS = "JavaScript:location.replace(new String('" & szLink & "'))"
		szLinkJS = Replace(szLinkJS, "\", "\\")
	End if
	if Len(szFirstGif) > 0 Then
%>
			<TABLE CELLPADDING="0" CELLSPACING="0" HEIGHT="16">
			<TR>
				<TD WIDTH="5" VALIGN="middle" ALIGN="left"><IMG SRC="<%=szFirstGif%>" WIDTH="5" HEIGHT="16" BORDER="0"></tD>
<%
	if nSevere > 0 Then
%>
				<TD onclick="<%=szLinkJS%>" ID="tdSevere" class="ecs_red" WIDTH="<%=nSevere%>" VALIGN="middle">&nbsp;<A HREF="<%=szLink%>" CLASS="white"><%=nSevere%></A></tD>
<%
	End if
	If nWarning > 0 Then
%>
				<TD onclick="<%=szLinkJS%>" ID="tdWarning" class="ecs_yellow" WIDTH="<%=nWarning%>" VALIGN="middle">&nbsp;<A HREF="<%=szLink%>" CLASS="white"><%=nWarning%></A></tD>
<%
	End if
	If nInformational > 0 Then
%>
				<TD onclick="<%=szLinkJS%>" ID="tdInformational" class="ecs_green" WIDTH="<%=nInformational%>" VALIGN="middle">&nbsp;<A HREF="<%=szLink%>" CLASS="white"><%=nInformational%></A></tD>
<%
	End if
	If nDiagnostic > 0 Then
%>
				<TD onclick="<%=szLinkJS%>" ID="tdDiagnostic" class="ecs_blue" WIDTH="<%=nDiagnostic%>" VALIGN="middle">&nbsp;<A HREF="<%=szLink%>" CLASS="white"><%=nDiagnostic%></A></tD>
<%
	End if
%>
				<TD WIDTH="5" VALIGN="middle" ALIGN="right"><IMG SRC="<%=szLastGif%>" WIDTH="5" HEIGHT="16" BORDER="0"></tD>
				<TD WIDTH="100%">&nbsp;</tD>
			</TR>
			</tABLE>
<%
	Else
		Response.Write "&nbsp;"
	End if
End Function

' assumes g_nMaxOpenEvents set
Function CreateCrossSectionScript()
%>
<SCRIPT LANGUAGE="JavaScript">
var g_nMaxOpenEvents = <%=g_nMaxOpenEvents%>;

function AdjustCrossSectionOfTD(szTdId)
{
	var oTd, nWidth, nMaxOpenEvents;
	nMaxOpenEvents = g_nMaxOpenEvents;
	if (nMaxOpenEvents < 1)
	{
		nMaxOpenEvents = 1;
	}
	try
	{
		oTd = eval("document.getElementsByName(\"" + szTdId + "\")")
	}
	catch(e)
	{
		return;
	}
	nLength = parseInt(oTd.length)
	if (isNaN(nLength))
	{
		nWidth = oTd.width * 100 / nMaxOpenEvents;
		if (nWidth < 1) 
		{
			nWidth = 1;
		}
		oTd.width = nWidth + "%";
	}
	else
	{
		for (i=0; i < nLength; i++)
		{
			nWidth = oTd[i].width * 100 / nMaxOpenEvents;
			if (nWidth < 1) 
			{
				nWidth = 1;
			}
			oTd[i].width = nWidth + "%";
		}
	}
}

function AdjustCrossSection()
{
	AdjustCrossSectionOfTD("tdSevere");
	AdjustCrossSectionOfTD("tdWarning");
	AdjustCrossSectionOfTD("tdInformational");
	AdjustCrossSectionOfTD("tdDiagnostic");
}

</SCRIPT>

<%
End Function

Function CreateLocalizedJS()
%>

function RespondBottom(mode, nValue, szID)
{
//alert("respondbottom");
	nID = parseInt(szID);
//alert(nID);
//alert(nValue);
	if (mode == 3)
	{
		if (nValue == 0)
		{
			alert("<%=SC_THAT_EVENT_HAS_BEEN_DELETED_ALREADY%>");
			return;
		}
		Events(nID);
	}
	else // 4
	{
		if (nValue == 0)
		{
			alert("<%=SC_THAT_JOB_HAS_BEEN_DELETED_ALREADY%>");
			return;
		}
		Jobs(nID);
	}
}

function TryJobs(nJobID)
{
	nJobExists = GetJobExists(nJobID)

	//code fork
	if (IsIE())
	{
		if (nJobExists == 0)
		{
			alert("<%=SC_THAT_JOB_HAS_BEEN_DELETED_ALREADY%>");
			return;
		}
		Jobs(nJobID);
	}
}

function TryEvents(nEventID)
{
	nEventExists = GetEventExists(nEventID)
	
	//code fork
	if (IsIE())
	{
		if (nEventExists == 0)
		{
			alert("<%=SC_THAT_EVENT_HAS_BEEN_DELETED_ALREADY%>");
			return;
		}
		Events(nEventID);
	}
}
<%
End Function

Function StripKSBag(ByVal szKnowledgeScript)
	Dim nPos
	nPos = Instr(szKnowledgeScript, ":")
	if nPos > 0 Then
		szKnowledgeScript = right(szKnowledgeScript, Len(szKnowledgeScript) - nPos)
	End if
	StripKSBag = szKnowledgeScript
End Function

Function GetRootPath()
	Dim szRootPath, szPathInfo, nPos
	szRootPath = ""
	szPathInfo = Request.ServerVariables("PATH_INFO")
	nPos = Instr(szPathInfo, "wizards")
	if nPos > 0 Then
		szRootPath = "../"
	End if
	GetRootPath = szRootPath
End Function

' Because of IE 5.0 limitations (but not IE 5.5)
' we need to remove the <A HREF="#"> tag or else our form submit won't execute
' This results in a missing onMouseOver textdecoration
Function CreateOrangeButtonTableRow(ByVal szLink, ByVal szDisplayedText)
	Dim szRootPath
	szRootPath = GetRootPath
%>
		<TR class="nn_hotlink" onClick="<%=szLink%>"><TD VALIGN="top" ALIGN="right"><IMG SRC="<%=szRootPath%>images/button2_left.jpg" BORDER="0"></TD>
			<TD CLASS="singlelinebutton" VALIGN="middle" ALIGN="center"><NOBR><A HREF=<%=szLink%>><%=szDisplayedText%></A></NOBR></TD>
			<TD VALIGN="top" ALIGN="left"><IMG SRC="<%=szRootPath%>images/button2_right.jpg" BORDER="0"></TD>
		</TR>
<%	
End Function

' same as CreateButtonTableRow, but wimpy version that doesn't use text decoration for
' compatibility with IE 5.0
Function CreateGreenButtonTableRow(ByVal szLink, ByVal szDisplayedText)
%>
		<TR class="nn_hotlink" onClick="<%=szLink%>"><TD VALIGN="top" ALIGN="right"><IMG SRC="<%=szRootPath%>images/button_left.jpg" BORDER="0"></TD>
			<TD CLASS="button" VALIGN="middle" ALIGN="center"><NOBR><A HREF="<%=szLink%>"><%=szDisplayedText%></A></NOBR></TD>
			<TD VALIGN="top" ALIGN="left"><IMG SRC="<%=szRootPath%>images/button_right.jpg" BORDER="0"></TD>
		</TR>
<%	
End Function

Function CreateButtonTableRow(ByVal szLink, ByVal szDisplayedText)
	Dim szRootPath
	szRootPath = GetRootPath
%>

		<TR class="nn_hotlink" onClick="<%=szLink%>"><TD VALIGN="top" ALIGN="right"><IMG SRC="<%=szRootPath%>images/button_left.gif" BORDER="0"></TD>
			<TD CLASS="button" VALIGN="middle" ALIGN="center"><NOBR><A href="<%=szLink%>"><%=szDisplayedText%></A></NOBR></TD>
			<TD VALIGN="top" ALIGN="left"><IMG SRC="<%=szRootPath%>images/button_right.gif" BORDER="0"></TD>
		</TR>
<%	
End Function

Function CreateButtonTable(ByVal szLink, ByVal szDisplayedText)
%>
	<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
CreateButtonTableRow szLink, szDisplayedText
%>
	</TABLE>
<%
End Function

Function CreateQuickFindHandler()
	Dim szQueryString
	szQueryString = Request("QUERY_STRING")
	If Instr(szQueryString, "portal") Then
		SwitchView ""
	End if
	CreateClientSqlScripts Session("currentViewID")
%>

//ENG193508 [Diwakar]: Encrypt string
function xor_str(to_enc)
{
	var xor_key=6
	var the_res="";//the result will be here
	for(i=0;i<to_enc.length;++i)
	{
		the_res+=String.fromCharCode(xor_key^to_enc.charCodeAt(i));
	}
	return the_res;
}

function SubmitXMLQuery(szQuery, szServer, szRepository)
{
	var szRequest;
	szQuery = xor_str(szQuery);	//ENG193508 [Diwakar]: Encrypt query string
	szQuery = escape(szQuery);
	szQuery = szQuery.replace(/\+/g,"%2B"); //ENG193508: encode plus sign to hexadecimal to avoid conversion to space in URL query string
	szRequest = "xmlRecordset.asp";
	szRequest += "?query=" + szQuery;
	if (szServer.length > 0)
	{
		szRequest += "&Server=" + szServer;
	}
	if (szRepository.length > 0)
	{
		szRequest += "&Repository=" + szRepository;
	}
//alert(szRequest);
	oXMLDOMDocument.async = false;
	oXMLDOMDocument.src = szRequest;
}

function SubmitASPQuery(mode, szQuery, szServer, szRepository, szInput)
{
	var szRequest, szCountName;
	szQuery = xor_str(szQuery);	//ENG193508 [Diwakar]: Encrypt query string
	szQuery = escape(szQuery);
	szQuery = szQuery.replace("+","%2B"); //ENG193508: encode plus sign to hexadecimal to avoid conversion to space in URL query string 
	szRequest = "xmlRecordset.asp";
	szRequest += "?query=" + szQuery;
	if (szServer.length > 0)
	{
		szRequest += "&Server=" + szServer;
	}
	if (szRepository.length > 0)
	{
		szRequest += "&Repository=" + szRepository;
	}
	if (mode == 2)
	{
		szRequest += "&CountName=ComputerCount";
	}
	else if (mode == 3)
	{
		szRequest += "&CountName=EventCount";
	}
	else // 4
	{
		szRequest += "&CountName=JobCount";	
	}
	window.top.ProcessExistQuery(0, mode, szRequest, szServer, szRepository, szInput);			
}

function RespondTop(mode, szServer, szRepository, szInput, szValue)
{
//alert("respondtop");
//alert(szValue);
	nValue = parseInt(szInput);
	switch (mode)
	{
		case 2:
// computers
			if (szValue == 0)
			{
				alert("<%=SC_COMPUTER%>" + " " + szInput + " " + "<%=SC_DOESNOT_EXIST%>");
				return false;
			}
// this needs to change
			if (szServer.length == 0)
			{
				window.parent.bottom.location.replace(new String("ComputerDetailsFrame.asp?ComputerName=" + szInput));
			}
			else
			{
				window.location.replace(new String("Portal.asp?ComputerName=" + szInput + "&Server=" + szServer + "&Repository=" + szRepository));
			}
			return false;
		case 3:
// events
			if (szValue == 0)
			{
				alert("<%=SC_EVENT%>" + " " + nValue + " " + "<%=SC_DOESNOT_EXIST%>");
				return false;
			}
// this needs to change
			if (szServer.length == 0)
			{
				window.parent.bottom.location.replace(new String("ChildrenEventFrame.asp?Search=1&EventID=" + nValue));
			}
			else
			{
				window.location.replace(new String("Portal.asp?EventID=" + nValue + "&Server=" + szServer + "&Repository=" + szRepository));
			}
			return false;
		case 4:
// jobs
			if (szValue == 0)
			{
				alert("<%=SC_JOB%>" + " " + nValue + " " + "<%=SC_DOESNOT_EXIST%>");
				return false;
			}
// this needs to change
			if (szServer.length == 0)
			{
				window.parent.bottom.location.replace(new String("ChildrenJobFrame.asp?Search=1&JobID=" + nValue));
			}
			else
			{
				window.location.replace(new String("Portal.asp?JobID=" + nValue + "&Server=" + szServer + "&Repository=" + szRepository));
			}
			return false;
	}
	return false;

}


function QuickFind()
{
	var oCombo, oRepositoriesCombo, oTextField, nSelectedIndex, szQuery, szInput, szValue, nValue, nSelectedRepository, szServer, szRepository, stringArray, sRepoName;
	szServer = "";
	szRepository = "";

	//nn6 compatability
	oCombo = document.getElementById("CRITERIA");
	oTextField = document.getElementById("QUICKFIND_VALUE");
	oRepositoriesCombo = document.getElementById("REPOSITORIES");

	nSelectedIndex = oCombo.selectedIndex;
	if (nSelectedIndex < 2)
	{
		alert("<%=SC_PLEASE_SELECT_CRITERION%>");
		return false;
	}
	if (oRepositoriesCombo != null)
	{
		nValue = oRepositoriesCombo.selectedIndex;
		if (nValue < 2)
		{
			alert("<%=SC_PLEASE_SELECT_REPOSITORY%>");
			return false;
		}
		oOption = oRepositoriesCombo.options[nValue];
		szValue = oOption.innerHTML; //szValue = oOption.innerText;
		stringArray = szValue.split(":");
		szServer = stringArray[0];
		szRepository = stringArray[1];
	}
	szInput = oTextField.value;
	if (szInput.length == 0)
	{
		switch (nSelectedIndex)
		{
			case 2:
			alert("<%=SC_PLEASE_ENTER_COMPUTER%>");
			break;

			case 3:
			alert("<%=SC_PLEASE_ENTER_EVENT%>");
			break;

			case 4:
			alert("<%=SC_PLEASE_ENTER_JOB%>");
			break;
		}
		return false;
	}
	nValue = parseInt(szInput);
	switch (nSelectedIndex)
	{
		case 2:
// computers
			szInput = szInput.toUpperCase();
			szQuery = ComputerExistsQuery(szInput);
//alert(szQuery);
// yep, these need to change too
			//code fork
			if (IsIE())
			{
				SubmitXMLQuery(szQuery, szServer, szRepository);
				objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName("z:row");
				objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
				if (objXMLDOMNodeRow == null)
				{
					alert ("<%=SC_INVALID_VALUE%>");
					return false;
				}
				objXMLDOMNodeMap = objXMLDOMNodeRow.attributes;
				szValue = objXMLDOMNodeMap.getNamedItem("ComputerCount").value;
				if (szValue == 0)
				{
					alert("<%=SC_COMPUTER%>" + " " + szInput + " " + "<%=SC_DOESNOT_EXIST%>");
					return false;
				}
			}
			else
			{
				SubmitASPQuery(2, szQuery, szServer, szRepository, szInput);
//alert("done proc");
				return false;
			}
// this needs to change
			if (szServer.length == 0)
			{
				window.parent.bottom.location.replace(new String("ComputerDetailsFrame.asp?ComputerName=" + szInput));
			}
			else
			{
				sRepoName = szQuery = escape(szRepository);
				sRepoName = sRepoName.replace("+","%2B");
				window.location.replace(new String("Portal.asp?ComputerName=" + szInput + "&Server=" + szServer + "&Repository=" + sRepoName));
			}
			return false;
		case 3:
// events

			if (isNaN(nValue))
			{
				alert("<%=SC_PLEASE_ENTER_NUMBER%>");
				return false;
			}
			if (nValue > 2147483647)
			{
				alert("<%=SC_INVALID_VALUE%>");
				return false;
			}

			szQuery = EventExistsQuery(nValue);

			//code fork
			if (IsIE())
			{
				SubmitXMLQuery(szQuery, szServer, szRepository);
				objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName("z:row");
				objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
				if (objXMLDOMNodeRow == null)
				{
					alert ("<%=SC_INVALID_VALUE%>");
					return false;
				}
				objXMLDOMNodeMap = objXMLDOMNodeRow.attributes;
				szValue = objXMLDOMNodeMap.getNamedItem("EventCount").value;

				if (szValue == 0)
				{
					alert("<%=SC_EVENT%>" + " " + nValue + " " + "<%=SC_DOESNOT_EXIST%>");
					return false;
				}
// this needs to change
//
				if (szServer.length == 0)
				{
					var sLocation;
					sLocation = new String(window.parent.bottom.location);
					if (sLocation.indexOf("PortalChildrenEventFrame.asp")==-1)
					{
						window.parent.bottom.location.replace(new String("ChildrenEventFrame.asp?Search=1&EventID=" + nValue));
					}
					else
					{
						window.parent.bottom.location.replace(new String("PortalChildrenEventFrame.asp?Search=1&EventID=" + nValue));
					}
				}
				else
				{
					sRepoName = szQuery = escape(szRepository);
					sRepoName = sRepoName.replace("+","%2B");
					window.location.replace(new String("Portal.asp?EventID=" + nValue + "&Server=" + szServer + "&Repository=" + sRepoName));
				}
				return false;
			}
			else //nn6
			{
				SubmitASPQuery(3, szQuery, szServer, szRepository, szInput);
				return false;
			}
		case 4:
// jobs
			if (isNaN(nValue))
			{
				alert("<%=SC_PLEASE_ENTER_NUMBER%>");
				return false;
			}
			if (nValue > 2147483647)
			{
				alert("<%=SC_INVALID_VALUE%>");
				return false;
			}

			szQuery = JobExistsQuery(nValue);
			//code fork
			if (IsIE())
			{
				SubmitXMLQuery(szQuery, szServer, szRepository);
				objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName("z:row");
				objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
				if (objXMLDOMNodeRow == null)
				{
					alert ("<%=SC_INVALID_VALUE%>");
					return false;
				}
				objXMLDOMNodeMap = objXMLDOMNodeRow.attributes;
				szValue = objXMLDOMNodeMap.getNamedItem("JobCount").value;
				if (szValue == 0)
				{
					alert("<%=SC_JOB%>" + " " + nValue + " " + "<%=SC_DOESNOT_EXIST%>");
					return false;
				}
// this needs to change
				if (szServer.length == 0)
				{
					window.parent.bottom.location.replace(new String("ChildrenJobFrame.asp?Search=1&JobID=" + nValue));
				}
				else
				{
					sRepoName = szQuery = escape(szRepository);
					sRepoName = sRepoName.replace("+","%2B");
					window.location.replace(new String("Portal.asp?JobID=" + nValue + "&Server=" + szServer + "&Repository=" + sRepoName));
				}
				return false;
			}
			else //nn6
			{
				SubmitASPQuery(4, szQuery, szServer, szRepository, szInput);
				return false;
			}

	}
	return false;
}
<%
End Function

Function GetPreferences()
	Dim recordset, szMachine, szUser, szSectionName, szKeyName, szValue, vt
	szSectionName = "Web Preferences"
	szMachine = "*" ' all webconsoles should share the same preference
	szUser = Session("QDB_RuntimeUserName")
' This is the wrong user for connected QDB's, but oh well
	Set recordset = GetPrefBySectionRecordset(szMachine, szUser, szSectionName)
	while not recordset.EOF
		szKeyName = recordset("KeyName")
		szValue = recordset("Value")
		vt = VarType(Session(szKeyName))
		if (vt = vbInteger) Then
			Session(szKeyName) = CInt(szValue)
		else
			Session(szKeyName) = szValue
		End if
		recordset.MoveNext
	Wend
End Function

Function AddToArray(theArray, ByVal theValue)
	Redim Preserve theArray(UBound(theArray) + 1)
	theArray(UBound(theArray)) = theValue
End Function

Function AddToDistinctArray(theArray, ByVal theValue)
	nSize = UBound(theArray)
	bExist = False
	for n = 0 to nSize
		if theArray(n) = theValue then
			bExist = True
			exit for
		end if
	next
	if Not bExist then
		AddToArray theArray, theValue
	end if
End Function

' returns 0 on success, -1 on failure
Function GetSecurity()
	Dim recordset, nRoleID
' initialization, give administrator permissions
	Session("AllowedViewsArray") = ""
	Session("AllowedKSCategoriesArray") = ""
	SetRights(1)
'***************************
	Set recordset = ifadminRecordset()
	nSystemAdmin = recordset("rc")
	if nSystemAdmin = 1 Then
'' unrestricted permissions for the administrator
		Exit Function
	End if

	Set recordset = RoleIDRecordset()
	
	if recordset.EOF Then
' hmm.. security manager hasn't been configured yet,
' or the user doesn't exist in the security context
' so let's give him all rights
		recordset.Close
		GetSecurity = 0
		Exit Function
	End if

	Dim rolesArray
	rolesArray = Array()
	while not recordset.EOF 
		nRoleID = recordset("RoleID")
		AddToArray rolesArray, nRoleID 
		recordset.MoveNext
	wend
		
	recordset.Close
	Set recordset = Nothing


	Session("RoleID") = nRoleID 'ENG180104
'joe: the web console handles security based on the rights set for each role only
'overriden rights for each view and exceptions are not accounted for

	nRoleCount = UBound(rolesArray) + 1
	if nRoleCount > 0 then
		'need to remove default admin right here
		SetRights(0)
		Dim allowedViewsArray, allowedKSCategoriesArray
		allowedViewsArray = Array()
		allowedKSCategoriesArray = Array()
		bAllViews = False
		for iRole = 0 to nRoleCount-1
			retFetchRoleRights = GetRoleRights(rolesArray(iRole), bAllViews, allowedViewsArray, allowedKSCategoriesArray)
			if retFetchRoleRights = -1 then
				'set rights back to admin priviledges
				Session("AllowedViewsArray") = ""
				Session("AllowedKSCategoriesArray") = ""
				SetRights(1)
				GetSecurity = -1				
				Exit Function			
			end if
		next
		
		
		
		'ENG180104 [Diwakar]: Computers on which additional roles are applied
		Dim exceptComputerRolesArray
		Dim szSql1
		szSql1 = "select SExRight.RightID, Object.Name from SExRight, Object where Object.ObjID = SExRight.MachineObjID and SExRight.RoleID = "  & nRoleID & " order by SExRight.RoleID, SExRight.MachineObjID "
		szSQLMode = Session("SQLMode")
		Set QDB = Server.CreateObject("ADODB.Connection")
		QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
		QDB.CommandTimeout = Session("QDB_CommandTimeout")
		QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")			
		Set recordSet = QDB.Execute(szSql1)		
		exceptComputerRolesArray = Array()
		
		while not recordset.EOF
			AddToDistinctArray exceptComputerRolesArray, recordset("RightID")
			recordset.MoveNext
		wend
		
		if IsEmpty(exceptComputerRolesArray) = false then
			Session("ExceptComputerArray") = exceptComputerRolesArray
		End If
		
		if bAllViews then
			Session("AllowedViewsArray") = ""
		else
			Session("AllowedViewsArray") = allowedViewsArray		
						
			'ENG180104 Overwrite Roles for the views		
			Dim szSqlView, nViewCount, nRightsCount, recRightCnt		
			
			nViewCount = ubound(allowedViewsArray)
			'StrgCheck = " "
			'For i= 0 to nViewCount
			'	StrgCheck = StrgCheck & " &nbsp " & allowedViewsArray(i)
			'Next
			
			'Response.Write StrgCheck
			'Response.End
			szSqlView = "select Count(SRoleRight.RightID) as RightCnt from SRoleRight, SRoleView where SRoleRight.RoleID = SRoleView.RoleID and SRoleView.ViewCategory = 1 and SRoleRight.ViewID <> -1 and SRoleView.RoleID = " & nRoleID & " group by SRoleRight.ViewID"
			'Response.Write szSqlView
			'Response.End
			set recRightCnt = QDB.Execute(szSqlView)
			
			nRightsCount = 0
			if not recRightCnt.EOF then
				nRightsCount = recRightCnt("RightCnt")
			end if
					
			recRightCnt.Close
			Set recRightCnt = Nothing
			
			dim overWriteRolesArray	
			if nViewCount > 0 and nRightsCount > 0 then
				nRightsCount = nRightsCount + 1 'One space for the View ID
						
				redim overWriteRolesArray(nViewCount, nRightsCount)			
				
				for nRow = 0 to nViewCount - 1
					nCol = 0
					overWriteRolesArray(nRow, nCol) = allowedViewsArray(nRow)
				
					Dim szSql
					szSql = "select SRoleRight.RightID as RightID, SRoleRight.Value as Value from SRoleRight, SRoleView where SRoleRight.RoleID = SRoleView.RoleID and SRoleView.ViewCategory = 1 and SRoleRight.ViewID = " & allowedViewsArray(nRow) & " and SRoleView.RoleID = "  & nRoleID & " order by SRoleRight.ViewID, SRoleRight.RightID"				
					'Response.Write szSql
					'Response.End
					Set recordSet = QDB.Execute(szSql)
					
					'strCheck =" "
					
					while not recordset.EOF 					
						nCol = nCol + 1
						szRightValue = recordset("RightID") & "|" & recordset("Value")
						overWriteRolesArray(nRow, nCol) = szRightValue
						'strCheck = strCheck & "&nbsp" & szRightValue
						recordset.MoveNext
						
					wend
				next
			End if
			
			'Response.Write strCheck
			'Response.End
			Session("OverWriteRights") = overWriteRolesArray	
						
			SwitchView ""
		end if
			Session("AllowedKSCategoriesArray") = allowedKSCategoriesArray
	else
		GetSecurity = 0
		Exit Function
	end if
	GetSecurity = 0	
End Function

'1 for grant right, 0 for deny right 
Function SetRights(nHasRight)

	Session("SECRIGHT_APPMANAGER_RUN") = nHasRight
	Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = nHasRight
	Session("SECRIGHT_JOBSEXISTING_DELETE") = nHasRight
	Session("SECRIGHT_JOBSNEW_START") = nHasRight
	Session("SECRIGHT_EVENT_ACKCLOSE") = nHasRight
	Session("SECRIGHT_EVENT_COMMENTS") = nHasRight
	Session("SECRIGHT_EVENT_DELETE") = nHasRight
	Session("SECRIGHT_TREEVIEW_ADDMACHINE") = nHasRight
	Session("SECRIGHT_TREEVIEW_DELETEMACHINE") = nHasRight
	Session("SECRIGHT_TREEVIEW_ADDMACHINEGROUP") = nHasRight
	Session("SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP") = nHasRight
	Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP") = nHasRight
	Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = nHasRight
	Session("SECRIGHT_CHARTCONSOLE_RUN") = nHasRight
	Session("SECRIGHT_CHARTCONSOLE_PUBLIC") = nHasRight
End Function


'GetRoleRights(nRoleID) will use a logical OR when dealing with multiple roles
Function GetRoleRights(nRoleID, bAllViews, allowedViewsArray, allowedKSCategoriesArray)

	Set appObject = GetAppObject()
	Set rolesObject = appObject.Roles
	rolesObject.SetFilter ROLEFILTER_ROLEID, nRoleID, ""
	
	nSpecificViewsIndex = rolesObject.Fields.IndexFromName("SpecificViews")
	nSpecificViews = rolesObject.GetField(nSpecificViewsIndex)

' ks category permissions
	Set ksCategoryPermissionsObject = rolesObject.KSCategoryPermissions
	categoryCount = ksCategoryPermissionsObject.CategoryCount
	for iCat = 0 to categoryCount-1
		if ksCategoryPermissionsObject.IsSelected(iCat) then
			AddToDistinctArray allowedKSCategoriesArray, ksCategoryPermissionsObject.CategoryName(iCat)
		end if
	next


' view permissions
	if nSpecificViews = 1 and Not bAllViews Then

		Set viewPermissionsObject = rolesObject.ViewPermissions
		nViewCount = viewPermissionsObject.count
		if nViewCount = 0 Then
			GetRoleRights = -1
			Exit Function
		End if
		nViewIDColIndex = viewPermissionsObject.Fields.IndexFromName("ViewID")
		viewPermissionsObject.SortIndex = nViewIDColIndex
		for i = 1 to nViewCount
		   permissionsViewID = CInt(viewPermissionsObject.GetField(nViewIDColIndex))
		   AddToDistinctArray allowedViewsArray, permissionsViewID
		   viewPermissionsObject.MoveNext
		next
	Else
		bAllViews = True		
	End if


' security rights
	SetDefaultRights(nRoleID)
	GetRoleRights = 0
End Function

'ENG180104
Function SetDefaultRights(nRoleID)
	
	Set appObject = GetAppObject()
	Set rolesObject = appObject.Roles
	rolesObject.SetFilter ROLEFILTER_ROLEID, nRoleID, ""
	
	Set rightsObject = rolesObject.rights
	nCount = rightsObject.Count
	nColRightID = RightsObject.Fields.IndexFromName("RightID")
	nColValue = rightsObject.Fields.IndexFromName("Value")
	If CInt(Session("SECRIGHT_APPMANAGER_RUN")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_APPMANAGER_RUN
		Session("SECRIGHT_APPMANAGER_RUN") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE
		Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = RightsObject.GetField(nColValue)
	End if
	
	If CInt(Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_JOBSEXISTING_STARTSTOPCLOSEPROPERTIES
		Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSEPROPERTIES") = RightsObject.GetField(nColValue)
		if Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1 or Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSEPROPERTIES") = 1 Then
			Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1
		else
			Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 0
		End if
	End if

	If CInt(Session("SECRIGHT_JOBSEXISTING_DELETE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_JOBSEXISTING_DELETE
		Session("SECRIGHT_JOBSEXISTING_DELETE") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_JOBSNEW_START")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_JOBSNEW_START
		Session("SECRIGHT_JOBSNEW_START") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_EVENT_ACKCLOSE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_EVENT_ACKCLOSE
		Session("SECRIGHT_EVENT_ACKCLOSE") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_EVENT_COMMENTS")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_EVENT_COMMENTS
		Session("SECRIGHT_EVENT_COMMENTS") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_EVENT_DELETE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_EVENT_DELETE
		Session("SECRIGHT_EVENT_DELETE") = RightsObject.GetField(nColValue)
	End if


	
	If CInt(Session("SECRIGHT_TREEVIEW_ADDMACHINE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_ADDMACHINE
		Session("SECRIGHT_TREEVIEW_ADDMACHINE") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_TREEVIEW_DELETEMACHINE")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_DELETEMACHINE
		Session("SECRIGHT_TREEVIEW_DELETEMACHINE") = RightsObject.GetField(nColValue)
	End if


	If CInt(Session("SECRIGHT_TREEVIEW_ADDMACHINEGROUP")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_ADDMACHINEGROUP
		Session("SECRIGHT_TREEVIEW_ADDMACHINEGROUP") = RightsObject.GetField(nColValue)
	End if
	
	If CInt(Session("SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP
		Session("SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_DELETEMACHINEGROUP
		Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP") = RightsObject.GetField(nColValue)
	End if

	If Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_TREEVIEW_MAINTENANCEMODE
		Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = RightsObject.GetField(nColValue)
	End if


	If CInt(Session("SECRIGHT_CHARTCONSOLE_RUN")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_CHARTCONSOLE_RUN
		Session("SECRIGHT_CHARTCONSOLE_RUN") = RightsObject.GetField(nColValue)
	End if

	If CInt(Session("SECRIGHT_CHARTCONSOLE_PUBLIC")) = 0 Then
		RightsObject.Search nColRightId, SECRIGHT_CHARTCONSOLE_PUBLIC
		Session("SECRIGHT_CHARTCONSOLE_PUBLIC") = RightsObject.GetField(nColValue)
	End if

End Function

' load the event and job filters, and maybe computers?
Function GetFilterSettings()
	Dim nTextPointerID, recordset, szXML
	nTextPointerID = Session("EventFilterTextPointerID")
	if Len(nTextPointerID) > 0 Then
		Set recordset = FetchTextPtTextRecordset(nTextPointerID)
		if not recordset.EOF Then
			szXML = recordset("TextField")
			Session("XMLEventFilterList") = szXML
			LoadXMLEventSettings
		End if
		recordset.Close
	End if
	nTextPointerID = Session("JobFilterTextPointerID")
	if Len(nTextPointerID) > 0 Then
		Set recordset = FetchTextPtTextRecordset(nTextPointerID)
		if not recordset.EOF Then
			szXML = recordset("TextField")
			Session("XMLJobFilterList") = szXML
			LoadXMLJobSettings
		End if
		recordset.Close
	End if
	nTextPointerID = Session("ComputerFilterTextPointerID")
	if Len(nTextPointerID) > 0 Then
		Set recordset = FetchTextPtTextRecordset(nTextPointerID)
		if not recordset.EOF Then
			szXML = recordset("TextField")
			Session("XMLComputerFilterList") = szXML
			LoadXMLComputerSettings
		End if
		recordset.Close
	End if
	if Len(Session("XMLEventFilterList")) = 0 Then
		Session("XMLEventFilterList") = CreateDefaultFilter("XMLEventFilterList")
		LoadXMLEventSettings
	End if
	if Len(Session("XMLJobFilterList")) = 0 Then
		Session("XMLJobFilterList") = CreateDefaultFilter("XMLJobFilterList")
		LoadXMLJobSettings
	End if
	if Len(Session("XMLComputerFilterList")) = 0 Then
		Session("XMLComputerFilterList") = CreateDefaultFilter("XMLComputerFilterList")
		LoadXMLComputerSettings
	End if
End Function

Function VerifyConnectionWithNetIQOLE()
	Dim recordset, nRetVal
	Set recordset = ifadminRecordset()
	if TypeName(recordset) = "Nothing" Then
		nRetVal = -1
	else
		nRetVal = 0
	End if
	VerifyConnectionWithNetIQOLE = nRetVal
End Function

'Dim g_nBlah
'g_nBlah = 0

Function SwitchRepository(ByVal szServer, ByVal szRepository)
	Dim szOldQDBMachineName, szOldQDBRuntimeDatabase

'g_nBlah = g_nBlah + 1

	szOldQDBMachineName = Session("CurrentQDB_MachineName")
	szOldQDBRuntimeDatabase = Session("CurrentQDB_RuntimeDatabase")
' need to revert back to these if either licensing or security checks fails
	Session("CurrentQDB_MachineName") = szServer
	Session("CurrentQDB_RuntimeDatabase") = szRepository
' next switch the view to the 1st one, and then 
' load security settings here
'if g_nBlah > 1 Then
'Response.end
'End if
' probably good to do a vbs ping if we have time
' todo: test the connection using netiqole
	nConnection = VerifyConnectionWithNetIQOLE
	if nConnection < 0 Then
' the connection to the repository failed, so switch back to the original
		Session("CurrentQDB_MachineName") = szOldQDBMachineName
		Session("CurrentQDB_RuntimeDatabase") = szOldQDBRuntimeDatabase
		SwitchRepository = -1
		CloseAppObject()
		Exit Function
	End if
	GetSecurity
' reload the preferences with the new repository settings
	Session("EventFilterTextPointerID") = ""
	Session("JobFilterTextPointerID") = ""
	Session("ComputerFilterTextPointerID") = ""
	Session("XMLEventFilterList") = ""
	Session("XMLJobFilterList") = ""
	Session("XMLComputerFilterList") = ""
	GetPreferences
	GetFilterSettings
	SwitchView ""
	SwitchRepository = 0
End Function

' This version only changes the repository settings, and doesn't load security or preferences
Function SwitchRepositoryFast(ByVal szServer, ByVal szRepository)
	Session("CurrentQDB_MachineName") = szServer
	Session("CurrentQDB_RuntimeDatabase") = szRepository
End Function

Function IsInArray(theArray, ByVal theValue)
	For i = LBound(theArray) to UBound(theArray)
		if theValue = theArray(i) Then
			IsInArray = True
			Exit Function
		End if
	Next
	IsInArray = False
End Function

Function CheckLoginStatusFromWizard()
	If CInt(Session("loginStatus")) = 0 Then
%>
<SCRIPT LANGUAGE="javascript">
try {
parent.window.opener.parent.location = new String("Login.asp");
} catch (e) {}

try {
parent.close();
} catch (e) {}

</SCRIPT>
<%
		Response.end
	End if
End Function

Function CheckLoginStatusFromWizardFrame()
	If CInt(Session("loginStatus")) = 0 Then
%>
<SCRIPT LANGUAGE="javascript">
//alert(window.top.name);
try {
window.top.window.opener.parent.location = new String("Login.asp");
} catch (e) {}

try {
window.top.close();
} catch (e) {}

</SCRIPT>
<%
		Response.end
	End if
End Function

Function CheckLoginStatusFromDialog()
	If CInt(Session("loginStatus")) = 0 Then
%>
<SCRIPT LANGUAGE="javascript">
	window.top.returnValue = "logout";
	window.top.close();
</SCRIPT>
<%
		Response.end
	End if
End Function

Function CreateDefaultFilterWithShowAllNode()
	Dim oXMLDOMDocument, oFiltersNode, oFilterNode
	Set oXMLDOMDocument = GetXMLDOMDocument("")
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFilterNode = AppendTag(oFiltersNode, "Filter")
	AppendAttribute oFilterNode, "Name", SC_SHOW_ALL
	Set CreateDefaultFilterWithShowAllNode = oXMLDOMDocument
End Function

' probably will get rid of this
Function CreateDefaultEventFilters()
	Dim oXMLDOMDocument
	Set oXMLDOMDocument = CreateDefaultFilterWithShowAllNode()
	Session("XMLEventFilterList") = oXMLDOMDocument.xml
End Function

' probably will get rid of this
Function CreateDefaultJobFilters()
	Dim oXMLDOMDocument
	Set oXMLDOMDocument = CreateDefaultFilterWithShowAllNode()
	Session("XMLJobFilterList") = oXMLDOMDocument.xml
End Function

Function CreateDefaultFilter(ByVal szXMLSessionVariable)
	Dim oXMLDOMDocument
	Set oXMLDOMDocument = CreateDefaultFilterWithShowAllNode()
	Session(szXMLSessionVariable) = oXMLDOMDocument.xml
	CreateDefaultFilter = oXMLDOMDocument.xml
End Function

' Generate the select options from the xml, then load up the current filter settings from the
' selected filter
' returns a string of options based on event filter xml
Function GenerateEventFilterSelectOptions()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLEventFilterList", "CurrentEventFilter", 0)
	GenerateEventFilterSelectOptions = szOptions
End Function

Function GenerateJobFilterSelectOptions()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLJobFilterList", "CurrentJobFilter", 0)
	GenerateJobFilterSelectOptions = szOptions
End Function

Function GenerateComputerFilterSelectOptions()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLComputerFilterList", "CurrentComputerFilter", 0)
	GenerateComputerFilterSelectOptions = szOptions
End Function

Function GenerateEventFilterSelectOptionsWithoutShowAll()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLEventFilterList", "CurrentEventFilter", 1)
	GenerateEventFilterSelectOptionsWithoutShowAll = szOptions
End Function

Function GenerateJobFilterSelectOptionsWithoutShowAll()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLJobFilterList", "CurrentJobFilter", 1)
	GenerateJobFilterSelectOptionsWithoutShowAll = szOptions
End Function

Function GenerateComputerFilterSelectOptionsWithoutShowAll()
	Dim szOptions
	szOptions = GenerateFilterSelectOptions("XMLComputerFilterList", "CurrentComputerFilter", 1)
	GenerateComputerFilterSelectOptionsWithoutShowAll = szOptions
End Function


' nMode:
'	0: include Show All
'	1: hide Show All
Function GenerateFilterSelectOptions(ByVal szXMLSessionVariable, ByVal szCurrentFilterSessionVariable, ByVal nMode)
	Dim szXMLFilterList, oXMLDOMDocument, oFiltersNode, oFiltersNodeList, i, oNode, szText, szOptions, szSelected, bInclude
	szOptions = ""
	szXMLFilterList = Session(szXMLSessionVariable)
' testing
'szXMLFilterList = ""
	if Len(szXMLFilterList) = 0 Then
		szXMLFilterList = CreateDefaultFilter(szXMLSessionVariable)
'Response.write "ickblah"
'Response.write szXMLSessionVariable
'Response.write Server.HTMLEncode(szXMLFilterList)
		Session(szCurrentFilterSessionVariable) = SC_SHOW_ALL
	End if
	Set oXMLDOMDocument = GetXMLDOMDocument(szXMLFilterList)
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFiltersNodeList = oFiltersNode.childNodes
'Response.write "foo: "&Session(szCurrentFilterSessionVariable)
	For i = 0 to oFiltersNodeList.length - 1
		Set oNode = oFiltersNodeList.item(i)
' need to get the "name" attribute
		szAttributeValue = GetNodeAttributeValue(oNode, "Name")
		szSelected = ""
'Response.write Session(szCurrentFilterSessionVariable)
		if szAttributeValue = Session(szCurrentFilterSessionVariable) Then
			szSelected = " SELECTED"
		End if
		bInclude = True
		if Len(szAttributeValue) = 0 Then
			bInclude = false
		End if
		if nMode = 1 and szAttributeValue = SC_SHOW_ALL Then
			bInclude = false
		End if
		if bInclude Then
			szOptions = szOptions & "<OPTION" & szSelected & ">" & szAttributeValue & "</OPTION>" & Chr(10)
		End if
	Next
	GenerateFilterSelectOptions = szOptions
End Function

' not very useful, probably need to remove
Function GetEventFiltersNode()
	Dim szXMLEventFilterList, oXMLDOMDocument, oFiltersNode
	szXMLEventFilterList = Session("XMLEventFilterList")
	Set oXMLDOMDocument = GetXMLDOMDocument(szXMLEventFilterList)
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set GetEventFiltersNode = oFiltersNode
End Function

Function CreateCommaDelimitedString(szOrigString, szStringToAdd)
	szReturnedString = Trim(szOrigString)
	if Len(szReturnedString) > 0 Then
		szReturnedString = szReturnedString & ", "
	End if
	szReturnedString = szReturnedString & Trim(szStringToAdd)
	CreateCommaDelimitedString = szReturnedString
End Function

Function CreateQuotedCommaDelimitedString(szOrigString, szStringToAdd)
	szReturnedString = Trim(szOrigString)
	if Len(szReturnedString) > 0 Then
		szReturnedString = szReturnedString & ", "
	End if
	szReturnedString = szReturnedString & """" & Trim(szStringToAdd) & """"
	CreateQuotedCommaDelimitedString = szReturnedString
End Function

Function GetCurrentFilterNode(ByVal szXMLFilterListName, ByVal szCurrentFilterName)
	Dim szSelectedFilter, oXMLDOMDocument
 	szSelectedFilter = Session(szCurrentFilterName)
'	Response.write "szSelectedFilter: "&szSelectedFilter
'	Response.write "xml: "&Server.HTMLEncode(Session(szXMLFilterListName))
	if Len(szSelectedFilter) = 0 Then
'		Set GetCurrentFilterNode = Nothing
'		Exit Function
		szSelectedFilter = SC_SHOW_ALL
		Session(szCurrentFilterName) = szSelectedFilter
	End if
	Set oXMLDOMDocument = GetXMLDOMDocument(Session(szXMLFilterListName))
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szSelectedFilter)
	Set GetCurrentFilterNode = oFilterNode
End Function

Function GetCurrentEventFilterNode()
	Set GetCurrentEventFilterNode = GetCurrentFilterNode("XMLEventFilterList", "CurrentEventFilter")
End Function

Function GetCurrentJobFilterNode()
	Set GetCurrentJobFilterNode = GetCurrentFilterNode("XMLJobFilterList", "CurrentJobFilter")
End Function

Function GetCurrentComputerFilterNode()
	Set GetCurrentComputerFilterNode = GetCurrentFilterNode("XMLComputerFilterList", "CurrentComputerFilter")
End Function

' Read the xml and set up the proper session variables
' This should be called whenever someone changes the filter select
Function LoadXMLEventSettings()
	Dim szSelectedFilter, oXMLDOMDocument
	
	Set oFilterNode = GetCurrentEventFilterNode()
	If TypeName(oFilterNode) = "Nothing" Then
' default = no filter
		Session("eventlist_open") = True
		Session("eventlist_acknowledged") = True
		Session("eventlist_closed") = True
		Session("eventlist_severity_severe") = True
		Session("eventlist_severity_warning") = True
		Session("eventlist_severity_informational") = True
		Session("eventlist_severity_diagnostic") = True
		Session("eventlist_computers") = ""
		Session("eventlist_groups") = ""
		Session("eventlist_kss") = ""
		Session("eventlist_period_quanity") = ""
		Session("eventlist_period_unit") = ""
		Exit Function
	End if
' by default set everything to true, then disable one by one
	SetPreference("CurrentEventFilter")
	Session("eventlist_open") = True
	Session("eventlist_acknowledged") = True
	Session("eventlist_closed") = True
	if NodeExists(oFilterNode, "States") Then
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		if not NodeExists(oStatesNode, "Open") Then
			Session("eventlist_open") = False
		End if
		if not NodeExists(oStatesNode, "Acknowledged") Then
			Session("eventList_acknowledged") = False
		End if
		if not NodeExists(oStatesNode, "Closed") Then
			Session("eventList_closed") = False
		End if
	End if

	Session("eventlist_severity_severe") = True
	Session("eventlist_severity_warning") = True
	Session("eventlist_severity_informational") = True
	Session("eventlist_severity_diagnostic") = True
	if NodeExists(oFilterNode, "Severities") Then
		Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		if not NodeExists(oSeveritiesNode, "Severe") Then
			Session("eventlist_severity_severe") = False
		End if
		if not NodeExists(oSeveritiesNode, "Warning") Then
			Session("eventlist_severity_warning") = False
		End if
		if not NodeExists(oSeveritiesNode, "Informational") Then
			Session("eventlist_severity_informational") = False
		End if
		if not NodeExists(oSeveritiesNode, "Diagnostic") Then
			Session("eventlist_severity_diagnostic") = False
		End if
	End if

	Session("eventlist_computers") = ""
	if NodeExists(oFilterNode, "Computers") Then
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		Set oNodeList = oComputersNode.childNodes
		szComputers = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Name")
			szComputer = oAttribute.nodeValue
			szComputers = CreateCommaDelimitedString(szComputers, szComputer)
		Next
		Session("eventlist_computers") = szComputers
	End if

	Session("eventlist_groups") = ""
	If NodeExists(oFilterNode, "Groups") Then
		Set oGroupsNode = GetSelectedNode(oFilterNode, "Groups")
		Set oNodeList = oGroupsNode.childNodes
		szGroups = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Key")
			szGroup = oAttribute.nodeValue
			szGroups = CreateCommaDelimitedString(szGroups, szGroup)
		Next
		Session("eventlist_groups") = szGroups
	End if

	Session("eventlist_kss") = ""
	if NodeExists(oFilterNode, "KSs") Then
		Set oKSsNode = GetSelectedNode(oFilterNode, "KSs")
		Set oNodeList = oKSsNode.childNodes
		szKSs = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Name")
			szKS = oAttribute.nodeValue
			szKSs = CreateCommaDelimitedString(szKSs, szKS)
		Next
		Session("eventlist_KSs") = szKSs
	End if

	Session("eventlist_period_quanity") = ""
	Session("eventlist_period_unit") = ""
	if NodeExists(oFilterNode, "Period") Then
		Set oPeriodNode = GetSelectedNode(oFilterNode, "Period")
		Set oNamedNodeMap = oPeriodNode.attributes
		Set oAttribute = oNamedNodeMap.getNamedItem("Quantity")
		nQuantity = oAttribute.nodeValue
		Set oAttribute = oNamedNodeMap.getNamedItem("Unit")
		nUnit = oAttribute.nodeValue
		Session("eventlist_period_quantity") = nQuantity
		Session("eventlist_period_unit") = nUnit
	End if
End Function

Function LoadXMLJobSettings
	Dim szSelectedFilter, oXMLDOMDocument
	Set oFilterNode = GetCurrentJobFilterNode()
	If TypeName(oFilterNode) = "Nothing" Then
' default = no filter
		Session("joblist_running") = True
		Session("joblist_paused") = True
		Session("joblist_stopped") = True
		Session("joblist_closed") = True
		Session("joblist_error") = True
		Session("joblist_computers") = ""
		Session("joblist_KSs") = ""
		Exit Function
	End if
' by default set everything to true, then disable one by one

	SetPreference("CurrentJobFilter")
	Session("joblist_running") = True
	Session("joblist_pending") = True
	Session("joblist_stopped") = True
	Session("joblist_closed") = True
	Session("joblist_error") = True
'Response.write oFilterNode.XML
'Response.end
	if NodeExists(oFilterNode, "States") Then
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		if not NodeExists(oStatesNode, "Running") Then
			Session("joblist_running") = False
		End if
		if not NodeExists(oStatesNode, "Pending") Then
			Session("joblist_pending") = False
		End if
		if not NodeExists(oStatesNode, "Stopped") Then
			Session("joblist_stopped") = False
		End if
		if not NodeExists(oStatesNode, "Closed") Then
			Session("joblist_closed") = False
		End if
		if not NodeExists(oStatesNode, "Error") Then
			Session("joblist_error") = False
		End if
	End if

	Session("joblist_computers") = ""
	if NodeExists(oFilterNode, "Computers") Then
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		Set oNodeList = oComputersNode.childNodes
		szComputers = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Name")
			szComputer = oAttribute.nodeValue
			szComputers = CreateCommaDelimitedString(szComputers, szComputer)
		Next
		Session("joblist_computers") = szComputers
	End if

	Session("joblist_KSs") = ""
	if NodeExists(oFilterNode, "KSs") Then
		Set oKSsNode = GetSelectedNode(oFilterNode, "KSs")
		Set oNodeList = oKSsNode.childNodes
		szKSs = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Name")
			szKS = oAttribute.nodeValue
			szKSs = CreateCommaDelimitedString(szKSs, szKS)
		Next
		Session("joblist_KSs") = szKSs
	End if
End Function

Function LoadXMLComputerSettings()
	Set oFilterNode = GetCurrentComputerFilterNode()
	Session("computerlist_severity_severe") = false
	Session("computerlist_severity_warning") = false
	Session("computerlist_severity_informational") = false
	Session("computerlist_severity_diagnostic") = false
' computerslist_computers will be replaced by computerlist_objids
	Session("computerlist_computers") = ""
	Session("computerlist_objids") = ""
	If TypeName(oFilterNode) = "Nothing" Then
		Exit Function
	End if
	SetPreference("CurrentComputerFilter")
	if NodeExists(oFilterNode, "Severities") Then
		Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		if NodeExists(oSeveritiesNode, "Severe") Then
			Session("computerlist_severity_severe") = True
		End if
		if NodeExists(oSeveritiesNode, "Warning") Then
			Session("computerlist_severity_warning") = True
		End if
		if NodeExists(oSeveritiesNode, "Informational") Then
			Session("computerlist_severity_informational") = True
		End if
		if NodeExists(oSeveritiesNode, "Diagnostic") Then
			Session("computerlist_severity_diagnostic") = True
		End if
	End if
	if NodeExists(oFilterNode, "Computers") Then
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		Set oNodeList = oComputersNode.childNodes
		szComputers = ""
		szObjIDs = ""
		for i = 0 to oNodeList.length - 1
			Set oNode = oNodeList.item(i)
			Set oNamedNodeMap = oNode.attributes
			Set oAttribute = oNamedNodeMap.getNamedItem("Name")
			szComputer = oAttribute.nodeValue
			szComputers = CreateCommaDelimitedString(szComputers, szComputer)
			Set oAttribute = oNamedNodeMap.getNamedItem("ObjID")
			szObjID = oAttribute.nodeValue
			szObjIDs = CreateCommaDelimitedString(szObjIDs, szObjID)
		Next
'Response.write "szObjIDS: " & szObjIDs
		Session("computerlist_computers") = szComputers
		Session("computerlist_objids") = szObjIDs
	End if
End Function

Function SaveXMLSettings(ByVal szXMLFilterList, ByVal szCurrentFilter, ByVal szTextPointerIDName)
	Dim szXML, nTextPointerID, recordset, szCurrentFilterValue, bNeedToCreateTextPt, nTextPtCount
	szXML = Session(szXMLFilterList)
	if Len(szXML) = 0 Then
		Exit Function
	End if
	bNeedToCreateTextPt = false
	nTextPointerID = Session(szTextPointerIDName)
	if Len(nTextPointerID) = 0 Then
' create a new entry in the TextPt table and preference table
		bNeedToCreateTextPt = True
	else
' verify that this textpointerid actually exists
		Set recordset = TextPtCountRecordset(nTextPointerID)
		nTextPtCount = recordset("TextPtCount")
		if nTextPtCount = 0 Then
			bNeedToCreateTextPt = True
		End if
	End if
	If bNeedToCreateTextPt Then
		Set recordset = CreateTextPtRecordset(szXML)
		nTextPointerID = recordset("TextPointerID")
		recordset.close
		Session(szTextPointerIDName) = nTextPointerID
		SetPreference(szTextPointerIDName)
	else
' update the existing entry in the TextPt table
'Response.write "nTextPointerID: "& nTextPointerID
		UpdateTextPtRecordset szXML, nTextPointerID
	End if
	if Len(szCurrentFilter) > 0 Then
		szCurrentFilterValue = Session(szCurrentFilter)
		if Len(szCurrentFilterValue) > 0 Then
			SetPreference(szCurrentFilter)
		End if
	End if
'	Response.write "TextPointerID: "&nTextPointerID
End Function

Function SaveXMLPortalSettings()
' we need to switch to the host repository, then switch back
	Dim szOldMachine, szOldDatabase
	szOldMachine = Session("CurrentQDB_MachineName")
	szOldDatabase = Session("CurrentQDB_RuntimeDatabase")
	SwitchRepositoryFast Session("HostQDB_RuntimeMachineName"), Session("HostQDB_RuntimeDatabase")
	SaveXMLSettings "XMLPortalFilterList", "", "PortalFilterTextPointerID"
	SwitchRepositoryFast szOldMachine, szOldDatabase
End Function

' save the xml in the session variable into the QDB
Function SaveXMLEventSettings()
	SaveXMLSettings "XMLEventFilterList", "CurrentEventFilter", "EventFilterTextPointerID"
End Function

Function SaveXMLJobSettings()
	SaveXMLSettings "XMLJobFilterList", "CurrentJobFilter", "JobFilterTextPointerID"
End Function

Function SaveXMLComputerSettings()
	SaveXMLSettings "XMLComputerFilterList", "CurrentComputerFilter", "ComputerFilterTextPointerID"
End Function

Function SetPreference(ByVal szKeyName)
	Dim szSectionName, szValue, szUser, szMachine
	szSectionName = WEB_PREFERENCES
	szValue = Session(szKeyname)
' This is a bug.  The user should be the user of the current repository,
' but hopefully no one will notice
	szUser = Session("QDB_RuntimeUserName")
	szMachine = "*"
	SetPrefRecordset szMachine, szUser, szSectionName, szKeyname, szValue
End Function

Function RedirectToEvents()
%>
<SCRIPT LANGUAGE="JavaScript">
try {
window.top.topwindow.events();
} catch (e) {}
</SCRIPT>
<%
	Response.end
End Function

Function RedirectToJobs()
%>
<SCRIPT LANGUAGE="JavaScript">
try {
window.top.topwindow.jobs();
} catch (e) {}
</SCRIPT>
<%
	Response.end
End Function

Function RefreshPage()
	 Dim szPage
	 szPage = Request("PATH_INFO") & "?" &  Request("QUERY_STRING")
	 Response.redirect(szPage)
End Function

Function RefreshComputers()
%>
<SCRIPT LANGUAGE="JavaScript">
try {
window.top.topwindow.computers();
} catch (e) {}
</SCRIPT>
<%
	Response.end
End Function


' rc4 stuff

   Dim sbox(255)
   Dim rc4key(255)


   Sub RC4Initialize(strPwd)
   ':::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
   ':::  This routine called by EnDeCrypt function. Initializes the :::
   ':::  sbox and the key array)                                    :::
   ':::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::

      dim tempSwap
      dim a
      dim b

      intLength = len(strPwd)
      For a = 0 To 255
         rc4key(a) = asc(mid(strpwd, (a mod intLength)+1, 1))
         sbox(a) = a
      next

      b = 0
      For a = 0 To 255
         b = (b + sbox(a) + rc4key(a)) Mod 256
         tempSwap = sbox(a)
         sbox(a) = sbox(b)
         sbox(b) = tempSwap
      Next
   
   End Sub
   
   Function EnDeCrypt(plaintxt, psw)
   ':::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
   ':::  This routine does all the work. Call it both to ENcrypt    :::
   ':::  and to DEcrypt your data.                                  :::
   ':::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::

      dim temp
      dim a
      dim i
      dim j
      dim k
      dim cipherby
      dim cipher

      i = 0
      j = 0

      RC4Initialize psw

      For a = 1 To Len(plaintxt)
         i = (i + 1) Mod 256
         j = (j + sbox(i)) Mod 256
         temp = sbox(i)
         sbox(i) = sbox(j)
         sbox(j) = temp
   
         k = sbox((sbox(i) + sbox(j)) Mod 256)

         cipherby = Asc(Mid(plaintxt, a, 1)) Xor k
         
		 if cipherby < 0 then
		 'something is wrong with the text
			EnDeCrypt = ""
			Exit Function				 
		 end if
		 
         cipher = cipher & Chr(cipherby)
      Next

      EnDeCrypt = cipher

   End Function

Function Scramble(ByVal szText)
'response.write szText
	Dim szKey
	Dim currentLcid
	szKey = "NetIQAppManagerWebconsoleKey" ' to be more secure, change this key to something else
					       ' and don't tell anyone about it
	currentLcid = GetLocale()
	SetLocale(1033)  'en_us
	Scramble = EnDeCrypt(szText, szKey)
	SetLocale(currentLcid)
End Function

Function IsCookieEnabled()
	IsCookieEnabled = False
End Function

' This is used by the computer list and monitor page
Function FilterEventsByComputer(ByVal szComputer)
		szFilterName = SC_CUSTOM
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
End Function

Function IsIEBrowser()
	strUA = Request.ServerVariables("HTTP_USER_AGENT")
	If InStr(strUA, "MSIE") Then  'its a Microsoft Browser
		IsIEBrowser = TRUE
	Else 'assume Netscape
		IsIEBrowser = FALSE
	End if
End Function

Function ActionLocationName(szActionLocID)
	dim szName

	If szActionLocID = "1" Then  
		szName = SC_MS
	Elseif szActionLocID = "2" Then
		szName = SC_MC
	Else 
		szName = SC_PROXY
	End if
	ActionLocationName = szName
End Function

Function ActionTypeName(szActionTypeID)
	dim szName

	If szActionTypeID = "1" Then  
		szName = SC_NEW_EVENT
	Elseif szActionTypeID = "2" Then
		szName = SC_REPEAT_EVENT
	Else 
		szName = SC_STATE_CHANGE
	End if
	ActionTypeName = szName
End Function

Function ActionScheduleName(szActionSchedID, versid)
	dim szName, nID

	szName = ""
	nID = CInt(szActionSchedID) - 1
	localcustomschedArray = Split(Session("jobprop_ActionCustomSched_" & versid), DELIMITER)

	if nID <= UBound(localcustomschedArray) Then
		szName = localcustomschedArray(nID)
	End if
	ActionScheduleName = szName
End Function

function deleteStringArray(szIdx, szArray)
	nIdx = CInt(szIdx)
	theArray = Split(szArray, DELIMITER)
	szNewArray = ""
	if nIdx <= UBound(theArray) then
		for i = 0 to UBound(theArray)
			if i <> nIdx then
				szNewArray = szNewArray & theArray(i) & DELIMITER
			end if
		next
		szNewArray = RemoveLastDelimiter(szNewArray)		
	else
		szNewArray = szArray
	end if
	deleteStringArray = szNewArray

end function

function addStringArray(value, szArray)
	

	theArray = Split(szArray, DELIMITER)
'	nIdx = UBound(theArray) + 1
	szNewArray = ""
'	theArray(nIdx) = value
	if UBound(theArray) >= 0 then
		szNewArray = szArray & DELIMITER & value
	else
		szNewArray = value
	end if
	addStringArray= szNewArray

end function

function addStringArray2(value, szArray)
	

	theArray = Split(szArray, DELIMITER)
'	nIdx = UBound(theArray) + 1
	szNewArray = ""
'	theArray(nIdx) = value
	if UBound(theArray) >= 0 then
		szNewArray = szArray & DELIMITER2 & value
	else
		szNewArray = value
	end if
	addStringArray2= szNewArray

end function

function editStringArray(value, szIdx, szArray)
	
	nIdx = CInt(szIdx)
	theArray = Split(szArray, DELIMITER)
	szNewArray = ""
	if nIdx <= UBound(theArray) then
		theArray(nIdx) = value
		for i = 0 to UBound(theArray)
			szNewArray = szNewArray & theArray(i) & DELIMITER
		next
		szNewArray = RemoveLastDelimiter(szNewArray)		
	else
		szNewArray = szArray
	end if
	editStringArray = szNewArray

end function

function editStringArray2(value, szIdx, szArray)
	
	nIdx = CInt(szIdx)
	theArray = Split(szArray, DELIMITER2)
	szNewArray = ""
	if nIdx <= UBound(theArray) then
		theArray(nIdx) = value
		for i = 0 to UBound(theArray)
			szNewArray = szNewArray & theArray(i) & DELIMITER2
		next
		szNewArray = RemoveLastDelimiter(szNewArray)		
	else
		szNewArray = szArray
	end if
	editStringArray2 = szNewArray

end function

function RemoveLastDelimiter(szValue)

	size = Len(szValue)
	if size > 0 Then
		RemoveLastDelimiter = Left(szValue, size-1)
	else
		RemoveLastDelimiter = szValue
	End if

end function

function isUnixKS(szStatus)
	nStatus = CLng(szStatus)
	if  (nStatus and 1048576) > 0 then
		isUnixKS = true
	else
		isUnixKS = false
	end if
end function

function isInstallKS(szStatus)
	nStatus = CLng(szStatus)
	if  (nStatus and 8388608) > 0 then
		isInstallKS = true
	else
		isInstallKS = false
	end if
end function

function isKSBag(szStatus)
	nStatus = CLng(szStatus)
	if  (nStatus and 512) > 0 then
		isKSBag = true
	else
		isKSBag = false
	end if
end function

Function CheckVar(input)

	inputSize = Len(input)
	inputType = UCase(TypeName(input))
	If inputType = "NULL" Then
		CheckVar = "&nbsp;"
	Elseif  inputSize <= 0 Then
		CheckVar = "&nbsp;"
	Else
		CheckVar = input
	End if
End Function

Function CheckLtGt(input)

	szVal = input
	inputSize = Len(input)
	inputType = UCase(TypeName(input))
	If inputType = "NULL" Then
		szVal = "&nbsp;"
	Elseif	inputSize <= 0 Then
		szVal = "&nbsp;"
	Else
		if  Instr(input, "<") Then
			szVal = Replace(szVal, "<", "&lt;")
		end if
		if  Instr(input, ">") Then
			szVal = Replace(szVal, ">", "&gt;")
		end if
	End if
	CheckLtGt = szVal
End Function
%>
