<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
CheckLoginStatusFromWizardFrame()
Dim szUser, g_szRows, nCurrentVersID
nCurrentVersID = Session("jobprop_nCurrentVersID")
'Response.write "nCurrentVersID1=" &nCurrentVersID
'Response.end
 if not Session("jobprop_schedIsLoaded_" & nCurrentVersID) then
	FetchKSSchedule(nCurrentVersID)
 end if
 
 	szUrl = ""
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "0" Then
		szUrl = "RunOnceSchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "1" Then
		szUrl = "RegIntervalSchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "2" Then
		szUrl = "XNumSchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "3" Then
		szUrl = "DailySchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "4" Then
		szUrl = "WeeklySchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "5" Then
		szUrl = "MonthlySchedule.asp"
	End if
	if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "6" Then
		szUrl = "AsyncSchedule.asp"
	End if
	szUrl = "jobprop_" + szUrl
'Response.Write "szurl="	& szUrl
 

%>
<TITLE>
</TITLE>
<FRAMESET FRAMEBORDER="0" BORDER="YES" FRAMESPACING="0" COLS="150,*">
<FRAME NAME="schedType" MARGINWIDTH="0" MARGINHEIGHT="0" SRC="jobprop_scheduletype.asp"
FRAMEBORDER="no" NORESIZE SCROLLING="no" TITLE="Schedule Types">
<FRAME NAME="schedContent" MARGINWIDTH="12" MARGINHEIGHT="0" SRC=<%=szUrl%> TITLE="Schedule Content">
</FRAMESET>