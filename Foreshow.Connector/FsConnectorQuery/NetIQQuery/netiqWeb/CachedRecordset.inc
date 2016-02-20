<%
' returns client side recordsets that are persisted in session variables
' maintains recordsets in xml format inside a custom recordset

Const TABID_NONE			= 0		'always cache based on query
' need to handle this case for caching

Const TABID_JOB				= 1
Const TABID_EVENT			= 2
Const TABID_OBJECT			= 3
Const TABID_DATAHEADER		= 4
Const TABID_DATA			= 5		'// invalid for tabcc
Const TABID_VIEWS			= 6
Const TABID_KP				= 7		'// map to VirtualKS table in 4.0
Const TABID_KPW				= 11
Const TABID_JOBOBJECT		= 12		'// invalid for tabcc
Const TABID_MACHINEINFO		= 13
Const TABID_TIMEZONE		= 14
Const TABID_MCVERSLANG		= 15

Const CACHING_MODE_ADO_DIRECT		= 0
Const CACHING_MODE_ADO_CACHED		= 1
Const CACHING_MODE_NETIQOLE_DIRECT	= 2
Const CACHING_MODE_NETIQOLE_CACHED	= 3

Dim cachedRecordsets
Dim g_cachingMode

'' !!!!!!!!!!!!! DO NOT CHANGE g_cachingMode without
'' !!!!!!!!!!!!! first changing Function GetUncachedRecordsetForEncryptionKey() below.
'' !!!!!!!!!!!!! See the associated comment in that function.
'g_cachingMode = CACHING_MODE_ADO_CACHED
g_cachingMode = CACHING_MODE_NETIQOLE_DIRECT
'g_cachingMode = CACHING_MODE_NETIQOLE_CACHED
'' !!!!!!!!!!!!!

Set cachedRecordsets = Nothing

Dim g_modtimeDictionary

Function GetModTime(nTabID)
	Dim connection, command, parameter, ins_up, del
	Dim nReturnValue
	if nTabID = 0 Then
		GetModTime = 0
		Exit Function
	End If
	if not IsObject(g_modtimeDictionary) Then
		Set g_modtimeDictionary = CreateObject("Scripting.Dictionary")
	Else
		if g_modtimeDictionary.Exists(nTabID) Then
			nReturnValue = g_modtimeDictionary(nTabID)
			GetModTime = nReturnValue
			Exit Function
		End if
	End if
' modtime not in cache, need to retrieve and make a new entry
'Response.write "getting modtime with tabid: "& nTabID

	select case g_cachingMode
		case CACHING_MODE ADO_CACHED
			Set connection = GetConnection()
			Set command = CreateObject("ADODB.Command")
			command.CommandType = adCmdStoredProc
			command.CommandText = "dbo.GetModTime"
			Set command.ActiveConnection = connection
			Set parameter = command.CreateParameter("@tabid", adInteger, adParamInput, 4, nTabID)
			command.Parameters.Append parameter
			Set parameter = command.CreateParameter("@ins_up", adInteger, adParamOutput)
			command.Parameters.Append parameter
			Set parameter = command.CreateParameter("@del", adInteger, adParamOutput)
			command.Parameters.Append parameter
			command.Execute
			ins_up = command.Parameters("@ins_up")
			del = command.Parameters("@del")
		case CACHING_MODE_NETIQOLE_CACHED
			Dim szSql, appObject, recordset
			szSql = GetModTimeQuery(nTabID)
'Response.write "szSql: "&szSql & "<BR>"
			Set recordset = GetUncachedRecordset(szSql)
'Response.write recordset(0)
			ins_up = recordset("ins_upt")
			del = recordset("del")
	End select			
	if ins_up > del Then
		nReturnValue = ins_up
	else
		nReturnValue = del
	End if
	g_modtimeDictionary.Add nTabID, nReturnValue
	GetModTime = nReturnValue
End Function
        
Function retrieveRecordsets()
	Dim xmlCachedRecordset
	Dim recordset
'Response.write "retrieveRecordsets<BR>"
	if typeName(cachedRecordsets) <> "Nothing" Then
		cachedRecordsets.filter = ""
		Set retrieveRecordsets = cachedRecordsets
'		Response.write "retrieveRecordsets: returning local recordset with count: "&cachedRecordsets.recordcount
		Exit Function
	End if
'Response.write "<BR>retrieveRecordsets: creating recordset from session variable"
	xmlCachedRecordset = Session("cachedRecordsets")
'Response.write "xmlCachedRecordset: "&xmlCachedRecordset
'Response.write "xmlCachedRecordset.length: "&Len(xmlCachedRecordset)
'	xmlCachedRecordset = ""
	If Len(xmlCachedRecordset) = 0 Then
' need to create the recordset
'Response.write "<BR>Creating new recordset object from Nothing"
		Set cachedRecordsets = CreateObject("ADODB.Recordset")
		cachedRecordsets.CursorLocation = adUseClient
'		cachedRecordsets.Fields.Append("RecordsetName"), adVarChar, 30
		cachedRecordsets.Fields.Append("RecordsetName"), adVarChar, 100
		cachedRecordsets.Fields.Append("modtime"), adInteger
		cachedRecordsets.Fields.Append("tabid"), adInteger
		cachedRecordsets.Open
	else
		Set cachedRecordsets = XmlToRecordset(xmlCachedRecordset)
	End if
'Response.write "<BR>retrieveRecordsets: recordcount: "&cachedRecordsets.recordcount
'Response.write cachedRecordsets(0)

	Set retrieveRecordsets = cachedRecordsets
End Function

Function retrieveRecordset(recordsetName)
	Dim recordsets, recordset, szXml
	Set recordsets = retrieveRecordsets()
	recordsets.Filter = "RecordsetName=" & recordsetName
	if recordsets.EOF Then
'cachedRecordsets.filter = ""
		Set retrieveRecordset = Nothing
		Exit Function
	End if
' The recordset is in the cache.
	szXml = Session(recordsetName)
	Set recordset = XmlToRecordset(szXml)
	Set retrieveRecordset = recordset
End Function

Function saveRecordset(ByRef recordset, recordsetName, tabid, modtime)
'Response.write "<BR>SaveRecordset<BR>"
	Dim recordsets, szXml
	if Len(recordsetname) = 0 Then
		Exit Function
	End if
	Set recordsets = retrieveRecordsets()
'Response.write "<BR>SaveRecordset.RecordCount: "&recordsets.recordcount & "blah<BR>"
'Response.write "<BR>SaveRecordset.cachedRecordsetsRecordCount: "&cachedRecordsets.recordcount & "blah<BR>"

	if not recordsets.EOF Then
		recordsets.Filter = "RecordsetName='" & recordsetname & "'"
	End if
'Response.write "recordsetName: "&recordsetname
	if recordsets.EOF Then
' doesn't exist, create a new entry
'Response.write "creating new cache entry:" & recordsetName
		recordsets.AddNew
		recordsets.Fields("RecordsetName").value = recordsetName
		recordsets.Fields("tabid").value = tabid
		recordsets.Fields("modtime").value = modtime
	End if
	recordsets.Fields("modtime").value = modtime
	szXml = RecordsetToXml(recordset)
'Response.write szXml
'Response.write "recordsetName: "&recordsetName
	Session(recordsetName) = szXml
	SaveRecordsets
End Function

Function GetCachedRecordset(ByVal szSql, ByVal recordsetName, ByVal tabid)
	Dim nModTime, nOldModtime, bNeedRecordset, recordset, recordsets
	bNeedRecordset = false
	nModTime = GetModTime(tabid)
' cross QDB support
	recordsetName = recordsetName & Session("CurrentQDB_MachineName") & Session("CurrentQDB_RuntimeDatabase")
	Set recordsets = retrieveRecordsets()
'	Response.write "<BR>GetCachedRecordset: recordcount: "&recordsets.RecordCount
	If not recordsets.EOF Then
		recordsets.Filter = "RecordsetName='" & recordsetname & "'"
	End if
'Response.write "<BR>foobar: "&cachedRecordsets.Recordcount
'Response.write "<BR>recordsetname: "&recordsetName & "<BR>"

	if recordsets.EOF Then
'Response.write "<BR>recordsetname: "&recordsetName & "<BR>"
'Response.write "not found.. creating new recordset"
		bNeedRecordset = true
	else
'Response.write "found cached recordset"
		nOldModtime = recordsets("modtime")
		if nModTime > nOldModtime Then
			bNeedRecordset = True
		else
			szXml = Session(recordsetName)
			Set recordset = XmlToRecordset(szXml)
		End if
	End if
	if bNeedRecordset Then
'		select case g_
'		Set recordset = GetDisconnectedRecordset(szSql)
		Set recordset = GetUncachedRecordset(szSql)
		if tabid <> 0 Then
			saveRecordset recordset, recordsetName, tabid, nModtime
		End if
	End if
	Set GetCachedRecordset = recordset
	cachedRecordsets.filter = ""
'Response.write "<BR>barfoo: "&cachedRecordsets.Recordcount

End Function

Function SaveRecordsets()
	Dim szXml
'	Response.write "SaveRecordsets"
	if typeName(cachedRecordsets) = "Nothing" Then
'Response.write "<BR>ERROR doesn't exist yet"
		Exit Function
	End if
	Set recordsets = retrieveRecordsets()
'	szXml = RecordsetToXml(cachedRecordsets)
	szXml = RecordsetToXml(recordsets)
	Session("cachedRecordsets") = szXml
End Function

Function GetRecordset(szSql, recordsetName, tabid)
	Dim appObject, nCachingMode
	nCachingMode = g_cachingMode
	if tabid = TABID_NONE Then
		if nCachingMode = CACHING_MODE_ADO_CACHED Then
			nCachingMode = CACHING_MODE_ADO_DIRECT
		End if
		if nCachineMode = CACHING_MODE_NETIQOLE_CACHED Then
			nCachingMode = CACHING_MODE_NETIQOLE_DIRECT
		End if
	End if
	Select case nCachingMode
		case CACHING_MODE_ADO_DIRECT
			Set GetRecordset = GetDisconnectedRecordset(szSql)
		case CACHING_MODE_ADO_CACHED
			Set GetRecordset = GetCachedRecordset(szSql, recordsetName, tabid)
		case CACHING_MODE_NETIQOLE_DIRECT
'Response.write "foo"
			Set appObject = GetHostAppObject()
			Set GetRecordset = appObject.Process(Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase"), szSql)
		case CACHING_MODE_NETIQOLE_CACHED
			Set GetRecordset = GetCachedRecordset(szSql, recordsetName, tabid)
	End Select
End Function 

Function GetUncachedRecordsetForEncryptionKey()
Dim keyLength
'''''''''''''''''''''''''''''''''''''''''''''''''''
'' As of May 2011, g_cachingMode is **ALWAYS** CACHING_MODE_NETIQOLE_DIRECT.
'' That is the only case I've handled here.  If g_cachingMode ever changes,
'' new code must be added.
'''''''''''''''''''''''''''''''''''''''''''''''''''
	Select case g_cachingMode
		case CACHING_MODE_NETIQOLE_DIRECT
			Set appObject = GetHostAppObject()

			returnedByteArrayString = appObject.WebFetchWebServerEncryptionKey(Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase"))
			GetUncachedRecordsetForEncryptionKey = returnedByteArrayString

	End Select
End Function

Function GetUncachedRecordset(szSql)
	Select case g_cachingMode
		case CACHING_MODE_ADO_DIRECT
			Set GetUncachedRecordset = GetDisconnectedRecordset(szSql)
		case CACHING_MODE_ADO_CACHED
'			Set GetUncachedRecordset = GetCachedRecordset(szSql, recordsetName, tabid)
		case CACHING_MODE_NETIQOLE_DIRECT
			Set appObject = GetHostAppObject()
'Response.write Session("CurrentQDB_MachineName")
'Response.write Session("CurrentQDB_RuntimeDatabase")
			Set GetUncachedRecordset = appObject.Process(Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase"), szSql)
		case CACHING_MODE_NETIQOLE_CACHED
			Set appObject = GetHostAppObject()
			Set GetUncachedRecordset = appObject.Process(Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase"), szSql)
	End Select
End Function

Function GetUncachedRecordsetWithRetry(ByVal szSql)
	Dim nRetryCount, recordset
	nRetryCount = 0
	while (nRetryCount < 5)
		Set recordset = GetUncachedRecordset(szSql)
		if (recordset.State <> adStateClosed) Then
			Set GetUncachedRecordsetWithRetry = recordset
			Exit Function
		End if
		nRetryCount = nRetryCount + 1
	Wend
	Set GetUncachedRecordsetWithRetry = recordset
End Function

Function GetHostRecordset(ByVal szSql)
'	Response.write "<BR>GetHostQuery: "&szSql
	Set GetHostRecordset = GetHostDisconnectedRecordset(szSql)
End Function

Function GetSortString(ByVal sortby)
	Dim szSortBy, nSpacePos, szDir, szLastSortDirSessionVariable
	if Len(sortBy) = 0 Then
		Exit Function
	End if
	szLastSortDirSessionVariable = "lastSortDir" & sortby
	if Len(Session(szLastSortDirSessionVariable)) = 0 Then
		if sortby = "EventID" or sortby = "JobID" Then
			Session(szLastSortDirSessionVariable) = "DESC"
		End if
	End if
	szSortBy = sortby & " " & session(szLastSortDirSessionVariable)
	if Session("resort") Then
		Session("resort") = false
		if Session("oldsortby") = sortby and Session(szLastSortDirSessionVariable) = "ASC" Then
			szSortBy = sortby & " DESC"
		else
			szSortBy = sortby & " ASC"
		End if
	End if
	nSpacePos = InstrRev(szSortBy, " ")
	szDir = right(szSortBy, Len(szSortBy) - nSpacePos)
	Session(szLastSortDirSessionVariable) = szDir
	Session("oldSortBy") = sortby
	GetSortString = szSortBy
End function

' not used
Function GetSortStringByList(sortby, szSortDirName)
	Dim szSortBy, nSpacePos, szDir
	szSortBy = sortby & " " & session(szSortDirName)
	if Session("resort") Then
		Session("resort") = false
		if Session("oldsortby") = sortby and Session(szSortDirName) = "ASC" Then
			szSortBy = sortby & " DESC"
		else
			szSortBy = sortby & " ASC"
		End if
'		if Session("oldsortby") = sortby and Session(szSortDirName) = "DESC" Then
'			szSortBy = sortby & " ASC"
'		else
'			szSortBy = sortby & " DESC"
'		End if
	End if
	nSpacePos = Instr(szSortBy, " ")
	szDir = right(szSortBy, Len(szSortBy) - nSpacePos)
	Session("lastSortDir") = szDir
	Session("oldSortBy") = sortby
	GetSortString = szSortBy
End Function

Function GetEventFilterString(filter_open, filter_acknowledged, filter_closed, machineObjID)
	Dim szAndClause
	szAndClause = ""
'	if Len(parentEventID) > 0 and parentEventID > 0 Then
'		szAndClause = szAndClause & " AND ParentEventID=" & parentEventID
'	else
'		szAndClause = szAndClause & " AND ParentEventID=NULL"
'	End if 
	if machineObjID = -1 OR machineObjID = "" Then
	else
		szAndClause = szAndCluse & " AND MachineObjID="&machineObjID
	End if
' EVENT_COMMENT_EXIST = 0x80000000 = 1073741824 = -2147483648
	if filter_open Then
		szFilter = szFilter & " OR (Status=0" & szAndClause & ")"
		szFilter = szFilter & " OR (Status=1073741824" & szAndClause & ")"
	End if
	if filter_acknowledged Then
		szFilter = szFilter & " OR (Status=1" & szAndClause & ")"
		szFilter = szFilter & " OR (Status=1073741825" & szAndClause & ")"
	End if
	if filter_closed Then
		szFilter = szFilter & " OR (Status=2" & szAndClause & ")"
		szFilter = szFilter & " OR (Status=1073741826" & szAndClause & ")"
	End if
	If Len(szFilter) > 0 Then
		nSpacePos = InStr(2, szFilter, " ")
		szFilter = Right(szFilter, Len(szFilter) - nSpacePos)
	End if
	GetEventFilterString = szFilter
End Function

Function EventRecordset(viewID, sortby, filter_open, filter_acknowledged, filter_closed, parentEventID, machineObjID)
	Dim szSql, recordset, szFilter, szSortby
	szSql = CachedEventQuery(viewID)
'	Set recordset = GetCachedRecordset(szSql, "CachedEventRecordset" & viewID, TABID_EVENT)
	Set recordset = GetRecordset(szSql, "CachedEventRecordset" & viewID, TABID_EVENT)
	szFilter = ""
	if Len(parentEventID) > 0 and parentEventID > 0 Then
		szAndClause = szAndClause & " AND ParentEventID=" & parentEventID
	else
		szAndClause = szAndClause & " AND ParentEventID=NULL"
	End if 
	if machineObjID = -1 OR machineObjID = "" Then
	else
		szAndClause = szAndCluse & " AND MachineObjID="&machineObjID
	End if

' EVENT_COMMENT_EXIST = 0x80000000 = 1073741824 = -2147483648
	if filter_open Then
		szFilter = szFilter & " OR (RealStatus=0" & szAndClause & ")"
		szFilter = szFilter & " OR (RealStatus=1073741824" & szAndClause & ")"
	End if
	if filter_acknowledged Then
		szFilter = szFilter & " OR (RealStatus=1" & szAndClause & ")"
		szFilter = szFilter & " OR (RealStatus=1073741825" & szAndClause & ")"
	End if
	if filter_closed Then
		szFilter = szFilter & " OR (RealStatus=2" & szAndClause & ")"
		szFilter = szFilter & " OR (RealStatus=1073741826" & szAndClause & ")"
	End if
	If Len(szFilter) > 0 Then
		nSpacePos = InStr(2, szFilter, " ")
		szFilter = Right(szFilter, Len(szFilter) - nSpacePos)
	End if

	szSortBy = GetSortString(sortBy)
	recordset.filter = szFilter
	recordset.sort = szSortBy
	Set EventRecordset = recordset
End function

' srvObjID is either the machine or SQL Server, Exchange Server, etc
' objID = "" Then return everything
Function ObjectDetailRecordset(viewid, srvObjID, objID, sortby)
	Dim szSql, recordset, szSortBy
'Response.write "ick"
	szSql = CachedServerDetailQuery(viewid, srvObjID)
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & srvObjID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & srvObjID, TABID_OBJECT)
	szSortBy = GetSortString(sortby)
	recordset.sort = szSortBy
'	Response.write szSql
	Set ObjectDetailRecordset = recordset
End Function

Function ChildrenObjectDetailRecordset(viewid, rootSrvObjID, parentObjID, bEq)
	Dim szSql, recordset, szFilter
	szSql = CachedServerDetailQuery(viewid, rootSrvObjID)
'Response.write szSql
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & srvObjID, TABID_OBJECT)
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)


'	szFilter = "RootSrvObjID=" & rootSrvObjID & " AND ParentObjID=" & parentObjID
	if (bEq) Then
		eqCharacter = "="
	else
		eqCharacter = "<>"
	End if
' do this only if we want to divide between NT Server and all other servers
'	szFilter = "RootSrvObjID" & eqCharacter & rootSrvObjID & "  AND ParentObjID=" & parentObjID
	szFilter = "ParentObjID=" & parentObjID
'Response.write "<BR>" & szFilter
	recordset.Filter = szFilter
	Set ChildrenObjectDetailRecordset = recordset
End Function

Function ChildrenServerDetailRecordset(ByVal nViewID, ByVal nParentObjID)
	Dim szSql, recordset
	szSql = ChildrenServerDetailQuery(nViewID, nParentObjID)
	Set recordset = GetRecordset(szSql, "ChildrenServerDetailRecordsetv" & nViewID & "p" & nParentObjID, TABID_OBJECT)
	Set ChildrenServerDetailRecordset = recordset
End Function

Function ObjectDetailRecordsetByObjID(viewid, rootSrvObjID, objid)
	Dim szSql, recordset, szFilter
	szSql = CachedServerDetailQuery(viewid, rootSrvObjID)
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)
'Response.write szSql
	szFilter = "ObjID="&objid
	recordset.Filter = szFilter
	Set ObjectDetailRecordsetByObjID = recordset
End Function

Function ObjectDetailRecordsetByParentObjID(viewid, rootSrvObjID, parentObjID)
	Dim szSql, recordset, szFilter
	szSql = CachedServerDetailQuery(viewid, rootSrvObjID)
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & rootSrvObjID, TABID_OBJECT)
	szFilter = "ParentObjID="&parentObjID
	recordset.Filter = szFilter
	Set ObjectDetailRecordsetByParentObjID = recordset
End Function

' not used, ok to delete
Function ChildrenServerObjectDetailRecordset(viewid, rootSrvObjID, parentObjID)
	Dim szSql, recordset, szFilter
	szSql = CachedServerDetailQuery(viewid, rootSrvObjID)
'	Set recordset = GetCachedRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & srvObjID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectDetailRecordsetv" & viewID & "s" & srvObjID, TABID_OBJECT)
	szFilter = "RootSrvObjID<>" & "34" & "  AND ParentObjID=" & parentObjID
	recordset.Filter = szFilter
	Set ChildrenServerObjectDetailRecordset = recordset
End Function

Function ObjectTypeRecordset(nTypeID)
	Dim szSql, recordset
'Response.write "ick" & nTypeID
	szSql = CachedObjectTypeQuery(nTypeID)
'	Set recordset = GetCachedRecordset(szSql, "ObjectTypeRecordset" &nTypeID, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectTypeRecordset" &nTypeID, TABID_OBJECT)
	Set ObjectTypeRecordset = recordset
End Function

Function ObjectRecordset(viewid, rootid, sortby)
	Dim szSql, recordset, szSortby
	szSql = CachedObjectQuery(viewid, rootid)
'	Response.write "<BR>OBjectrecordsetRootid: "&rootid
'Response.write "<BR>" &szSql
'	Set recordset = GetCachedRecordset(szSql, "ObjectRecordsetv" & viewid & "r" & rootid, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjectRecordsetv" & viewid & "r" & rootid, TABID_OBJECT)
	szSortBy = GetSortString(sortby)
	recordset.sort = szSortby
	Set ObjectRecordset = recordset
End Function

Function ParentEventRecordset(viewid, sortby, filter_open, filter_acknowledged, filter_closed, machineObjID)
	Dim szSql, recordset, szFilter
	szSql = CachedParentEventQuery(viewid)
'	Set recordset = GetCachedRecordset(szSql, "ParentEventRecordset" & viewid, TABID_EVENT)
	Set recordset = GetRecordset(szSql, "ParentEventRecordset" & viewid, TABID_EVENT)
	szFilter = GetEventFilterString(filter_open, filter_acknowledged, filter_closed, machineObjID)
	szSortby = GetSortString(sortBy)
	recordset.Filter = szFilter
'	Response.write "sortby: "&szSortby
	recordset.sort = szSortBy
	Set ParentEventRecordset = recordset
End Function

Function ChildrenEventRecordset(viewid, sortby, filter_open, filter_acknowledged, filter_closed, machineObjID, parentEventID)
	Dim szSql, recordset, szFilter
	szSql = CachedChildrenEventQuery(viewid, parentEventID)
'	Set recordset = GetCachedRecordset(szSql, "ChildrenEventRecordsetv" & viewid & "p" & parentEventID, TABID_EVENT)
	Set recordset = GetRecordset(szSql, "ChildrenEventRecordsetv" & viewid & "p" & parentEventID, TABID_EVENT)
	szFilter = GetEventFilterString(filter_open, filter_acknowledged, filter_closed, machineObjID)
	szSortby = GetSortString(sortBy)
	recordset.Filter = szFilter
	recordset.sort = szSortBy
	Set ChildrenEventRecordset = recordset
End Function

Function EventDetailRecordset(nEventID)
	Dim szSql, recordset
	szSql = CachedEventDetailQuery(nEventID)
'	Set recordset = GetCachedRecordset(szSql, "EventDetailRecordset" & nEventID, TABID_EVENT)
	Set recordset = GetRecordset(szSql, "EventDetailRecordset" & nEventID, TABID_EVENT)
	Set EventDetailRecordset = recordset
End Function

Function ParentJobRecordset(nViewID, sortby)
	Dim szSql, recordset, szSortby
	szSql = CachedParentJobQuery(nViewID)
'Response.write szSql
'	Set recordset = GetCachedRecordset(szSql, "ParentJobRecordset" & nViewID, TABID_JOB)
	Set recordset = GetRecordset(szSql, "ParentJobRecordset" & nViewID, TABID_JOB)
	szSortby = GetSortString(sortBy)
	recordset.sort = szSortby
	Set ParentJobRecordset = recordset
End Function

Function ChildrenJobRecordset(nViewID, sortby, nParentJobID)
	Dim szSql, recordset, szSortby
	szSql = CachedChildrenJobQuery(nViewID, nParentJobID)
'	Set recordset = GetCachedRecordset(szSql, "ChildrenJobRecordsetv" & nViewID & "p" & nParentJobID, TABID_JOB) 
	Set recordset = GetRecordset(szSql, "ChildrenJobRecordsetv" & nViewID & "p" & nParentJobID, TABID_JOB) 
	szSortby = GetSortString(sortby)
	recordset.sort = szSortby
	Set ChildrenJobRecordset = recordset
End Function

Function ParentObjIDRecordset(nViewID, nObjID)
	Dim szSql, recordset
	szSql = CachedParentObjIDQuery(nViewID, nObjID)
'	Set recordset = GetCachedRecordset(szSql, "ParentObjIDRecordset" & nViewID, TABID_VIEWS)
	Set recordset = GetRecordset(szSql, "ParentObjIDRecordset" & nViewID, TABID_VIEWS)
	Set ParentObjIDRecordset = recordset
End Function

Function ParentObjIDAndNameRecordset(nViewID, nObjID)
	Dim szSql, recordset
	szSql = CachedParentObjIDAndNameQuery(nViewID, nObjID)
'	Set recordset = GetCachedRecordset(szSql, "ParentObjIDAndNameRecordset" & nViewID, TABID_VIEWS)
	Set recordset = GetRecordset(szSql, "ParentObjIDAndNameRecordset" & nViewID, TABID_VIEWS)
	Set ParentObjIDAndNameRecordset = recordset
End Function

Function EventIDFromJobIDRecordset(nJobID)
	Dim szSql, recordset
	szSql = CachedEventIDFromJobIDQuery(nJobID)
'	Set recordset = GetCachedRecordset(szSql, "EventIDFromJobIDRecordset" & nJobID, TABID_EVENT)
	Set recordset = GetRecordset(szSql, "EventIDFromJobIDRecordset" & nJobID, TABID_EVENT)
	Set EventIDFromJobIDRecordset = recordset
End Function

Function ObjIDFromNameRecordset(szName)
	Dim szSql, recordset
	szSql = ObjIDFromNameQuery(szName)
'	Set recordset = GetCachedRecordset(szSql, "ObjIDFromName" & szName, TABID_OBJECT)
	Set recordset = GetRecordset(szSql, "ObjIDFromName" & szName, TABID_OBJECT)
	Set ObjIDFromNameRecordset = recordset
End Function

Function ParentJobIDFromChildJobIDRecordset(nChildJobID)
	Dim szSql, recordset
	szSql = ParentJobIDFromChildJobIDQuery(nChildJobID)
'	Set recordset = GetCachedRecordset(szSql, "ParentJobIDFromChildJobID" & nChildJobID, TABID_JOB)
	Set recordset = GetRecordset(szSql, "ParentJobIDFromChildJobID" & nChildJobID, TABID_JOB)
	Set ParentJobIDFromChildJobIDRecordset = recordset
End Function

Function GetHostPrefBySectionRecordset(szUser, szSectionName)
	Dim szSql, recordset
	szSql = GetHostPrefBySectionQuery(szUser, szSectionName)
'Response.write szSql
	Set recordset = GetHostRecordset(szSql)
'Response.write recordset.recordCount
	Set GetHostPrefBySectionRecordset = recordset
End Function

Function GetRegisteredQDBRecordset()
	Dim recordset
	Set recordset = GetHostPrefBySectionRecordset(Session("QDB_RuntimeUserName"), "NetIQDECRegisterQDB")
'Response.write recordset.RecordCount
	Set GetRegisteredQDBRecordset = recordset
End Function

'Function ViewsRecordset()
'	Dim szSql, recordset
'	szSql = ViewsQuery()
'Response.write "szSql: "&szSql
'Response.End
'	Set recordset = GetRecordset(szSql, "ViewsRecordset", TABID_VIEWS)
'	Set ViewsRecordset = recordset
'End Function

Function ViewIDFromViewNameRecordset(szName)
	Dim szSql, recordset
	szSql = ViewIDFromViewNameQuery(szName)
'Response.write "<BR>"
'Response.write szSql
'Response.write "<BR>"
	Set recordset = GetRecordset(szSql, "ViewIDFromViewNameRecordset" & szName, TABID_VIEWS)
	Set ViewIDFromViewNameRecordset = recordset
End Function

Function RootIDRecordset(nViewID)
	Dim szSql, recordset
	szSql = RootIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "RootIDRecordset" & nViewID, TABID_VIEWS)
	Set RootIDRecordset = recordset
End Function

Function ExistingGroupsRecordset(nViewID, nObjID)
	Dim szSql, recordset
	szSql = ExistingGroupsQuery(nViewID, nObjID)
	Set recordset = GetRecordset(szSql, "ExistingGroupsRecordsetv" & nViewID & "o" & nObjID, TABID_OBJECT)
	Set ExistingGroupsRecordset = recordset
End Function

Function ChildrenCountRecordset(nObjID)
	Dim szSql, recordset
	szSql = ChildrenCountQuery(nObjID)
	Set recordset = GetRecordset(szSql, "ChildrenCountRecordset" & nObjID, TABID_OBJECT)
	Set ChildrenCountRecordset = recordset
End Function

' used in wizards
Function ObjectTreeRecordset(ByVal nViewID, ByVal nObjID)
	Dim szSql, recordset
	szSql = ObjectTreeQuery(nViewID, nObjID)
	Set recordset = GetRecordset(szSql, "ObjectTreeRecordset" & nObjID, TABID_OBJECT)
	Set ObjectTreeRecordset = recordset
End Function

Function GetServerCntByViewIDRecordset(nViewID)
	Dim szSql, recordset
	szSql = GetServerCntByViewIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "GetServerCntByViewIDRecordset" & nViewID, TABID_OBJECT)
	Set GetServerCntByViewIDRecordset = recordset
End Function

Function GetSevereEventCountByViewIDRecordset(nViewID)
	Dim szSql, recordset
	szSql = GetSevereEventCountByViewIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "GetSevereEventCountByViewIDRecordset" & nViewID, TABID_OBJECT)
	Set GetSevereEventCountByViewIDRecordset = recordset
End Function

Function FetchServerCntByViewIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = FetchServerCntByViewIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "FetchServerCntByViewIDRecordset" & nViewID, TABID_OBJECT)
	Set FetchServerCntByViewIDRecordset = recordset
End Function

Function ViewsRecordset()
	Dim szSql, recordset
	szSql = ViewsQuery()
	Set recordset = GetRecordset(szSql, "ViewsRecordset", TABID_VIEWS)
	Set ViewsRecordset = recordset
End Function

Function GetComputersWithSevereEventsCountRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = GetComputersWithSevereEventsCountQuery(nViewID)
	Set recordset = GetRecordset(szSql, "GetComputersWithSevereEventsCountRecordset" & nViewID, TABID_EVENT)
	Set GetComputersWithSevereEventsCountRecordset = recordset
End Function

Function FetchJobSummaryByViewIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = FetchJobSummaryByViewIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "FetchJobSummaryByViewIDQuery" & nViewID, TABID_JOB)
	Set FetchJobSummaryByViewIDRecordset = recordset
End Function

Function FetchMasterEvtSummaryByViewIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = FetchMasterEvtSummaryByViewIDQuery(nViewID)
	Set recordset = GetRecordset(szSql, "FetchMasterEvtSummaryByViewIDRecordset" & nViewID, TABID_EVENT)
	Set FetchMasterEvtSummaryByViewIDRecordset = recordset
End Function

Function SeveritySummaryByViewIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = FetchSeverityEvtSummaryByViewIDQuery(nViewID, "")
	Set recordset = GetRecordset(szSql, "SeveritySummaryByViewIDRecordset" & nViewID, TABID_EVENT)
	Set SeveritySummaryByViewIDRecordset = recordset
End Function

Function ParentEventCountRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ParentEventCountQuery(nViewID)
'Response.write szSql
	Set recordset = GetRecordset(szSql, "ParentEventCountQuery" & nViewID, TABID_EVENT)
	Set ParentEventCountRecordset = recordset
End Function

Function ChildrenEventCountRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ChildrenEventCountQuery(nViewID)
	Set recordset = GetRecordset(szSql, "ChildrenEventCountQuery" & nViewID, TABID_EVENT)
	Set ChildrenEventCountRecordset = recordset
End Function

Function FetchSevEvtSummaryByViewIDRecordset(ByVal nViewID, ByVal nObjID)
	Dim szSql, recordset
	szSql = FetchSevEvtSummaryByViewIDQuery(nViewID, nObjID)
	Set recordset = GetRecordset(szSql, "FetchSevEvtSummaryByViewIDRecordsetv" & nViewID & "o" & nObjID, TABID_EVENT)
	Set FetchSevEvtSummaryByViewIDRecordset = recordset
End Function

Function ParentObjectRecordset(ByVal nViewID, ByVal nObjID)
	Dim szSql, recordset
	szSql = ParentObjectQuery(nViewID, nObjID)
	Set recordset = GetRecordset(szSql, "ParentObjectQueryv" & nViewID & "o" & nObjID, TABID_OBJECT)
	Set ParentObjectRecordset = recordset
End Function

Function ObjectNameRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = ObjectNameQuery(nObjID)
	Set recordset = GetRecordset(szSql, "ObjectNameQuery" & nObjID, TABID_OBJECT)
	Set ObjectNameRecordset = recordset
End Function

Function CreateServerGroupRecordset(ByVal nViewID, ByVal szGrpName, ByVal nParentObjID)
	Dim szSql, recordset
	szSql = CreateServerGroupQuery(nViewID, szGrpName, nParentObjID)
	Set recordset = GetRecordset(szSql, "CreateServerGroupRecordset", TABID_NONE)
	Set CreateServerGroupRecordset = recordset
End Function

Function ComputerListRecordset(ByVal nViewID, ByVal nRootID, ByVal sortby)
	Dim szSql, recordset, szSortby
	szSortBy = GetSortString(sortby)
	szSql = ComputerListQuery(nViewID, nRootID, szSortBy)
'	Set recordset = GetRecordset(szSql, "ComputerListRecordsetv" & nViewID & "r" & nRootID, TABID_OBJECT)
	Set recordset = GetUncachedRecordsetWithRetry(szSql)
'	recordset.sort = szSortby
	Set ComputerListRecordset = recordset
End Function

Function UpdateViewHierarchyRecordset(ByVal nViewID, ByVal nObjID, ByVal nParentObjID)
	Dim szSql, recordset
	szSql = UpdateViewHierarchyQuery(nViewID, nObjID, nParentObjID)
	Set recordset = GetRecordset(szSql, "UpdateViewHiearchy", TABID_NONE)
	Set UpdateViewHierarchyRecordset = recordset
End Function

Function DeleteObjectRecordset(ByVal nViewID, ByVal nObjID)
	Dim szSql, recordset
	szSql = DeleteObjectQuery(nViewID, nObjID)
	Set recordset = GetRecordset(szSql, "DeleteObjectRecordset", TABID_NONE)
	Set DeleteObjectRecordset = recordset
End Function

Function JobExistsRecordset(ByVal nJobID)
	Dim szSql, recordset
	szSql = JobExistsQuery(nJobID)
	Set recordset = GetRecordset(szSql, "JobExists" & nJobID, TABID_JOB)
	Set JobExistsRecordset = recordset
End Function

Function EventExistsRecordset(ByVal nEventID)
	Dim szSql, recordset
	szSql = EventExistsQuery(nEventID)
	Set recordset = GetRecordset(szSql, "EventExists" & nEventID, TABID_EVENT)
	Set EventExistsRecordset = recordset
End Function

Function ParentJobCountRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ParentJobCountQuery(nViewID)
	Set recordset = GetRecordset(szSql, "ParentJobCount" & nViewID, TABID_JOB)
	Set ParentJobCountRecordset = recordset
End Function

Function ChildJobCountRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ChildJobCountQuery(nViewID)
	Set recordset = GetRecordset(szSql, "ChildJobCount" & nViewID, TABID_JOB)
	Set ChildJobCountRecordset = recordset
End Function

Function ChildEventCommentRecordset(ByVal nEventID)
	Dim szSql, recordset
	szSql = ChildEventCommentQuery(nEventID)
	Set recordset = GetRecordset(szSql, "ChildEventCommentQuery" & nEventID, TABID_NONE)
	Set ChildEventCommentRecordset = recordset
End Function

Function SrvObjIDFromMachObjIDRecordset(ByVal nViewID, ByVal nMachObjID)
	Dim szSql, recordset
	szSql = SrvObjIDFromMachObjIDQuery(nViewID, nMachObjID)
	Set recordset = GetRecordset(szSql, "SrvObjIDFromMachObjIDRecordsetv" & nViewID & "o" & nMachObjID, TABID_OBJECT)
	Set SrvObjIDFromMachObjIDRecordset = recordset
End Function

Function ParentEventIDRecordset(ByVal nEventID)
	Dim szSql, recordset
	szSql = ParentEventIDQuery(nEventID)
	Set recordset = GetRecordset(szSql, "ParentEventIDRecordset" & nEventID, TABID_EVENT)
	Set ParentEventIDRecordset = recordset
End Function

Function SetPrefRecordset(ByVal szMachine, ByVal szUser, ByVal szSectionName, ByVal szKeyName, ByVal szValue)
	Dim szSql, recordset
	szSql = SetPrefQuery(szMachine, szUser, szSectionName, szKeyName, szValue)
'Response.write "szSql: "&szSql
	Set recordset = GetRecordset(szSql, "SetPrefRecordset", TABID_NONE)
	Set SetPrefRecordset = recordset
End Function

Function GetPrefBySectionRecordset(ByVal szMachine, ByVal szUser, ByVal szSectionName)
	Dim szSql, recordset
	szSql = GetPrefBySectionQuery(szMachine, szUser, szSectionName)
	Set recordset = GetRecordset(szSql, "GetPrefBySectionRecordset", TABID_NONE)
	Set GetPRefBySectionRecordset = recordset
End Function

Function RoleIDRecordset()
	Dim szSql, recordset
	szSql = RoleIDQuery()
	Set recordset = GetRecordset(szSql, "RoleIDQuery", TABID_NONE)
	Set RoleIDRecordset = recordset
End Function

Function GlobalRightRecordset(ByVal roleID, ByVal rightID)
	Dim szSql, recordset
	szSql = GlobalRightQuery(roleID, rightID)
	Set recordset = GetRecordset(szSql, "GlobalRightQuery", TABID_NONE)
	Set GlobalRightRecordset = recordset
End Function

Function DescendantGroupsRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = DescendantGroupsQuery(nObjID)
	Set recordset = GetRecordset(szSql, "DescendantGroupsQuery" & nObjID, TABID_OBJECT)
	Set DescendantGroupsRecordset = recordset
End Function

Function ifadminRecordset()
	Dim szSql, recordset
	szSql = ifadminQuery()
	Set recordset = GetRecordset(szSql, "ifadminQuery", TABID_NONE)
	Set ifadminRecordset = recordset
End Function

Function GroupIDsInViewRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = GroupIDsInViewQuery(nViewID)
	Set recordset = GetRecordset(szSql, "GroupIDsInViewQuery" & nViewID, TABID_OBJECT)
	Set GroupIDsInViewRecordset = recordset
End Function

Function ComputerIDsInViewRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ComputerIDsInViewQuery(nViewID)
	Set recordset = GetRecordset(szSql, "ComputerIDsInViewQuery" & nViewID, TABID_OBJECT)
	Set ComputerIDsInViewRecordset = recordset
End Function

Function FetchDescendantMachGrpRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = FetchDescendantMachGrpQuery(nViewID)
	Set recordset = GetRecordset(szSql, "FetchDescendantMachGrpQuery" & nViewID, TABID_NONE)
	Set FetchDescendantMachGrpRecordset = recordset
End Function

Function SrvObjIDFromNameRecordset(ByVal szName, ByVal nViewID)
	Dim szSql, recordset
	szSql = SrvObjIDFromNameQuery(szName, nViewID)
	Set recordset = GetRecordset(szSql, "SrvObjIDFromNameRecordsetn" & szName & "v" & nViewID, TABID_OBJECT)
	Set SrvObjIDFromNameRecordset = recordset
End Function

Function WebFetchObjectDetailRecordset(ByVal nObjID, ByVal nViewID, ByVal nMode)
	Dim szSql, recordset
	szSql = WebFetchObjectDetailQuery(nObjID, nViewID, nMode)
	Set recordset = GetRecordset(szSql, "WebFetchObjectDetailQuery" & nObjID & "v" & nViewID & "m" & nMode, TABID_OBJECT)
	Set WebFetchObjectDetailRecordset = recordset
End Function

Function RootSrvObjIDRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = RootSrvObjIDQuery(nObjID)
	Set recordset = GetRecordset(szSql, "RootSrvObjIDQuery" & nObjID, TABID_OBJECT)
	Set RootSrvObjIDRecordset = recordset
End Function

Function WebFetchParentEventRecordset(ByVal nViewID, ByVal nPageSize, ByVal nPage, ByVal sortby)
	Dim szSql, recordset
	szSortby = GetSortString(sortBy)
	szSql = WebFetchParentEventQuery(nViewID, nPageSize, nPage, szSortby)
	Set recordset = GetRecordset(szSql, "WebFetchParentEventRecordsetv" & nViewID & "s" & nPageSize & "p" & nPage, TABID_EVENT)
	Set WebFetchParentEventRecordset = recordset
End Function

Function WebFetchChildrenEventRecordset(ByVal nViewID, ByVal nParentEventID, ByVal nPageSize, ByVal nPage, ByVal sortby)
	Dim szSql, recordset
	szSortby = GetSortString(sortBy)
	szSql = WebFetchChildrenEventQuery(nViewID, nParentEventID, nPageSize, nPage, szSortby)
'Response.write szSql
	Set recordset = GetRecordset(szSql, "WebFetchChildrenEventRecordsetp" & nParentEventID & "s" & nPageSize & "p" & nPage, TABID_EVENT)
	Set WebFetchChildrenEventRecordset = recordset
End Function

Function FetchOpenChildrenEventRecordset(ByVal nViewID, ByVal nPageSize, ByVal nPage, ByVal sortby, ByVal severity)
	Dim szSql, recordset
	szSortby = GetSortString(sortBy)
	szSql = FetchOpenChildrenEventQuery(nViewID, nPageSize, nPage, szSortby, severity)
	Set recordset = GetRecordset(szSql, "FetchOpenChildrenEventRecordsetp" & nPageSize & "p" & nPage, TABID_EVENT)
	Set FetchOpenChildrenEventRecordset = recordset
End Function

Function WebFetchParentJobRecordset(ByVal nViewID, ByVal nPageSize, ByVal nPage, ByVal sortby)
	Dim szSql, recordset
	szSortby = GetSortString(sortBy)
	szSql = WebFetchParentJobQuery(nViewID, nPageSize, nPage, szSortby)
'Response.write szSql
'	Set recordset = GetRecordset(szSql, "WebFetchParentJobQueryv" & nViewID & "s" & nPageSize & "p" & nPage & "s" & szSortBy, TABID_JOB)
	Set recordset = GetUncachedRecordsetWithRetry(szSql)
	Set WebFetchParentJobRecordset = recordset
End Function

Function WebFetchChildrenJobRecordset(ByVal nViewID, ByVal nParentJobID, ByVal nPageSize, ByVal nPage, ByVal sortby)
	Dim szSql, recordset
	szSortBy = GetSortString(sortBy)
	szSql = WebFetchChildrenJobQuery(nViewID, nParentJobID, nPageSize, nPage, szSortBy)
'	Set recordset = GetRecordset(szSql, "WebFetchChildrenJobRecordsetv" & nViewID & "p" & nParentJobID & "s" & nPageSize & "p" & nPage & "s" & szSortBy, TABID_JOB)
	Set recordset = GetUncachedRecordsetWithRetry(szSql)
	Set WebFetchChildrenJobRecordset = recordset
End Function	

Function KSEventFilterTreeRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = KSEventFilterTreeQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set KSEventFilterTreeRecordset = recordset
End Function

Function GroupRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = GroupQuery(nViewID)
	Set recordset = GetRecordset(szSql, "GroupRecordset" & nViewID, TABID_OBJECT)
	Set GroupRecordset = recordset
End Function

Function NonGroupRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = NonGroupQuery(nViewID)
'	Set recordset = GetRecordset(szSql, "NonGroupRecordset" & nViewID, TABID_OBJECT)
	Set recordset = GetUncachedRecordset(szSql)
	Set NonGroupRecordset = recordset
End Function

Function CreateTextPtRecordset(ByVal szXML)
	Dim szSql, recordset
	szSql = CreateTextPtQuery(szXML)
	Set recordset = GetUncachedRecordset(szSql)
	Set CreateTextPtRecordset = recordset
End Function

Function FetchTextPtTextRecordset(ByVal nTextPointerID)
	Dim szSql, recordset
	szSql = FetchTextPtTextQuery(nTextPointerID)
	Set recordset = GetUncachedRecordset(szSql)
	Set FetchTextPtTextRecordset = recordset
End Function

Function UpdateTextPtRecordset(ByVal szXML, ByVal nTextPointerID)
	Dim szSql, recordset
	szSql = UpdateTextPtQuery(szXML, nTextPointerID)
	Set recordset = GetUncachedRecordset(szSql)
	Set UpdateTextPtRecordset = recordset
End Function

Function WebFetchRunningJobForAllViewsRecordset()
	Dim szSql, recordset
	szSql = WebFetchRunningJobForAllViewsQuery()
	Set recordset = GetRecordset(szSql, "WebFetchRunningJobForAllViewsQuery", TABID_JOB)
	if recordset.State = adStateClosed Then
' The query timed out.  Get the results from the last iteration
		szSql = WebFetchRunningJobForAllViewsBackupQuery
		Set recordset = GetUncachedRecordset(szSql)
	End if
	Set WebFetchRunningJobForAllViewsRecordset = recordset
End Function

Function FetchTextPtRecordset(ByVal nTextPointerID)
	Dim szSql, recordset
	szSql = FetchTextPtQuery(nTextPointerID)
	Set recordset = GetUncachedRecordset(szSql)
'Response.write TypeName(recordset)
	Set FetchTextPtRecordset = recordset
End Function

Function TextPtCountRecordset(ByVal nTextPointerID)
	Dim szSql, recordset
	szSql = TextPtCountQuery(nTextPointerID)
	Set recordset = GetUncachedRecordset(szSql)
	Set TextPtCountRecordset = recordset
End Function

Function MapIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = MapIDQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set MapIDRecordset = recordset
End Function

Function ComputerExistsInViewRecordset(ByVal szName, ByVal nViewID)
	Dim szSql, recordset
	szSql = ComputerExistsInViewQuery(szName, nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ComputerExistsInViewRecordset = recordset
End Function

Function ComputerExistInViewMultiRecordset(ByVal szCondition, ByVal nViewID)
	Dim szSql, recordset
	szSql = ComputerExistInViewMultiQuery(szCondition, nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ComputerExistInViewMultiRecordset = recordset
End Function

Function ChildJobMatchingRecordset(ByVal nJobID)
	Dim szSql, recordset
	szSql = ChildJobMatchingQuery(nJobID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ChildJobMatchingRecordset = recordset
End Function

Function ParentJobMatchingRecordset(ByVal nJobID, ByVal nViewID)
	Dim szSql, recordset
	szSql = ParentJobMatchingQuery(nJobID, nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ParentJobMatchingRecordset = recordset
End Function

Function MachineNameRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = MachineNameQuery(nObjID)
	Set recordset = GetUncachedRecordset(szSql)
	Set MachineNameRecordset = recordset
End Function

Function ViewRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ViewQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ViewRecordset = recordset
End Function

Function GroupExistsRecordset(ByVal nViewID, ByVal szGrpName, ByVal nParentObjID)
	Dim szSql, recordset
	szSql = GroupExistsQuery(nViewID, szGrpName, nParentObjID)
	Set recordset = GetUncachedRecordset(szSql)
	Set GroupExistsRecordset = recordset
End Function

Function ObjectExistsRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = ObjectExistsQuery(nObjID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ObjectExistsRecordset = recordset
End Function

Function CustomActionScheduleRecordset()
	Dim szSql, recordset
	szSql = CustomActionScheduleQuery()
	Set recordset = GetUncachedRecordset(szSql)
	Set CustomActionScheduleRecordset = recordset
End Function

Function CustomPropertiesCountRecordset(ByVal nObjID)
	Dim szSql, recordset
	szSql = CustomPropertiesCountQuery(nObjID)
'Response.write szSql
	Set recordset = GetRecordset(szSql, "CustomPropertiesCountQuery" & nObjID, TABID_NONE)
	Set CustomPropertiesCountRecordset = recordset
End Function

Function ViewNameFromViewIDRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = ViewNameFromViewIDQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set ViewNameFromViewIDRecordset = recordset
End Function

Function MonitorRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = MonitorQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set MonitorRecordset = recordset
End Function

Function WebFetchComputersMatchingKSRecordset(ByVal nViewID, ByVal nVirtualKSID)
	Dim szSql, recordset
'Joe: stop using the stored proc for now, since the query has been modified and
'     we don't want to update any stored procs for this release

'	szSql = WebFetchComputersMatchingKSQuery(nViewID, nVirtualKSID)
'	Set recordset = GetUncachedRecordset(szSql)
'	if recordset.State = adStateClosed Then
' the 5.0 QDB doesn't have the new 5.01 stored procedure yet, so issue a straight sql query
		szSql = WebFetchComputersMatchingKSManualQuery(nViewID, nVirtualKSID)
		Set recordset = GetUncachedRecordset(szSql)
'	End if
	Set WebFetchComputersMatchingKSRecordset = recordset
End Function

Function GroupsWithMonitorPolicyRecordset(ByVal nViewID)
	Dim szSql, recordset
	szSql = GroupsWithMonitorPolicyQuery(nViewID)
	Set recordset = GetUncachedRecordset(szSql)
	Set GroupsWithMonitorPolicyRecordset = recordset
End Function


%>