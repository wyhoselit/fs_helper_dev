<!--#include File="adofunctions.inc"-->
<!--#include File="sqlquery.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="GenericFunctions.inc" -->

<HTML>
<HEAD>
<META NAME="GENERATOR" Content="Microsoft FrontPage 4.0">
<TITLE></TITLE>
<SCRIPT ID=clientEventHandlersJS LANGUAGE=javascript>

</SCRIPT>
<SCRIPT LANGUAGE=javascript FOR=document EVENT=onbeforeupdate>
<!--
 document_onbeforeupdate()
//-->
</SCRIPT>
</HEAD>

<BODY topmargin="0" leftmargin="0">

<P>
<OBJECT classid=clsid:44B0ABD8-673F-4394-A27C-F7E255C3DD5E id=DAMChartHost1 
style="HEIGHT: 100%; WIDTH: 100%" NAME="_Version" VALUE="65536" <PARAM width="600" height="400"><PARAM NAME="_ExtentX" VALUE="16563"><PARAM NAME="_ExtentY" VALUE="10663"><PARAM NAME="_StockProps" VALUE="0"><PARAM NAME="HTTPServer" VALUE="">
</OBJECT>
</P>

<BODY>
<% 
'/***************************************************************
' Build an XML Data Island containing the Cookie ID
Response.write( "<P>Within this document is an XML data island.</P>" )
sheader=Request.ServerVariables("ALL_RAW")
nPos = Instr(sHeader, "Cookie")
sCookie = Right(sHeader, Len(sHeader) - nPos + 1)
nPos = Instr(sCookie, "Accept")
sCookie = Left(sCookie, nPos  - 1)
Response.write( "<XML ID='xmlHTTPCookie'>" & chr(10) )
' Write the first Cookie
Response.write( "<HTTPCoookie>")
Response.write sCookie
Response.write( "</HTTPCoookie>" & chr(10) )
Response.write( "</XML>" & chr(10) )

'/***************************************************************
' Build an XML Data Island of Repositories
Dim recordset
Response.write( "<XML ID='xmlRepositories'>" & chr(10) )
Response.write( "<Repositories>" & chr(10) )
'
' Write the first repository
Response.write( "<Repository>" )
Response.write( "\\" & Session("HostQDB_RuntimeMachineName") & "\" & Session("HostQDB_RuntimeDatabase") )
Response.write( "</Repository>" & chr(10) )
Set recordset = GetRegisteredQDBRecordset()
while not recordset.EOF
	szKeyName = recordset("KeyName")
	ParseRepositoryKey szKeyName, szServer, szQDB
    '
	' Write the Server and Database into the Repository Record
	Response.write( "<Repository>" )
	Response.write( "\\" & szServer & "\" & szQDB )
	Response.write( "</Repository>" & chr(10) )
    '
	recordset.MoveNext
Wend
'
Response.write( "</Repositories>" & chr(10) )
Response.write( "</XML>" & chr(10) )
recordset.Close
'***************************************************************/


'/***************************************************************
' Build an XML Data Island of Views
Response.write( "<XML ID='xmlViews'>" & chr(10) )
Response.write( "<Views>" & chr(10) )
'

	'Set ado_recordset = CreateObject("ADODB.Recordset")
	'ado_recordset.CursorLocation = adUseClient
	'Set connection = GetConnection()
	'ado_recordset.Open szSql, connection
	'Set ado_recordset.ActiveConnection = Nothing
	'Set GetDisconnectedRecordset = ado_recordset


Set recordset = ViewsRecordset()
Response.write( "<View>" )
szFirstView = recordset("name")
Response.write( "</View>" & chr(10) )
while not recordset.EOF
	'szSelected = ""
	Response.write( "<View>" )
	szView = recordset("name")
	Response.write( szView )
	Response.write( "</View>" & chr(10) )
	'if szView = Session("currentViewName") Then
	'	szSelected = " SELECTED "
	'	bViewFound = true
	'End if
	'szViewOptions = szViewOptions & "<OPTION" & szSelected & ">" & szView & "</option>"
	recordset.MoveNext
Wend
'if not bViewFound Then
'	Session("currentViewName") = szFirstView
'	Session("currentViewID") = ""
'End if
'
Response.write( "</Repositories>" & chr(10) )
Response.write( "</XML>" & chr(10) )
'recordset.Close
'***************************************************************/
%>









<SCRIPT LANGUAGE="JavaScript">
function OnLoad()
{
	viewSelectOptions = parent.topwindow.document.quickfind.ViewSelect.options;
	szRepositories = "Repositories:\n";
	szViews = "Views:\n";
	for (i = 0; i < xmlRepositories.XMLDocument.documentElement.childNodes.length; i++)
	{
		szRepository = xmlRepositories.XMLDocument.documentElement.childNodes.item(i).text;
		DAMChartHost1.AddRepository( szRepository )
	}
	for (i = 0; i < viewSelectOptions.length; i++)
	{
		szViews = szViews + viewSelectOptions[i].text + "\n";
	}

	DAMChartHost1.HTTPServer = "<%= Request.ServerVariables("LOCAL_ADDR") %>"
	DAMChartHost1.HTTPCookie = xmlHTTPCookie.XMLDocument.text;
}

OnLoad();
</SCRIPT>

</BODY>
</HTML>
