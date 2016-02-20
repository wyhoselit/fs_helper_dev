<!--#include File=../Resources.inc -->
<!--#include File=../netiqole.inc -->
<!--#include File=../adofunctions.inc-->
<!--#include File=../sqlquery.inc -->
<!--#include File=../cachedrecordset.inc -->
<!--#include File=../genericfunctions.inc -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
CheckLoginStatusFromWizardFrame()
nCurrentVersID = Session("jobprop_nCurrentVersID")
bUnix = isUnixKS(Session("jobprop_ksstatus"))
'Response.Write "versid=" & nCurrentVersID
submitAction = Request("submitAction")
if len(submitAction) > 0 then
	'Check to see if we need to switch versions
		szSwitchVersion = Request("switchVersion")
		if Len(szSwitchVersion) > 0 then
			nSwitchVersion = CInt(szSwitchVersion)
			if Session("jobprop_nCurrentVersID") <> nSwitchVersion then
				Session("jobprop_nCurrentVersID") = nSwitchVersion
			end if
		end if
	%>
	<script language=javascript>
	parent.propmenu.GotoCurrentPage('<%=submitAction%>');
	</script>
	<%	
		
	Response.end
end if



actIndex = Request("actIndex")
'Response.Write "joebug=" & session("joebug")
'session("joebug") = session("joebug") +1
'Response.Write "actIndex=" & actIndex 
if len(actIndex) > 0 then
'DELETE AN ACTION
'Response.Write "idx="  & Request("actIndex")
'Response.End
	Session("jobprop_ActionName_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionName_" & nCurrentVersID))
	Session("jobprop_ActionLoc_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionLoc_" & nCurrentVersID))
	Session("jobprop_ActionProxy_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionProxy_" & nCurrentVersID))
	Session("jobprop_ActionType_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionType_" & nCurrentVersID))
	Session("jobprop_ActionRepeat_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionRepeat_" & nCurrentVersID))
	Session("jobprop_ActionSched_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionSched_" & nCurrentVersID))
	Session("jobprop_ActionParam_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionParam_" & nCurrentVersID))
	Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID))
	Session("jobprop_ActionHasOverrides_" & nCurrentVersID) = deleteStringArray(actIndex, Session("jobprop_ActionHasOverrides_" & nCurrentVersID))
end if
if not Session("jobprop_actionIsLoaded_" & nCurrentVersID) then
	FetchKSActions(nCurrentVersID)
end if


	nameArray = Split(Session("jobprop_ActionName_" & nCurrentVersID), DELIMITER)
	locArray = Split(Session("jobprop_ActionLoc_" & nCurrentVersID), DELIMITER)
	proxyArray = Split(Session("jobprop_ActionProxy_" & nCurrentVersID), DELIMITER)
	typeArray = Split(Session("jobprop_ActionType_" & nCurrentVersID), DELIMITER)
	repeatArray = Split(Session("jobprop_ActionRepeat_" & nCurrentVersID), DELIMITER)
	schedArray = Split(Session("jobprop_ActionSched_" & nCurrentVersID), DELIMITER)
	customschedArray = Split(Session("jobprop_ActionCustomSched_" & nCurrentVersID), DELIMITER)
	actionCount = UBound(nameArray)+1
	
'Response.Write nameArray(0)
'Response.Write UBound(locArray)
'Response.Write UBound(proxyArray)
'Response.Write UBound(typeArray)
'Response.Write UBound(repeatArray)
'Response.Write UBound(schedArray)
'Response.Write UBound(customschedArray)
'Response.End

%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
</HEAD>
<BODY>
<form id=form1 name=form1>
<script language="JavaScript">
function LeavePage()
{
return true;
}
function ShowActionPropWindow(mode, idx)
{
//alert(mode);
	if (mode == "add")
	{
		szURL = '../wizards/wizard_frame.asp';
		szURL += "?wizard_title=<%=SC_ACTION_PROPERTIES%>&wizard_frame1=../jobprop/jobprop_actionprop.asp?data=" + mode;
		openPopupWindow(szURL, 'addactionwizard', 'scrollbars=yes, resizable=yes, width=370, height=400');
	}
	else
	{
		szURL = '../wizards/wizard_frame.asp';
		szURL += "?wizard_title=<%=SC_ACTION_PROPERTIES%>&wizard_frame1=../jobprop/jobprop_actionprop.asp?data=" + idx;
		openPopupWindow(szURL, 'addactionwizard', 'scrollbars=yes, resizable=yes, width=370, height=400');
	}
}

function deleteaction_onclick(szActionIdx)
{
	window.location.replace(new String("jobprop_actions.asp?actIndex=" + szActionIdx));
	//window.location.replace(new String("jobprop_actions.asp"));
	//alert("jobprop_parameters.asp?actIndex=" + szActionIdx);	
}
function editaction_onclick(szActionIdx)
{
	//window.location.replace(new String("jobprop_actions.asp?actIndex=" + szActionIdx));
	//window.location.replace(new String("jobprop_actions.asp"));
	//alert("jobprop_parameters.asp?actIndex=" + szActionIdx);	
	ShowActionPropWindow("edit", szActionIdx)
}
</script>
<br>

<%


Function CreateActionsTable()
	Dim i, szHtml, szSubHeader, bRowAvailable, szClass, nRow, nColSpan, propCount, machCount
	propCount = 0
	nRow = 0
	szHtml = ""
	
	nViewID = Session("currentViewID")
	'nObjID = Request("ObjID")
	'nRootSrvObjID = Request("RootSrvObjID")
	'szComputerName = Request("ComputerName")
	'if Len(nRootSrvObjID) = 0 Then
	'	nRootSrvObjID = nObjID
	'End if


				
	propCount = actionCount
	

	'szSubHeader = "<BR>" & "" & "<BR>"
	szSubHeader = "<br>"
	szTableOnlyHeader = "<TABLE HEIGHT=80% WIDTH=100% CELLPADDING=0 CELLSPACING=0><TR><TD height='95%'></TD></TR></table>"
	'CREATE TABLE HEADER
	szHtml = szHtml & "<TABLE WIDTH=100% CELLPADDING=0 CELLSPACING=0 BORDER=0>"
	szHtml = szHtml & "<TR>"& chr(10)
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tl.gif BORDER=0 WIDTH=6></TD>"
	szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle><B CLASS=white>" & SC_ACTIONS & "</B></TD>"
	
	nHeaderCount = 4
	for i = 1 to nHeaderCount 
		szColumnName = "Header" & i
		if i = 1 then
			szColumn = SC_LOCATION			
		end if
		if i = 2 then
			szColumn = SC_TYPE 		
		end if
		if i = 3 then
			szColumn = SC_SCHEDULE 		
		end if
		if i = 4 then
			szColumn = SC_COMMAND 		
		end if
		'szColumn = "columnname" & i 
'Response.write "szColumn: "&szColumnName
		szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
		szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
		
		
		
	next
	nColumns = nHeaderCount
	szHtml = szHtml & "<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=28 WIDTH=6></TD>"


	'HANDLE TABLE DATA
	nPropertiesCount = propCount

	for iprop = 1 to nPropertiesCount 
			if (nRow mod 2) = 0 Then
				szClass = "normrow"
				szBreakClass = ""
			else
				szClass = "altrow1"
				szBreakClass = "alt1break"
			End if
			nRow = nRow + 1
			szHtml = szHtml & "<TR>"& chr(10)
			szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=" & szClass & "><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=22 WIDTH=1></TD>"
			szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & nameArray(iprop-1) & "</TD>"
			for i = 1 to nHeaderCount
				szValueName = "String" & i
				if i = 1 then
					szValue = ActionLocationName(locArray(iprop-1))
					if szValue = SC_PROXY Then 'PROXY
						szValue = szValue & " - " & proxyArray(iprop-1)
					end if
				elseif i = 2 then
					szValue = ActionTypeName(typeArray(iprop-1))
					if szValue = SC_REPEAT_EVENT Then 
						szValue = szValue & " - " & repeatArray(iprop-1)
					end if
				elseif i = 3 then
					szValue = ActionScheduleName(schedArray(iprop-1), nCurrentVersID)
				end if
				if i = 4 then
					szHtml = szHtml & "<TD class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & "<TD align=""middle"" scope=""row"" CLASS=" & szClass & "><IMG TITLE=""" & SC_EDIT_ACTION & """ onclick=editaction_onclick('" & iprop-1 & "'); SRC=../images/ic_ack.gif>&nbsp;&nbsp;&nbsp;<IMG TITLE=""" & SC_DELETE_ACTION & """ onclick=deleteaction_onclick('" & iprop-1 & "'); SRC=../images/ic_delete.gif></TD>"
				else
					szHtml = szHtml & "<TD class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & szValue & "</TD>"
				end if					
			next
			szHtml = szHtml & "<TD CLASS=" & szClass & ">&nbsp;</TD>"
			szHtml = szHtml & "</TR>"& chr(10)

	Next
		szHtml = szHtml & "</TR>" & chr(10)

' now the bottom row
	nColSpan = nColumns * 2 + 1
	szHtml = szHtml & "<TR>"
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=bottom CLASS=tablehead1><IMG SRC=../images/c_bl_bl.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "<TD CLASS=tablehead1 COLSPAN="& nColSpan & " VALIGN=middle>"
	szHtml = szHtml & "<FONT CLASS=reallybig><FONT CLASS=white>&nbsp;</B></FONT></FONT>"
	szHtml = szHtml & "</TD>"
	szHtml = szHtml & "<TD WIDTH=6 CLASS=tablehead1 VALIGN=bottom ALIGN=right><IMG SRC=../images/c_bl_br.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "</TR>"
	szHtml = szHtml & "</TABLE><BR>"& chr(10)

	if propCount > 0 Then
		Response.write szSubHeader & szHtml
		'Set CustomPropObject = Nothing
		'Set MachinesObject = Nothing
	else
		'Response.write szSubHeader & szTableOnlyHeader
		Response.write szSubHeader & szHtml
	End if

End Function

Function ConvertFormat(byval formatid)

	Dim szFormat
	szFormat = ""
	
	if formatid = 0 then
	 	szFormat = SC_CUSTOMPROP_STRING 
	elseif formatid = 1 then
		szFormat = SC_CUSTOMPROP_INTEGER 
	elseif formatid = 2 then	
		szFormat = SC_CUSTOMPROP_DOUBLE 
	elseif formatid = 3 then
		szFormat = SC_CUSTOMPROP_DATETIME
	end if
	ConvertFormat = szFormat
End Function

g_bNeedBR = false

Function Display()
	nViewID = Session("currentViewID")
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	if Len(nRootSrvObjID) = 0 Then
		nRootSrvObjID = nObjID
	End if
	
	'response.write "<br>viewid = " & nViewID
	'response.write "<br>nObjID = " & nObjID
	'response.write "<br>nRootSrvObjID = " & nRootSrvObjID
	'response.write "<br>szComputerName = " & szComputerName 

	'response.write "<FONT CLASS='reallyBig'><B>" & SC_CUSTOM_PROPERTIES & "</B></FONT>"
	'if Len(nObjID) = 0 Then
	'	Exit Function
	'End if
	CreateActionsTable 
End Function

CheckLoginStatus
'CreateButtonTableRow "javascript:dude();", SC_CREATE_NEW_JOB

Display

%>

<TABLE WIDTH=100% ALIGN=BOTTOM CELLPADDING="0" CELLSPACING="0">
<TR BORDER="1">
<TD WIDTH=85% VALIGN=RIGHT ALIGN=BOTTOM>
</TD>
<TD VALIGN=RIGHT ALIGN=BOTTOM WIDTH=120>
<%
bFound = false

if IsArray(Session("AllowedKSCategoriesArray")) then
	arr = Session("AllowedKSCategoriesArray")	
	for i = 0 to UBound(arr)
		if UCase(arr(i)) = "ACTION" then
			bFound = true
			exit for
		end if
	next
elseif Session("AllowedKSCategoriesArray") = "" then
	bFound = true
end if

if bFound then
'if nCurrentVersID <> NTMC_VERSION1 or actionCount < 1 then%>
<TABLE WIDTH=100% ALIGN=BOTTOM CELLPADDING="0" CELLSPACING="0">
		<TR class="nn_hotlink" onClick="Javascript:ShowActionPropWindow('add','');"><TD VALIGN="top" ALIGN="right"><IMG SRC="../images/button_left.gif" BORDER="0"></TD>
			<TD CLASS="button" VALIGN="middle" ALIGN="center"><NOBR><A href="Javascript:ShowActionPropWindow('add','');"><%=SC_ADD_ACTION%></A></NOBR></TD>
			<TD VALIGN="top" ALIGN="left"><IMG SRC="../images/button_right.gif" BORDER="0"></TD>
		</TR>
</TABLE>		
<%end if%>
</TD>	
</TR>	
</TABLE>

<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
</form>
</BODY>
</HTML>

































































