<!--#include File="../Resources.inc" -->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<!--#include File="../HelpContext.inc" -->
<%
' Return the XML that represents the chart user settings
If Len (Session("QDB_RuntimeMachineName")) = 0 Then
	Session("QDB_RuntimeMachineName") = "sjcnguyenq03"
	Session("QDB_RuntimeUserName") = "sa"
	Session("QDB_RuntimeDatabase") = "QDB"
	Session("QDB_RuntimePassword") = ""
	Session("NTAuthentication") = False
	Session("HostQDB_RuntimeMachineName") = Session("QDB_RuntimeMachineName")
	Session("HostQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
	Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
	Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
End if


'If Len (Session("QDB_RuntimeMachineName")) = 0 Then
'	g_szUser = "sa"
'	g_szPassword = ""
'	g_szComputer= "sjcnguyenq03"
'	g_szDatabase = "QDB"
'	g_bNTAuthentication = false
'	Session("QDB_RuntimeMachineName") = g_szComputer
'	Session("QDB_RuntimeUserName") = g_szUser
'	Session("QDB_RuntimeDatabase") = g_szDatabase
'	Session("QDB_RuntimePassword") = g_szPassword
'	Session("NTAuthentication") = g_bNTAuthentication
'	Session("HostQDB_RuntimeMachineName") = g_szComputer
'	Session("HostQDB_RuntimeDatabase") = g_szDatabase
'	Session("CurrentQDB_MachineName") = g_szComputer
'	Session("CurrentQDB_RuntimeDatabase") = g_szDatabase
'	connectionString = "Provider=SQLOLEDB;User ID=" & g_szUser & ";Password=" & g_szPassword & ";Data Source=" & g_szComputer & ";Initial Catalog=" & g_szDatabase
'	Session("QDB_ConnectionString") = connectionString
'	Session("HostQDB_ConnectionString") = connectionString
'End if

Function ChartUserSettings
	Dim appObject
	Response.ContentType = "text/xml"
	Set appObject = GetHostAppObject()
	szInit = AppObject.ProcessExInit(UCase(Session("HostQDB_RuntimeMachineName")),_
						Session("HostQDB_RuntimeDatabase"),_
						Session("QDB_RuntimeUserName"),_
						Session("QDB_RuntimePassword"),_
						Session("NTAuthentication") )
	szBlob = appObject.WebFetchCharts(szInit)
	Response.write szBlob
End Function

ChartUserSettings
%>