<!-- #include file="../adofunctions.inc" -->
<!-- #include file="../sqlquery.inc" -->
<!-- #include file="../cachedrecordset.inc" -->
<!-- #include file="../genericfunctions.inc" -->
<!-- #include file="../netiqole.inc" -->
<%
If Len (Session("QDB_RuntimeMachineName")) = 0 Then
'	Session("QDB_RuntimeMachineName") = "sjcnguyenq03"
'	Session("QDB_RuntimeUserName") = "sa"
'	Session("QDB_RuntimeDatabase") = "QDB"
'	Session("QDB_RuntimePassword") = ""
'	Session("NTAuthentication") = False
'	Session("HostQDB_RuntimeMachineName") = Session("QDB_RuntimeMachineName")
'	Session("HostQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
'	Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
'	Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
End if

g_szUser = Session("QDB_RuntimeUserName")
g_szPassword = Session("QDB_RuntimePassword")
g_szComputer = Session("QDB_RuntimeMachineName")
g_szDatabase = Session("QDB_RuntimeDatabase")

connectionString = "Provider=SQLOLEDB;User ID=" & g_szUser & ";Password=" & g_szPassword & ";Data Source=" & g_szComputer & ";Initial Catalog=" & g_szDatabase
Session("QDB_ConnectionString") = connectionString
Session("HostQDB_ConnectionString") = connectionString

'------------------
Set appObject = getAppObject()
g_szInit = AppObject.ProcessExInit(UCase(Session("HostQDB_RuntimeMachineName")),_
						Session("HostQDB_RuntimeDatabase"),_
						Session("QDB_RuntimeUserName"),_
						Session("QDB_RuntimePassword"),_
						Session("NTAuthentication") )
g_szInit = Server.HTMLEncode(g_szInit)
%>
<repositorykeys>
<repositorykey>
<server><%=Session("HostQDB_RuntimeMachineName")%></server>
<repository><%=Session("HostQDB_RuntimeDatabase")%></repository>
<init><%=g_szInit%></init>
</repositorykey>
<%
' display all the registered repositories
Dim szServer, szRepository, szKeyName, nIntegerated
Set oRecordset = GetRegisteredQDBRecordset()
while not oRecordset.EOF
	szKeyName = oRecordset("KeyName")
'ParseRepositoryKey szKeyName, szServer, szRepository
	FullParseRepositoryKey szKeyName, szServer, szRepository, nIntegrated
	szInit = AppObject.GetInitString(szServer, szRepository)
	szInit = Server.HTMLEncode(szInit)
%>
<repositorykey>
<server><%=szServer%></server>
<repository><%=szRepository%></repository>
<init><%=szInit%></init>
</repositorykey>
<%
	oRecordset.movenext
Wend
%>
</repositorykeys>