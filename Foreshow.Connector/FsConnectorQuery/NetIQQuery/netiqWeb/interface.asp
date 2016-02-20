<!-- #include File="Resources.inc" -->
<!-- #include File="adofunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="netiqole_errors.inc" -->
<!-- #include File="sqlquery.inc" -->
<!-- #include File="CachedRecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->
<!-- #include File="rp.inc" -->
<%
Dim g_szDetailedMessage
Dim g_szServer
Dim g_szDatabase
Dim g_szCredentials
Dim g_szOperation
Dim g_appObject
Dim g_nReturnCode, g_nReturnVal

g_nReturnCode = 1

Function StartSession()

End Function

Function StartSessionEx()

	szPath = Request.ServerVariables("PATH_TRANSLATED")
	nPos = InStrRev(szPath, "\")	
	szPath = Left(szPath, nPos)
	szPath = szPath & "interfacelogin.xml"

	'Response.write(szPath)

	set xmlDoc = CreateObject("MSXML.DomDocument")
	xmlDoc.async = false
	xmlDoc.load(szPath)

	set user = xmlDoc.getElementsByTagName("USER")
	user = user.item(0).text
	set password = xmlDoc.getElementsByTagName("PASSWORD")
	password = password.item(0).text
	set machine = xmlDoc.getElementsByTagName("SERVER")
	machine = machine.item(0).text
	set repository = xmlDoc.getElementsByTagName("REPOSITORY")
	repository = repository.item(0).text

	Session("QDB_RuntimeMachineName") = machine
	Session("QDB_RuntimeUserName") = user
	Session("QDB_RuntimeDatabase") = repository
	Session("QDB_RuntimePassword") = password

	Session("HostQDB_RuntimeMachineName") = machine
	Session("HostQDB_RuntimeDatabase") = repository

	Session("CurrentQDB_MachineName") = machine
	Session("CurrentQDB_RuntimeDatabase") = repository

	g_szUser = Session("QDB_RuntimeUserName")
	g_szPassword = Session("QDB_RuntimePassword")
	g_szComputer = Session("QDB_RuntimeMachineName")
	g_szDatabase = Session("QDB_RuntimeDatabase")

	connectionString = "Provider=SQLOLEDB;User ID=" & g_szUser & ";Password=" & g_szPassword & ";Data Source=" & g_szComputer & ";Initial Catalog=" & g_szDatabase
	'Response.write ConnectionString
	'Response.end

	Session("QDB_ConnectionString") = connectionString
	Session("HostQDB_ConnectionString") = connectionString

End Function


Function ProcessRequests()

	g_szCredentials = Request("Credentials")
	szOperation = Request("Operation")
'Response.write g_szCredentials
'	g_szCredentials = unescape(g_szCredentials)
	szOperation = unescape(szOperation)
	g_szOperation = szOperation
'SaveToFile g_szCredentials
	set xmlDoc = CreateObject("MSXML.DomDocument")
	xmlDoc.async = false
	xmlDoc.loadXML(szOperation)
	' Decode the Op name

	if Len(szOperation) > 0 Then
		for each x in xmlDoc.documentElement.attributes
			if (x.name = "Name") Then
				szOp = x.value
			End if
		next
	end if

	Select Case szOp
		Case "StreamLogin"
			retVal = StreamLogin
		Case "SetStreamLogin"
			retVal = SetStreamLogin
		Case "OLELogon"
			retVal = OLELogon
		Case "GetView"
			set viewNode = xmlDoc.getElementsByTagName("View")
			szView = viewNode.item(0).text
			retVal = GetView(szView)
		Case "GetViewID"
			set viewNode = xmlDoc.getElementsByTagName("View")
			szView = viewNode.item(0).text
			retVal = GetViewID(szView)
		Case "GetGroup"
			set groupNode = xmlDoc.getElementsByTagName("Group")
			szGroup = groupNode.item(0).text
			set idNode = xmlDoc.getElementsByTagName("ParentID")
			nParentID = idNode.item(0).text
			retVal = GetGroup(nParentID, szGroup)
		Case "GetAllMachineIDs"
			retVal = GetAllMachineIDs
		Case "GetMachineIDsByGroup"
			retVal = GetMachineIDsByGroup
		Case "GetGroupIDsByGroup"
			retVal = GetGroupIDsByGroup
		Case "MachineExists"
			set machineNode = xmlDoc.getElementsByTagName("Machine")
			szMachine = machineNode.item(0).text
			set viewNode = xmlDoc.getElementsByTagName("View")
			szView = viewNode.item(0).text
			retVal = MachineExists(szMachine, szView)
		Case "AddMachine"
			set machineNode = xmlDoc.getElementsByTagName("Machine")
			szMachine = machineNode.item(0).text
			set idNode = xmlDoc.getElementsByTagName("ParentID")
			nParentID = idNode.item(0).text
			set autoNode = xmlDoc.getElementsByTagName("AutoDiscovery")
			nAutoDiscovery = autoNode.item(0).text
			set unixNode = xmlDoc.getElementsByTagName("Unix")
			nUnix = unixNode.item(0).text
			set viewIDNode = xmlDoc.getElementsByTagName("ViewID")
			nViewID = viewIDNode.item(0).text
			retVal = AddMachine(szMachine, nParentID, nUnix, nAutoDiscovery, nViewID)
		Case "MoveMachine"
			set machineNode = xmlDoc.getElementsByTagName("Machine")
			szMachine = machineNode.item(0).text
			set idNode = xmlDoc.getElementsByTagName("ParentID")
			nParentID = idNode.item(0).text
			set viewNode = xmlDoc.getElementsByTagName("ViewID")
			nViewID = viewNode.item(0).text
			retVal = MoveMachine(szMachine, nParentID, nViewID)
		Case "AddMachineToViewAndGroup"
			retVal = AddMachineToViewAndGroup
		Case "UpdateCustomProperty"
			retVal = UpdateCustomProperty
		Case "RunQuery"
			set queryNode = xmlDoc.getElementsByTagName("Query")
			szQuery = queryNode.item(0).text
			retVal = RunQuery(szQuery)
	End Select

	'szECred = escape(g_szCredentials)
	'Response.write g_szCredentials
	'Response.write retVal

	'StreamLogin

End Function

'Function UUDecode(ByVal szData As String) As String
Function UUDecode(szData)

    'Dim szOut   'As String
    'Dim nChar   'As Integer
    'Dim i       'As Integer

    For i = 1 To Len(szData) Step 4
        'szOut = szOut & Chr((Asc(Mid(szData, i, 1)) - 32) * 4 + (Asc(Mid(szData, i + 1, 1)) - 32) \ 16)
        'szOut = szOut & Chr((Asc(Mid(szData, i + 1, 1)) Mod 16) * 16 + (Asc(Mid(szData, i + 2, 1)) - 32) \ 4)
        'szOut = szOut & Chr((Asc(Mid(szData, i + 2, 1)) Mod 4) * 64 + Asc(Mid(szData, i + 3, 1)) - 32)
    Next 'i

    UUDecode = szOut

    Exit Function

End Function

Function FormSuccessXML(szValue, szMsg)
'	FormSuccessXML = "<ReturnCode>1</ReturnCode><ReturnVal>" & szValue & "</ReturnVal><ErrorMessage></ErrorMessage>"
	g_nReturnCode = 1
	g_nReturnVal = szValue
	FormSuccessXML = szMsg
End Function

Function FormErrorXML(szMsg)
'	FormErrorXML = "<ReturnCode>0</ReturnCode><ReturnVal>-1</ReturnVal><ErrorMessage>" & szMsg & "</ErrorMessage>"
	g_nReturnCode = -1
	g_nReturnVal = -1
	FormErrorXML = szMsg
End Function

Function Login()
	szUser = Request("User")
	szPassword = Request("Password")
	szMachine = Request("Server")
	szRepository = Request("Repository")
	
	'If current XML credentials aren't this one
	set xmlDoc = CreateObject("MSXML.DomDocument")
	xmlDoc.async = false
	xmlDoc.load(szPath)

	set user = xmlDoc.getElementsByTagName("USER")
	user = user.item(0).text
	set password = xmlDoc.getElementsByTagName("PASSWORD")
	password = password.item(0).text
	set machine = xmlDoc.getElementsByTagName("SERVER")
	machine = machine.item(0).text
	set repository = xmlDoc.getElementsByTagName("REPOSITORY")
	repository = repository.item(0).text

	If user <> szUser Then
		'Change the node
	End If

	If password <> szPassword Then
		'Change the node
	End If

	If machine <> szMachine Then
		'Change the node
	End If

	If repository <> szRepository Then
		'Change the node
	End If

	'Save the file
End Function

Function StreamLogin()
	'szCredentials = Request("Credentials")

	'Set AppObject = GetAppObject()
	GetHostAppObject
	g_szDetailedMessage = "Logon successful."

'	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

'	gbob = escape(g_szCredentials)
'	Response.write(gbob)

	'Response.write(g_szCredentials)

'	szRet = AppObject.StreamLogin(g_szCredentials)
'AppObject.Logon "sjcnguyenq03", "QDB", "sa", ""
'	credlength = len(g_szCredentials)

'	if AppObject.Error Then
'		g_szDetailedMessage = FormErrorXML("Logon failed.")
'	else
'		g_szDetailedMessage = FormSuccessXML("1", "Logon successful.")
'	end if

	'StreamLogin = g_szCredentials
End Function

Function SetStreamLogin()
	szUser = Request("User")
	szPassword = Request("Password")
	szMachine = Request("Server")
	szRepository = Request("Repository")

	'Set AppObject = GetAppObject()
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	szRet = AppObject.SetStreamLogin(szMachine, szRepository, szUser, szPassword)

	SetStreamLogin = szRet
End Function

Function OLELogon()

	szUser = Request("User")
	szPassword = Request("Password")
	szMachine = Request("Server")
	szRepository = Request("Repository")

	Set AppObject = GetAppObject()

	AppObject.Logon szMachine, szRepository, szUser, szPassword

	If AppObject.Error Then
		g_szDetailedMessage = "Failure"
	Else
		g_szDetailedMessage = "Success"
	End if

	OLELogon = g_szDetailedMessage
End Function

Function GetView(szView)
	'szView = Request("View")
	szMachine = "SJCKUOJ03"
	szRepository = "QDB"
	szUser = "sa"
	szPassword = "netiq"

'	Set AppObject = GetAppObject()
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	'AppObject.Logon szMachine, szRepository, szUser, szPassword
	success = AppObject.StreamLogin (g_szCredentials)
	if AppObject.Error Then
		g_szDetailedMessage = FormErrorXML("Logon failed.")
	Else
		if Len(szView) > 0 Then
			szQuery = ViewIDFromViewNameQuery(szView)
			Set recordset = AppObject.ProcessQuery (szQuery)
			'Set recordset = ViewIDFromViewNameRecordset(szView)
			while not recordset.EOF
				viewID = recordset("ViewID")
				recordset.MoveNext
			Wend
			recordset.Close
		Else
			viewID = "0"
		End if

		if Len(viewID) > 0 Then
			szQuery = RootIDQuery(viewID)
			Set recordset2 = AppObject.ProcessQuery (szQuery)
			'Set recordset2 = RootIDRecordset(viewID)
			while not recordset2.EOF
				viewObjID = recordset2("ObjID")
				recordset2.MoveNext
			Wend
			recordset2.Close
		End if

		if Len(viewObjID) > 0 Then
			g_szDetailedMessage = FormSuccessXML(viewObjID, "View '" & szView & "' retrieved successfully.")
		Else
			g_szDetailedMessage = FormErrorXML("View name '" & szView & "' not found.")
		End if
	End if

	GetView = viewObjID
End Function

Function GetViewID(szView)
	'szView = Request("View")

	'Set AppObject = GetAppObject()
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	AppObject.StreamLogin (g_szCredentials)

	if AppObject.Error Then
		g_szDetailedMessage = FormErrorXML("Logon failed.")
	Else
		if Len(szView) > 0 Then
			szQuery = ViewIDFromViewNameQuery(szView)
			set recordset = AppObject.ProcessQuery (szQuery)
			'Set recordset = ViewIDFromViewNameRecordset(szView)
			while not recordset.EOF
				viewID = recordset("ViewID")
				recordset.MoveNext
			Wend
			recordset.Close
		End if

		if Len(viewID) > 0 Then
			g_szDetailedMessage = FormSuccessXML(viewID, "GetViewID successful")
		Else
			g_szDetailedMessage = FormErrorXML("View name '" & szView & "' not found.")
		End if
	End if

	GetViewID = viewID

End Function

'### Gets objid of group specified by group name with given parent id ###
Function GetGroup(nParentID, szGroup)
	'nParentID = Request("ParentID")
	'szGroup = Request("Group")

	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	AppObject.StreamLogin (g_szCredentials)

	szQuery = SrvGrpIDFromParentIDAndNameQuery(nParentID, szGroup)

	if AppObject.Error Then
		g_szDetailedMessage = FormErrorXML("Logon failed.")
	Else
		if Len(nParentID) < 1 Then
			nParentID = 1
		End if

		if Len(szGroup) > 0 Then
			set recordset = AppObject.ProcessQuery (szQuery)
			'Set recordset = SrvGrpIDFromParentIDAndNameRecordset(nParentID, szGroup)
			while not recordset.EOF
				nGroupID = recordset("ObjID")
				recordset.MoveNext
			Wend
			recordset.Close
		End if

		if Len(nGroupID) > 0 Then
			g_szDetailedMessage = FormSuccessXML(nGroupID, "GetGroupSuccessful")
		Else
			g_szDetailedMessage = FormErrorXML("Group name '" & szGroup & "' not found.")
		End if
	End if

	'nGroupID = "34"

	GetGroup = nGroupID
	'GetGroup = szSql
End Function

'### Gets all machineobjIDs of all machines recursively based on this objID ###

Function GetAllMachineIDs
	nObjID = Request("ObjID")
	nViewID = Request("ViewID")

	GetAllMachineIDs = GetAllMachineIDsEx(nObjID, nViewID)
End Function

Function GetAllMachineIDsEx(nObjID, nViewID)

	nMachineIDs = GetMachineIDsByGroup(nObjID, nViewID)
	nGroupIDs = GetGroupIDsByGroup(nObjID, nViewID)

	nGroupID = -1

	nn = 0
	nnn = nGroupIDs

	while nGroupIDs <> ""
		nn = nn + 1
		nPos = InStr(nGroupIDs, ",")	
		if nPos = 0 Then '## Reached the end of the group ids
			nGroupID = nGroupIDs
			nGroupIDs = ""
		else
	'		nGroupID = "ELSE test"
			nGroupID = Left(nGroupIDs, nPos - 1)
			nGroupIDs = Right(nGroupIDs, Len(nGroupIDs) - nPos)
		End if

		'newMachineIDs = "1,2,3,4"
		newMachineIDs = GetAllMachineIDsEx(nGroupID, nViewID)
		if newMachineIDs <> "" And nMachineIDs <> "" Then
			nMachineIDs = nMachineIDs & "," & newMachineIDs
		elseif newMachineIDs <> "" And nMachineIDs = "" Then
			nMachineIDs = newMachineIDs
		else
			nMachineIDs = nMachineIDs
		End if
	Wend

	GetAllMachineIDsEx = nMachineIDs
End Function

'### Gets machineobjIDs of all machines in first level of a server group ###
Function GetMachineIDsByGroup(nParentID, nViewID)
	'nParentID = Request("ParentID")
	'nViewID = Request("ViewID")
	szObjIDs = ""

	szSql = MachObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)

	if Len(nParentID) < 1 Then
		nParentID = 1
	End if

	Set recordset = MachObjIDsFromParentIDandViewIDRecordset(nParentID, nViewID)
	while not recordset.EOF
		szObjIDs = szObjIDs & recordset("ObjID") & ","
		recordset.MoveNext
	Wend
	recordset.Close

	nEndPos = Len(szObjIDs)
	if nEndPos > 0 Then
		szObjIDs = Left(szObjIDs, nEndPos - 1)
	End if

	GetMachineIDsByGroup = szObjIDs
	'GetMachineIDsByGroup = szSql
End Function

'### Gets groupobjIDs of all groups in first level of a server group ###
Function GetGroupIDsByGroup(nParentID, nViewID)
	'nParentID = Request("ParentID")
	'nViewID = Request("ViewID")
	szObjIDs = ""

	szSql = GroupObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)

	if Len(nParentID) < 1 Then
		nParentID = 1
	End if

	Set recordset = GroupObjIDsFromParentIDandViewIDRecordset(nParentID, nViewID)
	while not recordset.EOF
		szObjIDs = szObjIDs & recordset("ObjID") & ","
		recordset.MoveNext
	Wend
	recordset.Close

	nEndPos = Len(szObjIDs)
	if nEndPos > 0 Then
		szObjIDs = Left(szObjIDs, nEndPos - 1)
	End if

	GetGroupIDsByGroup = szObjIDs
	'GetGroupIDsByGroup = szSql

End Function

'### Checks if specified machine exists in view ###
Function MachineExists(szMachine, szView)
	Set AppObject = GetHostAppObject()
	szQuery = "DECLARE @viewname varchar(20), @computername varchar(128) 	select @viewname='" & szView & "' select @computername='" & szMachine & "' 	select ComputerExists=COUNT(*) from ViewHierarchy v, Object o, Views vi, fnListAllMachineType(0) f  where vi.Name=@viewname and vi.ViewID = v.ViewID and v.ObjID=o.ObjID and (o.TypeID= f.TypeID)  and o.Status&0x08000000=0 and v.Status&0x08000000=0 and o.Name=@computername"
	Set recordset = AppObject.ProcessQuery(szQuery)
	nCount = recordset("ComputerExists")
	if (nCount > 0) Then
		g_szDetailedMessage = "Machine '" & szMachine & "' exists in view " & szView & "."
		g_nReturnCode = 1
	Else
		g_szDetailedMessage = "Machine '" & szMachine & "' does not exist in view " & szView & "."
		g_nReturnCode = 0
	End if
'	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
'	AppObject.StreamLogin (g_szCredentials)
'
'	if AppObject.Error Then
'		g_szDetailedMessage = FormErrorXML("Logon failed.")
'	Else
'		if Len(szView) > 0 Then
'			szQuery = ViewIDFromViewNameQuery(szView)
'			set recordset = AppObject.ProcessQuery (szQuery)
'			'Set recordset = ViewIDFromViewNameRecordset(szView)
'			while not recordset.EOF
'				nViewID = recordset("ViewID")
'				recordset.MoveNext
'			Wend
'			recordset.Close
'		End if
'
'
'		if Len(szMachine) > 0 Then
'			szQuery = ComputerExistsInViewQuery(szMachine, nViewID)
'			'Set recordset2 = ComputerExistsInViewRecordset(szMachine, nViewID)
'			set recordset2 = AppObject.ProcessQuery (szQuery)
'			while not recordset2.EOF
'				nCount = recordset2("ComputerExists")
'				recordset2.MoveNext
'			Wend
'		Else
'			nCount = 0
'		End if
'
'		'if nCount > 0 Then
'			g_szDetailedMessage = FormSuccessXML(nCount)
'		'Else
'		'	g_szDetailedMessage = FormErrorXML("Machine '" & szMachine & "' does not exist in view '" & szView & "'.")
'		'End if
'	End if
'
'	MachineExists = nCount

	MachineExists = g_nReturnCode
End Function

'### Adds machine with parentID as parent, with option for auto discovery ###
Function AddMachine(szMachine, nParentID, nUnix, nAutoDiscovery, nViewID)  
	'szMachine = Request("Machine")
	'parentObjID = Request("ParentID")
	'autoDiscovery= Request("AutoDiscovery")
	nMachType = -1
	nBaseID = -1

	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	AppObject.StreamLogin (g_szCredentials)

	Set MachObject = AppObject.Machines

	if nUnix = 1 Then
		nMachType = 1
	Else
		nMachType = 0
	End If

	MachObject.NewServerType nMachType

	if nAutoDiscovery = 1 Then
		MachObject.NTAutoDiscovery = True
	Else
		MachObject.NTAutoDiscovery = False
	End if

	if Len(nParentID) < 0 Then
		nParentID = 1
	End if

	If nViewID = 0 Then
		MachObject.AddServer szMachine, nParentID
	Else
		szQuery = BaseIDFromViewIDQuery(nViewID)
		set recordset = AppObject.ProcessQuery(szQuery)
		while not recordset.EOF
			nBaseID = recordset("MapID")
			recordset.MoveNext
		Wend

		If nBaseID = 0 Then
			MachObject.AddServerToSubView szMachine, nParentID, nViewID
		Else
			g_szDetailedMessage = FormErrorXML("Unable to add machine to non-Master based view.")
			Exit Function
		End if
	End if

	If MachObject.Error Then
		g_szDetailedMessage = FormErrorXML("Unable to add machine '" & szMachine & "'.")
		g_nReturnVal = 0
	Else
		g_szDetailedMessage = FormSuccessXML("1", "AddMachine successful.")
		g_nReturnVal = 1
	End if

	'MachObject.NewServerType = nComputerType
	AddMachine = g_szDetailedMessage
End Function

Function AddMachineToViewAndGroup
	szMachine = Request("Machine")
	szPath = Request("Path")

	'Now break down the Path and figure out the exact objid to add it to.
	Dim regEx, Match, Matches, viewMatch
	Set regEx = New RegExp
	regEx.Pattern = "[a-z0-9]*:"  'Look for the first \
	regEx.IgnoreCase = True   ' Set case insensitivity.
	regEx.Global = True   ' Set global applicability.

	Set Matches = regEx.Execute(szPath)

	'Get the first view

	set viewMatch = Matches(0)
	viewIndex = viewMatch.FirstIndex
	viewName = Left(viewMatch.Value, Len(viewMatch.Value) -1)
	
	if Len(viewName) > 0 Then
		Set recordset = ViewIDFromViewNameRecordset(viewName)
		while not recordset.EOF
			viewID = recordset("ViewID")
			recordset.MoveNext
		Wend
		recordset.Close
	Else
		viewID = "0"
	End if

	RetStr = RetStr & "View: " & viewName & " ViewID: " & viewID

	szPath = Right(szPath, Len(szPath) - Len(viewName) - 2)

	set Matches = regEx.Execute(szPath)

	dim Groups(10)
	dim GroupIDs(10)
	gIndex = 0

	For Each Match in Matches   ' Iterate Matches collection.
		'RetStr = RetStr & "Match " & I & " found at position "
		'RetStr = RetStr & Match.FirstIndex				'& ". Match Value is "'
		'RetStr = RetStr & Match.Value & "'." & vbCRLF
		slashIndex = Match.FirstIndex

		groupName = Left(Match.Value, Len(Match.Value) - 1)
		Groups(gIndex) = groupName
		gIndex = gIndex + 1

		'RetStr = RetStr & " Group: " & groupName & " "

		'viewName = Left(szPath, viewIndex)
		'pathLen = Len(szPath)
		'szPath = Right(szPath, pathLen - viewIndex - 1)
	Next

	if gIndex > 0 then
		groupName = Right(szPath, Len(szPath) - slashIndex - Len(Groups(gIndex-1)) - 1)
		groupName = Left(groupName, Len(groupName) - 1)
		Groups(gIndex) = groupName
	else
		groupName = szPath
		Groups(gIndex) = groupName
	end if

	'Groups.Count

	'RetStr = RetStr & Groups(2)

	i = 0

	while not Groups(i) = ""
		groupName = Groups(i)

		Set recordset = SrvObjIDFromNameRecordset("SJCKUOJ03", viewID)
		while not recordset.EOF
			groupID = recordset("ObjID")
			recordset.MoveNext
		Wend
		recordset.Close

		RetStr = RetStr & " Groups(" & i & ") = " & groupName '& " GroupID = " & groupID

		i = i + 1
	Wend

	

	g_szDetailedMessage = "Success"
	AddMachineToViewAndGroup = RetStr 'Left(szPath, 6)

End Function

Function AddMachineToView
	szMachine = Request("Machine")
	parentObjID = Request("ParentObjID")
	viewID = Request("ViewID")
	Set AppObject = GetAppObject()
	Set MachObject = AppObject.Machines
	'MachObject.DeleteServer "586", "1"
	MachObject.MoveServerEx 34, 1, 280, 0
	'MachObject.AddServerToSubView szMachine, parentObjID, viewID
	'MachObject.AddServerToSubView "KIRANJ", 280, 0

	If MachObject.Error Then
		g_szDetailedMessage = "Failure"
	Else
		g_szDetailedMessage = "Success"
	End if
End Function

'Function ParentID(nMachineID

Function MoveMachine(szMachine, nNewParentID, nViewID)
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	AppObject.StreamLogin (g_szCredentials)

	nMachineObjID = -1
	nOldParentID = -1

	Set MachObject = AppObject.Machines

	if Len(nNewParentID) < 0 Then
		g_szStatus = FormErrorXML("Invalid parent")
		Exit Function
	End if

	if Len(szMachine) > 0 Then
		szQuery = ObjIDFromNameQuery(szMachine)
		set recordset = AppObject.ProcessQuery (szQuery)
		while not recordset.EOF
			nMachineObjID = recordset("ObjID")
			recordset.MoveNext
		Wend
	End if

	If nMachineObjID = -1 Then
		g_szStatus = FormErrorXML("Machine '" &szMachine & "' not found.")
		Exit Function
	End if

	szQuery = ParentObjIDFromObjIDandViewIDQuery(nMachineObjID, nViewID)
	set recordset2 = AppObject.ProcessQuery(szQuery)
	while not recordset2.EOF
		nOldParentID = recordset2("ParentObjID")
		recordset2.MoveNext
	Wend

	If nOldParentID = -1 Then
		g_szStatus = FormErrorXML("Parent not found.")
		Exit Function
	End if

	MachObject.MoveServerEx nMachineObjID, nOldParentID, nNewParentID, nViewID
	
	If MachObject.Error Then
		g_szDetailedMessage = FormErrorXML("Unable to move machine '" & szMachine & "'.")
	Else
		g_szDetailedMessage = FormSuccessXML(nMachineObjID, "Move machine successful")
	End if

	MoveMachine = nParentID
End Function

Function MoveMachineOld(szMachine, nParentID)  
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	AppObject.StreamLogin (g_szCredentials)

	Set MachObject = AppObject.Machines

	if Len(nParentID) < 0 Then
		g_szStatus = FormErrorXML("Invalid parent")
		Exit Function
	End if

	if Len(szMachine) > 0 Then
		szQuery = ObjIDFromNameQuery(szMachine)
		set recordset = AppObject.ProcessQuery (szQuery)
		while not recordset.EOF
			'nCount = recordset("ComputerExists")
			nMachineObjID = recordset("ObjID")
			recordset.MoveNext
		Wend
	Else
		nCount = 0
	End if
	
	MachObject.MoveServer nMachineObjID, nParentID

	If MachObject.Error Then
		g_szStatus = FormErrorXML("Unable to move machine '" & szMachine & "'.")
	Else
		g_szStatus = FormSuccessXML(nMachineObjID, "")
	End if

	'MachObject.NewServerType = nComputerType
	MoveMachine = nParentID
End Function

'## Updates the customp property for a given machine
Function UpdateCustomProperty
	Dim oDoc, oNodeList, AppObject, MachObject
	Dim szProperty, szValue, colIndex, szMachine, szPath, szViewName, szMachines, szMachineArray, nGroupID
	Dim szSuccessMachines, szFailureMachines, szMachinesThatDontExist
	set oDoc = CreateObject("MSXML.DomDocument")
	oDoc.loadXML(g_szOperation)
	szProperty = oDoc.getElementsByTagName("Property").nextNode().nodeTypedValue
	szValue = oDoc.getElementsByTagName("Value").nextNode().nodeTypedValue
	If not CustomPropertyExists(szProperty) Then
		g_nReturnCode = 0
		g_szDetailedMessage = "Custom Property '" & szProperty & "' doesn't exist.  Please create it with the Operator Console."
		exit Function
	End if
	Set AppObject = GetHostAppObject()
' see if we're setting a custom property for a group
	Set oNodeList = oDoc.getElementsByTagName("GroupID")
	If oNodeList.length > 0 Then
		nGroupID = oNodeList.item(0).nodeTypedValue
	Else
		Set oNodeList = oDoc.getElementsByTagName("Machine")
		If oNodeList.length = 0 Then
' a path was specified
			szPath = oDoc.getElementsByTagName("Path").nextNode().nodeTypedValue
			szViewName = oDoc.getElementsByTagName("ViewName").nextNode().nodeTypedValue
			nGroupID = GroupPathToObjID(szViewName, szPath)
			if Len(nGroupID) = 0 Then
				g_nReturnCode = 0
				g_szDetailedMessage = "The group '" & szPath & "' doesn't exist in the view '" & szViewName & "'."
				Exit Function
			End if
		else
' particular machines were specified
			for i = 0 to oNodeList.length - 1
				szMachine = oNodeList.item(i).nodeTypedValue
				szMachines = CreateCommaDelimitedString(szMachines, szMachine)
			next
		End if
	End If
	If Len(nGroupID) > 0 Then
		szQuery = WebFetchMachinesInGroupQuery(nGroupID)
		Set oRecordset = appObject.ProcessQuery(szQuery)
		while not oRecordset.EOF
			szMachine = oRecordset("Name")
			oRecordset.MoveNext
			szMachines = CreateCommaDelimitedString(szMachines, szMachine)
		Wend
	End If
	szMachineArray = Split(szMachines, ",")
	if UBound(szMachineArray) < LBound(szMachineArray) Then
		g_nReturnCode = 0
		if Len(szPath) > 0 Then
			g_szDetailedMessage = "There are no machines in the group " & szPath & " to apply the custom property to."
		Else
			g_szDetailedMessage = "Please specify at least once machine to apply the custom property to."
		End if
		Exit Function
	End if
	Set MachObject = AppObject.Machines
	colIndex = MachObject.Fields.IndexFromName("Name")
	for i = LBound(szMachineArray) to UBound(szMachineArray)
		szMachine = Trim(szMachineArray(i))
' netiqole has a bug where the recordset becomes corrupt if we modify a custom property (static server cursor?)
' The client workaround is inefficient, but necessary until netiqole is fixed
'			MachObject.Refresh 'This seems to work in vbscript, but not asp
		appObject.Logoff
		Set appObject = CreateAppObject
		Set MachObject = AppObject.Machines
		MachObject.Search colIndex, szMachine
		If NOT MachObject.Error then
			Set CustomPropObject = MachObject.CustomProperties
			propIndex = CustomPropObject.FindIndexByName(szProperty)
			if propIndex >= 0 Then		
				CustomPropObject.Value(propIndex) = szValue
			Else
' probably need to add optional arguments to let user specify custom property type
				CPD_String = 0 ' string custom property type
				propIndex = CustomPropObject.Add (szProperty, szValue, CPD_String)
			End if
			If CustomPropObject.Error then
				szFailureMachines = CreateCommaDelimitedString(szFailureMachines, szMachine)
			Else
				szSuccessMachines = CreateCommaDelimitedString(szSuccessMachines, szMachine)
			End If
		Else
' The machine doesn't exist in the repository yet
			szMachinesThatDontExist = CreateCommaDelimitedString(szMachinesThatDontExist, szMachine)
		End if
	next
' figure out the return code
	g_nReturnCode = 0
	if Len(szSuccessMachines) > 0 Then
		g_nReturnCode = 1
	End if
	if Len(szSuccessMachines) > 0 and (Len(szFailureMachines) > 0 or Len(szMachinesThatDontExist) > 0) Then
		g_nReturnCode = 2
	End if
' Now generate the detailed message
	if Len(szSuccessMachines) > 0 Then
		g_szDetailedMessage = g_szDetailedMessage & "  The custom property '" & szProperty & "' was set to '" & szValue & "' on the following computers: " & szSuccessMachines & "."
	End if
	If Len(szFailureMachines) > 0 Then
		g_szDetailedMessage = g_szDetailedMessage & "  The custom property '" & szProperty & "' was not set to '" & szValue & "' on the following computers: " & szFailureMachines & "."
	End if
	If Len(szMachinesThatDontExist) > 0 Then
		g_szDetailedMessage = g_szDetailedMessage & "  The following machines don''t exist in the repository: " & szMachinesThatDontExist & "."
	End if
	g_szDetailedMessage = Trim(g_szDetailedMessage)
	UpdateCustomProperty = g_szDetailedMessage
End Function

'### SQL queries to get specific info, eventually move to CachedRecordset.inc??  ###

Function SrvGrpIDFromParentIDAndNameQuery(nParentID, szName)
	Dim szSql
	szSql = "select v.ObjID from ViewHierarchy v, Object o where v.ParentObjID =" & nParentID & " and o.ObjID = v.ObjID and o.Name='" & szName & "'"
	SrvGrpIDFromParentIDAndNameQuery = szSql
End Function

Function SrvGrpIDFromParentIDAndNameRecordset(nParentID, szName)
	Dim szSql, recordset
	szSql = SrvGrpIDFromParentIDAndNameQuery(nParentID, szName)
	Set recordset = GetRecordset(szSql, "SrvGrpIDFromParentIDAndName" & szName, TABID_OBJECT)
	Set SrvGrpIDFromParentIDAndNameRecordset = recordset
End Function

Function MachObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)
	Dim szSql
	szSql = "select v.ObjID from ViewHierarchy v, Object o,fnListAllMachineType(0) f where v.ParentObjID =" & nParentID & " and v.ViewID =" & nViewID & " and v.Status = 0 AND v.ObjID = o.ObjID and o.TypeID = f.TypeID "
	MachObjIDsFromParentIDandViewIDQuery = szSql
End Function

Function MachObjIDsFromParentIDandViewIDRecordset(nParentID, nViewID)
	Dim szSql, recordset
	szSql = MachObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)
	Set recordset = GetRecordset(szSql, "MachObjIDsFromParentIDandViewID" & nParentID, TABID_OBJECT)
	Set MachObjIDsFromParentIDandViewIDRecordset = recordset
End Function

Function GroupObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)
	Dim szSql
	szSql = "select v.ObjID from ViewHierarchy v, Object o where v.ParentObjID =" & nParentID & " and v.ViewID =" & nViewID & " and v.Status = 0 AND v.ObjID = o.ObjID and o.TypeID = 1"
	GroupObjIDsFromParentIDandViewIDQuery = szSql
End Function

Function GroupObjIDsFromParentIDandViewIDRecordset(nParentID, nViewID)
	Dim szSql, recordset
	szSql = GroupObjIDsFromParentIDandViewIDQuery(nParentID, nViewID)
	Set recordset = GetRecordset(szSql, "GroupObjIDsFromParentIDandViewID" & nParentID, TABID_OBJECT)
	Set GroupObjIDsFromParentIDandViewIDRecordset = recordset
End Function

Function ParentObjIDFromObjIDandViewIDQuery(nObjID, nViewID)
	Dim szSql
	szSql = "select v.ParentObjID from ViewHierarchy v where v.ViewID = " & nViewID & " and v.ObjID = " & nObjID
	ParentObjIDFromObjIDandViewIDQuery = szSql
End Function

Function BaseIDFromViewIDQuery(nViewID)
	Dim szSql
	szSql = "select v.MapID from Views v where v.ViewID = " & nViewID
	BaseIDFromViewIDQuery = szSql
End Function

Function CustomPropertyExistsQuery(ByVal szCustomProperty)
	Dim szSql
	szSql =  "select Count=COUNT(*) from ObjectProp o where o.Status&0x2>0 and o.Name='" & szCustomProperty & "'" 
	CustomPropertyExistsQuery = szSql
End Function

Function CustomPropertyExists(ByVal szCustomProperty)
	Dim szSql, recordset
	CustomPropertyExists = False
	szSql = CustomPropertyExistsQuery(szCustomProperty)
	Set recordset = ProcessQuery(szSql)
	if recordset("Count") > 0 Then
		CustomPropertyExists = True
	End if
End Function

Function SaveToFile(ByVal sz)
	ForReading = 1
	ForWriting = 2
	ForAppending = 8  

	TristateUseDefault = -2 
	TristateTrue = -1 
	TristateFalse = 0 
Response.write  Chr(10)& sz
'	szFile = "c:\foo.txt"
'	Set fso = Server.CreateObject("Scripting.FileSystemObject")
'	fso.CreateTextFile szFile
'	Set f = fso.GetFile(szFile)
'	Set ts = f.OpenAsTextStream(ForWriting, TristateUseDefault)
'	ts.Write sz
'	ts.Close
End Function

Function GetHostAppObject()
	if TypeName(HostAppManagerObject) <> "Nothing" Then
		Set GetHostAppObject = HostAppManagerObject
		Exit Function
	End if
	Set HostAppManagerObject = createHostAppObject
	Set GetHostAppObject = HostAppManagerObject
End Function

function createHostAppObject()
	Dim AppObject
	On Error Resume Next
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	On Error Goto 0
	if not IsObject(AppObject) Then
	   CheckMFCVersion()
	   ' Don't know what happened.  Just recreate error conditions and
	   ' wait for the tech support call
	   Set AppObject = CreateObject("NETIQOLE.APPMANAGER")
	End if
	AppObject.Component = LICENSE_COMPONENT_NORMAL_WEB_CONSOLE
	success = AppObject.StreamLogin (g_szCredentials)
	if AppObject.Error Then
		g_nReturnCode = 0
		g_szDetailedMessage = appObject.ErrorDescription
		PrintResponse
		Response.end
	end if
	Set createHostAppObject = AppObject
End Function

Function ProcessQuery(ByVal szSql)
	Dim appObject, oRecordset
	Set appObject = GetHostAppObject
	Set oRecordset = appObject.ProcessQuery(szSql)
	Set ProcessQuery = oRecordset
End Function

' Retrieves the top level group of a view
Function RootIDFromViewNameQuery(ByVal szViewName)
	Dim szQuery
	szQuery = "declare @viewname varchar(20) select @viewname='" & szViewName & "' select v.ViewID, vh.ObjID from Views v, ViewHierarchy vh  where ParentObjID IS NULL    and v.Name = @viewname    and v.ViewID = vh.ViewID"
	RootIDFromViewNameQuery = szQuery
End Function

' Retrieves the ObjID of a child group
Function ChildGroupObjIDQuery(ByVal nViewID, ByVal nParentObjID, ByVal szObjName)
    Dim szQuery
    szQuery = "DECLARE @viewid INT, @parentObjID INT, @objname varchar(128) select @viewid=" & nViewID & " select @parentObjID=" & nParentObjID & " select @objname='" & szObjName & "' select o.ObjID, o.Name from ViewHierarchy v, Object o   where o.TypeID = 1    and v.ObjID = o.ObjID    and v.ViewID = @viewid    and v.ParentObjID = @parentObjID    and o.Name = @objname"
    ChildGroupObjIDQuery = szQuery
End Function

' Returns objid representing a group
' Sample usage: GroupPathToObjID("Master", "/foo/bar") (foo and bar are groups)
Function GroupPathToObjID(ByVal szView, ByVal szPath)
	Dim oRecordset, appObject
    Dim regEx, Match, Matches, viewMatch
    Dim nViewID, szQuery, nObjID
	Set AppObject = GetHostAppObject
	szQuery = RootIDFromViewNameQuery(szView)
	Set oRecordset = appObject.ProcessQuery(szQuery)
	nViewID = oRecordset("ViewID")
	nObjID = oRecordset("ObjID")
    Set regEx = New RegExp
    regEx.Pattern = "[^/]+"
    regEx.IgnoreCase = True   ' Set case insensitivity.
    regEx.Global = True   ' Set global applicability.
    set Matches = regEx.Execute(szPath)    
    For Each Match in Matches   ' Iterate Matches collection.
        szQuery = ChildGroupObjIDQuery(nViewID, nObjID, Match)
		Set oRecordset = appObject.ProcessQuery(szQuery)
		if oRecordset.EOF Then
' The path doesn't exist
			Exit Function
		End if
		nObjID = oRecordset("ObjID")
    Next
    GroupPathToObjID = nObjID
End Function

'Returns all the machines in a group
Function WebFetchMachinesInGroupQuery(ByVal nObjID)
	Dim szQuery
	szQuery = "SET NOCOUNT ON DECLARE @objid int select @objid = " & nObjID & " DECLARE @parentcnt int CREATE TABLE #tmp_Servers(ObjID int) CREATE TABLE #tmp_Groups(ObjID int) CREATE TABLE #tmp_NewGroups(ObjID int) INSERT INTO #tmp_Groups(ObjID) VALUES (@objid) SELECT @parentcnt = COUNT(*) FROM #tmp_Groups WHILE (@parentcnt > 0) BEGIN  INSERT #tmp_Servers(ObjID)    SELECT o.ObjID       FROM dbo.Object o (NOLOCK), dbo.ViewHierarchy v (NOLOCK), #tmp_Groups g      WHERE v.ParentObjID = g.ObjID       AND o.ObjID = v.ObjID      AND o.TypeID <> 1      AND v.Status & 0x8000000 <> 0x8000000  INSERT #tmp_NewGroups(ObjID)    SELECT o.ObjID      FROM dbo.Object o (NOLOCK), dbo.ViewHierarchy v (NOLOCK), #tmp_Groups g      WHERE v.ParentObjID = g.ObjID       AND o.ObjID = v.ObjID      AND o.TypeID = 1  TRUNCATE TABLE #tmp_Groups  INSERT INTO #tmp_Groups(ObjID)    SELECT ObjID      FROM #tmp_NewGroups  TRUNCATE TABLE #tmp_NewGroups  SELECT @parentcnt = COUNT(*) FROM #tmp_Groups END SELECT o.ObjID, o.Name from dbo.Object o, #tmp_Servers s  where o.ObjID = s.ObjID DROP TABLE #tmp_Servers DROP TABLE #tmp_Groups DROP TABLE #tmp_NewGroups"
	WebFetchMachinesInGroupQuery = szQuery
End Function

' Run arbitrary SQL Query code

Function RecordsetToXml(ByVal objRS)
	 Set objStm = CreateObject("ADODB.Stream")
	 objRS.Save objStm, adPersistXML
	 strXML = objStm.ReadText
	 objStm.Close
	 Set objStm = Nothing
	 RecordsetToXml = strXML
End Function

Function RunQuery(szQuery)
	set recordset = ProcessQuery (szQuery)

	szXml = RecordsetToXml(recordset)
	'Response.write szXml
	recordset.Close
	g_szDetailedMessage = szXml
	RunQuery = szXml
End Function



Function PrintResponse
%>
<Status>
	<ReturnCode><%=g_nReturnCode%></ReturnCode>
<% If Len(g_nReturnVal) > 0 Then %>
	<ReturnVal><%=g_nReturnVal%></ReturnVal>
<% End if%>
<% If Len(g_szDetailedMessage) > 0 Then %>
	<DetailedMessage><%=g_szDetailedMessage%></DetailedMessage>
<% End if %>
</Status>
<%
End Function

StartSession
ProcessRequests
PrintResponse
%>
