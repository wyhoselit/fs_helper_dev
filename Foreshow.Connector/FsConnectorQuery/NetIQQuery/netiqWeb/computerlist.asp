<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="HelpContext.inc" -->
<!--#include File="xml.inc" -->

<%
Session("HelpContext") = HELP_COMPUTER_LIST

Function ProcessRequests()
	Dim szSubmitAction, oXMLDOMDocument, oFiltersNode, szFilterName, oFilterNode, oComputersNode
	Dim szComputer, szSeverity, nObjID, szKey, szSrc
	szSrc = Request("SRC")
	if Len(szSrc) > 0 Then
	' coming from the top menu, redirect to monitor frame if necessary
		if Session("ComputerList_Mode") = MODE_CHILDREN Then
			Response.redirect("Monitor.asp")
		End if
	Else
		Session("ComputerList_Mode") = MODE_PARENT
	End if
	if Len(Request("RootID")) > 0 Then
		Session("RootID") = Request("RootID")
	End if
	if Len(Request("sortby")) > 0 Then
		Session("resort") = true
		Session("MachineList_SortBy") = Request("sortby")
	End if
	szAction = Request("Action")
	if Len(szAction) > 0 Then
		szComputer = Request("szComputer")
		select case szAction
			case "EnableMaintenance"
				EnableMaintenanceMode(szComputer)
			case "DisableMaintenance"
				DisableMaintenanceMode(szComputer)
		End Select
	End if
		
	szSubmitAction = Request("SubmitAction")
	szComputer = Request("Computer")
	szSeverity = Request("Severity")
	nObjID = Request("ObjID")
	szFilterName = SC_CUSTOM
	
	if szSubmitAction = "EnableMaintenance" or szSubmitAction = "DisableMaintenance" Then
		if szSubmitAction = "EnableMaintenance" Then
			computerArray = split(Request("EnableActionCheckbox"), ",")
		else
			computerArray = split(Request("DisableActionCheckbox"), ",")
		End if
		if UBound(computerArray) >= 0 Then
			select case szSubmitAction
				case "EnableMaintenance"
					EnableMaintenanceModeBatch(computerArray)
				case "DisableMaintenance"
					DisableMaintenanceModeBatch(computerArray)			
			End Select
		End if
	End if
	
	if szSubmitAction = "FilterChange" Then
		szSelectedFilter = Request("FilterSelect")
		Session("CurrentComputerFilter") = szSelectedFilter
'Response.write "CurrentComputerFilter: "&szSelectedFilter
		LoadXMLComputerSettings
	End if
' this will never be called because QDB can't efficiently calculate #running jobs
'	if szSubmitAction = "FilterJobsByComputer" Then
'		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLJobFilterList"))
'		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
'		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
'		RemoveChildrenNodes(oFilterNode)
'		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
'		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
'		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
'		AppendTag oStatesNode, "Running"
'		Session("CurrentJobFilter") = szFilterName
'		Session("XMLJobFilterList") = oXMLDOMDocument.xml
'		SaveXMLJobSettings
'		LoadXMLJobSettings
'		RedirectToJobs
'	End if
	if szSubmitAction = "FilterEventsByOpenState" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "FilterEventsByComputer" Then
		FilterEventsByComputer(szComputer)
'		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
'		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
'		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
'		RemoveChildrenNodes(oFilterNode)
'		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
'		AppendTag oStatesNode, "Open"
'		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
'		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
'		Session("CurrentEventFilter") = szFilterName
'		Session("XMLEventFilterList") = oXMLDOMDocument.xml
'		SaveXMLEventSettings
'		LoadXMLEventSettings
'		RedirectToEvents
	End if
	if szSubmitAction = "FilterEventsBySeverity" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		AppendTag oSeveritiesNode, szSeverity
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "FilterEventsByComputerAndSeverity" Then
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
		Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		AppendTag oSeveritiesNode, szSeverity
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "FilterEventsByGroupAndSeverity" Then
		szKey = nObjID & ";" & szComputer
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Set oComputersNode = GetSelectedNode(oFilterNode, "Groups")
		AppendNodeWithAttribute oComputersNode, "Group", "Key", szKey
		Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		AppendTag oSeveritiesNode, szSeverity
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "FilterEventsByGroup" Then
		szKey = nObjID & ";" & szComputer
		Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
		Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
		Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szFilterName)
		RemoveChildrenNodes(oFilterNode)
		Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		AppendTag oStatesNode, "Open"
		Set oComputersNode = GetSelectedNode(oFilterNode, "Groups")
		AppendNodeWithAttribute oComputersNode, "Group", "Key", szKey
		Session("CurrentEventFilter") = szFilterName
		Session("XMLEventFilterList") = oXMLDOMDocument.xml
		SaveXMLEventSettings
		LoadXMLEventSettings
		RedirectToEvents
	End if
	if szSubmitAction = "EnableMaintenance" or szSubmitAction = "DisableMaintenance" Then
		'set maintenance mode
	End if
End Function

Function CreateRowStrings()
	Dim recordset, eventRecordset, nObjID, szName, szString1, nTypeID, nRunningJobs, nOpenEvents, nSevere, nWarning, nInformation, nDiagnostic, nRecordsProcessed, nPageSize, nStatus
	Set recordset = g_objectRecordset
	if recordset.EOF Then
		Exit Function
	End if
	recordset.AbsolutePage = Session("MachineList_AbsolutePage")
	if Session("MachineList_ShowAll") Then
		recordset.PageSize = recordset.RecordCount
		recordset.AbsolutePage = 1
	End if
	nRecordsProcessed = 0
	Do while not recordset.EOF
		nRecordsProcessed = nRecordsProcessed + 1
		if nRecordsProcessed > recordset.PageSize Then
			Exit Do
		End if
		nObjID = recordset("ObjID")
		szName = recordset("Name")
		szString1 = recordset("String1")
		nTypeID = recordset("TypeID")
		nRunningJobs = recordset("JobCount")

		nSevere = recordset("TotSevere")
		nWarning = recordset("TotWarning")
		nInformational = recordset("TotInformation")
		nDiagnostic = recordset("TotDiagnostic")
		nOpenEvents = recordset("TotOpenEvt")
		nDiscovered = recordset("Discovered")
		
		nVersID = recordset("VersID")		
		nStatus = recordset("Status")
		
		'Check for the the exception rights
		szSExRight = ""
				
		if IsArray(Session("ExceptComputerArray")) and Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 1 then
		
			Set QDB = Server.CreateObject("ADODB.Connection")
			QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
			QDB.CommandTimeout = Session("QDB_CommandTimeout")
			QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
			
			ExceptComputerArray = Session("ExceptComputerArray")
			For i = LBound(ExceptComputerArray) to UBound(ExceptComputerArray)
				if (ExceptComputerArray(i) = "7008") then
					Dim szSql	
					szSql = "select count(*) from dbo.SExRight where SExRight.MachineObjID = " & nObjID & " and SExRight.RoleID = " & Session("RoleID") & " and SExRight.RightID = " & ExceptComputerArray(i)

					Set rs = QDB.Execute(szSql)				
					
					if not rs.EOF then
					
						if cint(rs(0)) > 0 then						
							if len(szSExRight) > 0 then
								szSExRight = szSExRight & "|" & ExceptComputerArray(i)
								szName	   = szName & "|" & ExceptComputerArray(i)
							else
								szSExRight = szSExRight & ExceptComputerArray(i)
								szName = szName & "|" & ExceptComputerArray(i)
							end if
						end if
					End if
					
					Set rs = nothing
				end if
			Next
			Set QDB = nothing
		end if
		
		CreateRowString nObjID, szName, szString1, nTypeID, nRunningJobs, nOpenEvents, nSevere, nWarning, nInformational, nDiagnostic, nDiscovered, nStatus, nVersID, szSExRight
		recordset.MoveNext
	Loop
End Function

Function QuotedString(varTemp)
	If IsNull(varTemp) Then
		QuotedString = Chr(34) & Chr(34)
	Else
		QuotedString = Chr(34) & CStr(varTemp) & Chr(34)
	End If
End Function

' probably function declaration needs to have computer name
Function CreateCrossSection(ByVal szComputer, ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic, ByVal nTypeID, ByVal nObjID)
	Dim nOpenEvents, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic, szLink
	szLinkSevere		= "JavaScript:FilterEventsByComputerAndSeverity('" & szComputer & "', 'Severe')"
	szLinkWarning		= "JavaScript:FilterEventsByComputerAndSeverity('" & szComputer & "', 'Warning')"
	szLinkInformational = "JavaScript:FilterEventsByComputerAndSeverity('" & szComputer & "', 'Informational')"
	szLinkDiagnostic	= "JavaScript:FilterEventsByComputerAndSeverity('" & szComputer & "', 'Diagnostic')"

	if nTypeID = 1 Then
'		szLinkSevere		= "JavaScript:FilterEventsBySeverity('Severe')"
'		szLinkWarning		= "JavaScript:FilterEventsBySeverity('Warning')"
'		szLinkInformational = "JavaScript:FilterEventsBySeverity('Informational')"
'		szLinkDiagnostic	= "JavaScript:FilterEventsBySeverity('Diagnostic')"
		szLinkSevere		= "JavaScript:FilterEventsByGroupAndSeverity(" & nObjID & ", '" & szComputer & "', 'Severe')"
		szLinkWarning		= "JavaScript:FilterEventsByGroupAndSeverity(" & nObjID & ", '" & szComputer & "', 'Warning')"
		szLinkInformational = "JavaScript:FilterEventsByGroupAndSeverity(" & nObjID & ", '" & szComputer & "', 'Informational')"
		szLinkDiagnostic	= "JavaScript:FilterEventsByGroupAndSeverity(" & nObjID & ", '" & szComputer & "', 'Diagnostic')"
	End if

' this needs to change
'	CreateCrossSectionHTML nSevere, nWarning, nInformational, nDiagnostic, "JavaScript:EventsPage();"
	CreateCrossSectionHTMLWithSeverityLinks nSevere, nWarning, nInformational, nDiagnostic, szLinkSevere, szLinkWarning, szLinkInformational, szLinkDiagnostic, szComputer

	nOpenEvents = nSevere + nWarning + nDiagnostic + nInformational
	if nOpenEvents > g_nMaxOpenEvents Then
		g_nMaxOpenEvents = nOpenEvents
	End if
End Function

Function EnableMaintenanceMode(ByVal szComputer)
	Set appObject = GetAppObject()
	Set machObject = AppObject.Machines
	' ### SEEK TO THE RECORD 				
	colIndex = machObject.Fields.IndexFromName("Name")			
	machObject.Search colIndex, szComputer
	If NOT machObject.Error then
		machObject.SetMaintenanceMode(true)
	End if
End Function

Function DisableMaintenanceMode(ByVal szComputer)
	Set appObject = GetAppObject()
	Set machObject = AppObject.Machines
	' ### SEEK TO THE RECORD 				
	colIndex = machObject.Fields.IndexFromName("Name")			
	machObject.Search colIndex, szComputer
	If NOT machObject.Error then
		machObject.SetMaintenanceMode(false)
	End if
End Function

Function EnableMaintenanceModeBatch(ByRef computerArray)
	Set appObject = GetAppObject()
	Set machObject = AppObject.Machines
	colIndex = machObject.Fields.IndexFromName("Name")			
		
	for i = LBound(computerArray) to UBound(computerArray)
		' ### SEEK TO THE RECORD 				
		szComputer = Trim(computerArray(i))
		machObject.Search colIndex, szComputer
		If NOT machObject.Error then
			machObject.SetMaintenanceMode(true)
'Response.Write " " & computerArray(i)			
		else
'Response.Write " Error-" & computerArray(i)							
		End if
	next
	
End Function

Function DisableMaintenanceModeBatch(ByRef computerArray)
	Set appObject = GetAppObject()
	Set machObject = AppObject.Machines
	colIndex = machObject.Fields.IndexFromName("Name")			
		
	for i = LBound(computerArray) to UBound(computerArray)
		' ### SEEK TO THE RECORD 				
		szComputer = Trim(computerArray(i))
		machObject.Search colIndex, szComputer
		If NOT machObject.Error then
			machObject.SetMaintenanceMode(false)
'Response.Write " " & computerArray(i)			
		else
'Response.Write " Error-" & computerArray(i)							
		End if
	next
End Function

Function IsStartMaintenanceAllowed(ByVal nStatus, ByVal nTypeID, ByVal nDiscovered, ByVal nVersID)
	Dim bRetVal
	bRetVal = false
	MC_MACHINE_BLACKOUT = &H00004000
	'must verify agent version supports maintenance mode	
	'must verify that this is a machine
	'must verify that this is not cluster nTypeID = 17 or nTypeID = 18
	if nDiscovered <> 0 and ((nTypeID = 2 and nVersID >= 2) or (nTypeID = 16 and nVersID >= 4)) Then
		if nStatus and MC_MACHINE_BLACKOUT Then
			bRetVal = false
		else
			bRetVal = true
		End if
	End if
	IsStartMaintenanceAllowed = bRetVal
End Function

Function IsStopMaintenanceAllowed(ByVal nStatus, ByVal nTypeID, ByVal nDiscovered, ByVal nVersID)
	Dim bRetVal
	bRetVal = false
	MC_MACHINE_BLACKOUT = &H00004000
	'must verify agent version supports maintenance mode
	'must verify that this is a machine
	'must verify that this is not cluster nTypeID = 17 or nTypeID = 18
	if nDiscovered <> 0 and ((nTypeID = 2 and nVersID >= 2) or (nTypeID = 16 and nVersID >= 4)) Then
		if nStatus and MC_MACHINE_BLACKOUT Then
			bRetVal = true
		else
			bRetVal = false
		End if
	End if	
	IsStopMaintenanceAllowed = bRetVal
End Function

Function CreateRowString(ByVal nObjID, ByVal szMachine, ByVal szDescription, ByVal nTypeID, ByVal nRunningJobs, ByVal nOpenEvents, ByVal nSevere, ByVal nWarning, ByVal nInformational, ByVal nDiagnostic, ByVal nDiscovered, ByVal nStatus, ByVal nVersID, byval szSExRight)
	Dim szImage, szClass, szObjectLink, szPathInfo, bDiscovered, szAlt, szActionGraphic, szScriptAction, szActionClass, szActionAlt, szActionName	
	Dim pos
	pos=InStr(szMachine,"|")
	
	szActionGraphic = ""
	szScriptAction = ""
	szActionAlt = ""	
	szActionName = ""
	'check for maint mode permission
	if Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 1 Then
		if IsStartMaintenanceAllowed(nStatus, nTypeID, nDiscovered, nVersID) Then
			szActionGraphic = "images/ic_enable.gif"
			szScriptAction = "EnableMaintenance"
			szActionAlt = SC_START_MAINTENANCE_MODE
			szActionName = "EnableActionCheckbox"
		End if
		If IsStopMaintenanceAllowed(nStatus, nTypeID, nDiscovered, nVersID) then
			szActionGraphic = "images/ic_disable.gif"
			szScriptAction = "DisableMaintenance"
			szActionAlt = SC_STOP_MAINTENANCE_MODE
			szActionName = "DisableActionCheckbox"
		End if
		if Len(szScriptAction) > 0 Then
			g_bHasActionItem = true
			szScriptAction = "JavaScript:" & szScriptAction & "('" & szMachine & "');"
		End if
	End if
	
	If pos>0 Then
	szMachine = Mid(szMachine,1,pos-1)
	End if
	
	szPathInfo = Request.ServerVariables("PATH_INFO")
	szAlt = szMachine & " " & SC_DETAILS
	if nTypeID = 1 Then
		szDescription = SC_COMPUTER_GROUP
		szImage = "ic_plus"
		szObjectLink = szPathInfo & "?RootID=" & nObjID
		szAlt = SC_EXPAND & " " & szMachine
	elseif nStatus and &H80000000 Then
		szImage = "unix"
		szObjectLink = "ComputerDetailsFrame.asp?ObjID="&nObjID& "&RootSrvObjID=" & nObjID
	else
		szImage = "ic_comp"
		szObjectLink = "ComputerDetailsFrame.asp?ObjID="&nObjID& "&RootSrvObjID=" & nObjID
	End if
	bDiscovered = True
	if nDiscovered = 0 and (nTypeID = 2 or nTypeID = 16 or nTypeID = 17 or nTypeID = 18) Then
		szDescription = SC_NOT_DISCOVERED
		bDiscovered = false
		if nTypeID = 16 or nTypeID = 18 Then
			szImage = "unix_off"
		else ' nTypeID = 2 or nTypeID = 17
			szImage = "ic_comp_off"
		End if
	End if
	
	'TODO: need to handle sched_maintmode ks as well
	MC_MACHINE_BLACKOUT = &H00004000
	MC_MACHINE_SCHED_MACHINE_MAINT = &H00000100
	MC_MACHINE_SCHED_SERVER_MAINT = &H00000200

	if (nStatus and MC_MACHINE_BLACKOUT) or (nStatus and MC_MACHINE_SCHED_MACHINE_MAINT) Then
		szImage = "ic_comp_maintenance"
	else
		if (nStatus and MC_MACHINE_SCHED_SERVER_MAINT) 	Then
			szImage = "ic_comp_clock"
		End if
	End if
	szImage = "images/" & szImage & ".gif"
	if (g_nTableRow mod 2) = 0 Then
		szClass = "normrow"
	else
		szClass = "altrow1"
	End if
	szActionClass = "altrow1"
	szFirstClass = szClass
	szLastClass = szActionClass	
	'szActionClass = szClass
	g_nTableRow = g_nTableRow + 1
%>
	<TR>
		<TD scope="row" class="<%=szClass%>"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
		<TD class="<%=szClass%>" VALIGN="middle" ALIGN="left">
<%
if bDiscovered Then
%>
		<A HREF="<%=szObjectLink%>">
<%
End if
%>
		<IMG SRC="<%=szImage%>" BORDER="0" HEIGHT="17" WIDTH="17" ALT="<%=szAlt%>" TITLE="<%=szAlt%>">
<%
if bDiscovered Then
%>
		</A>
<%
End if
%>
		</TD>
		<TD class="<%=szClass%>" ALIGN="left">
<%
	if bDiscovered Then
%>
			<A HREF="<%=szObjectLink%>">
<%
	End if
%>
			<B><%=CheckLtGt(szMachine)%></B>
<%
	if bDiscovered Then
%>
			</A>
<%
	End if
%>

		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>">
			<B><%=CheckVar(szDescription)%></B>
			
		</TD>
<%
	if false Then
%>
		<TD class="<%=szClass%>">&nbsp;</TD>

		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="JavaScript:FilterJobsByComputer('<%=szMachine%>');">
			<B><%=nRunningJobs%></B>
			</A>
		</TD>
<%
	End if
%>
<%
	if nTypeID = 1 Then
'		szLink = "JavaScript:FilterEventsByOpenState();"
		szLink = "JavaScript:FilterEventsByGroup(" & nObjID & ", '" & szMachine & "');"
	Else
		szLink = "JavaScript:FilterEventsByComputer('" & szMachine & "');"
	End if
%>
		<TD class="<%=szClass%>">&nbsp;</TD>


		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szLink%>" TITLE="<%=SC_VIEW_OPEN_EVENTS_ON & " " & szMachine%>"><B><%=nOpenEvents%></B></A>
		</TD>

		<TD class="<%=szClass%>">&nbsp;</TD>	
		<TD class="<%=szClass%>">

<%
CreateCrossSection szMachine, nSevere, nWarning, nInformational, nDiagnostic, nTypeID, nObjID
%>
		</TD>
		
		<TD class="<%=szClass%>">&nbsp;&nbsp;</TD>
		<TD class="<%=szClass%>" WIDTH="28">
<%
	if Len(szActionGraphic) > 0 and Len(szScriptAction) > 0 Then
%>
			<A class="hotlink" href="<%=szScriptAction%>"><IMG SRC="<%=szActionGraphic%>" HEIGHT="17" WIDTH="17" HSPACE="1" BORDER="0" ALT="<%=szActionAlt%>" TITLE="<%=szActionAlt%>"></A>
<%
	Else
%>
		&nbsp;
<%		
	End if
%>
		</TD>
		
<%
szNewMachine = szMachine
if Len(szScriptAction) > 0 and len(szSExRight) > 0 then
szNewMachine = szMachine & "|" & szSExRight
end if
if Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 1 and Len(szScriptAction) > 0 Then
'ONLY DISPLAY CKBOX IF START OR STOP IS ALLOWED
%>
		<TD class="<%=szActionClass%>" ALIGN="right" VALIGN="middle" WIDTH="19">
		<INPUT id="<%=szNewMachine%>" name="<%=szActionName%>" TYPE="checkbox" ALIGN="right" value="<%=szMachine%>">
		</TD>
		<TD class="<%=szLastClass%>">&nbsp;</TD>
<%
Else
%>
		<TD class="<%=szClass%>" ALIGN="right" VALIGN="middle" WIDTH="19">
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
				
	</TR>
<%
End Function

Function CreateBreadCrumb()
	Dim recordset, nObjID, szBreadCrumb, szLevelUp, szName
	nObjID = Session("RootID")
	Set recordset = ObjectNameRecordset(nObjID)
	szBreadCrumb = "<B>" & CheckLtGt(recordset("Name")) & "</B>"
	recordset.Close
	do
		Set recordset = ParentObjectRecordset(Session("currentViewID"), nObjID)
		if recordset.EOF Then
			recordset.Close
			Exit Do
		End if
		nObjID = recordset("ObjID")
		szName = CheckLtGt(recordset("Name"))
		szLevelUp = "<a href=""computerlist.asp?RootID=" & nObjID & """><B>"
		szLevelUp = szLevelUp & szName
		szLevelUp = szLevelUp & "</B></a> "
		szLevelUp = szLevelUp & "<IMG SRC=""images/breadcrumbarrow.gif"">"
		szBreadCrumb = szLevelUp & szBreadCrumb
		recordset.Close
	Loop
	Response.write szBreadCrumb
End Function

Function CreateComputersDiscoveredCount()
	Dim recordset, nCount
	Set recordset = FetchServerCntByViewIDRecordset(Session("currentViewID"))
	nCount = recordset(0)
	Response.write nCount
End Function

Function IsAddComputersAllowed()
	Dim recordset, nViewID, nMapID
	nViewID = Session("currentViewID")
	if nViewID = 0 Then
		IsAddComputersAllowed = True
		Exit Function
	End if
	Set recordset = MapIDRecordset(nViewID)
	nMapID = recordset("MapID")
	recordset.Close
	if nMapID = 0 Then
		IsAddComputersAllowed = True
		Exit Function
	End if
	IsAddComputersAllowed = False
End Function

Function IsDynamicView(ByVal szViewName)
	Dim szView, firstChar, lastChar

	szView = Trim(szViewName)
	
	'check to see if the view name is enclosed in curly brackets
	firstChar = Left(szView, 1)
	lastChar = Right(szView, 1)
	if firstChar = Chr(123) and lastChar = Chr(125) Then
		IsDynamicView = TRUE
		Exit Function
	End if
	IsDynamicView = FALSE
End Function

Function CheckView()
	Dim recordset, nViewID, bEOF
	nViewID = Session("currentViewID")
	Set recordset = ViewRecordset(nViewID)
	bEOF = recordset.EOF
	recordset.Close
	if not bEOF Then
		Exit Function
	End if
	SwitchView ""
' The view no longer exists.  Refresh the parent frame
%>
<SCRIPT LANGUAGE="javascript">
window.parent.location = new String(window.parent.location);
</SCRIPT>
<%
Response.end
End Function

CheckLoginStatus
Session("MainPage") = "ComputerList.asp"

Dim g_nTableRow, g_nMaxOpenEvents, g_objectRecordset, g_nPageCount, g_bHasActionItem
g_bHasActionItem = false
g_nTableRow = 0
g_nMaxOpenEvents = 0

' Make sure the view still exists (it may have been deleted)
CheckView()

' Defaults
if Len(Session("rsmachineObject_AbsolutePage")) = 0 Then
	Session("rsmachineObject_AbsolutePage") = 1
End if
if Len(Session("rsmachineObject_PageSize")) = 0 Then
	Session("rsmachineObject_PageSize") = 10
End if
if Len(Session("MachineList_sortby")) = 0 Then
	Session("MachineList_sortby") = "Name"
End if
if Len(Session("currentViewID")) = 0 Then
	Session("currentViewID") = 0
End if
if Len(Session("topLevel_rootID")) = 0 Then
	Set recordset = RootIDRecordset(Session("currentViewID"))
	Response.write "<BR> setting new rootid"
	Session("topLevel_rootID") = recordset("ObjID")
	recordset.close
End if
if Len(Session("RootID")) = 0 Then
	Session("RootID") = Session("topLevel_rootID")
End if
if Len(Session("FlatList")) = 0 Then
	Session("FlatList") = 1
End if

' Requests
ProcessRequests

Function CheckGroupExists()
	Dim oRecordset
	Dim bEOF
	Set oRecordset = ObjectExistsRecordset(Session("RootID"))
	bEOF = oRecordset.EOF
	oRecordset.Close
	if not bEOF Then
		Exit Function
	End if
	Set oRecordset = RootIDRecordset(Session("currentViewID"))
	Session("RootID") = oRecordset("ObjID")
	oRecordset.Close
End Function

function ProcessComputerListPageRequest()
	Dim rsPagingMove
	rsPagingMove = Request("rsPagingMove")
	select case rsPagingMove
			Case "FlatList"
				Session("FlatList") = 2
			Case "GroupHierarchy"
				Session("FlatList") = 1
		End Select

End Function

'Set g_objectRecordset = ObjectRecordset(Session("currentViewID"), Session("RootID"), Session("MachineList_sortby"))
CheckGroupExists()
g_nPageCount = Session("machinelist_pagesize")
'g_nAbsolutePage = NavigationBarInit("MachineList_AbsolutePage", g_nPageCount)
ProcessComputerListPageRequest()

Set g_objectRecordset = ComputerListRecordset(Session("currentViewID"), Session("RootID"), Session("MachineList_sortby"))
g_objectRecordset.PageSize = Session("machinelist_pagesize")

'g_objectRecordset.MoveNext

g_nPageCount = g_objectRecordset.PageCount
if Session("MachineList_AbsolutePage") > g_nPageCount Then
	Session("MachineList_AbsolutePage") = g_nPageCount
End if
g_nAbsolutePage = NavigationBarInit("MachineList_AbsolutePage", g_nPageCount)

%>
<HTML>
<HEAD>
	<%
	' setup automatic polling for this page
	if (Session("machinelist_pollrate") > 0) then						
		Response.Write("<META HTTP-EQUIV=" & QuotedString("Refresh") & " Content=" & QuotedString(Session("machinelist_pollrate") & ";URL=Computerlist.asp") & ">")
	end if
	%>

<TITLE></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<%
'g_nAbsolutePage = NavigationBarInit("MachineList_AbsolutePage", g_nPageCount)
%>
<SCRIPT LANGUAGE="JavaScript" SRC="js/general.js"></SCRIPT>
</HEAD>
<BODY onload="javascript:body_onload();">
<FORM NAME="form1" action="ComputerList.asp">
<INPUT TYPE="Hidden" NAME="submitAction" value=""></INPUT>
<INPUT TYPE="Hidden" NAME="Computer" value=""></INPUT>
<INPUT TYPE="Hidden" NAME="Severity" value=""></INPUT>
<INPUT TYPE="Hidden" NAME="ObjID" value=""></INPUT>
	<!-- the header area:-->

	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR><TD VALIGN="middle" WIDTH="100%">
		<%CreateBreadCrumb%><BR>
		<B CLASS="reallyBig"><%=SC_COMPUTERS%></B> 

			&nbsp; <%=SC_FILTERED_BY%>: 			
				<SELECT NAME="FilterSelect" ONCHANGE="Filter(this);" VSPACE="4" HSPACE> 
					<OPTION><%=SC_EDIT_FILTERS%>
					<OPTION>-----------------
<%=GenerateComputerFilterSelectOptions()%>
				</SELECT>

				<BR>
		<%=SC_TOTAL_SERVERS_DISCOVERED%>: <B><%CreateComputersDiscoveredCount%></B><BR>
<a href="monitor.asp"><b><%=SC_MONITOR_COMPUTERS_WITH_EVENTS%></b></a>
		&nbsp;
	
		
	</TD>
	<TD VALIGN="bottom">
	<!--this table defines the text-based green buttons:-->
		<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
bIsDynamicView = IsDynamicView(Session("currentViewName"))
if Session("SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP") = 1 and NOT bIsDynamicView Then
CreateButtonTableRow "JavaScript:ShowMoveGroupWindow();", SC_MOVE_COMPUTERS_GROUPS
End if
%>
		<TR><TD HEIGHT="4"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="4" WIDTH="1"></TD></TR>
<%
if (Session("SECRIGHT_TREEVIEW_DELETEMACHINE") = 1 or Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP") = 1) and NOT bIsDynamicView Then
CreateButtonTableRow "JavaScript:ShowDeleteWindow();", SC_DELETE_COMPUTERS_GROUPS
End if
%>
		</TABLE>
	</TD>

	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>

	<TD VALIGN="bottom">
	<!--this table defines the text-based green buttons:-->
		<TABLE WIDTH="132" CELLPADDING="0" CELLSPACING="0" BORDER="0">
<% 
if IsAddComputersAllowed() and Session("SECRIGHT_TREEVIEW_ADDMACHINE") = 1 and NOT bIsDynamicView Then
CreateButtonTableRow "JavaScript:ShowBrowseWindow();", SC_ADD_COMPUTERS
%>

		<TR><TD HEIGHT="4"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="4" WIDTH="1"></TD></TR>
<%
End if
if Session("SECRIGHT_TREEVIEW_ADDMACHINEGROUP") = 1 and NOT bIsDynamicView Then
CreateButtonTableRow "JavaScript:ShowCreateGroupWindow();", SC_ADD_GROUPS
End if
%>
		</TABLE>
	</TD>
	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
	<TD VALIGN="bottom">
		<A class="hotlink" ONCLICK="JavaScript:Refresh();"><IMG SRC="images/refresh.gif" BORDER="0" HEIGHT="31" WIDTH="33" ALT="<%=SC_REFRESH%>" TITLE="<%=SC_REFRESH%>"></A>
	</TD></TR>
	</TABLE>

<IMG SRC="images/clear_dot.gif" WIDTH="1" HEIGHT="4">

<!--the is the main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead1" HEIGHT="28"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="20" WIDTH="6"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
<%
CreateColumnHeaderLink "MachineList_SortBy", "Name", SC_COMPUTER_GROUP_NAME
%>
<!--
			<A HREF="#" ><B CLASS="black">Computer/Group Name</B> <IMG SRC="images/sort_down_bl.gif" width="9" HEIGHT="9" BORDER="0"></A>
-->
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink "MachineList_SortBy", "String1", SC_DESCRIPTION
%>
<!--
			<B><A HREF="#" CLASS="white">Description</A></B>
-->
		</TD>	
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle"><NOBR>
<%
'If Session("machinelist_jobcount") Then
if False Then
	CreateColumnHeaderLink "MachineList_SortBy", "JobCount", SC_RUNNING_JOBS
%>
<!--
			<B><A HREF="#" CLASS="white">Running Jobs</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle"><NOBR>
<%
End If

'Session("machinelist_eventcount") = false

'If Session("machinelist_eventcount") Then
if True Then
	CreateColumnHeaderLink "MachineList_SortBy", "TotOpenEvt", SC_OPEN_EVENTS
%>
<!--
			<B><A HREF="#" CLASS="white">Open Events</A></B>
			<B>Open Events</B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
End If
CreateColumnHeaderLink "MachineList_SortBy", "TotSevere", SC_EVENT_CROSS_SECTION
%>
<!--
			<B><A HREF="#" CLASS="white">Event Cross-Section</A></B>
			<B>Event Cross-Section</B>
-->
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		
		<TD COLSPAN=2 scope="col" CLASS="tablehead1" VALIGN="middle">
<%
'CreateColumnHeaderLink g_szSortBy, "Occurrence", SC_COUNT
%>
<!--
			<B><A HREF="#" CLASS="white">Actions</A></B>
-->
			<B CLASS="white"><%=SC_ACTIONS%></B>
		</TD>
		
		<TD CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>

<%
'szAbsolutePageName = "MachineList_AbsolutePage"
'g_nAbsolutePage = ProcessPageRequest(szAbsolutePageName, g_nPageCount)
CreateRowStrings
%>
<TR>
<TD COLSPAN="100%">
<%

CreateNavigationBarHelper g_nAbsolutePage, g_nPageCount, Session("FlatList")
%>
</TD>
</TR>

<%
if Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 1 and g_bHasActionItem Then
%>
<TR>
<TD COLSPAN="100%" align="right">
<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD CLASS="normrow" VALIGN="middle" COLSPAN="10">
			<B CLASS="white">Page 1 of 8
		</TD>		
		<TD CLASS="altrow1" VALIGN="bottom" ALIGN="left"><IMG SRC="images/c_gy_bl.gif" BORDEr="0"></TD>
		<TD CLASS="altrow1" VALIGN="top" ALIGN="center" COLSPAN="8">
			<TABLE>
			<TR>
<%
if Session("SECRIGHT_TREEVIEW_MAINTENANCEMODE") = 1 Then
%>
			<TD WIDTH="28">
			<A HREF="JavaScript:EnableMaintenanceSelected();" TITLE="<%=SC_START_MAINTENANCE_MODE_ON_SELECTED_MACHINES%>">
			<IMG SRC="images/ic_g_enable.gif" BORDER="0" VALIGN="middle" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:EnableMaintenanceSelected();" TITLE="<%=SC_START_MAINTENANCE_MODE_ON_SELECTED_MACHINES%>">
			<B><%=SC_START_MAINTENANCE_MODE%></B>
			</A>
			 &nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
			<TD WIDTH="28">
			<A HREF="JavaScript:DisableMaintenanceSelected();" TITLE="<%=SC_STOP_MAINTENANCE_MODE_ON_SELECTED_MACHINES%>">
			<IMG SRC="images/ic_g_disable.gif" BORDER="0" VALIGN="middle" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:DisableMaintenanceSelected();" TITLE="<%=SC_STOP_MAINTENANCE_MODE_ON_SELECTED_MACHINES%>">
			<B><%=SC_STOP_MAINTENANCE_MODE%></B></A>
				&nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
<%
End if
%>
		</TR>
			</TABLE>							
		</TD>
		<TD WIDTH="6"  CLASS="altrow1" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_gy_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	</TD>
<%
End if
%>
	</TR>


</TABLE>
</form>
</BODY>
</HTML>
<%
CreateCrossSectionScript
%>
<SCRIPT LANGUAGE="JavaScript" SRC="js/general.js">
</script>

<SCRIPT LANGUAGE="JavaScript">
var g_szLocation = "ComputerList.asp"
var g_nSelectedFilterIndex;

function EnableMaintenance(szComputer)
{
//alert("EnableMaintenance" + szComputer);

	if (szComputer.match("7008") == "7008")
	{
		var pos;
		pos = szComputer.indexOf("|");
		szComputer = szComputer.substring(0,pos);
		alert("<%=SC_MAINTENANCE_MODE_DENAIED_TO_ENABLE_MAINTENANCEMODE%>" + szComputer);
		return;
	}
	//alert("enabled")
	var szLocation;
	szLocation = g_szLocation
	szLocation = szLocation + "?Action=EnableMaintenance&szComputer=" + szComputer;
	window.location.replace(new String(szLocation));
}

function DisableMaintenance(szComputer)
{
//alert("DisableMaintenance" + szComputer);
	var szLocation;
	szLocation = g_szLocation;
	szLocation = szLocation + "?Action=DisableMaintenance&szComputer=" + szComputer;
	window.location.replace(new String(szLocation));
}

function EnableMaintenanceSelected()
{
//alert("EnableMaintenanceSelected");
	var bSomethingIsChecked;
	bSomethingIsChecked = EnableActionIsChecked();
	if (!bSomethingIsChecked)
	{
		if (DisableActionIsChecked())
			alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_COMPUTER_THAT_IS_NOT_CURRENTLY_IN_MAINTENANCEMODE%>");
		else
			alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_COMPUTER_TO_ENABLE_MAINTENANCEMODE%>");
		return;
	}
	if(IsAllSelectedAllowed(true)==0)
	{
		document.form1.submitAction.value = "EnableMaintenance";
		document.form1.submit();
	}
}

function DisableMaintenanceSelected()
{
//alert("DisableMaintenanceSelected");
	var bSomethingIsChecked;
	bSomethingIsChecked = DisableActionIsChecked();
	if (!bSomethingIsChecked)
	{
		if (EnableActionIsChecked())
			alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_COMPUTER_THAT_IS_CURRENTLY_IN_MAINTENANCEMODE%>");
		else
			alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_COMPUTER_TO_DISABLE_MAINTENANCEMODE%>");
		return;
	}
	if(IsAllSelectedAllowed(false) == 0)
	{
		document.form1.submitAction.value = "DisableMaintenance";
		document.form1.submit();
	}
}

//Returns:
//0: Operation allowed to all the selected jobs
//1: Operation fails for some of the selected jobs
function IsAllSelectedAllowed(bEnable)
{
	//Find the list of jobs for whcih user doesn't have permission
	var nLength, sComps, nRc;
	sComps = "";
	nRc = 0;
	if (bEnable)
	{
		nLength = document.form1.EnableActionCheckbox.length;
		
		if (isNaN(nLength))
		{
			if (document.form1.EnableActionCheckbox.checked)
			{
				nStatus = document.form1.EnableActionCheckbox.id;			
				if (nStatus.match("7008") == "7008")
				{
					nRc = 1;
					sComps = document.form1.EnableActionCheckbox.value;
				}
			}
		}
		else
		{
			for (i = 0; i < nLength; i++)
			{
				if (document.form1.EnableActionCheckbox[i].checked)
				{
					var sID = document.form1.EnableActionCheckbox[i].id;
					if (sID.match("7008") == "7008")
					{
						nRc = 1;
						if (sComps.length > 0)
						{
							sComps = sComps + ", " + document.form1.EnableActionCheckbox[i].value;
						}
						else
						{
							sComps = document.form1.EnableActionCheckbox[i].value;
						}
					}
				}
			}
		}	
		
		if (nRc == 1)
		{
			alert("<%=SC_MAINTENANCE_MODE_DENAIED_TO_ENABLE_MAINTENANCEMODE%>" + sComps);
		}
	}
	else
	{
		nLength = document.form1.DisableActionCheckbox.length;
		if (isNaN(nLength))
		{
			if (document.form1.DisableActionCheckbox.checked)
			{
				nStatus = document.form1.DisableActionCheckbox.id;			
				if (nStatus.match("7008") == "7008")
				{
					nRc = 1;
					sComps = document.form1.DisableActionCheckbox.value;
				}
			}
		}
		else
		{
			for (i = 0; i < nLength; i++)
			{
				if (document.form1.DisableActionCheckbox[i].checked)
				{
					var sID = document.form1.DisableActionCheckbox[i].id;
					if (sID.match("7008") == "7008")
					{
						nRc = 1;
						if (sComps.length > 0)
						{
							sComps = sComps + ", " + document.form1.DisableActionCheckbox[i].value;
						}
						else
						{
							sComps = document.form1.DisableActionCheckbox[i].value;
						}
					}
				}
			}
		}	
		
		if (nRc == 1)
		{
			alert("<%=SC_MAINTENANCE_MODE_DENAIED_TO_DISABLE_MAINTENANCEMODE%>" + sComps);
		}
	}
	
	return nRc;
}

function EnableActionIsChecked()
{
	var bSomethingIsChecked, nLength;
	bSomethingIsChecked = false;
	try
	{
		nLength = document.form1.EnableActionCheckbox.length;
	}
	catch(e) 
	{
		return false;
	}
	if (isNaN(nLength))
	{
		if (document.form1.EnableActionCheckbox.checked)
		{
			bSomethingIsChecked = true;
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.EnableActionCheckbox[i].checked) 
			{
				bSomethingIsChecked = true;
				break;
			}	
		}
	}
	return bSomethingIsChecked;
}

function DisableActionIsChecked()
{
	var bSomethingIsChecked, nLength;
	bSomethingIsChecked = false;
	try
	{
		nLength = document.form1.DisableActionCheckbox.length;
	}
	catch(e) 
	{
		return false;
	}
	if (isNaN(nLength))
	{
		if (document.form1.DisableActionCheckbox.checked)
		{
			bSomethingIsChecked = true;
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.DisableActionCheckbox[i].checked) 
			{
				bSomethingIsChecked = true;
				break;
			}	
		}
	}
	return bSomethingIsChecked;
}

function ShowBrowseWindow()
{
    szUrl = 'wizards/wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_ADD_COMPUTER_WIZARD%>")+"&wizard_frame1=add_machine_wizard.asp";
    openPopupWindow(szUrl, 'add_machine_wizard', 'scrollbars=yes, resizable=yes, width=500, height=350'); 
}

function ShowCreateGroupWindow()
{
    szUrl = 'wizards/wizard_frame.asp'
    szUrl += "?wizard_title="+escape("<%=SC_CREATE_GROUP_WIZARD%>")+"&wizard_frame1=manipulate_groups.asp";
    openPopupWindow(szUrl, 'Wizard', 'scrollbars=yes, resizable=yes, width=550, height=450');
}

function ShowMoveGroupWindow()
{
    szUrl = 'wizards/wizard_frame.asp'
    szUrl += "?wizard_title="+escape("<%=SC_MOVE_COMPUTERS_AND_GROUPS_WIZARD%>")+"&wizard_frame1=move_machine_and_group.asp";
    openPopupWindow(szUrl, 'Wizard', 'scrollbars=yes, resizable=yes, width=600, height=400');
}

function ShowDeleteWindow()
{
    szUrl = 'wizards/wizard_frame.asp'
    szUrl += "?wizard_title="+escape("<%=SC_DELETE_COMPUTERS_AND_GROUPS_WIZARD%>")+"&wizard_frame1=delete_machine_and_group.asp";
    openPopupWindow(szUrl, 'Wizard', 'scrollbars=yes, resizable=yes, width=600, height=450');
}

function Refresh()
{
	window.location.replace(new String(g_szLocation));
	//window.location.replace(new String(window.location));
}

function ShowEditFilterWindow()
{
	var szUrl;
	szUrl = 'wizards/wizard_frame.asp';
	szUrl += "?wizard_title="+escape("<%=SC_EDIT_COMPUTER_FILTERS%>")+"&wizard_frame1=Computer_Filter.asp";
	openPopupWindow(szUrl, 'filter_wizard', 'scrollbars=yes, resizable=yes, width=500, height=350');
}

function Filter(oSelect)
{
	//nn6 compliance
	//oSelect = window.event.srcElement;
	//oSelect = document.form1.FilterSelect;
	nSelectedIndex = oSelect.selectedIndex;	
	if (nSelectedIndex <= 1)
	{
		ShowEditFilterWindow();
		oSelect.selectedIndex = g_nSelectedFilterIndex;
		return true;
	}
	document.form1.submitAction.value = "FilterChange";
	window.document.form1.submit();
}

function FilterJobsByComputer(szComputer)
{
	window.document.form1.submitAction.value = "FilterJobsByComputer";
	window.document.form1.Computer.value = szComputer;
	window.document.form1.submit();
}

function FilterEventsByComputer(szComputer)
{
	window.document.form1.submitAction.value = "FilterEventsByComputer";
	window.document.form1.Computer.value = szComputer;
	window.document.form1.submit();
}

function FilterEventsByGroup(nObjID, szComputer)
{
	window.document.form1.submitAction.value = "FilterEventsByGroup";
	window.document.form1.ObjID.value = nObjID;
	window.document.form1.Computer.value = szComputer;
	window.document.form1.submit();
}

function FilterEventsBySeverity(szSeverity)
{
	window.document.form1.submitAction.value = "FilterEventsBySeverity";
	window.document.form1.Severity.value = szSeverity;
	window.document.form1.submit();
}

function FilterEventsByComputerAndSeverity(szComputer, szSeverity)
{
	window.document.form1.submitAction.value = "FilterEventsByComputerAndSeverity";
	window.document.form1.Computer.value = szComputer;
	window.document.form1.Severity.value = szSeverity
	window.document.form1.submit();
}

function FilterEventsByGroupAndSeverity(nObjID, szComputer, szSeverity)
{
	window.document.form1.submitAction.value = "FilterEventsByGroupAndSeverity";
	window.document.form1.ObjID.value = nObjID;
	window.document.form1.Computer.value = szComputer;
	window.document.form1.Severity.value = szSeverity
	window.document.form1.submit();
}

function FilterEventsByOpenState()
{
	window.document.form1.submitAction.value = "FilterEventsByOpenState";
	window.document.form1.submit();
}

function body_onload()
{
	Init();
}

function Init()
{
	AdjustCrossSection();
	try
	{
		window.top.topwindow.SwitchColors("computers");
	}
	catch (e)
	{
	}
	//nn6 compatability
	oSelect = document.getElementsByTagName("SELECT")[0];
	if (oSelect != null)
	{
		g_nSelectedFilterIndex = oSelect.selectedIndex;
	}
}

//Init();
</SCRIPT>




























