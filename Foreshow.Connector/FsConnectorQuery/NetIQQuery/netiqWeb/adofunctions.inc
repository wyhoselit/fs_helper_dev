<!-- #include File="adovbs.inc" -->
<%

'Const WEB_PREFERENCES = "Web Preferences"
Const INT_MAX = 2147483647

Set ado_connection = nothing
Set g_adoHostConnection = nothing

Function GetConnection()
'Response.write "getting connection"
	if TypeName(ado_connection) <> "Nothing" Then
		Set GetConnection = ado_connection
		Exit Function
	End if
	Set ado_connection = CreateObject("ADODB.Connection")
	ado_connection.ConnectionTimeout = Session("QDB_ConnectionTimeout")
	ado_connection.CommandTimeout = Session("QDB_CommandTimeout")
	ado_connection.Open Session("QDB_ConnectionString")
	Set GetConnection = ado_connection
End Function

Function GetHostConnection()
'Response.write "getting host connection"
	if TypeName(g_adoHostConnection) <> "Nothing" Then
		Set GetHostConnection = g_adoHostConnection
		Exit Function
	End if
	Set g_adoHostConnection = CreateObject("ADODB.Connection")
	g_adoHostConnection.ConnectionTimeout = Session("QDB_ConnectionTimeout")
	g_adoHostConnection.CommandTimeout = Session("QDB_CommandTimeout")
'Response.write Session("HostQDB_ConnectionString")
	g_adoHostConnection.Open Session("HostQDB_ConnectionString")
	Set GetHostConnection = g_adoHostConnection
End Function

Function GetCommand(szSql)
	Set ado_command = CreateObject("ADODB.Command")
	ado_command.CommandType = adCmdText
	ado_command.CommandText = szSql
	Set ado_command.ActiveConnection = GetConnection()
	Set GetCommand = ado_command
End Function

' Need to phase out the use of this, because client side cursors are slow
Function GetDisconnectedRecordset(szSql)
	Set ado_recordset = CreateObject("ADODB.Recordset")
	ado_recordset.CursorLocation = adUseClient
	Set connection = GetConnection()
	ado_recordset.Open szSql, connection
	Set ado_recordset.ActiveConnection = Nothing
	Set GetDisconnectedRecordset = ado_recordset
End Function

Function GetHostDisconnectedRecordset(szSql)
	Dim ado_recordset
'Response.write "<BR>adoquery: "&szSql
	Set ado_recordset = CreateObject("ADODB.Recordset")
	ado_recordset.CursorLocation = adUseClient
	Set connection = GetHostConnection()
'Response.write "<BR>adoquery2: "&szSql

	ado_recordset.Open szSql, connection
	Set ado_recordset.ActiveConnection = Nothing
	Set GetHostDisconnectedRecordset = ado_recordset
End Function

' Need to phase out the use of this, because client side cursors are slow
Function GetDisconnectedRecordsetFromCommand(ado_command)
	Set ado_recordset = CreateObject("ADODB.Recordset")
	ado_recordset.CursorLocation = adUseClient
	ado_recordset.Open ado_command
	Set ado_recordset.ActiveConnection = Nothing
	Set GetDisconnectedRecordsetFromCommand = ado_recordset
End Function

' Not used yet
Function GetRecordsetFromCommand(ado_command)
	Set ado_recordset = CreateObject("ADODB.Recordset")
	ado_recordset.Open ado_command
	Set GetRecordsetFromCommand = ado_recordset
End Function

Function GetForwardOnlyRecordset(szSql)
	Set ado_recordset = CreateObject("ADODB.Recordset")
	Set ado_command = GetCommand(szSql)
'Response.write szSql
	ado_recordset.Open ado_command
	Set GetForwardOnlyRecordset = ado_recordset
End Function

' This uses a keyset cursor, which returns quickly, but takes a while to calculate the recordcount
Function GetRecordset(szSql)
	Set ado_recordset = CreateObject("ADODB.Recordset")
	Set ado_command = GetCommand(szSql)
	ado_recordset.CursorType = adOpenKeyset
	ado_recordset.Open ado_command
	Set GetRecordset = ado_recordset
End Function

Function CalculatePageCount(nRecordCount, nPageSize)
	nPageCount = Int(nRecordCount / nPageSize)
	if nRecordCount mod nPageSize <> 0 Then
		nPageCount = nPageCount + 1
	End if
	CalculatePageCount = nPageCount
End Function

' used internally
Function GetPageCountFromRecordset(ByRef recordset)
	if not recordset.Supports(adMovePrevious) Then
		GetPageCountFromRecordset = -1
		exit Function
	End if
	nPageCount = recordset.PageCount
'	recordset.MoveLast
'	nAbsolutePosition = recordset.AbsolutePosition
'	nPageSize = recordset.PageSize
'	nPageCount = CalculatePageCount(nAbsolutePosition, nPageSize)
	GetPageCountFromRecordset = nPageCount
End Function

Function GetRecordCountFromQuery(szSql, szIndex)
	szCountSql = szSql
	nPos = Instr(szCountSql, "ORDER")
	if nPos > 0 Then
		szCountSql = Left(szSql, nPos - 1)
	End if
	nPos = InstrRev(szCountSql, "FROM")
	szCountSql = Right(szCountSql, Len(szCountSql) - nPos + 1)
	szCountSql = "SELECT COUNT(" & szIndex & ") " & szCountSql
'	Response.write "<p>"
'	Response.write szCountSql
	Set ado_recordset = GetForwardOnlyRecordset(szCountSql)
	nCount = ado_recordset(0)
	ado_recordset.Close
	GetRecordCountFromQuery = nCount
End Function

Function GetPageCountFromQuery(szSql, nPageSize)
	nRecordCount = GetRecordCountFromQuery(szSql, "*")
	GetPageCountFromQuery = CalculatePageCount (nRecordCount, nPageSize)
End Function

Function GetPageCountFromQueryWithIndex(szSql, nPageSize, szIndex)
	nRecordCount = GetRecordCountFromQuery(szSql, "distinct " & szIndex)
	GetPageCountFromQueryWithIndex = CalculatePageCount (nRecordCount, nPageSize)
End Function

' Replacement for recordset.PageCount which is terribly slow
' returns -1 for forward-only and dynamic cursors
Function GetPageCount(ByRef argument)
	szTypeName = typeName(argument)
	select case szTypeName
		case "Recordset"
			GetPageCount = GetPageCountFromRecordset(argument)
		case "String"
			GetPageCount = GetPageCountFromQuery(argument)
	End Select
End Function

Function CloseConnection()
'	Response.write "trying to close"
	If TypeName(ado_connection) = "Connection" Then
	    ado_connection.Close
	    Set ado_connection = Nothing
'Response.write "close successful"
	End if
	if TypeName(g_adoHostConnection) = "Connection" then
		g_adoHostConnection.Close
		Set g_adoHostConnection = Nothing
'Response.write "closed host connection"
	End if
End Function

Function GetRecordCount(szSql)
End Function

Function GetObjectPath(ObjID)
	adofunctions_parentObjID = ObjID
	adofunctions_szObjectPath = ""
	while not IsNull(adofunctions_parentObjID)
		adofunctions_szSql = "select o.Name, v.ParentObjID from Object o, ViewHierarchy v where o.ObjID = v.ObjID and  o.ObjID = " & adofunctions_parentObjID
		Set adofunctions_rs = GetDisconnectedRecordset(adofunctions_szSql)
		adofunctions_parentObjID = adofunctions_rs("ParentObjID")
		if (Len(adofunctions_szObjectPath)) = 0 Then
			adofunctions_szObjectPath = adofunctions_rs("Name")
		else
			adofunctions_szObjectPath = adofunctions_rs("Name") & "\" & adofunctions_szObjectPath 
		End if
		adofunctions_rs.Close
	Wend
	Set adofunctions_rs = Nothing
	GetObjectPath = adofunctions_szObjectPath	
End function

Sub Sort(inpArray())
      For intLoopTimes = 1 To UBound(inpArray)
         For intCompare = LBound(inpArray) To UBound(inpArray) - 1
            intRet = StrComp(inpArray(intCompare), _
            inpArray(intCompare + 1), vbTextCompare)
            If intRet = 1 Then
               ' String1 is greater than String2
               strTemp = inpArray(intCompare)
               inpArray(intCompare) = inpArray(intCompare + 1)
               inpArray(intCompare + 1) = strTemp
            End If
         Next
      Next
End Sub

g_bUseStoredProcedure = True

Function SetPreferenceADO(ByVal keyname)
    Set connection = GetConnection()
    value = Session(keyname)
	if TypeName(value) = "Empty" Then
		Exit Function
	End if
    sectionname = WEB_PREFERENCES
	machinename = Session("QDB_RuntimeMachineName")
	username = Session("QDB_RuntimeUserName")
	If g_bUseStoredProcedure Then
		Set command = CreateObject("ADODB.Command")
		command.CommandType = adCmdStoredProc
		command.CommandText = "dbo.SetPref"
		Set command.ActiveConnection = connection
		Set parameter = command.CreateParameter("Return Value", adInteger, adParamReturnValue, 4)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@machinename", adVarChar, adParamInput, 128, machinename)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@username", adVarChar, adParamInput, 30, username)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@sectionname", adVarChar, adParamInput, 128, sectionname)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@keyname", adVarChar, adParamInput, 255, keyname)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@value", adVarChar, adParamInput, 255, value)
		command.Parameters.Append parameter
		command.Execute
	Else
		query = "DELETE Preference where MachineName='"&machinename&"' and UserID=USER_ID() and SectionName='"&sectionname&"' and KeyName='"&keyname&"'"
		connection.execute(query)
		query = "INSERT Preference(MachineName,UserID,SectionName,KeyName,Value) VALUES('"&machinename&"',USER_ID(),'"&sectionname&"','"&keyname&"','"&value&"')"
		connection.execute(query)
	End If
End Function

' This function will be removed and replaced by GetPreferences
Function GetPreference(ByVal keyname)
	Set connection = GetConnection()
	sectionname = WEB_PREFERENCES
	machinename = Session("QDB_RuntimeMachineName")
	username = Session("QDB_RuntimeUserName")
	If g_bUseStoredProcedure Then
		Set command = CreateObject("ADODB.Command")
		command.CommandType = adCmdStoredProc
		command.CommandText = "dbo.GetPref"
		Set command.ActiveConnection = connection
		Set parameter = command.CreateParameter("Return Value", adInteger, adParamReturnValue, 4)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@machinename", adVarChar, adParamInput, 128, machinename)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@username", adVarChar, adParamInput, 30, username)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@sectionname", adVarChar, adParamInput, 128, sectionname)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@keyname", adVarChar, adParamInput, 255, keyname)
		command.Parameters.Append parameter
		Set recordset = GetDisconnectedRecordsetFromCommand (command)
	Else
		query = "SELECT Value from Preference where MachineName='"&machinename&"' and UserID=USER_ID() and SectionName='"&sectionname&"' and KeyName='"&keyname&"'"
		Set recordset = connection.Execute(query)
	End if
	if not recordset.EOF Then
		value = recordset("Value")
		vt = VarType(Session(keyname))
		If (vt = vbInteger) Then
			Session(keyname) = CInt(value)
		else
			Session(keyname) = value
		End if
	End if
	recordset.Close
End Function

' this doesn't work cross, so we need to use the one in genericfunctions.inc
Function GetPreferencesADO()
	Set connection = GetConnection()
	sectionname = WEB_PREFERENCES
	machinename = Session("QDB_RuntimeMachineName")
	username = Session("QDB_RuntimeUserName")
	If g_bUseStoredProcedure Then
		Set command = CreateObject("ADODB.Command")
		command.CommandType = adCmdstoredProc
		command.CommandText = "dbo.GetPrefBySection"
		Set command.ActiveConnection = connection
		Set parameter = command.CreateParameter("Return Value", adInteger, adParamReturnValue, 4)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@machinename", adVarChar, adParamInput, 128, machinename)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@username", adVarChar, adParamInput, 30, username)
		command.Parameters.Append parameter
		Set parameter = command.CreateParameter("@sectionname", adVarChar, adParamInput, 128, sectionname)
		command.Parameters.Append parameter
		Set recordset = GetDisconnectedRecordsetFromCommand (command)
	else
' this part doesn't work yet
		query = "SELECT KeyName, Value from Preference where MachineName='"&machinename&"' and UserID=USER_ID() and SectionName='"&sectionname&"'"
		Set recordset = GetDisconnectedRecordset(query)
	End if
	while not recordset.EOF
		keyname = recordset("KeyName")
		value = recordset("Value")
		vt = VarType(Session(keyname))
		if (vt = vbInteger) Then
			Session(keyname) = CInt(value)
		else
			Session(keyname) = value
		End if
		recordset.MoveNext
	Wend
	recordset.Close
End Function

Function GetGlobalPreference()
	query = "Select name, val from GlobalPref where name >= 'GPREF_C1SEVERITY_MAX' and name <= 'GPREF_C4SEVERITY_MIN'"
	Set recordset = GetDisconnectedRecordset(query)
	Do while not recordset.EOF
		Session(recordset("name")) = recordset("val")
		recordset.MoveNext
	Loop
End Function

Function GetPublicChartSecurity()
	username = Session("QDB_RuntimeUserName")
	query = "select Value from SRoleRight INNER JOIN SRole on SRoleRight.RoleID = SRole.RoleID INNER JOIN SUser on SUser.RoleID = SRoleRight.RoleID where RightID = 13002 and UserName = " + "'" + username + "'"

	if( username = "sa") then
		Session("PublicChartSecurity") = "1"
	else
		Set recordset = GetDisconnectedRecordset(query)
		Do while not recordset.EOF
			Session("PublicChartSecurity") = recordset("Value")
			recordset.MoveNext
		Loop
	End if
End Function

Function RecordsetToXml(ByVal objRS)
	Dim objStm, strXML
	Set objStm = CreateObject("ADODB.Stream")
	objRS.Save objStm, adPersistXML
	strXML = objStm.ReadText
	objStm.Close
	Set objStm = Nothing
	RecordsetToXml = strXML	 
End Function

Function XmlToRecordset(ByVal szXml)
	Dim recordset, objStm
	Set objStm = CreateObject("ADODB.Stream")
	objStm.Open
	objStm.WriteText szXml
	objStm.Position = 0
	Set recordset = CreateObject("ADODB.Recordset")
	recordset.CursorLocation = adUseClient
	recordset.Open objStm
	objStm.Close
	Set objStm = Nothing
	Set XmlToRecordset = recordset
End Function

%>




