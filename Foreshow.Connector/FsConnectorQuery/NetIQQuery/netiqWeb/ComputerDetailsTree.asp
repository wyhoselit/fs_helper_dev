<!--#include File="Resources.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="GenericFunctions.inc" -->

<%
Session("MainPage") = "ComputerDetailsFrame.asp"

Function ProcessRequests()
	Dim nRootSrvObjID, nObjID, szSubmitAction, szComputerName
	nObjID = Request("ObjID")
	if Len(nObjID) > 0 Then
		Session("ObjID") = nObjID
	End if
	nRootSrvObjID = Request("RootSrvObjID")
	if Len(nRootSrvObjID) > 0 Then
		Session("RootSrvObjID") = nRootSrvObjID
	End if
	szComputerName = Session("ComputerName")
	szSubmitAction = Request("submitAction")
	if szSubmitAction = "GoToEvents" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		szFilterName = SC_CUSTOM
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputerName
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "GoToJobs" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLJobFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		szFilterName = SC_CUSTOM
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputerName
		Session("CurrentJobFilter") = szFilterName
		Session("XMLJobFilterList") = oXMLDOMDocument.xml
		SaveXMLJobSettings
		LoadXMLJobSettings
		RedirectToJobs
	End if
End Function

Dim recordset, g_bNew
g_bNew = True

CheckLoginStatus
ProcessRequests

nViewID = Session("currentViewID")
nObjID = Session("ObjID")
nRootSrvObjID = Session("RootSrvObjID")
if Session("currentViewID") <> 0 Then
' if coming in from the event or job pages, then objID is the rootmachineobjid,
' which we need to translate to srvobjid
	Set srvObjIDRecordset = SrvObjIDFromMachObjIDRecordset(Session("currentViewID"), Session("ObjID"))
	if not srvObjIDRecordset.EOF Then
		Session("ObjID") = srvObjIDRecordset("SrvObjID")
		nObjID  = Session("ObjID")
	End if
End if

Set recordset = MachineNameRecordset(Session("RootSrvObjID"))
szComputerName = recordset("Name")
recordset.Close
Session("ComputerName") = szComputerName

if nViewID = 0 Then
	nComputerObjID = 	nRootSrvObjID
else 'need to find the root computer objectid
	nComputerObjID = GetComputerObjIDFromName(szComputerName)
End if	
szComputerObjID = CStr(nComputerObjID)

%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<script language="JavaScript">
function GoToEvents()
{
	try
	{
	window.document.form1.submitAction.value = "GoToEvents"
	window.document.form1.submit();
//	window.top.topwindow.events();
	} catch (e) {}
}

function GoToJobs()
{
	try
	{
	window.document.form1.submitAction.value = "GoToJobs"
	window.document.form1.submit();
//	window.top.topwindow.jobs();
	} catch (e) {}
}

function Init()
{
	try
	{
	if (window.top == null)
	{
		return;
	}
	if (window.top.topwindow == null)
	{
		return;
	}
	window.top.topwindow.SwitchColors("computers");
	}
	catch (e)
	{
	}
}

Init();
</script>
</HEAD>
<BODY>
<SCRIPT LANGUAGE="JavaScript" src="js/foldernavexplorer.js">
</SCRIPT>
<SPAN style="display=none">
<FORM method="POST" name="form1">
<input type="hidden" name="submitAction" value="">
</FORM>
</SPAN>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR><TD VALIGN="middle" WIDTH="100%">
		<B><A HREF="computerlist.asp" TARGET="_parent"><IMG SRC="images/backarrow.gif" WIDTH="10" HEIGHT="7" VALIGN="middle" BORDER="0"><NOBR>Back to Computer List</NOBR></A></B><BR>
		<FONT CLASS="reallyBig"><nobr><%=SC_DETAILS%>: <B><%=szComputerName%></B></FONT>
		</TD>
	</TR>
	</TABLE>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD COLSPAN="3" HEIGHT="28"><B><%=SC_ACTIONS%></B></TD>
	</TR>
	<TR>
		<TD WIDTH="6">&nbsp;</TD>
<TD WIDTH="21" HEIGHT="22" ><A HREF="JavaScript:GoToEvents();"><IMG SRC="images/ic_goevents.gif" WIDTH="17" HEIGHT="17" BORDER="0" ALT="<%=SC_GO_TO_EVENTS%>" TITLE="<%=SC_GO_TO_EVENTS%>"></A></TD>
		<TD ><A HREF="JavaScript:GoToEvents();"><B><nobr><%=SC_GO_TO_EVENTS%></B></A></TD>
	</TR>
	<TR>
		<TD WIDTH="6">&nbsp;</TD>
<TD WIDTH="21" HEIGHT="22" ><A HREF="JavaScript:GoToJobs();"><IMG SRC="images/ic_gojobs.gif" WIDTH="17" HEIGHT="17" BORDER="0" ALT="<%=SC_GO_TO_JOBS%>" TITLE="<%=SC_GO_TO_JOBS%>"></A></TD>
		<TD ><A HREF="JavaScript:GoToJobs();"><B><nobr><%=SC_GO_TO_JOBS%></B></A></TD>
	</TR>
<!--
	<TR>
		<TD WIDTH="6">&nbsp;</TD>
<TD WIDTH="21" HEIGHT="22" ><A HREF="#"><IMG SRC="images/ic_ping.gif" WIDTH="17" HEIGHT="17" BORDER="0"></A></TD>
		<TD ><A HREF="#"><B>Ping</B></TD>
	</TR>
	<TR>
		<TD WIDTH="6">&nbsp;</TD>
<TD WIDTH="21" HEIGHT="22" ><A HREF="#"><IMG SRC="images/ic_reboot.gif" WIDTH="17" HEIGHT="17" BORDER="0"></A></TD>
		<TD ><A HREF="#"><B>Reboot</B></TD>
	</TR>
	<TR>
		<TD WIDTH="6">&nbsp;</TD>
<TD WIDTH="21" HEIGHT="22" ><A HREF="#"><IMG SRC="images/ic_newjob.gif" WIDTH="17" HEIGHT="17" BORDER="0"></A></TD>
		<TD ><A HREF="#"><B>Start New Job</B></TD>
	</TR>
-->
</TABLE>
<BR>
<%

Function BuildXMLFolder(oXMLDOMDocument, oRecordset, oXMLDOMElementParent, bEq)
	Dim recordset, oXMLDOMElement, szUrl, nObjID, bEOF
	Err.Clear
	On Error Resume Next
	bEOF = oRecordset.EOF
	On Error Goto 0
	If Err.Number <> 0 Then
' probably some obscure iis bug, just refresh the page
             RefreshPage()
	End if
	while not oRecordset.EOF
		nObjID = oRecordset("ObjID")
' probably need to redo this to get rid of arguments
if g_bNew Then
Set recordset = oRecordset.Clone
recordset.Filter = "ParentObjID=" & nObjID
else
		Set recordset = ChildrenServerDetailRecordset(Session("currentViewID"), nObjID)
End if
			szUrl = "computerdetailstable.asp"
			szUrl = szUrl & "?objid=" & oRecordset("ObjID")
if not g_bNew Then
			szUrl = szUrl & "&rootsrvobjid=" & oRecordset("RootSrvObjID")
End if
		if g_bNew Then
			szName = oRecordset("ObjName")
		else
			szName = oRecordset("Name")
		End if
		if recordset.recordCount > 0 Then
			Set oXMLDOMElement = oXMLDOMDocument.CreateElement("FOLDER")
			oXMLDOMElement.setAttribute "NAME", "<B>" & szName & "</B>"
			oXMLDOMElement.setAttribute "IMAGE", "images/tree/foldericon.gif"
			BuildXMLFolder oXMLDOMDocument, recordset, oXMLDOMElement, bEq
		else
			Set oXMLDOMElement = oXMLDOMDocument.CreateElement("ITEM")
			oXMLDOMElement.setAttribute "NAME", "<B>" & szName & "</B>"
			oXMLDOMElement.setAttribute "IMAGE", "images/no-comment.gif"
		End if
		oXMLDOMElement.setAttribute "URL", szUrl
		oXMLDOMElementParent.appendChild(oXMLDOMElement)
		oRecordset.MoveNext
	Wend
End Function

Function BuildXMLBinder(oRecordset, bEq, szRoot)
	Dim recordset
	Set oXMLDOMDocument = CreateObject("Microsoft.XMLDOM")
	Set oXMLDOMElementBinder = oXMLDOMDocument.CreateElement("Binder")
	oXMLDOMElementBinder.SetAttribute "VERSION", 1
	oXMLDOMElementBinder.SetAttribute "ROOTNAME", szRoot
	oXMLDOMElementBinder.SetAttribute "ROOTIMAGE", "images/tree/topopen.gif"
	oXMLDOMElementBinder.SetAttribute "IMAGEPATH", "images/tree/"
	oXMLDOMElementBinder.SetAttribute "FRAMETARGET", "main"
	oXMLDOMDocument.appendChild(oXMLDOMElementBinder)
	BuildXMLFolder oXMLDOMDocument, oRecordset, oXMLDOMElementBinder, bEq
	TreeObject.ParseXMLBinder(oXMLDOMDocument)
	TreeObject.Attach
End function

Set layoutObj = CreateObject("AMLAYOUT.Layout")
layoutObj.GenerateHeaderTemplate = false
layoutObj.GenerateEndTags = false
layoutObj.BufferedMode = true
layoutobj.BeginReport ""
'Set TreeObject = layoutObj.Tree
Set TreeObject = layoutObj.TreeGenerator


Function EndReport()
	layoutObj.EndReport
	Response.write layoutObj.Buffer
End Function

Function GetCustomPropertiesCount(szComputerObjID)
	Dim recordset, nCustomPropertiesCount
	
	nCustomPropertiesCount = 0
	if Len(szComputerObjID) > 0 Then
		Set recordset = CustomPropertiesCountRecordset(szComputerObjID)
		nCustomPropertiesCount = recordset(0)
		recordset.Close
	End if
	GetCustomPropertiesCount = nCustomPropertiesCount
End Function

Function GetComputerObjIDFromName(szComputerName)
	Dim recordset, nComputerObjID

	nComputerObjID = 0
	if Len(szComputerName) > 0 Then
		Set recordset = ObjIDFromNameRecordset(szComputerName)
		nComputerObjID = recordset(0)
		recordset.Close
	End if
	GetComputerObjIDFromName = nComputerObjID
End Function

bEq = true
'Response.write "<BR>nViewID: "&nViewID
'Response.write "<BR>nRootSrvObjID: "&nRootSrvObjID
'Response.write "<BR>nObjID: "&nObjID

if g_bNew Then
	Set recordset = WebFetchObjectDetailRecordset(nObjID, nViewID, 0)
	recordset.Filter = "ParentObjID=" & nObjID
Else
	Set recordset = ChildrenObjectDetailRecordset(Session("currentViewID"), Session("RootSrvObjID"), Session("ObjID"), bEq)
End if
BuildXMLBinder recordset, bEq, "<B>" & SC_DETAILS & "</B>"

'bEq = false
'Set recordset = ChildrenObjectDetailRecordset(nViewID, nRootSrvObjID, nObjID, bEq)
'BuildXMLBinder recordset, bEq, "Server Details"
%>
<nobr>
<%
EndReport

szShowAllURL = "computerdetailstable.asp"
szShowAllURL = szShowAllURL & "?ObjID=" & nObjID
szShowAllURL = szShowAllURL & "&RootSrvObjID=" & nRootSrvObjID
szShowAllURL = szShowAllURL & "&ShowAll=1"
szShowAllURL = szShowAllURL & "&ComputerName=" & szComputerName

nCustomPropsCount = GetCustomPropertiesCount(szComputerObjID)
szCustomProps = "customproperties.asp"
szCustomProps = szCustomProps & "?ObjID=" & nObjID
szCustomProps = szCustomProps & "&RootSrvObjID=" & nRootSrvObjID
szCustomProps = szCustomProps & "&ComputerName=" & szComputerName

%>
<BR>
<a href="<%=szShowAllURL%>" TARGET="main"><B><%=SC_SHOW_ALL_PRINTABLE%></B></a>
<BR><BR>

<% if nCustomPropsCount > 0 Then %>
<a href="<%=szCustomProps%>" TARGET="main"><B><%=SC_CUSTOM_PROPERTIES%></B></a>
<% End if %>


<SCRIPT LANGUAGE="JavaScript">
//function OnLoad()
//{
//	window.parent.main.location.replace("<%=szShowAllURL%>");
//}

//OnLoad();
</SCRIPT>
</BODY>
</HTML>