<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
'### Copyright (c) 1995, 1996, 1997, 1998 NetIQ Corporation.  
'### All rights reserved.
'###
'### ksschedule.asp
'###

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties(appObject)
	Response.write KSProperties.ScheduleMode & " "
	Response.write KSProperties.Iteration & " "
	Response.write KSProperties.MonthlyUnit & " "
	Response.write KSProperties.IntervalUnit & " "
	Response.write KSProperties.EveryNTimes & " "
	Response.write KSProperties.EveryNDays & " "
	Response.write KSProperties.EveryNWeeks & " "
	Response.write KSProperties.StartDate & " "	
	Response.write KSProperties.EndDate & " "
	Response.write KSProperties.StartTime & " "
	Response.write KSProperties.EndTime & " "
	Response.write KSProperties.RelativeInterval & " "
	Response.write KSProperties.CollapsingInterval & " "
	Response.write KSProperties.EventOccurrences
	' ### LOGOFF OF THE QDB
	AppObject.Logoff
	Set AppObject = Nothing
%>