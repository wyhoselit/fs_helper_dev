<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="KPCSchedule.inc" -->

<%
Function ProcessRequests()
	Dim nJobID
	nJobID = Request("JobID")
	if Len(nJobID) > 0 Then
		Session("JobID") = nJobID
	End if
End Function

Function CreateDetailsRow(ByVal szLabel, ByVal szValue)
	if Len(Trim(szValue)) = 0 Then
		Exit Function
	End if
%>
	<TR>
		<TD CLASS="altrow1" VALIGN="top" ALIGN="right" COLSPAN=2>
			<%=szLabel%>:&nbsp;&nbsp;
		</TD>
		<TD CLASS="normrow" VALIGN="top" WIDTH="100%" COLSPAN="2">
			&nbsp;&nbsp;<B><%=szValue%></B>
		</TD>
	</TR>
<%
End Function

Function CreateParameterRow(ByVal szParameter, ByVal szValue, ByVal szUnit, ByVal bIsPassword, ByVal bHasOverride, ByVal szOverride)
	
	'ENG210688 Skip the Class ID Parameter
	if InStr(1, szParameter, "Class ID") > 0 then exit function
	
	Dim szClass
	if (g_nRow mod 2) = 0 Then
		szClass = "normrow"
	else
		szClass = "altrow1"
	End if
	if bIsPassword Then
		szValue = "********"
	End if
	g_nRow = g_nRow + 1
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="<%=szClass%>"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
		<TD CLASS="<%=szClass%>">
			<%=szParameter%>
		</TD>	
		<TD CLASS="<%=szClass%>">
			<%=szValue%>
		</TD>	
<% if bHasOverride then%>		
		<TD CLASS="<%=szClass%>">
			<%=szOverride%>&nbsp;
		</TD>	
<%end if%>		
		<TD CLASS="<%=szClass%>">
			<%=szUnit%>
		</TD>	
		<TD WIDTH="6" CLASS="<%=szClass%>" VALIGN="top" ALIGN="right">&nbsp;</TD>
	</TR>
<%
End Function

Function CreateAdvOptionRow(ByVal szParameter, ByVal szValue)
	Dim szClass
	if (g_nRow mod 2) = 0 Then
		szClass = "normrow"
	else
		szClass = "altrow1"
	End if
	g_nRow = g_nRow + 1
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="<%=szClass%>"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
		<TD CLASS="<%=szClass%>">
			<%=szParameter%>
		</TD>	
		<TD CLASS="<%=szClass%>">
			<%=szValue%>
		</TD>	
		<TD CLASS="<%=szClass%>">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="<%=szClass%>" VALIGN="top" ALIGN="right">&nbsp;</TD>
	</TR>
<%
End Function


Function CreateBlankDetailsRow()
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="8" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD>&nbsp;</TD>
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>

<%
End Function

Function SecondsToMinutes(szSeconds)
	On Error Resume Next
	nVal = CInt(szSeconds)
	If Err.Number <> 0 Then
		nVal = 1200
	End if
	Err.Clear    
	nVal = nVal / 60
	SecondsToMinutes = CStr(nVal)	
End Function

Function DisplayActions()
	Dim nActionCount, nParameterCount, szName, nRepeatCnt, nActionLocation, szActionHost, nActionCtrl, nActionType, nActionSchedule
	Dim szActionLocationArray, szActionTypeArray, szActionScheduleArray, szActionLocation, szActionType, szActionSchedule
	szActionLocationArray = Array(SC_MS, SC_MC, SC_PROXY)
	szActionTypeArray = Array(SC_NEW_EVENT, SC_REPEAT_EVENT, SC_CLOSE_EVENT, SC_CLOSE_JOB, SC_STATE_CHANGE)
	szActionScheduleArray = Array(SC_ALWAYS, SC_WORK_HOURS, SC_NON_WORK_HOURS, SC_WEEKDAYS, SC_WEEKENDS)
' add the custom action schedules
	Set oRecordset = CustomActionScheduleRecordset()
	nIndex = UBound(szActionScheduleArray) + 1
	Redim Preserve szActionScheduleArray(UBound(szActionScheduleArray) + oRecordset.RecordCount)
	while not oRecordset.EOF
		szActionScheduleArray(nIndex) = oRecordset("name")
		nIndex = nIndex + 1
		oRecordset.MoveNext
	Wend
	oRecordset.Close
'	for i = LBound(szActionScheduleArray) to UBound(szActionScheduleArray)
'		Response.write "i: " & szActionScheduleArray(i) & "<BR>"
'	Next
	Set oActions = KSProperties.Actions
	nActionCount = oActions.Count
	for i = 0 to nActionCount - 1
		szName = oActions.Value(i)
		nRepeatCnt = oActions.RepeatCnt(i)
		nActionLocation = oActions.ActionLocation(i)
		szActionHost = oActions.ActionHost(i)
		nActionCtrl = oActions.ActionCtrl(i)
		nActionType = oActions.ActionType(i)
		nActionSchedule = oActions.ActionSchedule(i)
'Response.write "nActionSchedule: " & nActionSchedule
		szActionLocation = szActionLocationArray(nActionLocation - 1)
		if nActionLocation = LOC_PROXY Then
			szActionLocation = szActionLocation & " - " & szActionHost
		End if
		On Error Resume Next
		szActionType = szActionTypeArray(nActionType - 1)
		If Err.Number <> 0 Then
			szActionType = SC_UNKNOWN_ACTION_TYPE
		End if
		if nActionType = TYPE_RepeatEvt Then
			szActionType = szActionType & " - " & nRepeatCnt
		End if
		szActionSchedule = szActionScheduleArray(nActionSchedule - 1)
%>
	<BR>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/c_or_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		
		<TD CLASS="tablehead2" ALIGN="left" VALIGN="middle" NOWRAP>
			<FONT CLASS="reallybig"><FONT CLASS="white"><%=SC_ACTION%>: <B><%=szName%>&nbsp;</B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="top" ALIGN="right"><IMG SRC="images/c_or_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" HEIGHT="5" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="middle" WIDTH="8" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
<%
		CreateDetailsRow SC_LOCATION, szActionLocation
		CreateDetailsRow SC_TYPE, szActionType
		CreateDetailsRow SC_SCHEDULE, szActionSchedule

	Set oActionParameters = oActions.Parameters(i)
	bActionHasOverrides = oActionParameters.HasOverrides		
%>
	</TABLE>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" VALIGN="middle">
			<B CLASS="white"><%=SC_PARAMETER%></B>
		</TD>	
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_VALUE%></B>
		</TD>	
<%if bActionHasOverrides then%>		
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_OVERRIDE%>&nbsp;</B>
		</TD>	
<%end if%>		
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_UNITS%></B>
		</TD>	
		<TD WIDTH="6" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
	</TR>
<%
nParameters = oActionParameters.Count
for j = 0 to nParameters - 1
	szParameter = oActionParameters.Message(j)
	szValue = CheckVar(oActionParameters.Value(j))
	szUnit = CheckVar(oActionParameters.Units(j))
	bIsPassword = oActionParameters.IsPassword(j)
	if bActionHasOverrides then
		szOverride = CheckVar(oActionParameters.OverrideValue(j))
	else
		szOverride = ""
	end if		
	CreateParameterRow szParameter, szValue, szUnit, bIsPassword, bActionHasOverrides, szOverride
Next
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="bottom" CLASS="tablehead2"><IMG SRC="images/c_or_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD CLASS="tablehead2" COLSPAN="4" VALIGN="middle">
			 <FONT CLASS="reallybig"><FONT CLASS="white">&nbsp;</B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_or_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
</TABLE>
<%
	Next
End Function

Dim nEventID, g_nRow, appObject, jobObject, KSProperties, g_oMatching, g_szMatchingObjects, szObjectName, szPhysicalNodeName, szNodeNameLink

CheckLoginStatus
ProcessRequests

g_szMatchingObjects = ""
g_nRow = 0

'Set appObject = CreateAppObject()
Set appObject = GetAppObject()
Set jobObject = appObject.Jobs
'Response.write Session("JobID")
'response.end
jobObject.SetFilter JOBFILTER_JOBID, Cstr(Session("JobID")), ""
Set KSProperties = jobObject.Parse
Set KSParameters = KSProperties.Parameters
Set g_oMatching = KSProperties.Matching

select case KSProperties.ScheduleMode
	case "0"
		scheduleType = SC_RUN_ONCE
	case "1"
		scheduleType = SC_REGULAR_INTERVALS
		nInterval = KSProperties.EveryNTimes
			Select Case KSProperties.IntervalUnit
				Case "0"
					szIntervalUnit = SC_SECONDS
				Case "1"
					szIntervalUnit = SC_MINUTES
				Case "2"
					szIntervalUnit = SC_HOURS
			End Select
	Case "2"
		scheduleType = SC_X_NUMBER_OF_TIMES
		nInterval = KSProperties.EveryNTimes
		Select Case KSProperties.IntervalUnit
			Case "0"
				szIntervalUnit = SC_SECONDS
			Case "1"
				szIntervalUnit = SC_MINUTES
			Case "2"
				szIntervalUnit = SC_HOURS
		End Select
	Case "3"
		scheduleType = SC_DAILY_SCHEDULE
		nInterval = KSProperties.EveryNDays
		szIntervalUnit = SC_DAYS
	Case "4"
		scheduleType = SC_WEEKLY_SCHEDULE
		nInterval = KSProperties.EveryNWeeks
		szIntervalUnit = SC_WEEKS
	Case "5"
		scheduleType = SC_MONTHLY_SCHEDULE
		nInterval = KSProperties.EveryNWeeks
		szIntervalUnit = SC_MONTHS
End Select
If (KSProperties.ScheduleMode <> 0) Then
	szInterval = SC_EVERY & " " & nInterval & " " & szIntervalUnit
End if
if (KSProperties.ScheduleMode = 2) Then
	szEndAfter = KSProperties.Iteration & " " & SC_TIMES
End if
If (KSProperties.ScheduleMode = 4) Then
	szDays = ""
	if (KSProperties.EveryNDays and 1) Then
		szDays = szDays & SC_SUNDAY & ", "
	End if
	if (KSProperties.EveryNDays and 2) Then
		szDays = szDays & SC_MONDAY & ", "
	End if
	if (KSProperties.EveryNDays and 4) Then
		szDays = szDays & SC_TUESDAY & ", "
	End if
	if (KSProperties.EveryNDays and 8) Then
		szDays = szDays & SC_WEDNESDAY & ", "
	End if
	if (KSProperties.EveryNDays and 16) Then
		szDays = szDays & SC_THURSDAY & ", "
	End if
	if (KSProperties.EveryNDays and 32) Then
		szDays = szDays & SC_FRIDAY & ", "
	End if
	if (KSProperties.EveryNDays and 64) Then
		szDays = szDays & SC_SATURDAY & ", "
	End if
	szDays = Left(szDays, Len(szDays) - 2)
End if
If (KSProperties.ScheduleMode = 5 and KSProperties.MonthlyUnit <> 7) Then
	Select Case KSProperties.MonthlyUnit
		Case "0"
			szWeekDay = SC_SUNDAY
		Case "1"
			szWeekDay = SC_MONDAY
		Case "2"
			szWeekDay = SC_TUESDAY
		Case "3"
			szWeekDay = SC_WEDNESDAY
		Case "4"
			szWeekDay = SC_THURSDAY
		Case "5"
			szWeekDay = SC_FRIDAY
		Case "6"
			szWeekDay = SC_SATURDAY
		Case "8"
			szWeekDay = SC_WEEKDAY
		Case "9"
			szWeekDay = SC_WEEKEND
	End Select
	szWeek = ""
	if (KSProperties.RelativeInterval and 1) Then
		szDays = szDays & SC_THE & " " & SC_FIRST & " " & szWeekDay & ", "
	End if
	if (KSProperties.RelativeInterval and 2) Then
		szDays = szDays & SC_THE & " " & SC_SECOND & " " & szWeekDay & ", "
	End if
	if (KSProperties.RelativeInterval and 4) Then
		szDays = szDays & SC_THE & " " & SC_THIRD & " " & szWeekDay & ", "
	End if
	if (KSProperties.RelativeInterval and 8) Then
		szDays = szDays & SC_THE & " " & SC_FOURTH & " " & szWeekDay & ", "
	End if
	if (KSProperties.RelativeInterval and 16) Then
		szDays = szDays & SC_THE & " " & SC_LAST & " " & szWeekDay & ", "
	End if
	szDays = Left(szDays, Len(szDays) - 2)
End if
If (KSProperties.ScheduleMode = 5 and KSProperties.MonthlyUnit = 7) Then
	szDays = ""
	for i = 1 to 30
		if (KSProperties.EveryNDays and CLng(2^i)) Then
			szDays = szDays & i & ", "
		End if
	Next
	if (KSProperties.EveryNDays < 0) Then 'overflow
		szDays = szDays & 31 & ", "
	End if
	if (KSProperties.EveryNDays and 1) Then
		szDays = szDays & SC_LAST_DAY & ", "
	End if
	szDays = Left(szDays, Len(szDays) - 2)
End if
If (KSProperties.ScheduleMode < 3) Then
	if (CLng(KSProperties.StartDate) = 0 and CLng(KSProperties.StartTime) = CLng(START_NOW_TIME)) Then
		szStartTime = SC_NOW
	else
		szStartTime = FormatDate(KSProperties.StartDate) & " " & FormatTime(KSProperties.StartTime)
	End if
	If (KSProperties.ScheduleMode = 1) Then
		If (KSProperties.EndDate = 99991231) Then
			szEndTime = SC_NEVER
		Else
			szEndTime = FormatDate(KSProperties.EndDate) & " " & FormatTime(KSProperties.Endtime)
		End if
	End if
else
	if (KSProperties.StartDate = 0) Then
		szStartDate = SC_NOW
	else
		szStartDate = FormatDate(KSProperties.StartDate)
	End if
	if (KSProperties.EndDate = STOP_NEVER_DATE) Then
		szEndDate = SC_NO_END_DATE
	else
		szEndDate = FormatDate(KSProperties.EndDate)
	End if
	if (KSProperties.EveryNTimes = 0) Then
		szDailyFrequency = SC_ONCE
	else
		Select Case KSProperties.IntervalUnit
			Case "0"
				szIntervalUnit = SC_SECONDS
			Case "1"
				szIntervalUnit = SC_MINUTES
			Case "2"
				szIntervalUnit = SC_HOURS
		End Select
		szDailyFrequency = SC_EVERY & " " & KSProperties.EveryNTimes & " " & szIntervalUnit
	End if
		szStartTime = FormatTime(KSProperties.StartTime)
	If (KSProperties.EveryNTimes > 0) Then
		szEndTime = FormatTime(KSProperties.EndTime)
	End if
End if

nStatus = GetItem(jobObject, "Status")
szKnowledgeScript = GetItem(jobObject, "KPName")
szKnowledgeScript = StripKSBag(szKnowledgeScript)
szComputer = GetItem(jobObject, "MachineName")
if Session("ParentJobID") = Session("JobID") Then
	nChildCount = GetItem(jobObject, "ChildCount")
	if nChildCount > 1 Then
		szComputer = "..."
	End if
End if
szUser = GetItem(jobObject, "UserName")
nSubmitTime = GetItem(jobObject, "SubmitTime")
nPauseTime = GetItem(jobObject, "PauseTime")

'netiqole doesn't support object matching on jobs
' to iterate through the machines
'for i = 0 to g_oMatching.Count - 1
'	szObjectName = g_oMatching.GetObjectName(i)
'	if Session("ParentJobID") = Session("JobID") Then
''	    szMachineName = g_oMatching.GetMachineName(i)
'	    szMachineName = g_oMatching.GetMachineName(0)
'	    szObjectName = szMachineName & ":" & szObjectName
'	End if
''Response.write g_oMatching.SelectionStateMultiMachs(0, i)
''	if g_oMatching.SelectionStateMultiMachs(0, i) Then
'		g_szMatchingObjects = CreateCommaDelimitedString(g_szMatchingObjects, szObjectName)
''	ENd if
'Next

if Session("ParentJobID") = Session("JobID") Then
	Set oRecordset = ParentJobMatchingRecordset(Session("JobID"), Session("currentViewID"))
Else
	Set oRecordset = ChildJobMatchingRecordset(Session("JobID"))
End if
while not oRecordset.EOF
	if Session("ParentJobID") = Session("JobID") and oRecordset("MachineName") <> oRecordset("Name") Then
		szObjectName = oRecordset("MachineName") & ":" & oRecordset("Name")
	else
		szObjectName = oRecordset("Name")
	End if
	g_szMatchingObjects = CreateCommaDelimitedString(g_szMatchingObjects, szObjectName)
	oRecordset.MoveNext
Wend
oRecordset.Close

Set eventIDRecordset = EventIDFromJobIDRecordset(Session("JobID"))

eventIDArray = Array()
nodeNameArray = Array()

while not eventIDRecordset.EOF
'
'	nEventID = eventIDRecordset("EventID")
	szEventID = eventIDRecordset("EventID")
	szTempName = eventIDRecordset("NodeName")
	if isNull(szTempName) then
		szTempName = " "
	end if
	If not IsInArray(eventIDArray, szEventID) then
		AddToArray eventIDArray, szEventID
		AddToArray nodeNameArray, szTempName
	end if
	eventIDRecordset.MoveNext
wend
eventIDRecordset.Close


'response.Write 	UBound(eventIDArray)
'response.Write 	UBound(nodeNameArray)

'We are only displaying the first physical node name found
'even though there is a list of them
szNodeNameLink = ""
szPhysicalNodeName = ""
if UBound(nodeNameArray) >= 0 then
szPhysicalNodeName = Trim(nodeNameArray(0))
szNodeNameLink = "<a href=""JavaScript:Computers('" & szPhysicalNodeName & "');"">" & szPhysicalNodeName & "</a>"
end if

szComputerLink = "<a href=""JavaScript:Computers('" & szComputer & "');"">" & szComputer & "</a>"
if szComputer = "..." Then
	szComputerLink = szComputer
End if

szEventIDLink = ""
for eventIndex = LBound(eventIDArray) to UBound(eventIDArray)
	nEventID = eventIDArray(eventIndex)
	if eventIndex = LBound(eventIDArray) then
		szEventIDLink = szEventIDLink & "<a href=""JavaScript:TryEvents(" & nEventID & ");"">" & nEventID & "</a>"
	else
		szEventIDLink = szEventIDLink & ", <a href=""JavaScript:TryEvents(" & nEventID & ");"">" & nEventID & "</a>"		
	end if
next		

%>

<HTML>
<HEAD>
<TITLE></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<SCRIPT LANGUAGE="JavaScript" SRC="js/general.js"></SCRIPT>
<SCRIPT LANGUAGE="JavaScript">
<%CreateLocalizedJS%>
</SCRIPT>
</HEAD>
<BODY><FORM NAME="filter" action="#">

<!--the is the main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/c_or_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" COLSPAN="2" VALIGN="middle">
			<FONT CLASS="reallybig"><FONT CLASS="white"><%=SC_DETAILS%>: <B><%=SC_JOB%>&nbsp;<%=Session("JobID")%></B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" ALIGN="left"><IMG SRC="<%=GetBigJobStatusGraphic(nStatus)%>" BORDER="0" ALT="<%=GetJobStatusString(nStatus)%>"></TD>
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="top" ALIGN="right"><IMG SRC="images/c_or_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" HEIGHT="5" CLASS="altrow1"><IMG SRC="images/cleardot.gif" WIDTH="1" HEIGHT="5"></TD>
		<TD CLASS="altrow1" VALIGN="middle" WIDTH="125" ALIGN="right"><IMG SRC="images/cleardot.gif" WIDTH="125" HEIGHT="1"></TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
<%
CreateDetailsRow SC_KNOWLEDGE_SCRIPT, szKnowledgeScript
CreateDetailsRow SC_STATUS, GetJobStatusString(nStatus)
CreateBlankDetailsRow
CreateDetailsRow SC_COMPUTER, szComputerLink
CreateDetailsRow SC_EVENT_ID, szEventIDLink
CreateDetailsRow SC_USER, szUser
CreateBlankDetailsRow
CreateDetailsRow SC_SUBMIT_TIME, UTCToDate(nSubmitTime)
CreateDetailsRow SC_STOP_TIME, UTCToDate(nPauseTime)
CreateBlankDetailsRow
CreateDetailsRow SC_SCHEDULE_TYPE, scheduleType
CreateDetailsRow SC_INTERVAL, szInterval
CreateDetailsRow SC_END_AFTER, szEndAfter
CreateDetailsRow SC_ON_DAYS, szDays
CreateDetailsRow SC_START_DATE, szStartDate
CreateDetailsRow SC_START_TIME, szStartTime
CreateDetailsRow SC_END_DATE, szEndDate
CreateDetailsRow SC_END_TIME, szEndTime
CreateDetailsRow SC_DAILY_FREQUENCY, szDailyFrequency

if Len(g_szMatchingObjects) > 0 Then
	CreateBlankDetailsRow
	CreateDetailsRow SC_OBJECTS, g_szMatchingObjects
End if
if CLng(Session("ParentJobID")) <> CLng(Session("JobID")) Then
	szParentJobIDLink = "<a href=""JavaScript:ParentJobs(" & Session("ParentJobID") & ");"">" & "Job" & " " & Session("ParentJobID") & "</a>"
	CreateDetailsRow SC_PARENT, szParentJobIDLink
End if

if Len(szPhysicalNodeName) > 0 Then
	CreateDetailsRow SC_PHYSICALNODENAME, szNodeNameLink
End if

nParameters = KSParameters.Count
bKSHasOverrides = KSParameters.HasOverrides
%>
	</TABLE>
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" VALIGN="middle">
			<B CLASS="white"><%=SC_PARAMETER%></B>
		</TD>	
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_VALUE%></B>
		</TD>	
<%if bKSHasOverrides then%>		
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_OVERRIDE%>&nbsp;</B>
		</TD>	
<%end if%>		
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_UNITS%></B>
		</TD>	
		<TD WIDTH="6" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
	</TR>
<%

for i = 0 to nParameters - 1
	szParameter = KSParameters.Message(i)
	szValue = CheckVar(KSParameters.Value(i))
	szUnit = CheckVar(KSParameters.Units(i))
	bIsPassword = KSParameters.IsPassword(i)
	if bKSHasOverrides then
		szOverride = CheckVar(KSParameters.OverrideValue(i))
	else
		szOverride = ""
	end if
	CreateParameterRow szParameter, szValue, szUnit, bIsPassword, bKSHasOverrides, szOverride
Next
%>
	
</TABLE>

<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" VALIGN="middle">
			<B CLASS="white"><%=SC_ADVANCED & " " & SC_EVENTOPTIONS_PARENTHESIZED%></B>
		</TD>	
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_VALUE%></B>
		</TD>	
		<TD CLASS="tablehead2">&nbsp;</TD>
		<TD WIDTH="6" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
	</TR>
<%
'szAgentBuildHigh = KSProperties.AgentBuildHigh
szCollapsingInterval = KSProperties.CollapsingInterval
szUseLastEvent = KSProperties.UseLastEvent
szEventOccurrences = KSProperties.EventOccurrences
szEventInterval = KSProperties.EventInterval
szStateChange = KSProperties.StateChange
szStateChangeSeverity = KSProperties.StateChangeSeverity
szAutoAck = KSProperties.AutoAck

bIsReportKS = KSProperties.IsReportKS
szDataCollectCfg = KSProperties.DataCollectCfg
szDataCollectIter = KSProperties.DataCollectIter
szDataCollectAverage = KSProperties.DataCollectAverage
szDataCollectOnEvent = KSProperties.DataCollectOnEvent
szDataCollectOnEventStop = KSProperties.DataCollectOnEventStop
szDataUploadRDB = KSProperties.DataUploadRDB


'Advanced Event options
	szParameter = SC_COLLAPSEEEVENTS
	if szCollapsingInterval = "0" then
		szValue = SC_OFF
	else	
		szValue = SC_ON_2
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_TIMEINTERVAL
	if szCollapsingInterval = "0" then
		szValue = "&nbsp;"
	else	
		szValue = SecondsToMinutes(szCollapsingInterval) & " " & SC_MINUTES
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_TIMEINTERVALTYPE
	if szCollapsingInterval = "0" then
		szValue = "&nbsp;"
	else	
		if szUseLastEvent = "0" then
			szValue = SC_INITOCCUR
		else
			szValue = SC_MOSTRECENTOCCUR 
		end if
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_RAISEEVENT
	if Len(szEventOccurrences) > 0 then
		szValue = szEventOccurrences & " " & SC_TIMES
	else
		szValue = "&nbsp;"
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_INTERVAL_FOR_IGNORING_DUPLICATE_EVENTS 
	if Len(szEventInterval) > 0 then
		szValue = szEventInterval & " " & SC_JOBITERATIONS2 
	else
		szValue = "&nbsp;"
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_GENNEWEVENT 
	if szStateChange = "0" then
		szValue = SC_OFF
	else	
		szValue = SC_ON_2
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_NEWEVENTSEV 
	if szStateChange = "0" then
		szValue = "&nbsp;"
	else	
		szValue = szStateChangeSeverity
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_AUTOACK 
	if szStateChange = "0" then
		szValue = "&nbsp;"
	else	
		if szAutoAck <> "1" then
			szValue = SC_OFF
		else	
			szValue = SC_ON_2
		end if
	end if	
	CreateAdvOptionRow szParameter, szValue
'Next
if not bIsReportKS then
%>
</TABLE>
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" VALIGN="middle">
			<B CLASS="white"><%=SC_ADVANCED & " " & SC_DATAOPTIONS_PARENTHESIZED%></B>
		</TD>	
		<TD CLASS="tablehead2" VALIGN="middle" WIDTH="50">
			<B CLASS="white"><%=SC_VALUE%></B>
		</TD>	
		<TD CLASS="tablehead2">&nbsp;</TD>
		<TD WIDTH="6" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
	</TR>
<%
'nParameters = KSParameters.Count
	szParameter = SC_DATADETAILS
	if szDataCollectCfg = "1" then
		szValue = SC_ON_2		
	else	
		szValue = SC_OFF
	end if
	CreateAdvOptionRow szParameter, szValue

	szParameter = SC_DATAPOINTSONLY
	if szDataCollectCfg = "1" then
		szValue = SC_OFF
	else
		szValue = SC_ON_2					
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_COLLECTDATAEVERY
	if szDataCollectIter = "0" then
		szValue = "&nbsp;"
	else
		szValue = szDataCollectIter & " " & SC_JOBITERATIONS2
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_CALCAVERAGE
	if szDataCollectIter = "0" or szDataCollectIter = "1" then
		szValue = "&nbsp;"
	else
		if szDataCollectAverage <> "1" then
			szValue = SC_OFF
		else	
			szValue = SC_ON_2
		end if
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_STARTCOLLECTING
	if szDataCollectOnEvent = "0" then
		szValue = SC_OFF
	else	
		szValue = SC_ON_2
	end if
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_STOPCOLLECTING
	if szDataCollectOnEvent = "0" then
		szValue = "&nbsp;"
	else
		if szDataCollectOnEventStop <> "1" then
			szValue = SC_OFF
		else	
			szValue = SC_ON_2
		end if
	end if	
	CreateAdvOptionRow szParameter, szValue
	
	szParameter = SC_UPLOADDATA
	if szDataUploadRDB <> "1" then
		szValue = SC_OFF
	else	
		szValue = SC_ON_2
	end if
	CreateAdvOptionRow szParameter, szValue
end if 'not bIsReportKS
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="bottom" CLASS="tablehead2"><IMG SRC="images/c_or_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD CLASS="tablehead2" COLSPAN="3" VALIGN="middle">
			 <FONT CLASS="reallybig"><FONT CLASS="white">&nbsp;</B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_or_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
</TABLE>



<%
DisplayActions
%>

<XML ID="oXMLDOMDocument"></XML>
</FORM>
</BODY>
</HTML>
