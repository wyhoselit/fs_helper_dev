<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="secrights.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="helpcontext.inc" -->

<%

Session("HelpContext") = HELP_PORTAL
Function ProcessRequest()
	Dim szRepositoryPath, szMainPage, szView, szServer, szRepository, szComputerName, nEventID, nJobID, szSeverity
	szRepositoryPath = DecryptString(Request("RepositoryPath"))	'ENG160389
	szView = Request("View")
	szMainPage = Request("MainPage")
	szServer = Request("Server")
	szRepository = Request("Repository")
	szComputerName = Request("ComputerName")
	nEventID = Request("EventID")
	nJobID = Request("JobID")
	szSeverity = Request("Severity")
	if Len(szSeverity) > 0 Then
		Session("EventID")=""
		Session("ChildrenEventList_AbsolutePage")=0
		if (szSeverity = "ALL") then
			Session("Severity") = ""
		else
			Session("Severity") = szSeverity
		end if
	End if
	if Len(szRepositoryPath) > 0 Then
		ParseRepositoryPath szRepositoryPath, szServer, szRepository
	End if
	if Len(szComputerName) > 0 Then
		szMainPage = "ComputerDetailsFrame.asp?ComputerName=" & szComputerName
	End if
	if Len(nEventID) > 0 Then
		szMainPage = "ChildrenEventFrame.asp?Search=1&EventID=" & nEventID
	End if
	if Len(nJobID) > 0 Then
		szMainPage = "ChildrenJobFrame.asp?Search=1&JobID=" & nJobID
	End if
	if Len(szServer) > 0 Then
		Session("CurrentQDB_MachineName") = szServer
	End if
	if Len(szRepository) > 0 Then
		Session("CurrentQDB_RuntimeDatabase") = szRepository
	End if
	if Len(szServer) > 0 or Len(szRepository) > 0 Then
		SwitchRepository Session("CurrentQDB_MachineName"), Session("CurrentQDB_RuntimeDatabase")
	End if
	if Len(szView) > 0 Then
		'SwitchView(szView)
		SwitchViewByID(CInt(szView))
	End if
	if Len(szMainPage) > 0 Then
		Session("MainPage") = szMainPage
	End if
' now do all the filter stuff
	szFilterName = SC_CUSTOM
	if szMainPage = "ParentJobList.asp" Then
		'filter by running jobs
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLJobFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Running"
		Session("CurrentJobFilter") = szFilterName
		Session("XMLJobFilterList") = oXMLDOMDocument.xml
		SaveXMLJobSettings
		LoadXMLJobSettings
	End if
	if szMainPage = "ParentEventList.asp" Then
		'filter by open events
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		if Len(szSeverity) > 0 Then
			Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
			AppendTag oSeveritiesNode, szSeverity
		End if
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
	End if
'Response.write "s: "&szSeverity
'Response.end
	if szMainPage = "ComputerList.asp" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLComputerFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		if szSeverity = "Severe" Then

			Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
			AppendTag oSeveritiesNode, "Severe"
		End if
		Session("CurrentComputerFilter") = szFilterName
		Session("XMLComputerFilterList") = oXMLDOMDocument.xml
		SaveXMLComputerSettings
		LoadXMLComputerSettings
	End if
	Response.redirect "RepositoryFrame.asp"
End Function

Function ProcessSubmitAction()
	Dim oXMLDOMDocument, oServersNode, oServerNodes, oServerNode, oNodeList, oNode
	szAction = Request("submitAction")
	szServer = Request("Computer")
	szRepository = Request("Repository")
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))

	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", UCase(szServer), "Repository", UCase(szRepository))
	if szAction = "Collapse" Then
		GetSelectedNode oServerNode, "Collapsed"
	Elseif szAction = "Expand" Then
		RemoveTag oServerNode, "Collapsed"
	End if
' do cleanup to remove xml for unused repositories
' put a mark on the used repositories, then remove all the unmarked repositories
	for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
		Dim szServer, szRepository
		ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
		Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", UCase(szServer), "Repository", UCase(szRepository))
		GetSelectedNode oServerNode, "Marked"
	Next
' remove the unmarked repositories, and unmark the marked ones
	Set oNodeList = oServersNode.childNodes
	for i = 1 to oNodeList.length
		Set oServerNode = oNodeList.NextNode
		if NodeExists(oServerNode, "Marked") Then
			Set oNode = GetSelectedNode(oServerNode, "Marked")
			oServerNode.RemoveChild oNode
		else
			oServersNode.RemoveChild oServerNode
		End if
	Next
	Session("XMLPortalFilterList") = oXMLDOMDocument.xml
	SaveXMLPortalSettings
'	Response.write Server.HTMLEncode(oXMLDOMDocument.xml)
End Function

Function ProcessRepository(ByVal szServer, ByVal szRepository)
	Dim rsViews, nViewID, szView, rsServerCnt, nServerCnt, rsServerWithServerEvents, nSevere, nWarning, nDiagnostic, nInformational, allowedViewsArray, nRet, recordset, oRunningJobsDictionary, bCollapsed, bHidden
	Dim oXMLDOMDocument, oServersNode, oServerNode
	bHidden = false

	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))
	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", UCase(szServer), "Repository", UCase(szRepository))
	Set oViewsNode = GetSelectedNode(oServerNode, "Views")
	if NodeExists(oServerNode, "Hidden") Then
		Exit Function
	End if

	nRet = SwitchRepository (szServer, szRepository)
	if nRet < 0 Then
		Response.write "<font color=#ff0000>" & SC_WARNING_UNABLE_TO_CONNECT_TO & " <B>\\" & szServer & "\" & szRepository & "</B></font>"
		Exit Function
	End if

	Set rsViews = ViewsRecordset
	allowedViewsArray = Session("AllowedViewsArray")


	if IsArray(allowedViewsArray) Then
		if not IsInArray(allowedViewsArray, 0) Then
	' special case where user doesn't have permission to see
	' the master view
			CreateRepositoryRowString szServer & ":" & szRepository, nServerCnt, nTotalRunning, nServerWithSevereEventsCnt, nTotalOpen, nSevere, nWarning, nInfo, nDiag
		End if
	End if

' get the total running jobs for all views, and put it into a Dictionary
	Set oRunningJobsDictionary = CreateObject("Scripting.Dictionary")
	Set recordset = WebFetchRunningJobForAllViewsRecordset()
	while not recordset.EOF
		nViewID = recordset("ViewID")
		nTotalRunning = recordset("RunningJobCount")
		if not oRunningJobsDictionary.Exists(nViewID) Then
			oRunningJobsDictionary.add nViewID, nTotalRunning
		End if
		recordset.MoveNext
	Wend
	recordset.Close
	bCollapsed = IsCollapsed(szServer, szRepository)
	while not rsViews.EOF
		Dim bSecurityAllowed
		bSecurityAllowed = true
		nViewID = CInt(rsViews("ViewID"))
		szView = rsViews("Name")
'Response.write "szView: "&szView
		if IsArray(allowedViewsArray) Then
			if not IsInArray(allowedViewsArray, nViewID) Then
				bSecurityAllowed = false
			End if
		End if
		if bCollapsed and nViewID <> 0 Then
			bSecurityAllowed = false
		End if
		if NodeAttributeExists(oViewsNode, "View", "Name", szView) Then
			bSecurityAllowed = false
		End if
		if bSecurityAllowed Then

			Set rsServerCnt = FetchServerCntByViewIDRecordset(nViewID)
			nServerCnt = rsServerCnt(0) ' need to update
			rsServerCnt.Close

			Set rsServerWithServerEvents = GetComputersWithSevereEventsCountRecordset(nViewID)
			nServerWithSevereEventsCnt = rsServerWithServerEvents(0)
			rsServerWithServerEvents.Close

' this query is inaccurate
'			Set rsJobSummary = FetchJobSummaryByViewIDRecordset(nViewID)
'			nTotalRunning = rsJobSummary("TotalRunning")
'			rsJobSummary.Close

			nTotalRunning = oRunningJobsDictionary(nViewID)
'			if Len(nTotalRunning) = 0 Then
'				nTotalRunning = 0
'			End if

' This query is also very inaccurate.  Use the open events by severity to calculate total open
'			Set rsEventSummary = FetchMasterEvtSummaryByViewIDRecordset(nViewID)
'			nTotalOpen = rsEventSummary("TotalOpen")
'			rsEventSummary.Close

			Set rsSeveritySummaryByViewID = SeveritySummaryByViewIDRecordset(nViewID)
			nSevere = rsSeveritySummaryByViewID("TotSevere")
			nWarning = rsSeveritySummaryByViewID("TotWarning")
			nInfo = rsSeveritySummaryByViewID("TotInformation")
			nDiag = rsSeveritySummaryByViewID("TotDiagnostic")
			rsSeveritySummaryByViewID.Close

			nTotalOpen = nSevere + nWarning + nInfo + nDiag

			if IsNull(nSevere) Then
				nSevere = 0
			End if
			if IsNull(nWarning) Then
				nWarning = 0
			End if
			If IsNull(nInfo) Then
				nInfo = 0
			End if
			If IsNull(nDiag) Then
				nDiag = 0
			End if

			If nViewID = 0 Then
				CreateRepositoryRowString szServer & ":" & szRepository, nServerCnt, nTotalRunning, nServerWithSevereEventsCnt, nTotalOpen, nSevere, nWarning, nInfo, nDiag
	' only update the totals in the master view
				g_nTotalComputersDiscovered = g_nTotalComputersDiscovered + nServerCnt
				g_nTotalRunningJobs = g_nTotalRunningJobs + nTotalRunning
				g_nTotalComputersWithSevereEvents = g_nTotalComputersWithSevereEvents + nServerWithSevereEventsCnt
				g_nTotalOpenSevereEvents = g_nTotalOpenSevereEvents + nSevere
				g_nTotalOpenEvents = g_nTotalOpenEvents + nTotalOpen
			else
				CreateViewRowString nViewID, szView, nServerCnt, nTotalRunning, nServerWithSevereEventsCnt, nTotalOpen, nSevere, nWarning, nInfo, nDiag
			End If
		End if
		rsViews.MoveNext
	Wend
	rsViews.Close
End Function

Function CreateSummaryRows()
	Dim i, szServer, szRepository
	Dim currentServer, currentRepository
	currentServer = Session("CurrentQDB_MachineName")
	currentRepository = Session("CurrentQDB_RuntimeDatabase")		
	for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
		ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
		ProcessRepository szServer, szRepository
	Next
	'since ProcessRepository changes the current repository
	'we should switch back to the original setting
	if UBound(g_registeredRepositoryArray) > 0 then
		SwitchRepository currentServer, currentRepository
	end if
End Function

Function CreateCrossSection(ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic, szBase)
	Dim nOpenEvents, szLink, szEventsLink, szPathInfo, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic
	szPathInfo = Request.ServerVariables("PATH_INFO")
	szLink = szPathInfo & "?RepositoryPath=" & Server.URLEncode(Enc_str(g_szRepositoryPath)) 'ENG160389
	'szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	szEventsLink = szLink & "&MainPage=PortalChildrenEventFrame.asp"
	g_szView = Server.URLEncode(g_szView)
	if Len(g_szView) > 0 Then
		szEventsLink = szEventsLink & "&View=" & g_szView
	End if
	szLinkSevere = szEventsLink & "&Severity=Severe"
	szLinkWarning = szEventsLink & "&Severity=Warning"
	szLinkInformational = szEventsLink & "&Severity=Informational"
	szLinkDiagnostic = szEventsLink & "&Severity=Diagnostic"
' this needs to change
'	CreateCrossSectionHTML nSevere, nWarning, nInformational, nDiagnostic, szEventsLink
	CreateCrossSectionHTMLWithSeverityLinks nSevere, nWarning, nInformational, nDiagnostic, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic, szBase

	nOpenEvents = nSevere + nWarning + nDiagnostic + nInformational
	if nOpenEvents > g_nMaxOpenEvents Then
		g_nMaxOpenEvents = nOpenEvents
	End if
End Function

Function IsCollapsed(ByVal szServer, ByVal szRepository)
	Dim oXMLDOMDocument, oServersNode, oServerNode, bTagExists
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))
	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", UCase(szServer), "Repository", UCase(szRepository))
	bTagExists = NodeExists(oServerNode, "Collapsed")
	IsCollapsed = bTagExists
End Function

Function CreateRepositoryRowString(szRepositoryPath, nComputersDiscovered, nRunningJobs, nComputersWithSevereEvents, nOpenEvents, nSevere, nWarning, nInformational, nDiagnostic)
	Dim szLink, szComputerLink, szJobsLink, szEventsLink, szSevereEventsLink, szSevereComputerLink, bCollapsed, szServer, szRepository, szModifiedServer

	ParseRepositoryPath szRepositoryPath, szServer, szRepository

' if view is unspecified, assume master
	szLink = "portal.asp?RepositoryPath=" & Server.URLEncode(Enc_str(szRepositoryPath)) 'ENG160389 
	szComputerLink = szLink & "&MainPage=ComputerList.asp"
	szSevereComputerLink = szComputerLink & "&Severity=Severe"
	szJobsLink = szLink & "&MainPage=ParentJobList.asp"
	'szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	szEventsLink = szLink & "&MainPage=PortalChildrenEventFrame.asp"
	szSevereEventsLink = szEventsLink & "&Severity=Severe"
	szEventsLink = szEventsLink & "&Severity=ALL"
	g_szRepositoryPath = szRepositoryPath
	g_szView = ""
%>
	<TR>
		<TD class="altrow2"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="26" WIDTH="1"></TD>
		<TD scope="row" class="altrow2"  COLSPAN="2" NOWRAP>
<%
	bCollapsed = IsCollapsed(szServer, szRepository)
	szModifiedServer = Replace(szServer, "\", "\\")
	if bCollapsed = true Then
		szAlt = SC_EXPAND
		szImg = "ic_plus.gif"
		szHREF = "JavaScript:Expand('" & szModifiedServer & "', '" & szRepository & "');"
	Else
		szAlt = SC_COLLAPSE
		szImg = "ic_minus.gif"
		szHREF = "JavaScript:Collapse('" & szModifiedServer & "', '" & szRepository & "');"
	End if
%>
			<TABLE CELLSPACING=0 CELLPADDING=0 BORDER=0>
				<TR >
					<TD class="altrow2" valign="bottom">
						<A HREF="<%=szHREF%>"><IMG SRC="images/<%=szImg%>" BORDER="0" ALT="<%=szAlt%>"></IMG></a>&nbsp;
					</TD>
					<TD class="altrow2" height=22>
						<A HREF="<%=szComputerLink%>"><B><%=szRepositoryPath%></B></A>
					</TD>
				</TR>
			</TABLE>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" ALIGN="right">
			<A HREF="<%=szComputerLink%>"><B><%=nComputersDiscovered%></B></A>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" ALIGN="right">
			<A HREF="<%=szJobsLink%>"><B><%=nRunningJobs%></B></A>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" ALIGN="right">
			<A HREF="<%=szSevereComputerLink%>"><B><%=nComputersWithSevereEvents%></B></A>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" ALIGN="right">
			<A HREF="<%=szSevereEventsLink%>"><B><%=nSevere%></B></A>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" ALIGN="right">
			<A HREF="<%=szEventsLink%>"><B><%=nOpenEvents%></B></A>
		</TD>
		<TD class="alt2break">&nbsp;</TD>
		<TD class="altrow2" VALIGN="middle">			
<%
CreateCrossSection nSevere, nWarning, nInformational, nDiagnostic, szRepositoryPath
%>
		</TD>
	</TR>
<%
	g_nRowNumber = 0
End Function

Function CreateViewRowString(nViewID, szView, nComputersDiscovered, nRunningJobs, nComputersWithSevereEvents, nOpenEvents, nSevere, nWarning, nInformational, nDiagnostic)
	Dim szRowClass, szLink, szComputerLink, szJobsLink, szEventsLink, szSevereEventsLink, szSevereComputerLink

	if g_nRowNumber mod 2 = 0 Then
		szClass = "normrow"
		szBreakClass = ""
	else
		szClass = "altrow1"
		szBreakClass = "alt1break"
	End if
	g_nRowNumber = g_nRowNumber + 1

	szLink = "portal.asp?RepositoryPath=" & Server.URLEncode(Enc_str(g_szRepositoryPath)) 'ENG160389 
	szLink = szLink & "&View=" & nViewID
	szComputerLink = szLink & "&MainPage=ComputerList.asp"
	szSevereComputerLink = szComputerLink & "&Severity=Severe"
	szJobsLink = szLink & "&MainPage=ParentJobList.asp"
	'szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	szEventsLink = szLink & "&MainPage=PortalChildrenEventFrame.asp"
	szSevereEventsLink = szEventsLink & "&Severity=Severe"
	szEventsLink = szEventsLink & "&Severity=ALL"
	g_szView = nViewID
%>
<!--
	<SPAN style="display=none">
	<TR>
	<TD>
	
	</TD>
	<TD>
	<SPAN style="display=none">dsf
	</SPAN>
	</TD>
	<TR>
	</span>
-->
	<TR>
		<TD><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
		<TD WIDTH="20"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="25"></TD>
		<TD scope="row" class="<%=szClass%>" NOWRAP>&nbsp;
			<A HREF="<%=szComputerLink%>"><B><%=szView%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szComputerLink%>"><B><%=nComputersDiscovered%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szJobsLink%>"><B><%=nRunningJobs%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szSevereComputerLink%>"><B><%=nComputersWithSevereEvents%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szSevereEventsLink%>"><B><%=nSevere%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szEventsLink%>"><B><%=nOpenEvents%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" VALIGN="middle">			
	<%
	CreateCrossSection nSevere, nWarning, nInformational, nDiagnostic, szView
	%>
	</TR>
<%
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

Dim g_nMaxOpenEvents, g_nRowNumber, g_nTotalComputersDiscovered, g_nTotalRunningJobs, g_nTotalComputersWithSevereEvents, g_nTotalOpenSevereEvents, g_nTotalOpenEvents, g_szRepositoryPath, g_szView
Dim g_registeredRepositoryArray

CheckLoginStatusFromPortal
GetAppObject

g_registeredRepositoryArray = Array(Session("QDB_RuntimeMachineName") & ";" & Session("QDB_RuntimeDatabase") & ";0")
PopulateRegisteredRepositoryArray

g_nMaxOpenEvents = 0

' totals
g_nTotalComputersDiscovered = 0
g_nTotalRunningJobs = 0
g_nTotalComputersWithSevereEvents = 0
g_nTotalOpenSevereEvents = 0
g_nTotalOpenEvents = 0

if Len(Request("RepositoryPath")) > 0 or Len(Request("MainPage")) > 0 or Len(Request("Server")) > 0 Then
' A request has been made. Process it and go
	ProcessRequest()
End if
If Len(Request("submitAction")) > 0 Then
	ProcessSubmitAction()
End if

%>

<HTML>
<HEAD>
<%
if Session("portal_pollrate") > 0 Then
%>
<META HTTP-EQUIV="Refresh" Content="<%=Session("portal_pollrate")%>;URL=Portal.asp")>
<%
End if
%>
<TITLE><%=SC_WELCOME_TO_NETIQ_APPMANAGER_PORTAL%></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<SCRIPT LANGUAGE="JavaScript" SRC="./js/general.js">
</SCRIPT>
</HEAD>
<BODY LEFTMARGIN="0" TOPMARGIN="0" MARGINWIDTH="0" MARGINHEIGHT="0">

<FORM NAME="form1" method="POST" onsubmit="JavaScript:QuickFind();return false;">
<input type="hidden" name="submitAction" value="">
<input type="hidden" name="computer" value="">
<input type="hidden" name="repository" value="">
<input type="hidden" name="mainPage" value="">

<!--define the master table, in which all content lies:-->
<TABLE WIDTH="100%" CELLPADDING="6" BORDER="0">
<TR>
<%
if Session("HidePortalMenu") <> True Then
%>
<TD ALIGN="center" VALIGN="top">
<IMG SRC="images/logo_home.gif" BORDER="0" ALT="<%=SC_NETIQ%>"><BR>
	<IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="3" WIDTH="1">

	<!--define the QuickFind table:-->
	<TABLE WIDTH="180" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="8" HEIGHT="6" CLASS="quickfind"><IMG SRC="images/c_bk_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD HEIGHT="8" WIDTH="168" CLASS="quickfind"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="168"></TD>
		<TD WIDTH="8" HEIGHT="6" CLASS="quickfind"><IMG SRC="images/c_bk_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	<TR>
		<TD HEIGHT="6" CLASS="quickfind"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="1"></TD>
		<TD HEIGHT="6" CLASS="quickfind">
			<FONT SIZE=3><B><LABEL FOR="QUICKFIND_VALUE"><%=SC_QUICKFIND%>:</LABEL></B></FONT>
<!--
			<IMG SRC="images/quickfind14.gif" BORDER="0">
-->
			<BR>
			<nobr>
			<INPUT ID="QUICKFIND_VALUE" TYPE="text" SIZE="19" NAME="findvalue" VSPACE="4" HSPACE="2"> <INPUT TYPE="image" SRC="images/gobutton.gif" BORDER="0" ALT="<%=SC_QUICKFIND%>">
			</nobr>
			<BR>
			<B><LABEL FOR="CRITERIA"><%=SC_FOR%></LABEL></B>: <SELECT ID="CRITERIA" NAME="findcriteria" VSPACE="4" HSPACE> 
				<OPTION SELECTED><%=SC_SELECT_CRITERION%>:
				<OPTION>------------------------
				<OPTION><%=SC_COMPUTER%>
				<OPTION><%=SC_EVENT_ID%>
				<OPTION><%=SC_JOB_ID%>
			</SELECT><BR>
			<B><LABEL FOR="REPOSITORIES"><%=SC_ON%></LABEL></B>: <SELECT ID="REPOSITORIES" NAME="findrepositories" VSPACE="4" HSP.ACE> 
				<OPTION SELECTED><%=SC_SELECT_REPOSITORY%>:
				<OPTION>------------------------
<%
for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
	Dim szServer, szRepository
	ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
%>
	<OPTION><%=szServer & ":" & szRepository%></OPTION>
<%
Next
%>
			</SELECT>

		</TD>
		<TD HEIGHT="6" CLASS="quickfind"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="1"></TD>
	</TR>
	<TR>
		<TD WIDTH="6" HEIGHT="8" CLASS="quickfind"><IMG SRC="images/c_bk_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD HEIGHT="8" WIDTH="164" CLASS="quickfind"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="168"></TD>
		<TD WIDTH="6" HEIGHT="8" CLASS="quickfind"><IMG SRC="images/c_bk_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	<IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="7" WIDTH="1"><BR>
	
	
	<!--define the Shortcuts sidebar:-->
	<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0" WIDTH="100%">
	<TR>
		<TD WIDTH="8" HEIGHT="6"><IMG SRC="images/c_gr_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD HEIGHT="8" BGCOLOR="#AADD88"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1"></TD>
		<TD WIDTH="8" HEIGHT="6"><IMG SRC="images/c_gr_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	<TR>
		<TD HEIGHT="6" BGCOLOR="#AADD88"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="1"></TD>
		<TD HEIGHT="6" BGCOLOR="#AADD88">
			<B><%=SC_APPMANAGER_SHORTCUTS%></B><BR>
			<BLOCKQUOTE>
<%
if Len(Session("SECRIGHT_HOST_CHARTCONSOLE_RUN")) = 0 Then
Session("SECRIGHT_HOST_CHARTCONSOLE_RUN") = 1
End if
if Session("SECRIGHT_HOST_CHARTCONSOLE_RUN") = 1 and Session("SECRIGHT_CHARTCONSOLE_RUN") = 1 Then
%>
				<A HREF="Portal.asp?MainPage=AMChart.asp?CheckInstallation=1"><B><%=SC_CHARTS%><B></A></BR>
<%
End if
%>
				<A HREF="Portal.asp?MainPage=ReportBinder.asp"><B><%=SC_REPORTS%></B></a><BR>
			</BLOCKQUOTE>
			<BR>
<%
if Not OEM_RELEASE = True Then
%>
			<B><%=SC_SUPPORT_SHORTCUTS%></B><BR>
			<BLOCKQUOTE>
				<A HREF="http://www.netiq.com"><%=SC_NETIQ_HOME_PAGE%></A><BR>
				<A HREF="http://search.support.microsoft.com"><%=SC_MS_KNOWLEDGE_BASE%></A><BR>
				<A HREF="http://www.netiq.com/support/am/upgrade"><%=SC_PRODUCT_UPDATES%></A><BR>
				<A HREF="http://www.netiq.com/support/"><%=SC_NETIQ_SUPPORT_PAGE%></A><BR>
			</BLOCKQUOTE>
<%
End if
%>




		</TD>
		<TD HEIGHT="6" BGCOLOR="#AADD88"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="1"></TD>
	</TR>
	<TR>
		<TD WIDTH="6" HEIGHT="8"><IMG SRC="images/c_gr_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD HEIGHT="6" BGCOLOR="#AADD88"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1"></TD>
		<TD WIDTH="6" HEIGHT="8"><IMG SRC="images/c_gr_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>


</TD>
<%
End if
%>
<TD WIDTH="100%" VALIGN="top">

	<!-- the header area:-->

	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
<!--
	<TD>
		<IMG SRC="images/entataglance.gif" BORDER="0" HEIGHT="49" WIDTH="201">
	</TD>
-->
<!-- This might be easier to internationalize -->
	<TD NOWRAP>
	<FONT SIZE=3>
	<B>
	AppManager Web Console
	<BR>
	Enterprise-At-A-Glance
	</B>
	</FONT>
	</TD>
	<TD WIDTH="100%">&nbsp;</TD>
	<TD VALIGN="bottom">
	<!--this table defines the text-based green button:-->
	<TABLE WIDTH="132" HEIGHT="31" CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
CreateButtonTableRow "JavaScript:ShowCustomizePortalWindow();", SC_CUSTOMIZE_PORTAL
%>
	</TABLE>
	</TD>
	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
	<TD VALIGN="bottom">
	<!--this table defines the text-based green button:-->
	<TABLE WIDTH="132" HEIGHT="31" CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
CreateButtonTableRow "JavaScript:ShowConfigureRepositoryWindow();", SC_CONFIGURE_REPOSITORIES
%>
	</TABLE>
	</TD>
	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
	<TD VALIGN="bottom">
	<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
CreateButtonTableRow "JavaScript:help();", SC_HELP
%>
	</TABLE>
	</TD>
	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
	<TD VALIGN="bottom">
	<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
CreateGreenButtonTableRow "JavaScript:logout();", SC_LOGOUT
%>
	</TABLE>
	</TD>


	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
	<TD VALIGN="bottom">
		<A HREF="JavaScript:Refresh()"><IMG SRC="images/refresh.gif" BORDER="0" HEIGHT="31" WIDTH="33" ALT="<%=SC_REFRESH%>"></A>
	</TD></TR>
	</TABLE>
	<IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="3" WIDTH="1">
	
	<!--the is the At-A-Glance main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR BGCOLOR="red">
		<TD WIDTH="6"  VALIGN="top" CLASS="tablehead1"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="34" WIDTH="6"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
			<B CLASS="white"><%=SC_REPOSITORY_VIEW%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_COMPUTERS%><!--<BR><%=SC_DISCOVERED%>--></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_RUNNING%><BR><%=SC_JOBS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_COMPUTERS%><BR><%=SC_WITH_SEVERE%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_OPEN%><BR><%=SC_SEVERE_ONLY%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD scope="col" CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_OPEN%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
			<B CLASS="white"><%=SC_EVENT_CROSS_SECTION%><BR></B><SMALL CLASS="white"><%=SC_NUMBER_OF_OPEN_EVENTS_BY_SEVERITY%></SMALL>
		</TD>
		<TD WIDTH="6"  CLASS="tablehead1"  VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	<TR>
		<TD><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="28" WIDTH="1"></TD>
		<TD class="normrow" COLSPAN="2">
			<B><%=SC_TOTAL%></B>
		</TD>
		<TD></TD>
		<TD ALIGN="right">
			<B><SPAN ID="TotalComputersDiscovered">690</SPAN></B>
		</TD>
		<TD></TD>
		<TD ALIGN="right">
			<B><SPAN ID="TotalRunningJobs">2067</SPAN></B>
		</TD>
		<TD></TD>
		<TD ALIGN="right">
			<B><SPAN ID="TotalComputersWithSevereEvents">245</SPAN></B>
		</TD>
		<TD></TD>
		<TD ALIGN="right">
			<B><SPAN ID="TotalOpenSevereEvents">345</SPAN></B>
		</TD>
		<TD></TD>
		<TD ALIGN="right">
			<B><SPAN ID="TotalOpenEvents">1023</SPAN></B>
		</TD>
		<TD></TD>	
		<TD VALIGN="middle"><NOBR><SMALL>
			<IMG SRC="images/ecs_r_legend.gif" WIDTH="15" HEIGHT="12" ALT="<%=SC_SEVERE%>"> <%=SC_SEVERE%> &nbsp; 
			<IMG SRC="images/ecs_y_legend.gif" WIDTH="15" HEIGHT="12" ALT="<%=SC_WARNING%>"> <%=SC_WARNING%> &nbsp; 
			<IMG SRC="images/ecs_g_legend.gif" WIDTH="15" HEIGHT="12" ALT="<%=SC_INFORMATIONAL%>"> <%=SC_INFORMATIONAL%> &nbsp; 
			<IMG SRC="images/ecs_b_legend.gif" WIDTH="15" HEIGHT="12" ALT="<%=SC_DIAGNOSTIC%>"> <%=SC_DIAGNOSTIC%></NOBR>
		</TD>
	</TR>

<%
'CreateRepositoryRowString "Manhattan:QDB", 250, 781, 89, 367, 108, 83, 75, 97
'CreateViewRowString "NT", 60, 145, 34, 156, 37, 24, 58, 41
'CreateViewRowString "SQL", 83, 265, 26, 121, 34, 24, 38, 31
'CreateViewRowString "WMI", 156, 189, 27, 96, 45, 29, 13, 9

'CreateRepositoryRowString "PaloAlto:QDB", 360, 854, 118, 480, 151, 89, 123, 117
'CreateViewRowString "IIS", 690, 2067, 245, 145, 71, 41, 16, 19
'CreateViewRowString "NT", 690, 2067, 245, 187, 82, 47, 33, 46

'CreateRepositoryRowString "Chicago:QDB", 80, 432, 38, 246, 86, 56, 61, 43
'CreateViewRowString "NT", 690, 2067, 245, 93, 35, 24, 14, 2


CreateSummaryRows

CloseAppObject

%>
	</TABLE>
	<!-- end at-a-glance table -->
	<!-- define the table for the dials and graphs (graphs in first column ,dials in the next 5) -->
<!--
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="2" BORDER="0">
	<TR><TD VALIGN="top">
		<IMG SRC="images/graph.gif" BORDER="0" WIDTH="150" HEIGHT="91"><BR>

		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
	</TR><TR>
		<TD ALIGN="left" VALIGN="top">
		Graph Title
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
	</TR>
	<TR><TD VALIGN="top">
		<IMG SRC="images/graph.gif" BORDER="0" WIDTH="150" HEIGHT="91"><BR>

		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
		<TD ALIGN="center">
		<IMG SRC="images/dial.gif" BORDER="0" WIDTH="100" HEIGHT="85"><BR>
		</TD>
	</TR><TR>
		<TD ALIGN="left" VALIGN="top">
		Graph Title
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		<TD ALIGN="center" VALIGN="top">
		Dial Name.<BR>
		<B>Value</B> (average)
		</TD>
		</TR></TABLE>
-->
				
</TD>
</TR>
</TABLE>


</FORM>

</BODY>
</HTML>

<%
CreateCrossSectionScript
%>

<SCRIPT LANGUAGE="JavaScript">
var g_nTotalComputersDiscovered = <%=g_nTotalComputersDiscovered%>;
var g_nTotalRunningJobs = <%=g_nTotalRunningJobs%>;
var g_nTotalComputersWithSevereEvents = <%=g_nTotalComputersWithSevereEvents%>;
var g_nTotalOpenSevereEvents = <%=g_nTotalOpenSevereEvents%>;
var g_nTotalOpenEvents = <%=g_nTotalOpenEvents%>;

function Submit()
{
	alert("submitting");
}

function AdjustTotals()
{
	document.getElementById("TotalComputersDiscovered").innerHTML = g_nTotalComputersDiscovered;
	document.getElementById("TotalRunningJobs").innerHTML = g_nTotalRunningJobs;
	document.getElementById("TotalComputersWithSevereEvents").innerHTML = g_nTotalComputersWithSevereEvents;
	document.getElementById("TotalOpenSevereEvents").innerHTML = g_nTotalOpenSevereEvents;
	document.getElementById("TotalOpenEvents").innerHTML = g_nTotalOpenEvents;
}

function help()
{
	openPopupWindow("LaunchHelp.asp", 'help', 'scrollbars=yes, resizable=yes, width=810, height=600');
}

function logout()
{
	window.location.replace(new String("Login.asp?DataAction=Logoff"));
}

function Init()
{
	AdjustCrossSection();
	AdjustTotals();
}

function Refresh()
{
	window.location.replace(new String("Portal.asp"));
}

function ExpandOrCollapse(szServer, szRepository, szAction)
{
	window.document.form1.submitAction.value = szAction;
	window.document.form1.computer.value = szServer;
	window.document.form1.repository.value = szRepository;
	window.document.form1.submit();
}

function Collapse(szServer, szRepository)
{
	ExpandOrCollapse(szServer, szRepository, "Collapse")
}

function Expand(szServer, szRepository)
{
	ExpandOrCollapse(szServer, szRepository, "Expand")
}

function ShowConfigureRepositoryWindow()
{
    szUrl = 'wizards/wizard_frame.asp';
	szUrl += "?wizard_title="+escape("<%=SC_CONFIGURE_REPOSITORIES%>")+"&wizard_frame1=ConfigureRepositories.asp";
    openPopupWindow(szUrl, 'blah', 'scrollbars=yes, resizable=yes, width=500, height=350'); 
}

function ShowCustomizePortalWindow()
{
    szUrl = 'wizards/wizard_frame.asp';
	szUrl += "?wizard_title="+escape("<%=SC_CUSTOMIZE_PORTAL%>")+"&wizard_frame1=customize_portal.asp";
    openPopupWindow(szUrl, 'blah', 'scrollbars=yes, resizable=yes, width=500, height=350'); 
}

var g_szRequest, g_szServer, g_szRepository, g_szInput, g_nValue, g_mode, g_bQuerying, g_clientFrame;
InitVars();

function InitVars()
{
	//g_Exist = false;
	g_szRequest = "";
	g_szServer = "";
	g_szRepository = "";
	g_szInput = "";
	g_nValue = "";
	g_mode = "";
	g_bQuerying = false;
	g_clientFrame = 0; //topwindow=0, bottom=1
}


function Respond(szValue)
{
	if (g_bQuerying)
	{
		g_nValue = parseInt(szValue);
//alert("szValue=" + szValue);
		if (g_clientFrame == 0) //topwindow
			//window.topwindow.RespondTop(g_mode, g_szServer, g_szRepository, g_szInput, g_nValue);
			window.RespondTop(g_mode, g_szServer, g_szRepository, g_szInput, g_nValue);
//		if (g_clientFrame == 1)  //bottom
//			window.bottom.RespondBottom(g_mode, g_nValue, g_szInput);			
//		if (g_clientFrame == 2) //EventListFrame or JobListFrame
//			window.bottom.frames[0].RespondBottom(g_mode, g_nValue, g_szInput);
//		if (g_clientFrame == 3) //EventDetailsFrame or JobDetailsFrame
//			window.bottom.frames[1].RespondBottom(g_mode, g_nValue, g_szInput);
			
		InitVars();
	}
}
function ProcessExistQuery(clientFrame, mode, szRequest, szServer, szRepository, szInput)
{
//alert("processexistquery");
	InitVars();
	g_bQuerying = true;
	g_szRequest = szRequest;
	g_mode = mode;
	g_szServer = szServer;
	g_szRepository = szRepository;
	g_szInput = szInput;
	g_clientFrame = clientFrame;
	window.queryframe.location.replace(szRequest);
}

<%
CreateQuickFindHandler
%>

Init();
</SCRIPT>
<IFRAME NAME="queryframe" style="height: 0px; width: 0px" FRAMEBORDER="no">
</IFRAME>
<XML ID="oXMLDOMDocument"></XML>
