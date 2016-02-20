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

if CInt(Session("loginStatus")) = 0 Then
	Session("summary") = 1
	Response.redirect "autologinsummary.asp"
End if

Session("HelpContext") = HELP_PORTAL

Function ProcessRequest()
	Dim szRepositoryPath, szMainPage, szView, szServer, szRepository, szComputerName, nEventID, nJobID, szSeverity
	szRepositoryPath = Request("RepositoryPath")
	szView = Request("View")
	szMainPage = Request("MainPage")
	szServer = Request("Server")
	szRepository = Request("Repository")
	szComputerName = Request("ComputerName")
	nEventID = Request("EventID")
	nJobID = Request("JobID")
	szSeverity = Request("Severity")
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
		SwitchView(szView)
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
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", szServer, "Repository", szRepository)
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
		Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", szServer, "Repository", szRepository)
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
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", szServer, "Repository", szRepository)
	Set oViewsNode = GetSelectedNode(oServerNode, "Views")

'Response.write Server.HTMLEncode(oXMLDOMDocument.xml)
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
		oRunningJobsDictionary.add nViewID, nTotalRunning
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
				CreateViewRowString szView, nServerCnt, nTotalRunning, nServerWithSevereEventsCnt, nTotalOpen, nSevere, nWarning, nInfo, nDiag
			End If
		End if
		rsViews.MoveNext
	Wend
	rsViews.Close
End Function

Function CreateSummaryRows()
	Dim i, szServer, szRepository
	for i = LBound(g_registeredRepositoryArray) to UBound(g_registeredRepositoryArray)
		ParseRepositoryKey g_registeredRepositoryArray(i), szServer, szRepository
		ProcessRepository szServer, szRepository
	Next
End Function

Function CreateCrossSection(ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic)
	Dim nOpenEvents, szLink, szEventsLink, szPathInfo, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic
	szPathInfo = Request.ServerVariables("PATH_INFO")
	szLink = szPathInfo & "?RepositoryPath=" & g_szRepositoryPath
	szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	if Len(g_szView) > 0 Then
		szEventsLink = szEventsLink & "&View=" & g_szView
	End if
	szLinkSevere = szEventsLink & "&Severity=Severe"
	szLinkWarning = szEventsLink & "&Severity=Warning"
	szLinkInformational = szEventsLink & "&Severity=Informational"
	szLinkDiagnostic = szEventsLink & "&Severity=Diagnostic"
' this needs to change
'	CreateCrossSectionHTML nSevere, nWarning, nInformational, nDiagnostic, szEventsLink
	CreateCrossSectionHTMLWithSeverityLinks nSevere, nWarning, nInformational, nDiagnostic, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic

	nOpenEvents = nSevere + nWarning + nDiagnostic + nInformational
	if nOpenEvents > g_nMaxOpenEvents Then
		g_nMaxOpenEvents = nOpenEvents
	End if
End Function

Function IsCollapsed(ByVal szServer, ByVal szRepository)
	Dim oXMLDOMDocument, oServersNode, oServerNode, bTagExists
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))
	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
	Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", szServer, "Repository", szRepository)
	bTagExists = NodeExists(oServerNode, "Collapsed")
	IsCollapsed = bTagExists
End Function

Function CreateRepositoryRowString(szRepositoryPath, nComputersDiscovered, nRunningJobs, nComputersWithSevereEvents, nOpenEvents, nSevere, nWarning, nInformational, nDiagnostic)
	Dim szLink, szComputerLink, szJobsLink, szEventsLink, szSevereEventsLink, szSevereComputerLink, bCollapsed, szServer, szRepository, szModifiedServer

	ParseRepositoryPath szRepositoryPath, szServer, szRepository

' if view is unspecified, assume master
	szLink = "portal.asp?RepositoryPath=" & szRepositoryPath
	szComputerLink = szLink & "&MainPage=ComputerList.asp"
	szSevereComputerLink = szComputerLink & "&Severity=Severe"
	szJobsLink = szLink & "&MainPage=ParentJobList.asp"
	szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	szSevereEventsLink = szEventsLink & "&Severity=Severe"
	g_szRepositoryPath = szRepositoryPath
	g_szView = ""
%>
	<TR>
		<TD class="altrow2"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="26" WIDTH="1"></TD>
		<TD class="altrow2"  COLSPAN="2" NOWRAP>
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
CreateCrossSection nSevere, nWarning, nInformational, nDiagnostic
%>
		</TD>
	</TR>
<%
	g_nRowNumber = 0
End Function

Function CreateViewRowString(szView, nComputersDiscovered, nRunningJobs, nComputersWithSevereEvents, nOpenEvents, nSevere, nWarning, nInformational, nDiagnostic)
	Dim szRowClass, szLink, szComputerLink, szJobsLink, szEventsLink, szSevereEventsLink, szSevereComputerLink

	if g_nRowNumber mod 2 = 0 Then
		szClass = "normrow"
		szBreakClass = ""
	else
		szClass = "altrow1"
		szBreakClass = "alt1break"
	End if
	g_nRowNumber = g_nRowNumber + 1

	szLink = "portal.asp?RepositoryPath=" & g_szRepositoryPath
	szLink = szLink & "&View=" & szView
	szComputerLink = szLink & "&MainPage=ComputerList.asp"
	szSevereComputerLink = szComputerLink & "&Severity=Severe"
	szJobsLink = szLink & "&MainPage=ParentJobList.asp"
	szEventsLink = szLink & "&MainPage=ParentEventList.asp"
	szSevereEventsLink = szEventsLink & "&Severity=Severe"
	g_szView = szView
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
		<TD class="<%=szClass%>" NOWRAP>&nbsp;
			<A HREF="<%=szComputerLink%>"><B><%=szView%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szComputerLink%>"><B><%=nComputersDiscovered%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szJobsLink%>"><B><%=nRunningJobs%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szSevereComputerLink%>"><B><%=nComputersWithSevereEvents%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szSevereEventsLink%>"><B><%=nSevere%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szEventsLink%>"><B><%=nOpenEvents%></B></A>
		</TD>
		<TD class="<%=szClass%>"></TD>
		<TD class="<%=szClass%>" VALIGN="middle">			
	<%
	CreateCrossSection nSevere, nWarning, nInformational, nDiagnostic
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

CheckLoginStatus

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
<!--
<META HTTP-EQUIV="Refresh" Content="<%=Session("portal_pollrate")%>;URL=Portal.asp")>
-->
<%
End if
%>
<TITLE><%=SC_WELCOME_TO_NETIQ_APPMANAGER_PORTAL%></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<SCRIPT LANGUAGE="JavaScript" SRC="./js/general.js">
</SCRIPT>
</HEAD>
<BODY MARGINWIDTH="0" MARGINHEIGHT="0">

<FORM NAME="form1" method="POST" onsubmit="JavaScript:QuickFind();return false;">
<input type="hidden" name="submitAction" value="">
<input type="hidden" name="computer" value="">
<input type="hidden" name="repository" value="">
<input type="hidden" name="mainPage" value="">

<!--define the master table, in which all content lies:-->
	<!--the is the At-A-Glance main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR BGCOLOR="red">
		<TD WIDTH="6"  VALIGN="top" CLASS="tablehead1"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="34" WIDTH="6"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
			<B CLASS="white"><%=SC_REPOSITORY_VIEW%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_COMPUTERS%><BR><%=SC_DISCOVERED%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_RUNNING%><BR><%=SC_JOBS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_COMPUTERS%><BR><%=SC_WITH_SEVERE%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_OPEN%><BR><%=SC_SEVERE%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle" WIDTH="65">
			<B CLASS="white"><%=SC_OPEN%><BR><%=SC_EVENTS%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD CLASS="tablehead1" VALIGN="middle">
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
			<IMG SRC="images/ecs_r_legend.gif" WIDTH="15" HEIGHT="12"> <%=SC_SEVERE%> &nbsp; 
			<IMG SRC="images/ecs_y_legend.gif" WIDTH="15" HEIGHT="12"> <%=SC_WARNING%> &nbsp; 
			<IMG SRC="images/ecs_g_legend.gif" WIDTH="15" HEIGHT="12"> <%=SC_INFORMATIONAL%> &nbsp; 
			<IMG SRC="images/ecs_b_legend.gif" WIDTH="15" HEIGHT="12"> <%=SC_DIAGNOSTIC%></NOBR>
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
	TotalComputersDiscovered.innerHTML = g_nTotalComputersDiscovered;
	TotalRunningJobs.innerHTML = g_nTotalRunningJobs;
	TotalComputersWithSevereEvents.innerHTML = g_nTotalComputersWithSevereEvents;
	TotalOpenSevereEvents.innerHTML = g_nTotalOpenSevereEvents;
	TotalOpenEvents.innerHTML = g_nTotalOpenEvents;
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

<%
CreateQuickFindHandler
%>

Init();
</SCRIPT>
<XML ID="oXMLDOMDocument"></XML>
