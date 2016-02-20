<!-- #include File="Resources.inc" -->
<!-- #include File="adofunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="sqlquery.inc" -->
<!-- #include File="cachedrecordset.inc" -->
<!-- #include File="genericfunctions.inc" -->

<%
Function RecordsetToXml(ByVal objRS)
	 Set objStm = CreateObject("ADODB.Stream")
	 objRS.Save objStm, adPersistXML
	 strXML = objStm.ReadText
	 objStm.Close
	 Set objStm = Nothing
	 RecordsetToXml = strXML
End Function

Function PopulateRegisteredRepositoryArray
	Dim rsRegisteredQDB, szKeyName
	Set rsRegisteredQDB = GetRegisteredQDBRecordset()
	while not rsRegisteredQDB.EOF
		szKeyName = rsRegisteredQDB("KeyName")
		ReDim Preserve g_registeredRepositoryArray(UBound(g_registeredRepositoryArray) + 1)
		g_registeredRepositoryArray(UBound(g_registeredRepositoryArray)) = szKeyName
		rsRegisteredQDB.MoveNext
	Wend
	rsRegisteredQDB.Close
	Set rsRegisteredQDB = nothing
End Function

Function IsJavaUserAgent()
    Dim szUserAgent, retVal
    szUserAgent = Request.ServerVariables("HTTP_USER_AGENT")
    retVal = Instr(szUserAgent, "Java")
    IsJavaUserAgent = retVal
End Function

Dim recordset, szQuery, szServer, szRepository, szRequestedServer, szRequestedRepository, bFound, szOldServer, szOldRepository, g_registeredRepositoryArray

g_registeredRepositoryArray = Array(Session("QDB_RuntimeMachineName") & ";" & Session("QDB_RuntimeDatabase") & ";0")
PopulateRegisteredRepositoryArray
bFound = False

'szQuery = Request("query")
szQuery = DecryptString(Request("query"))	'ENG193508: Decrypt SQL Injection
szRequestedServer = Trim(Request("Server"))
szRequestedRepository = Trim(Request("Repository"))
szCountName = Trim(Request("CountName"))
if Len(szRequestedServer) > 0 and Len(szRequestedRepository) > 0 Then
	for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
		ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
		if UCase(szServer) = UCase(szRequestedServer) and szRepository = szRequestedRepository Then
			bFound = True
			Exit For
		End if
	Next
Else
	szServer = Session("CurrentQDB_MachineName")
	szRepository = Session("CurrentQDB_RuntimeDatabase")
End if

szOldServer = Session("CurrentQDB_MachineName")
szOldRepository = Session("CurrentQDB_RuntimeDatabase")
SwitchRepositoryFast szServer, szRepository
Set recordset = GetUncachedRecordset(szQuery)
szXml = RecordsetToXml(recordset)
nCount = 0
if Len(szCountName) > 0 Then
	nCount = recordset(szCountName)
End if

recordset.Close
SwitchRepositoryFast szOldServer, szOldRepository

g_IEBrowser = IsIEBrowser()
If g_IEBrowser or IsJavaUserAgent() Then  'its a Microsoft Browser
    szXml = "<?xml version='1.0' encoding='" & Response.CharSet & "'?>" & Chr(10) & szXml
	Response.write szXml
Else 'assume Netscape
%>
<SCRIPT LANGUAGE="javascript">
var agent = "<%=Request.ServerVariables("HTTP_USER_AGENT")%>";
	var retCount;
	retCount = <%=nCount%>;
//alert("retCount=" + retCount);
	window.top.Respond(retCount);
</SCRIPT>
<%
	Response.end
End if

%>