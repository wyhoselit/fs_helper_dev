<!-- #include File="Resources.inc" -->
<!-- #include File="adofunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="sqlquery.inc" -->
<!-- #include File="CachedRecordset.inc" -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

%>

<HTML>
<HEAD>
<META NAME="GENERATOR" Content="Microsoft Visual InterDev 1.0">
<TITLE>UpdatePrefs</TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
</HEAD>

<body bgcolor="#FFFFFF">
<%

g_nTableRow = 0

Dim oRowDictionary, oNonePollDictionary, oShortPollDictionary, oPollDictionary, oLongPollDictionary

Set oRowDictionary = CreateObject("Scripting.Dictionary")
Set oNonePollDictionary = CreateObject("Scripting.Dictionary")
Set oShortPollDictionary = CreateObject("Scripting.Dictionary")
Set oPollDictionary = CreateObject("Scripting.Dictionary")
Set oLongPollDictionary = CreateObject("Scripting.Dictionary")

oRowDictionary.Add 5, SC_5_ROWS
oRowDictionary.Add 10, SC_10_ROWS
oRowDictionary.Add 15, SC_15_ROWS
oRowDictionary.Add 20, SC_20_ROWS
oRowDictionary.Add 25, SC_25_ROWS
oRowDictionary.Add 50, SC_50_ROWS
oRowDictionary.Add 100, SC_100_ROWS
oRowDictionary.Add 500, SC_500_ROWS
oRowDictionary.Add 1000, SC_1000_ROWS
	
oNonePollDictionary.Add -1, SC_NONE
oNonePollDictionary.Add 30, SC_30_SECONDS
oNonePollDictionary.Add 60, SC_1_MINUTE
oNonePollDictionary.Add 120, SC_2_MINUTES
oNonePollDictionary.Add 180, SC_3_MINUTES
oNonePollDictionary.Add 240, SC_4_MINUTES
oNonePollDictionary.Add 300, SC_5_MINUTES
oNonePollDictionary.Add 600, SC_10_MINUTES
oNonePollDictionary.Add 900, SC_15_MINUTES
oNonePollDictionary.Add 1200, SC_20_MINUTES

oShortPollDictionary.Add 15, SC_15_SECONDS
oShortPollDictionary.Add 30, SC_30_SECONDS
oShortPollDictionary.Add 45, SC_45_SECONDS
oShortPollDictionary.Add 60, SC_1_MINUTE
oShortPollDictionary.Add 120, SC_2_MINUTES
oShortPollDictionary.Add 180, SC_3_MINUTES
oShortPollDictionary.Add 240, SC_4_MINUTES
oShortPollDictionary.Add 300, SC_5_MINUTES
oShortPollDictionary.Add 600, SC_10_MINUTES
oShortPollDictionary.Add 1200, SC_20_MINUTES

oLongPollDictionary.Add 1, SC_1_MINUTE
oLongPollDictionary.Add 10, SC_10_MINUTES
oLongPollDictionary.Add 20, SC_20_MINUTES
oLongPollDictionary.Add 30, SC_30_MINUTES
oLongPollDictionary.Add 60, SC_1_HOUR
oLongPollDictionary.Add 720, SC_12_HOURS
oLongPollDictionary.Add 1440, SC_1_DAY

oPollDictionary.Add 30, SC_30_SECONDS
oPollDictionary.Add 60, SC_1_MINUTE
oPollDictionary.Add 120, SC_2_MINUTES
oPollDictionary.Add 180, SC_3_MINUTES
oPollDictionary.Add 240, SC_4_MINUTES
oPollDictionary.Add 300, SC_5_MINUTES
oPollDictionary.Add 600, SC_10_MINUTES
oPollDictionary.Add 900, SC_15_MINUTES
oPollDictionary.Add 1200, SC_20_MINUTES			

Function CreateTableEntry(ByVal keyDisplayed, ByVal keyName, ByRef oTempDict)
	Dim szClass, key, item
	
	if keyDisplayed <> SC_STARTING_PAGE then	
		key = CInt(Session(keyname))
		if oTempDict.Exists(key) then
			item = oTempDict.Item(key)
		else	
			item = Session(keyname)
		end if
	else
		item = Session(keyname)
	end if
	
	g_nTableRow = g_nTableRow + 1
	if g_nTableRow mod 2 = 0 Then
		szClass = "olapDataEvenRow"
	else
		szClass = "olapDataOddRow"
	End if
%>
<tr>
<td scope="row" class="olapDimensionRow"><%=keyDisplayed%></td>
<td class="<%=szClass%>"><%=item%></td>
</tr>
<%
end Function

Function OldSetPref(QDB, ByVal keyName, ByVal value)
	sectionname = "Web Preferences"

	'Make this a session variable?
	Set cmdTemp = Server.CreateObject("ADODB.Command")
	Set DataRangeHdr1 = Server.CreateObject("ADODB.Recordset")
	cmdTemp.CommandText = "dbo.""SetPref"""
	cmdTemp.CommandType = 4
	Set cmdTemp.ActiveConnection = QDB
	Set tmpParam = cmdTemp.CreateParameter("Return Value", 3, 4, 4)
	cmdTemp.Parameters.Append tmpParam
	Set tmpParam = cmdTemp.CreateParameter("@machinename", 200, 1, 128, "" &Session("QDB_RuntimeMachineName") &"")
	cmdTemp.Parameters.Append tmpParam

	'200=varchar, 1=input
	Set tmpParam = cmdTemp.CreateParameter("@username", 200, 1, 30, "" &Session("QDB_RuntimeUserName") &"")
	cmdTemp.Parameters.Append tmpParam
	Set tmpParam = cmdTemp.CreateParameter("@sectionname", 200, 1, 128, "" &sectionname &"")
	cmdTemp.Parameters.Append tmpParam
	Set tmpParam = cmdTemp.CreateParameter("@keyname", 200, 1, 255, "" &keyName &"")
	cmdTemp.Parameters.Append tmpParam
	Set tmpParam = cmdTemp.CreateParameter("@value", 200, 1, 255, "" &value &"")
	cmdTemp.Parameters.Append tmpParam

	DataRangeHdr1.Open cmdTemp, , 0, 1
	SetPref = TRUE
End Function

Function SetPrefKindofOld(QDB, ByVal keyName, ByVal value)

	sectionname = "Web Preferences"
	machinename = Session("QDB_RuntimeMachineName")
	username = Session("QDB_RuntimeUserName")
	query = "DELETE Preference where MachineName='"&machinename&"' and UserID=USER_ID() and SectionName='"&sectionname&"' and KeyName='"&keyname&"'"
	QDB.execute(query)
	query = "INSERT Preference(MachineName,UserID,SectionName,KeyName,Value) VALUES('"&machinename&"',USER_ID(),'"&sectionname&"','"&keyname&"','"&value&"')"
	QDB.execute(query)
	
End Function

' probably can get rid of this and use SetPreference in GenericFunctions.inc
Function SetPref(ByVal szKeyName)
	Dim szValue, szSectionName, szMachine, szUser
	szValue = Session(szKeyName)
	if TypeName(szValue) = "Empty" Then
		Exit Function
	End if
	szSectionName = "Web Preferences"
	szMachine = "*" ' all webconsoles should share the same preference
' This is a bug.  The user should be the user of the current repository,
' but hopefully no one will notice
	szUser = Session("QDB_RuntimeUserName")
	SetPrefRecordset szMachine, szUser, szSectionName, szKeyName, szValue
End Function

Function SetPrefByKey(QDB, ByVal keyName)
  SetPref QDB, keyName, Session(keyName) 
End Function

Function UpdateUserProfile()
	' Store into SQL table here!!!
	SetPref "portal_pollrate"
    SetPref "machinelist_pollrate"
    SetPref "machinelist_pagesize"
    SetPref "eventlist_pollrate"
    SetPref "eventlist_pagesize"
    SetPref "joblist_pollrate"
    SetPref "joblist_pagesize"
    SetPref "QDB_ScriptTimeout"
    SetPref "QDB_ConnectionTimeout"
    SetPref "QDB_CommandTimeout"
    SetPref "QDB_SessionTimeout"
    SetPref "StartingPage"
End Function

'================================================
' portal values
'================================================
if len(Trim(Request("portalrefreshrate"))) > 0 then
	Session("portal_pollrate") = CInt(Trim(Request("portalrefreshrate")))
end if


'================================================
' machine values
'================================================


if len(Trim(Request("machjobcount"))) > 0 then
	Session("machinelist_jobcount")  = TRUE
else
	Session("machinelist_jobcount") = FALSE
end if


if len(Trim(Request("macheventcount"))) > 0 then
	Session("machinelist_eventcount") = TRUE
else
	Session("machinelist_eventcount") = FALSE
end if


if len(Trim(Request("machrefreshrate"))) > 0 then
	Session("machinelist_pollrate") = CInt(Trim(Request("machrefreshrate")))
end if

if len(Trim(Request("machlistsize"))) > 0 then
	Session("machinelist_pagesize") = CInt(Trim(Request("machlistsize")))
end if


'================================================
' event values
'================================================
if len(Trim(Request("eventsrefreshrate"))) > 0 then
	Session("eventlist_pollrate") = CInt(Trim(Request("eventsrefreshrate")))
end if

if len(Trim(Request("eventlistsize"))) > 0 then
	Session("eventlist_pagesize") = CInt(Trim(Request("eventlistsize")))
end if

'=================================================
' job values
'=================================================
if len(Trim(Request("jobsrefreshrate"))) > 0 then
	Session("joblist_pollrate") = CInt(Trim(Request("jobsrefreshrate")))
end if

if len(Trim(Request("JOBLISTSIZE"))) > 0 then	
	Session("joblist_pagesize") = CInt(Trim(Request("JOBLISTSIZE")))	
end if



'=================================================
' java plugin values
'=================================================
if len(Trim(Request("java_plugin"))) > 0 then
	Session("java_plugin") = TRUE	
else
	Session("java_plugin") = FALSE
end if


'=================================================
' ASP Timeout values
'=================================================

if len(Trim(Request("QDB_ScriptTimeout"))) > 0 then
	Session("QDB_ScriptTimeout") = Trim(Request("QDB_ScriptTimeout"))
	Server.ScriptTimeout = Session("QDB_ScriptTimeout")
End if

if len(Trim(Request("QDB_ConnectionTimeout"))) > 0 then
	Session("QDB_ConnectionTimeout") = Trim(Request("QDB_ConnectionTimeout"))
End if

if len(Trim(Request("QDB_CommandTimeout"))) > 0 then
	Session("QDB_CommandTimeout") = Trim(Request("QDB_CommandTimeout"))
End if

if len(Trim(Request("QDB_SessionTimeout"))) > 0 then
	Session("QDB_SessionTimeout") = Trim(Request("QDB_SessionTimeout"))
	Session.Timeout = Session("QDB_SessionTimeout")
End if


'=================================================
' General values
'=================================================

szStartingPage = Trim(Request("StartingPage"))
if Len(szStartingPage) > 0 Then
	Session("StartingPage") = szStartingPage
End if
%>


<!----------------------Header ------------------------>
<!--
<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
	<TR>
		<TH NOWRAP BGCOLOR=<%=Session("headingBgColor")%> ALIGN=Left >
			<FONT COLOR="#FFFFFF" SIZE=6>&nbsp;<%=SC_SAVE_PREFERENCES%></FONT>
		</TH>
		<TD BGCOLOR=<%=Session("headingBgColor")%> VALIGN=Middle ALIGN=Right WIDTH=100%>
			<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
			&nbsp;
		</TD>
	</TR>
</TABLE>
-->
<body bgcolor="#FFFFFF">
<!--
<P>
-->
<%
UpdateUserProfile()
%>

<B><%=SC_ACCOUNT_UPDATED%></B><p>

<div align="left">

<table class=olapTable style="TABLE-LAYOUT: auto; BORDER-COLLAPSE: collapse" cellSpacing=0 cellPadding=0 border=0>
    <tr class=DarkPurpleBackground>
        <td scope="col" class=olapDimensionCol><B><%=SC_KEY%></B></td>
        <td scope="col" class=olapDimensionCol><B><%=SC_VALUE%></B></td>
    </tr>
<%
	CreateTableEntry SC_PORTAL_POLL_RATE, "portal_pollrate", oNonePollDictionary
	CreateTableEntry SC_MACHINE_LIST_POLL_RATE, "machinelist_pollrate", oNonePollDictionary
    CreateTableEntry SC_MACHINE_LIST_PAGE_SIZE, "machinelist_pagesize", oRowDictionary
	CreateTableEntry SC_EVENT_LIST_POLL_RATE, "eventlist_pollrate", oNonePollDictionary
    CreateTableEntry SC_EVENT_LIST_PAGE_SIZE, "eventlist_pagesize", oRowDictionary
	CreateTableEntry SC_JOB_LIST_POLL_RATE, "joblist_pollrate", oNonePollDictionary
    CreateTableEntry SC_JOB_LIST_PAGE_SIZE, "joblist_pagesize", oRowDictionary
	CreateTableEntry SC_SCRIPT_TIMEOUT, "QDB_ScriptTimeout", oPollDictionary
	CreateTableEntry SC_CONNECTION_TIMEOUT, "QDB_ConnectionTimeout", oShortPollDictionary
	CreateTableEntry SC_COMMAND_TIMEOUT, "QDB_CommandTimeout", oShortPollDictionary
	CreateTableEntry SC_SESSION_TIMEOUT, "QDB_SessionTimeout", oLongPollDictionary
	CreateTableEntry SC_STARTING_PAGE, "StartingPage", null
%>
</table>
</div>

</BODY>
</HTML>
