<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../Login.inc" -->
<!-- #include File="../secrights.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../cachedrecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<html>

<head>

<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">

<%

Function GenerateConnectionString(ByVal userName, ByVal passWord, ByVal machine, ByVal database, ByVal use_windows_authentication)
	strConnection = "Provider=SQLOLEDB;SERVER=" & machine & ";UID=" & userName & ";PWD=" & passWord & ";APP=WebConsole;LANGUAGE=us_english;DATABASE=" & database
	If use_windows_authentication = 1 Then
		strConnection = strConnection & ";Trusted_Connection=yes"
	End if
	strConnection = strConnection & ";OLE DB Services=-2"
	GenerateConnectionString = strConnection
End Function

Function VerifyLaunchConsoleRight(ByVal userName, ByVal passWord, ByVal machine, ByVal database, ByVal use_windows_authentication)
	Dim recordset, nRoleID, szConnectionString, szSavedConnectionString, szReturn

	szSavedConnectionString = Session("QDB_ConnectionString")
	
	szSql = ifadminQuery()
	Set recordset = GetDisconnectedRecordset(szSql)
	'Set recordset = ifadminRecordset()	
	nSystemAdmin = recordset("rc")
	recordset.Close
	if nSystemAdmin = 1 Then
		VerifyLaunchConsoleRight = TRUE
' unrestricted permissions for the administrator
		Exit Function
	End if

	szSql = RoleIDQuery()
	Set recordset = GetDisconnectedRecordset(szSql)
	'Set recordset = RoleIDRecordset()
	if recordset.EOF Then
' hmm.. security manager hasn't been configured yet,
' or the user doesn't exist in the security context
' so let's give him all rights
		recordset.Close
		VerifyLaunchConsoleRight = TRUE
		Exit Function
	End if
	nRoleID = recordset("RoleID")
	recordset.Close
	
	'restore default connection string
	'Session("QDB_ConnectionString") = szSavedConnectionString
	
	szSQL = GlobalRightQuery(nRoleID, SECRIGHT_APPMANAGER_RUN)
	Set recordset = GetDisconnectedRecordset(szSql)
	'Set recordset = GlobalRightRecordset(nRoleID, SECRIGHT_APPMANAGER_RUN)
	
	if recordset.EOF Then
		'SHOULD NEVER REACH THIS POINT
		nValue = 1
	else
		nValue = recordset("Value")
	End if
	recordset.Close
	Set recordset = Nothing
	if nValue > 0 Then
		VerifyLaunchConsoleRight = TRUE
	else
		VerifyLaunchConsoleRight = FALSE	
	End if
End Function

Dim szError, szUserName, szPassword, szMachine, szDatabase, appObject

if (Request.Form("submitAction") = "done") Then
	szUserName = Request("USERNAME")
	szPassword = Request("PASSWORD")
	szMachine = Request("MACHINE")
	szDatabase = Request("DATABASE")
	nUseNTAuthentication = Request("use_windows_authentication")
	if nUseNTAuthentication > 0 Then
		szUserName = ""
		szPassword = ""
	End if
' First try logging into the database
	szError = VerifyConnection(szUserName, szPassword, szMachine, szDatabase, nUseNTAuthentication)
'Response.write "<BR>szError: "&szError
' Make sure we're not registering the host repository
	if UCase(szMachine) = UCase(Session("QDB_RuntimeMachineName")) and UCase(szDatabase) = UCase(Session("HostQDB_RuntimeDatabase")) Then
' need to externalize
		szError = SC_REPOSITORY & " \\" & szMachine & "\" & szDatabase & " " & SC_HAS_ALREADY_BEEN_ADDED
	End if
	if Len(szError) = 0 Then
' Verify that the repository isn't already registered and is not the host repository
		Set recordset = GetRegisteredQDBRecordset()
		Dim szKeyName, szServer, szRepository
		while not recordset.EOF
			szKeyName = recordset("KeyName")
			ParseRepositoryKey szKeyName, szServer, szRepository
'Response.write "checking " & szRepository
			if UCase(szMachine) = UCase(szServer) and UCase(szDatabase) = UCase(szRepository) Then
				szError = SC_REPOSITORY & " \\" & szMachine & "\" & szDatabase & " " & SC_HAS_ALREADY_BEEN_ADDED
			End if
			recordset.MoveNext
		Wend
	End if
' Test login using netiqole
' this is already done with VerifyConnection
'	szError = TestNetiqoleLogin(szMachine, szDatabase, szUserName, szPassword, nUseNTAuthentication > 0)
' new make sure that there are views, use ado
	if Len(szError) = 0 Then
		szConnectionString = GenerateConnectionString(szUserName, szPassword, szMachine, szDatabase, nUseNTAuthentication)
'Response.write szConnectionString
'Response.end
		Session("QDB_ConnectionString") = szConnectionString
		szSql = ViewsQuery()
		Set recordset = GetDisconnectedRecordset(szSql)
		nRecordCount = recordset.RecordCount
		recordset.Close
		if nRecordCount = 0 Then
			szError = SC_NO_VIEWS
		End if
	End if
	
	if Len(szError) = 0 Then
		if NOT VerifyLaunchConsoleRight(szUserName, szPassword, szMachine, szDatabase, nUseNTAuthentication) Then		
			szError = SC_NO_PERMISSION
		End if
	End if		
	
	if Len(szError) = 0 Then
' Everything checks out.  Register the repository
		Set appObject = GetHostAppObject()
		nRc = appObject.RegisterRepository(szMachine, szDatabase, szUserName, szPassword, nUseNTAuthentication)
'Response.write "nUseNTAuthentication: "&nUseNTAuthentication
		Session("RepositoriesChanged") = True
		CloseAppObject
		CloseWizardWindow
	End if
End if

szTitle = Session("wizard_title")
%>

<html>
<head>
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<title><%=szTitle%></title>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">
function OnSubmit()
{
	
	document.form1.submit();
	return true;
}

function EnableAndDisableButtons()
{
    try
	{
		//parent.frame2.previous_button_span.style.display = "none";
		parent.frame2.document.getElementById("previous_button_span").style.display = "none";
		parent.frame2.document.form1.DoneButton.value = "OK";
	}
	catch (e)
	{
	}
	return true;
}

function OnCancel()
{
	self.close();
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}


</SCRIPT>
</head>
<body class="WhiteBackground" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>
      </tr>
    </table>
<br>
<%
CreateWizardLogin szError, szUserName, szMachine, szDatabase
%>
<br>
</form>
</body>
</html>
