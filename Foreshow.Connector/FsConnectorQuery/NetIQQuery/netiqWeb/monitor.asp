<!-- #include File=Resources.inc -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="HelpContext.inc" -->
<!--#include File="xml.inc" -->


<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

Session("Context") = HELP_MONITOR

Dim g_szSeverityArray, g_monitorRecordset, g_nMaxcols
g_nMaxcols = 6
' don't localize this
g_szSeverityArray = Array("Severe", "Warning", "Informational", "Diagnostic")

Function ProcessRequests()
	Dim c1, c2, c3, c4, szSubmitAction
	Session("ComputerList_Mode") = MODE_CHILDREN
	szSubmitAction = Trim(Request("submitAction"))
	If Len(szSubmitAction) = 0 Then
		'This was just a refresh
		Exit Function
	End if
	If szSubmitAction = "updatefilter" Then
		Session("monitor_severe") = False
		Session("monitor_warning") = False
		Session("monitor_informational") = False
		Session("monitor_diagnostic") = False
		If UCase(Request("C1")) = "ON" Then
			Session("monitor_severe") = True
		End if
		If UCase(Request("C2")) = "ON" Then
			Session("monitor_warning") = True
		End if
		If UCase(Request("C3")) = "ON" Then
			Session("monitor_informational") = True
		End if
		If UCase(Request("C4")) = "ON" Then
			Session("monitor_diagnostic") = True
		End if
		SetPreference("monitor_severe")
		SetPreference("monitor_warning")
		SetPreference("monitor_informational")
		SetPreference("monitor_diagnostic")
		Exit Function
	End if
	If szSubmitAction = "FilterEventsByComputerAndSeverity" Then
		szComputer = Request("Computer")
		szSeverity = Request("Severity")
		FilterEventsByComputer(szComputer)
	End if
End Function

Function ConvertBooleanToJavaScript(ByVal bVal)
	Dim returnValue, bValue
	bValue = False
	if bVal Then
		bValue = True
	End if
	If bValue Then
		returnValue = "true"
	else
		returnValue = "false"
	End if
	ConvertBooleanToJavaScript = returnValue
End Function

ProcessRequests()
Set g_monitorRecordset = MonitorRecordset(Session("currentViewID"))
%>

<HTML>
<HEAD>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<%
if (Session("monitor_pollrate") > 0) then						
	Response.Write("<META HTTP-EQUIV=" & QuotedString("Refresh") & " Content=" & QuotedString(Session("machinelist_pollrate")) & ">")
end if
%>

<META NAME="GENERATOR" Content="Microsoft Visual InterDev 1.0">
<!--<META HTTP-EQUIV="Content-Type" content="text/html; charset=iso-8859-1">-->
<TITLE><%=SC_MONITOR_COMPUTERS_WITH_EVENTS%></TITLE>
<SCRIPT LANGUAGE="JavaScript" SRC="js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="JavaScript">
var g_bMonitorSevere, g_bMonitorWarning, g_bMonitorInformational, g_bMonitorDiagnostic;
g_bMonitorSevere = <%=ConvertBooleanToJavaScript(Session("monitor_severe"))%>;
g_bMonitorWarning = <%=ConvertBooleanToJavaScript(Session("monitor_warning"))%>;
g_bMonitorInformational = <%=ConvertBooleanToJavaScript(Session("monitor_informational"))%>;
g_bMonitorDiagnostic = <%=ConvertBooleanToJavaScript(Session("monitor_diagnostic"))%>;

function UpdateSettings()
{
	var bChanged = false;
	if (window.document.form1.c1.checked != g_bMonitorSevere 
	 || window.document.form1.c2.checked != g_bMonitorWarning
	 || window.document.form1.c3.checked != g_bMonitorInformational
	 || window.document.form1.c4.checked != g_bMonitorDiagnostic) 
	{
		bChanged = true;
	}
	if (bChanged)
	{
		window.document.form1.submit();
	}
	else
	{
		Refresh();
	}
}

function Refresh()
{
	window.location.replace(new String(CreateCleanURL(window.location)));
}

function FilterEventsByComputerAndSeverity(szComputer, szSeverity)
{
	window.document.form1.submitAction.value = "FilterEventsByComputerAndSeverity";
	window.document.form1.Computer.value = szComputer;
	window.document.form1.Severity.value = szSeverity
	window.document.form1.submit();
}

</SCRIPT>
</HEAD>
<BODY>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'-------------------------------------------------------------------------------
' Purpose:  Embeds bracketing quotes around the string
' Inputs:   varTemp	- the target value
' Returns:	The processed value
'-------------------------------------------------------------------------------

Function QuotedString(varTemp)
	If IsNull(varTemp) Then
		QuotedString = Chr(34) & Chr(34)
	Else
		QuotedString = Chr(34) & CStr(varTemp) & Chr(34)
	End If
End Function


Function GenerateProblemReport(severity)
		
	Set QDB = Server.CreateObject("ADODB.Connection")
    QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
    QDB.CommandTimeout = Session("QDB_CommandTimeout")
    QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")

	Set cmdTemp1 = Server.CreateObject("ADODB.Command")
	cmdTemp1.CommandTimeout = Session("QDB_CommandTimeout")
    Set rsObject = Server.CreateObject("ADODB.Recordset")			
				
	select case severity
		case 1
			fldName = "C1EventCount"
'			statusImg = "images\ico00035.gif"
			statusImg = "images/ic_alert.gif"
			severityType = SC_SEVERE
		case 2
			fldName = "C2EventCount"
'			statusImg = "images\ico00037.gif"
			statusImg = "images/ic_warn.gif"
			severityType = SC_WARNING
		case 3
			fldName = "C3EventCount"
'			statusImg = "images\ico00038.gif"
			statusImg = "images/ic_info.gif"
			severityType = SC_INFORMATIONAL
		case 4
			fldName = "C4EventCount"
'			statusImg = "images\magenta.gif"
			statusImg = "images/ic_diag.gif"
			severityType = SC_DIAGNOSTIC
	end select
		
	cmdTemp1.CommandText = "Select Name, ObjID, (Select SUM("&fldName&") From Object X where X.RootMachineObjID=Y.ObjID) From Object Y where ObjID IN(Select RootMachineObjID From Object group by RootMachineObjID having SUM(" & fldName & ")<>0) order by Name"
'Response.write cmdTemp1.CommandText
    cmdTemp1.CommandType = 1
    Set cmdTemp1.ActiveConnection = QDB
    rsObject.Open cmdTemp1, , 1, 3	
	
	Response.Write "<table border=""0"" width=""100%"" bordercolor=""#000000"" bordercolorlight=""#000000"">"
	Response.Write "<TR>"			
	Response.Write "<th align=""left"" bgcolor=""#000000""><font color=""#FFFFFF"">" & severityType & "</font></th>"		
	Response.Write "</TR>"
	Response.Write "</table>"

	Response.Write "<table border=""0""><tr>"        		

	If g_monitorRecordset.RecordCount > 0 Then
		g_monitorRecordset.MoveFirst
	End if

	curcol = 0
	nMachineCount = 0
	while not g_monitorRecordset.EOF
		szComputer = g_monitorRecordset("Name")
		nCount = g_monitorRecordset(fldName)
		if nCount > 0 Then
			nMachineCount = nMachineCount + 1
			urlString = "JavaScript:FilterEventsByComputerAndSeverity('" & szComputer & "', '" & szSeverity & "');"
			Response.Write "<td bgcolor=""WHITE""><font size=-1>" 
			Response.Write "<A HREF=""" & urlString & """ BORDER=0 >"
			Response.Write "<img src=" & QuotedString(statusImg) & " width=" & QuotedString("16") & " height=" & QuotedString("16") & "border=" & QuotedString("0") & ">&nbsp;"
			Response.Write "<B>" & szComputer & "&nbsp;("& nCount & ")</B></a></font></td>"
			curcol = curcol + 1
			if curcol >= g_nMaxcols then
				curcol = 0						
				Response.Write("</TR><TR>")								
			end if	
		End if
		g_monitorRecordset.MoveNext
	Wend
	if nMachineCount = 0 Then
		Response.Write "<font size=-1>" & SC_NONE & "</font>"		
	End if

	Response.Write "</table>"	
	Response.Write "<P>"

	'=======================================
	' close the recordset
	'=======================================
	rsObject.Close	
	set rsObject = Nothing
	QDB.Close
	set QDB = Nothing

End Function

</SCRIPT>


<!--------------------------- Formatting Section ------------------------------>

<!--<BASEFONT FACE="Tahoma, Arial, Helvetica, sans-serif">-->
<BODY BGCOLOR=White>


<!---------------------------- Heading Section ------------------------------->

<%' Response.Write "<FORM ACTION=monitorAction.asp METHOD=""POST"">" %>
<FORM NAME="form1" ACTION="monitor.asp" METHOD="POST">
<input type="hidden" name="submitAction" value="updatefilter"/>
<INPUT TYPE="Hidden" NAME="Computer" value=""></INPUT>
<INPUT TYPE="Hidden" NAME="Severity" value=""></INPUT>
<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
	<TR>
<!--
		<TH NOWRAP BGCOLOR=<%=Session("headingbgColor")%> ALIGN=Left>
			<FONT COLOR="#FFFFFF" SIZE=6>&nbsp;<%=SC_MONITOR%></FONT>
		</TH>
		<TD BGCOLOR=<%=Session("headingbgColor")%> VALIGN=Middle ALIGN=Right WIDTH=100% >
			<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
			&nbsp;<INPUT TYPE="SUBMIT" NAME="DataAction" VALUE="<%=SC_REQUERY%>">&nbsp;
		</TD>
-->
		<TD ALIGN=Left>
	<B><A HREF="ComputerList.asp"><IMG SRC="images/backarrow.gif" WIDTH="10" HEIGHT="7" VALIGN="middle" BORDER="0"><%=SC_BACK_TO_COMPUTER_LIST%></A></B><BR>
			<FONT CLASS="reallyBig">&nbsp;<%=SC_MONITOR_COMPUTERS_WITH_EVENTS%></FONT>
		</TD>
<!--
	<TD>
	<B><A HREF="ParentEventlist.asp?Mode=0" TARGET="_parent"><IMG SRC="images/backarrow.gif" WIDTH="10" HEIGHT="7" VALIGN="middle" BORDER="0">Back to Computer List</A></B><BR>

 		<FONT CLASS="reallyBig"><%=SC_MONITOR%> Computers with Events:
</TD>
-->
	</TR>
	<TR ALIGN=LEFT>
		<%
		Response.Write("<TD>")
		%>
		<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>			
			<%
			Response.write("<TD ALIGN=""LEFT"" NOWRAP>&nbsp;" & SC_SHOW & ":&nbsp;</TD>")

			if Session("monitor_severe") then
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " value=" & QuotedString("ON") & " checked name=" & QuotedString("c1") & ">" & SC_SEVERE & "&nbsp;</td>")
			else
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " name=" & QuotedString("c1") & ">" & SC_SEVERE & "&nbsp;</td>")
			end if

			if Session("monitor_warning") then			
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " value=" & QuotedString("ON") & " checked name=" & QuotedString("c2") & ">" & SC_WARNING & "&nbsp;</td>")
			else
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " name=" & QuotedString("c2") & ">" & SC_WARNING & "&nbsp;</td>")
			end if

			if Session("monitor_informational")  then
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " value=" & QuotedString("ON") & " checked name=" & QuotedString("c3") & ">" & SC_INFORMATIONAL & "&nbsp;</td>")
			else
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " name=" & QuotedString("c3") & ">" & SC_INFORMATIONAL & "&nbsp;</td>")
			end if

			if Session("monitor_diagnostic") then
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " value=" & QuotedString("ON") & " checked name=" & QuotedString("c4") & ">" & SC_DIAGNOSTIC & "&nbsp;</td>")
			else
				Response.Write("<TD ALIGN=""LEFT"" NOWRAP><input type=" & QuotedString("checkbox") & " name=" & QuotedString("c4") & ">" & SC_DIAGNOSTIC & "&nbsp;</td>")
			end if
			%>
		</TABLE>
		</TD>

			<TD ALIGN=LEFT WIDTH="100%">
	<!--this table defines the text-based green buttons:-->
		<TABLE WIDTH="132" CELLPADDING="0" CELLSPACING="0" BORDER="0">
<% 
CreateButtonTableRow "JavaScript:UpdateSettings();", SC_UPDATE
%>
</TABLE>
</TD>
</TR>
<TR>
<TD>
&nbsp;<%=SC_LAST_UPDATE_AT%>&nbsp;<B><%=now%></B>
</TD>
</TR>
</TABLE>
</FORM>

<!---------------------------- Body ------------------------------->

<%
	Response.Write "<P>"

	if Session("monitor_severe") then
		GenerateProblemReport(1)	' Severe
	end if

	if Session("monitor_warning") then
		GenerateProblemReport(2)	' Warning	
	end if

	if Session("monitor_informational") then
		GenerateProblemReport(3)	' Informational	
	end if

	if Session("monitor_diagnostic") then
		GenerateProblemReport(4)	' Diagnostic
	end if
%>

</BODY>
</HTML>
