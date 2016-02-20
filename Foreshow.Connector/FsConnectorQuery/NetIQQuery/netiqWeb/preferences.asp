<!-- #include File="Resources.inc" -->
<!-- #include File="HelpContext.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="cachedrecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->
<!-- #include File="HelpContext.inc" -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

Session("HelpContext") = HELP_PREFERENCES
CheckLoginStatus
Session("MainPage") = "Preferences.asp"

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

Function AddRow(value, label, selectedValue)
	if value = selectedValue then
		Response.Write "<option selected value=" & value & ">" & label & "</option>"
	else
		Response.Write "<option value=" & value & ">" & label & "</option>"
	end if
End Function

Function CreateShortPollCombo(name, selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"

	AddRow 15, SC_15_SECONDS, selectedValue
	AddRow 30, SC_30_SECONDS, selectedValue
	AddRow 45, SC_45_SECONDS, selectedValue
	AddRow 60, SC_1_MINUTE, selectedValue
	AddRow 120, SC_2_MINUTES, selectedValue
	AddRow 180, SC_3_MINUTES, selectedValue
	AddRow 240, SC_4_MINUTES, selectedValue
	AddRow 300, SC_5_MINUTES, selectedValue
	AddRow 600, SC_10_MINUTES, selectedValue
	AddRow 1200, SC_20_MINUTES, selectedValue

	Response.Write "</select>"							
End Function

Function CreateLongPollCombo(name, selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"

	AddRow 1, SC_1_MINUTE, selectedValue
	AddRow 10, SC_10_MINUTES, selectedValue
	AddRow 20, SC_20_MINUTES, selectedValue
	AddRow 30, SC_30_MINUTES, selectedValue
	AddRow 60, SC_1_HOUR, selectedValue
	AddRow 720, SC_12_HOURS, selectedValue
	AddRow 1440, SC_1_DAY, selectedValue
	Response.Write "</select>"
End Function

Function CreateNonePollCombo(name, selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"

	AddRow -1, SC_NONE, selectedValue
	AddRow 30, SC_30_SECONDS, selectedValue
	AddRow 60, SC_1_MINUTE, selectedValue
	AddRow 120, SC_2_MINUTES, selectedValue
	AddRow 180, SC_3_MINUTES, selectedValue
	AddRow 240, SC_4_MINUTES, selectedValue
	AddRow 300, SC_5_MINUTES, selectedValue
	AddRow 600, SC_10_MINUTES, selectedValue
	AddRow 900, SC_15_MINUTES, selectedValue
	AddRow 1200, SC_20_MINUTES, selectedValue
	Response.Write "</select>"
End Function

Function CreatePollCombo(name, selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"

	AddRow 30, SC_30_SECONDS, selectedValue
	AddRow 60, SC_1_MINUTE, selectedValue
	AddRow 120, SC_2_MINUTES, selectedValue
	AddRow 180, SC_3_MINUTES, selectedValue
	AddRow 240, SC_4_MINUTES, selectedValue
	AddRow 300, SC_5_MINUTES, selectedValue
	AddRow 600, SC_10_MINUTES, selectedValue
	AddRow 900, SC_15_MINUTES, selectedValue
	AddRow 1200, SC_20_MINUTES, selectedValue

	Response.Write "</select>"
End Function

Function CreateRowcombo(name, selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"

	AddRow 5, SC_5_ROWS, selectedValue
	AddRow 10, SC_10_ROWS, selectedValue
	AddRow 15, SC_15_ROWS, selectedValue
	AddRow 20, SC_20_ROWS, selectedValue
	AddRow 25, SC_25_ROWS, selectedValue
	AddRow 50, SC_50_ROWS, selectedValue
	AddRow 100, SC_100_ROWS, selectedValue
	AddRow 500, SC_500_ROWS, selectedValue
	AddRow 1000, SC_1000_ROWS, selectedValue

	Response.Write "</select>"

End Function

Function CreateStartingPageCombo(ByVal name, ByVal selectedValue)
	Response.Write "<select id=" & name & " name=" & name & " size=" & QuotedString("1") & ">"
	AddRow "Portal.asp", SC_PORTAL, selectedValue
	AddRow "ComputerList.asp", SC_COMPUTERS, selectedValue
	AddRow "ParentEventList.asp", SC_EVENTS, selectedValue
	AddRow "ParentJobList.asp", SC_JOBS, selectedValue
	if (Session("SECRIGHT_CHARTCONSOLE_RUN")) then AddRow "AMChart.asp", SC_CHART, selectedValue 'ENG192669 
	AddRow "ReportBinder.asp", SC_REPORTS, selectedValue
End Function

%>

<html>

<head>
<meta name="GENERATOR" content="Microsoft FrontPage 2.0">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<title><%=SC_PREFERENCES%></title>
<script language="JavaScript">
function UpdatePreferences()
{
	document.form1.submit();
}
</script>
</head>

<body >

<!----------------------Header ------------------------>
<!--
<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
	<TR>
		<TH NOWRAP BGCOLOR="#AADD88" ALIGN=Left >
			<FONT COLOR="#000000" SIZE=6>&nbsp;<%=SC_PREFERENCES%></FONT>
		</TH>
		<TD BGCOLOR="#AADD88" VALIGN=Middle ALIGN=Right WIDTH=100%>
			<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
			&nbsp;			
		</TD>
	</TR>
</TABLE>

<P>
-->
<TABLE CELLPADDING=0 BORDER=0 CELLPADDING = 0>
<!--
	<TR VALIGN=TOP><TD BGCOLOR="#AADD88" HEIGHT=8><TABLE CELLPADDING=0 BORDER=0 CELLPADDING = 0><TR>
	<TD WIDTH="8" HEIGHT="6"><IMG SRC="images/c_gr_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD HEIGHT="8" WIDTH="168" BGCOLOR="#AADD88"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="168"></TD>
		<TD WIDTH="8" HEIGHT="6"><IMG SRC="images/c_gr_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	</TD>
	</TR>
-->
<TR VALIGN=TOP>
<!--
<TD BGCOLOR="#AADD88">
-->
<TD class=wizard>


<!--
<TD BGCOLOR="#CCFFCC">
-->
<!--
<TD BGCOLOR="#9ACB34">
-->

<TABLE CELLPADDING=3 BORDER=0>
<form name="form1" ACTION=updatePrefs.asp method="POST">
	<!----------------------Portal ------------------------>
	<TR>
		<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_PORTAL%>:</B></FONT></TD>
		<TD>
			<table border=0>        		
				<TR>
					<TD><font size=-1><LABEL FOR="portalrefreshrate"><%=SC_AUTO_REFRESH_RATE%>: </LABEL></TD>
					<TD>						
						<%CreateNonePollCombo "portalrefreshrate", Session("portal_pollrate") %>			
					</TD>
				</TR>
			</TABLE>
			<HR>
		</TD>		
	</TR>	

	<!----------------------Machine List ------------------------>
	<TR> 
		<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_COMPUTERS%>:</B></FONT></TD>
		<TD>
			<table border=0>        		
				<TR>
					<TD><font size=-1><LABEL FOR="machrefreshrate"><%=SC_AUTO_REFRESH_RATE%>: </LABEL></TD>
					<TD>						
						<%CreateNonePollCombo "machrefreshrate", Session("machinelist_pollrate") %>			
					</TD>
				</TR>
		
				<TR>
					<TD><font size=-1><LABEL FOR="machlistsize"><%=SC_LIST_SIZE%>:</LABEL></TD>
					<TD>
						<%CreateRowcombo "machlistsize", Session("machinelist_pagesize") %>		
					</TD>
				</TR>
			</TABLE>
			<HR>
		</TD>		
		
	</TR>	
		
	<!----------------------Event List ------------------------>
	<TR>
		<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_EVENTS%>:</B></FONT></TD>
		<TD>
		<TABLE BORDER=0>
			<TR>
				<TD><font size=-1><LABEL FOR="eventsrefreshrate"><%=SC_AUTO_REFRESH_RATE%>: </LABEL></TD>
				<TD>						
					<%CreateNonePollCombo "eventsrefreshrate", Session("eventlist_pollrate") %>			
				</TD>
			</TR>
			<TR>
				<TD><font size=-1><LABEL FOR="eventlistsize"><%=SC_LIST_SIZE%>:</LABEL></font> </TD>
				<TD>
					<%CreateRowcombo "eventlistsize", Session("eventlist_pagesize") %>				
		</TD>
		</TR>
		</TABLE>
		</TD>
	</TR>
	<TR>

	<TD></TD>

	<TD>
	<HR>
	
	</TD>
	</TR>

	<!----------------------Job List ------------------------>
	<TR>
		<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_JOBS%>:</B></FONT></TD>
		<TD>
		<TABLE BORDER=0>
			<TR>
				<TD><font size=-1><LABEL FOR="jobsrefreshrate"><%=SC_AUTO_REFRESH_RATE%>: </LABEL></TD>
				<TD>						
					<%CreateNonePollCombo "jobsrefreshrate", Session("joblist_pollrate") %>			
				</TD>
			</TR>
		<TR>
		<TD><font size=-1><LABEL FOR="JOBLISTSIZE"><%=SC_LIST_SIZE%>:</LABEL></font></TD>
		<TD>
			<%CreateRowcombo "JOBLISTSIZE", Session("joblist_pagesize") %>
		</TD>
		</TR>
		</TABLE>
		</TD>
	</TR>
	<TR>
	<TD></TD>
	<TD>
		<% 
		'### TEMPORARILY DISABLE THIS OPTION
		if 1=0 Then
		%>			
		<TABLE BORDER=0>
			<TR>
				<TD>
					<font size=-1>
					<%=SC_HIDE_PARENT_JOBS%>:
					</font>
				</TD>
					<TD>
					<% 
					if Session("joblist_hideparents") then 						
						str = "<TD><font size=-1><input type=" & QuotedString("radio") & " checked name=" & QuotedString("joblist_hideparents") &  "value=" & QuotedString("1") & ">" & SC_YES
						Response.Write str
						str = "<input type=" & QuotedString("radio") & " name=" & QuotedString("joblist_hideparents") & " value=" & QuotedString("") & ">" & SC_NO & "</font></TD>"
						Response.Write str
					else
						str = "<TD><font size=-1><input type=" & QuotedString("radio") & " name=" & QuotedString("joblist_hideparents") &  "value=" & QuotedString("1") & ">" & SC_YES
						Response.Write str
						str = "<input type=" & QuotedString("radio") & " checked name=" & QuotedString("joblist_hideparents") & " value=" & QuotedString("") & ">" & SC_NO & "</font></TD>"
						Response.Write str	
					end If
					%>
				</TD>
			</TR>
		</TABLE>
		<%End if%>
		<HR>
				
	</font>
	</TD>
	</TR>

	<!---------------------- ASP Timeouts ------------------------>
	<TR>
	<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_ASP_TIMEOUTS%>: </B></FONT></TD>
	<TD>
		<TABLE BORDER=0>
			<TR>
				<TD>
					<font size=-1>
						<LABEL FOR="QDB_ScriptTimeout"><%=SC_SCRIPT_TIMEOUT%>:</LABEL>
					</font>
				</TD>
				<TD>
<!-- default is 90 seconds -->
					<%CreatePollCombo "QDB_ScriptTimeout", CInt(Session("QDB_ScriptTimeout")) %>	
				</TD>
			</TR>
			<TR>
				<TD>
					<font size=-1>
						<LABEL FOR="QDB_ConnectionTimeout"><%=SC_CONNECTION_TIMEOUT%>:</LABEL>
					</font>
				</TD>
				<TD>
<!-- default is 15 seconds -->
					<%CreateShortPollCombo "QDB_ConnectionTimeout", CInt(Session("QDB_ConnectionTimeout")) %>
				</TD>
			</TR>
			<TR>
				<TD>
					<font size=-1>
						<LABEL FOR="QDB_CommandTimeout"><%=SC_COMMAND_TIMEOUT%>:</LABEL>
					</font>
				</TD>
				<TD>
<!-- default is 30 seconds -->
					<%CreateShortPollCombo "QDB_CommandTimeout", CInt(Session("QDB_CommandTimeout")) %>
				</TD>
			</TR>
			<TR>
				<TD>
					<font size=-1>
						<LABEL FOR="QDB_SessionTimeout"><%=SC_SESSION_TIMEOUT%>:</LABEL>
					</font>
				</TD>
				<TD>
<!-- default is 20 minutes -->
					<%CreateLongPollCombo "QDB_SessionTimeout", CInt(Session("QDB_SessionTimeout")) %>
				</TD>
			</TR>
		</TABLE>
		<HR>
	</TD>
	</TR>
	<!-- starting page -->
	<TR> 
		<TD VALIGN=TOP><FONT SIZE=+1><B><%=SC_GENERAL%>:</B></FONT></TD>
		<TD>
		<TABLE BORDER=0>
			<TR>
				<TD>
					<font size=-1>
						<LABEL FOR="StartingPage"><%=SC_STARTING_PAGE%>:</LABEL>
					</font>
				</TD>
				<TD>
					<%CreateStartingPageCombo "StartingPage", Session("StartingPage")%>
				</TD>
			</TR>
		</TABLE>
		<HR>
		</TD>	
	</TR>




</TR></TABLE></CENTER>
</TR>
</TABLE>
<BR>
<TABLE WIDTH="132" HEIGHT="31" CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
'		CreateButtonTableRow "JavaScript:UpdatePreferences();", SC_UPDATE_PREFERENCES
		CreateGreenButtonTableRow "JavaScript:UpdatePreferences();", SC_UPDATE_PREFERENCES
%>
</TABLE>
<!--
<INPUT TYPE="SUBMIT" NAME="DataAction" VALUE="<%=SC_UPDATE_PREFERENCES%>">
-->
</form>
</body>
</html>