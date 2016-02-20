<!--#include File=HelpContext.inc-->

<%

'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

Dim strDFName
Dim strErrorAdditionalInfo
strDFName = "rseventEvent"

'==============================
' *** HELP CONTEXT VALUES ***
'
' 1 = List View
' 2 = Event List
' 3 = Job List
' 4 = Monitor
' 5 = Graph List
' 6 = Graph Form
' 7 = Event Form
' 8 = Details Report
' 9 = Job Form
' 10 = Preferences
' 11 = Reports
'==============================

%>


<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'---- FieldAttributeEnum Values ----
Const adFldUpdatable = &H00000004
Const adFldUnknownUpdatable = &H00000008
Const adFldIsNullable = &H00000020

'---- CursorTypeEnum Values ----
Const adOpenForwardOnly = 0
Const adOpenKeyset = 1
Const adOpenDynamic = 2
Const adOpenStatic = 3

'---- DataTypeEnum Values ----
Const adUnsignedTinyInt = 17
Const adBoolean = 11
Const adDate = 7
Const adDBDate = 133
Const adDBTimeStamp = 135
Const adBSTR = 8
Const adChar = 129
Const adVarChar = 200
Const adLongVarChar = 201
Const adWChar = 130
Const adVarWChar = 202
Const adLongVarWChar = 203
Const adBinary = 128
Const adVarBinary = 204
Const adLongVarBinary = 205

'---- Error Values ----
Const errInvalidPrefix = 20001		'Invalid wildcard prefix
Const errInvalidOperator = 20002	'Invalid filtering operator
Const errInvalidOperatorUse = 20003	'Invalid use of LIKE operator
Const errNotEditable = 20011		'Field not editable
Const errValueRequired = 20012		'Value required


'-------------------------------------------------------------------------------
' Purpose:  Substitutes Null for Empty
' Inputs:   varTemp	- the target value
' Returns:	The processed value
'-------------------------------------------------------------------------------

Function RestoreNull(varTemp)
	If Trim(varTemp) = "" Then
		RestoreNull = Null
	Else
		RestoreNull = varTemp
	End If
End Function


Sub RaiseError(intErrorValue, strFieldName)
	Dim strMsg	
	Select Case intErrorValue
		Case errInvalidPrefix
			strMsg = "Wildcard characters * and % can only be used at the end of the criteria"
		Case errInvalidOperator
			strMsg = "Invalid filtering operators - use <= or >= instead."
		Case errInvalidOperatorUse
			strMsg = "The 'Like' operator can only be used with strings."
		Case errNotEditable
			strMsg = strFieldName & " field is not editable."
		Case errValueRequired
			strMsg = "A value is required for " & strFieldName & "."
	End Select
	Err.Raise intErrorValue, "DataForm", strMsg
End Sub


'-------------------------------------------------------------------------------
' Purpose:  Converts to subtype of string - handles Null cases
' Inputs:   varTemp	- the target value
' Returns:	The processed value
'-------------------------------------------------------------------------------
Function ConvertToString(varTemp)
	If IsNull(varTemp) Then
		ConvertToString = Null
	Else
		ConvertToString = CStr(varTemp)
	End If
End Function


'-------------------------------------------------------------------------------
' Purpose:  Tests to equality while dealing with Null values
' Inputs:   varTemp1	- the first value
'			varTemp2	- the second value
' Returns:	True if equal, False if not
'-------------------------------------------------------------------------------
Function IsEqual(ByVal varTemp1, ByVal varTemp2)
	IsEqual = False
	If IsNull(varTemp1) And IsNull(varTemp2) Then
		IsEqual = True
	Else
		If IsNull(varTemp1) Then Exit Function
		If IsNull(varTemp2) Then Exit Function
	End If
	If varTemp1 = varTemp2 Then IsEqual = True
End Function


Sub LaunchHelp(nHelpID)

	dim helpFile
		
	Select Case nHelpID
		case HELP_LIST_VIEW 	' machine list
			helpFile = "help/views_frameset.asp"

		case HELP_COMPUTER_DETAILS 	' details report
			helpFile = "help/views_frameset.asp" ' need to set target

		case HELP_MONITOR 	' monitor
			helpFile = "help/monitor_frameset.htm"

		case HELP_EVENT_LIST  	' event list
			helpFile = "help/events_frameset.asp"

		case HELP_EVENT_DETAIL 	' event form
			helpFile = "help/events_frameset.asp"

		case HELP_JOB_LIST 	' job list
			helpFile = "help/jobs_frameset.asp"

		case HELP_JOB_DETAILS 	' job form
			helpFile = "help/jobs_frameset.asp"

		case HELP_NEW_JOB ' new job
			helpfile = "help/jobs_frameset.asp"

		case HELP_GRAPHS 	' graph form
			helpFile = "help/graphs_frameset.htm"

		case HELP_REPORTS  ' reports
'			helpFile = "help/reports_frameset.htm"
			helpFile = "help/reports_frameset.asp"		
		case HELP_PREFERENCES 	' preferences
			helpFile = "help/prefs_frameset.htm"

		case HELP_ABOUT		' about
			helpFile = "help/about_frameset.htm"

	End Select		
	
	Response.Redirect(helpFile)
	
End Sub

</SCRIPT>


<% 
strDataAction = ""
If Not IsEmpty(Request("DataAction")) Then
	strDataAction = Trim(Request("DataAction"))
Else
	' TODO what should we do if there is no DataAction
	'Response.Redirect "eventForm.asp?FormMode=Edit"
End If

' kill any active SQL connections
If not IsEmpty(Session("rsdf1Job_connection")) Then
    If not Session("rsdf1Job_connection") Is Nothing Then
		Session("rsdf1Job_connection").Close
		Set Session("rsdf1Job_connection") = Nothing
    End If
End If
If not IsEmpty(Session("rsmachineObject_Connection")) Then
    If not Session("rsmachineObject_Connection") Is Nothing Then
		Session("rsmachineObject_Connection").Close
		Set Session("rsmachineObject_Connection") = Nothing
    End If
End If
If not IsEmpty(Session("rsevent_connection")) Then
    If not Session("rsevent_connection") Is Nothing Then
		Session("rsevent_connection").Close
		Set Session("rsevent_connection") = Nothing
    End If
End If

if CInt(Session("loginStatus")) = 1 then
	select case strDataAction
		case "Monitor"
			Response.Redirect("monitor.asp")
		case "Logoff"
			session.Abandon
Response.write "abandoned"
			Response.Redirect("login.asp")
		case "Events"
			Session("machineFilterObjID") = -1
' Let's replace machineFilterObjID with machineFilterName
			Session("machineFilterName") = ""

			Set Session("rseventEvent_Recordset") = Nothing
'			Session("rseventEvent_AbsolutePage") = 1
			Session("ExpandedEventID") = -1
			Response.Redirect("eventList.asp")
		case "Jobs"
			set session("rsdf1Job_Recordset") = Nothing
			Response.Redirect("joblist.asp")
		case "Graphs"
			Set Session("rsgraphmanDataHeader_Recordset") = Nothing
            Response.Redirect("chart/chartview.asp")
		case "Reports"
			Session("Context") = HELP_REPORTS
			Session("ReportsHelpFile") = "reports.htm"
			if (Session("use_cached_reports")) Then
				Response.Redirect("reports/CachedReports.asp")
			Else
			Set reportSet = Server.CreateObject("netiqrpt.ReportSet")
szReportList = "reports/ReportList.asp"
On Error Resume Next
Err.Clear
			foo = reportSet.GenerateReportList()
If (Err.Number <> 0) Then
'This can occur if allow anonymous is used.
szReportList = "reports/ReportList-orig.asp"
End if				
			Set reportSet = nothing
			Response.Redirect(szReportList)
			End if
		case "Preferences"		
			Response.Redirect("preferences.asp")
		case "Help"
			LaunchHelp(Session("Context"))	
		case "Machines"
			Response.Redirect("machinelist.asp")
	end select
else
	Response.Redirect("autologoff.htm")
end if


%>
<%
'<!----------------------------- Error Handler --------------------------------->

   If Err Then %>
	<%
	' Add additional error information to clarify specific errors
	Select Case Err.Number
		Case -2147467259
			strErrorAdditionalInfo = "  This may be caused by an attempt to update a non-primary table in a view."
		Case Else
			strErrorAdditionalInfo = ""
	End Select
	%>
	<HTML>
	<HEAD>	
		<META NAME="GENERATOR" CONTENT="Microsoft Visual InterDev">
<!--		<META HTTP-EQUIV="Content-Type" CONTENT="text/html; charset=ISO-8859-1">
-->
		<META NAME="keywords" CONTENT="Microsoft Data Form, Events Form">
		<TITLE>Events Form</TITLE>
	</HEAD>
<!--	<BASEFONT FACE="Arial, Helvetica, sans-serif">-->
	<LINK REL=STYLESHEET HREF="./Stylesheets/Bluerose/Style2.css">
	<BODY BACKGROUND="./Images/Bluerose/Background/Back2.jpg" BGCOLOR=White>
	<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
		<TR>
			<TH COLSPAN=2 NOWRAP ALIGN=Left BGCOLOR=Silver BACKGROUND="./Images/Bluerose/Navigation/Nav1.jpg">
				<FONT SIZE=6>&nbsp;Message:&nbsp;</FONT>
			</TH>
		</TR>
		<TR>
			<TD BGCOLOR=#FFFFCC COLSPAN=2>
			<FONT SIZE=3><B>
			<% 
			Select Case strDataAction
				Case "Insert"
					Response.Write("Unable to insert the record into Event.")
				Case "Update"
					Response.Write("Unable to post the updated record to Event.")
				Case "Delete"
					Response.Write("Unable to delete the record from Event.")
			End Select
			%>
			</B></FONT>
			</TD>
		</TR>
	</TABLE>
	<TABLE WIDTH=100% CELLSPACING=1 CELLPADDING=2 BORDER=0>
		<TR>
			<TD ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>&nbsp;&nbsp;Item</B></FONT></TD>
			<TD WIDTH=100% ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>Description</B></FONT></TD>
		</TR>
		<TR>
			<TD><FONT SIZE=-1><B>&nbsp;&nbsp;Source:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Err.Source %></TD>
		</TR>
		<TR>
			<TD NOWRAP><FONT SIZE=-1><B>&nbsp;&nbsp;Error Number:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Err.Number %></FONT></TD>
		</TR>
		<TR>
			<TD><FONT SIZE=-1><B>&nbsp;&nbsp;Description:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Server.HTMLEncode(Err.Description & strErrorAdditionalInfo) %></FONT></TD>
		</TR>
		<TR>
			<TD COLSPAN=2><HR></TD>
		</TR>
		<TR>
			<TD>
				<% Response.Write "<FORM ACTION=""eventForm.asp"" METHOD=""POST"">" %>
				<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">		
				</FORM>
			</TD>
			<TD>
				<FONT SIZE=-1>
				To return to the form view with the previously entered 
				information intact, use your browsers &quot;back&quot; button
			</FONT>
			</TD>
		</TR>
	</TABLE>
	</BODY>
	</HTML>

<% Else %>
<!-- Action feedback -->
	<HTML>
	<HEAD>
		
		<META NAME="GENERATOR" CONTENT="Microsoft Visual InterDev">
<!--		<META HTTP-EQUIV="Content-Type" CONTENT="text/html; charset=ISO-8859-1">
-->
		<META NAME="keywords" CONTENT="Microsoft DataForm, Events Form">
		<TITLE>Events Form</TITLE>
	</HEAD>
<!--	<BASEFONT FACE="Arial, Helvetica, sans-serif">-->
	<LINK REL=STYLESHEET HREF="./Stylesheets/Bluerose/Style2.css">
	<BODY BACKGROUND="./Images/Bluerose/Background/Back2.jpg" BGCOLOR=White>
	<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
		<TR>
			<TH COLSPAN=2 NOWRAP ALIGN=Left BGCOLOR=#CCCCFF BACKGROUND="./Images/Bluerose/Navigation/Nav1.jpg">
				<FONT SIZE=6>&nbsp;Feedback:&nbsp;</FONT>
			</TH>
		</TR>
		<TR>
			<TD BGCOLOR=#FFFFCC COLSPAN=2>&nbsp;&nbsp;
			<FONT SIZE=-1>
			<% 
			Select Case strDataAction
				Case "Insert"
					Response.Write("The following record has been inserted into eventEvent.")
				Case "Update"
					Response.Write("The following updated record has been posted to eventEvent.")
				Case "Delete"
					Response.Write("The following record has been deleted from eventEvent.")
			End Select
			%>
			</FONT>
			</TD>
		</TR>
	</TABLE>
	<TABLE WIDTH=100% CELLSPACING=1 CELLPADDING=2 BORDER=0>
		<TR>
			<TD ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>&nbsp;&nbsp;Field</B></FONT></TD>
			<TD WIDTH=100% ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>Value</B></FONT></TD>
		</TR>
		<%
			FeedbackField "EventID", "EventID", Null			
			FeedbackField "MachineObjID", "MachineObjID", Null
			FeedbackField "MachineName", "MachineName", Null
			FeedbackField "Status", "Status", Null
			FeedbackField "Severity", "Severity", Null
			FeedbackField "Occurrence", "Occurrence", Null
		%>
		<TR>
			<TD COLSPAN=2><HR></TD>
		</TR>
		<TR>
			<TD COLSPAN=2>
			<% Response.Write "<FORM ACTION=""eventForm.asp"" METHOD=""POST"">" %>
				<% If strDataAction = "Insert" Then %>
					<INPUT TYPE="SUBMIT" NAME="FormMode" VALUE="New">
					<!-- <INPUT TYPE="SUBMIT" NAME="FormMode" VALUE="Form View"> -->
				<% Else %>
					<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
					<!-- <INPUT TYPE="SUBMIT" VALUE="Form View"> -->
				<% End If %>
			</FORM>
			</TD>
		</TR>
	</TABLE>
</BODY>
</HTML>

<% 
End If 
Set rseventEvent = Nothing
%>

