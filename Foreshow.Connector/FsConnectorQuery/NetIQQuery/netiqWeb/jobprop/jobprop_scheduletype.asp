<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<%
'CheckLoginStatusFromWizardFrame()
nCurrentVersID = Session("jobprop_nCurrentVersID")
'Response.Write "nCurrentVersID="&nCurrentVersID
szChecked = "runonce"

	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "0" Then
		szChecked = "runonce"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "1" Then
		szChecked = "reginterval"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "2" Then
		szChecked = "xnum"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "3" Then
		szChecked = "daily"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "4" Then
		szChecked = "weekly"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "5" Then
		szChecked = "monthly"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "6" Then
		szChecked = "async"
	End if

	
%>
<HTML>
<HEAD>

<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">

<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<TITLE></TITLE>
</HEAD>
<form id=form1 name=form1>
<BODY bgcolor="white">
<SCRIPT language=javascript>
var g_checked = "<%=szChecked%>";
var g_async = "<%=UCase(Session("jobprop_AsyncAllowed_" & nCurrentVersID))%>";
var g_runonce = "<%=UCase(Session("jobprop_RunOnceAllowed_" & nCurrentVersID))%>";
var g_reginterval = "<%=UCase(Session("jobprop_RegIntAllowed_" & nCurrentVersID))%>";
var g_daily = "<%=UCase(Session("jobprop_DailyAllowed_" & nCurrentVersID))%>";
var g_weekly = "<%=UCase(Session("jobprop_WeeklyAllowed_" & nCurrentVersID))%>";
var g_monthly = "<%=UCase(Session("jobprop_MonthlyAllowed_" & nCurrentVersID))%>";

function SetCheck()
{
	oRadios = document.getElementsByName("schedtype");
	for (i = 0; i < oRadios.length; i++)
	{
		if (oRadios[i].value == g_checked)
			oRadios[i].checked = true;
	}
}
function DisableSchedTypes()
{
	oRadios = document.getElementsByName("schedtype");
	if (g_runonce == "FALSE")
		oRadios[0].disabled = true;
	if (g_reginterval == "FALSE")
		oRadios[1].disabled = true;
	if (g_reginterval == "FALSE")
		oRadios[2].disabled = true;
	if (g_daily == "FALSE")
		oRadios[3].disabled = true;
	if (g_weekly == "FALSE")
		oRadios[4].disabled = true;
	if (g_monthly == "FALSE")
		oRadios[5].disabled = true;									
	if (g_async == "FALSE")
		oRadios[6].disabled = true;		
/*	if (g_async == "TRUE")
	{
		for (i = 0; i < oRadios.length; i++)
		{
			if (oRadios[i].value != "async")
				oRadios[i].disabled = true;
		}
	}
	else
	{
		for (i = 0; i < oRadios.length; i++)
		{
			if (oRadios[i].value == "async")
				oRadios[i].disabled = true;
		}
	}
*/
}

function ScheduleType(oRadio)
{
	switch (oRadio.value)
	{
		case "runonce":
			szUrl = "RunOnceSchedule.asp";
			break;
		case "reginterval":
			szUrl = "RegIntervalSchedule.asp";
			break;
		case "xnum":
			szUrl = "XNumSchedule.asp";
			break;
		case "daily":
			szUrl = "DailySchedule.asp";
			break;
		case "weekly":
			szUrl = "WeeklySchedule.asp";
			break;
		case "monthly":
			szUrl = "MonthlySchedule.asp";
			break;
		case "async":
			szUrl = "AsyncSchedule.asp";
			break;
	}			
	szUrl = "jobprop_" + szUrl;
	parent.schedContent.location.replace(szUrl);
}

</SCRIPT>
<br>

<table BORDER="0" width=150" height="225" align=left cellspacing=0 bgcolor="lightgrey">
<tr height="25"><td colspan="2" bgcolor=#6666CC STYLE="color:white;">&nbsp;<B><%=SC_SCHEDULE_TYPE%>:</B></td></tr>
<tr><td ><INPUT id=radio1 value=runonce type=radio onclick="javascript:ScheduleType(this);" name=schedtype checked></td><td><%=SC_RUN_ONCE%></td></tr>
<tr><td ><INPUT id=radio1 value=reginterval type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_REGULAR_INTERVALS%></td></tr>
<tr><td ><INPUT id=radio1 value=xnum type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_X_NUMBER_OF_TIMES%></td></tr>
<tr><td ><INPUT id=radio1 value=daily type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_DAILY_SCHEDULE%></td></tr>
<tr><td ><INPUT id=radio1 value=weekly type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_WEEKLY_SCHEDULE%></td></tr>
<tr><td ><INPUT id=radio1 value=monthly type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_MONTHLY_SCHEDULE%></td></tr>
<tr><td ><INPUT id=radio1 value=async type=radio onclick=javascript:ScheduleType(this); name=schedtype></td><td><%=SC_ASYNC%></td></tr>
</table>
</form>
</BODY>

<SCRIPT language=javascript>
SetCheck();
DisableSchedTypes();
</SCRIPT>
</HTML>
