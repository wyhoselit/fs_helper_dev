<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<!--#include File="KPCScheduleStrings.inc"-->

<%
'Response.write Session("jobprop_ksid") & chr(10)
Dim valueString
bIsIE = IsIEBrowser()
valueString = ""
submitAction = Request("submitAction")
nCurrentVersID = Session("jobprop_nCurrentVersID")
if len(submitAction) > 0 then
'Save data
	'START TIME AND START DATE
	if Request("sched_starttype") = "sched_startnow" then 'Start now
		Session("jobprop_StartDate_" & nCurrentVersID) = "0"
		Session("jobprop_StartTime_" & nCurrentVersID) = "0"
	else
		'start time
		szhour = Request("sched_starthour")
		szmin = Request("sched_startmin")
		if Len(Request("sched_startpm")) > 0 then
			bpm = true
		else
			bpm = false
		end if
		'startdate
		startdate = Request("sched_startdate")
		if IsDate(startdate) then
			oDate = CDate(startdate)
			szyear = Year(oDate)'Request("sched_startyear")
			szmonth = Month(oDate)'Request("sched_startmonth")
			szday = Day(oDate)'Request("sched_startday")
'		Response.Write "pm=" & bpm & chr(10)
'		Response.Write MakeNetiqTime(szhour,szmin,"00", bpm) & chr(10)
'		Response.Write MakeNetiqDate(szmonth,szday,szyear) & chr(10)
			Session("jobprop_StartDate_" & nCurrentVersID) = MakeNetiqDate(szmonth,szday,szyear)
			Session("jobprop_StartTime_" & nCurrentVersID) = MakeNetiqTime(szhour,szmin,"00", bpm)				
		else 'could not translate the date
			Session("jobprop_StartDate_" & nCurrentVersID) = "0"
			Session("jobprop_StartTime_" & nCurrentVersID) = "0"
		end if
	end if
	'EVERY N INTERVAL
	everyNTimes = Request("sched_everyiter")
	intervalUnit = Request("sched_everytype")
	intervalUnitIdx = "0"
	if intervalUnit = SC_SECONDS_CAPITALIZED then
		intervalUnitIdx = INTERVAL_SECONDS_STRING
	elseif	intervalUnit = SC_MINUTES_CAPITALIZED then
		intervalUnitIdx = INTERVAL_MINUTES_STRING
	else
		intervalUnitIdx = INTERVAL_HOURS_STRING
	end if
	Session("jobprop_EveryNTimes_" & nCurrentVersID) = everyNTimes
	Session("jobprop_IntervalUnit_" & nCurrentVersID) = intervalUnitIdx
	'END AFTER N TIMES
	iteration = Request("sched_endafter")
	Session("jobprop_Iteration_" & nCurrentVersID) = iteration
	
'	Response.Write everyNTimes & chr(10)
'	Response.Write intervalUnit & chr(10)
'	Response.Write iteration & chr(10)	
'	Response.End		

	Session("jobprop_ScheduleMode_" & nCurrentVersID) = "2"
	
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
	parent.parent.propmenu.GotoCurrentPage('<%=submitAction%>');
	</script>
	<%	
		
	Response.end
end if



if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "2" Then
	startDate = Session("jobprop_StartDate_" & nCurrentVersID)
	startTime = Session("jobprop_StartTime_" & nCurrentVersID)
	everyNTimes = Session("jobprop_EveryNTimes_" & nCurrentVersID)
	intervalUnit = Session("jobprop_IntervalUnit_" & nCurrentVersID)
	iteration = Session("jobprop_Iteration_" & nCurrentVersID)
else 'JUST LOAD DEFAULTS
	startDate = "0"
	startTime = "999999"
	everyNTimes = "5"
	intervalUnit = "1" 
	iteration = "1"
end if	
'Response.Write "-" &startDate
'Response.Write "-" &startTime
%>
<HTML>
<HEAD>

<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">


<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<TITLE></TITLE>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
</HEAD>
<form id=form1 name=form1>
<BODY bgcolor="white">
<%if bIsIE then%>
<SCRIPT language="vbscript">
Function ToLocaleStartDate(year, month, day)
'	if Len(document.form1.sched_startdate.value) > 0 then
'		enuDate = document.form1.sched_startdate.value
		'enuDate = # & enuDate & #
'		dt = CDate(enuDate)  
		'dt = DateSerial(99,10,12)
		dt = DateSerial(year, month, day)
		s = CStr(FormatDateTime(dt,2))
		document.form1.sched_startdate.value = s
'	end if	
End Function

Function ToLocaleEndDate(year, month, day)
'	if Len(document.form1.sched_startdate.value) > 0 then
'		enuDate = document.form1.sched_startdate.value
		'enuDate = # & enuDate & #
'		dt = CDate(enuDate)  
		'dt = DateSerial(99,10,12)
		dt = DateSerial(year, month, day)
		s = CStr(FormatDateTime(dt,2))
		document.form1.sched_enddate.value = s
'	end if	
End Function

Function ToEnuStartDate()

	localeDate = ""
	if Len(trim(document.form1.sched_startdate.value)) > 0 then
		localeDate = document.form1.sched_startdate.value
	else
		localeDate = Date()
		'st = CStr(localeDate)
		'MsgBox st
	end if

	'enuDate = # & enuDate & #
	dt = CDate(localeDate)  
	'dt = DateSerial(99,10,12)
	s = CStr(Month(dt) & "/" & Day(dt) & "/" & Year(dt))
	document.form1.sched_startdatehidden.value = s
End Function

Function ToEnuEndDate()
'	if Len(document.form1.sched_startdate.value) > 0 then
		localeDate = document.form1.sched_enddate.value
		'enuDate = # & enuDate & #
		dt = CDate(localeDate)  
		'dt = DateSerial(99,10,12)
		s = CStr(Month(dt) & "/" & Day(dt) & "/" & Year(dt))
		document.form1.sched_enddate.value = s
'	end if	
End Function
</SCRIPT>
<%end if%>


<SCRIPT>

function HandleHour(szHour)
{
//alert("handleh");
	nHour = parseInt(szHour);
	if (nHour > 12)
		nHour = nHour - 12;
	if (nHour == 0)
		nHour = 12;
	return nHour.toString();
}
function HandlePM(szHour)
{

	nHour = parseInt(szHour);
	if (nHour >= 12)
		return true;
	else
		return false;

}
function startradio_onclick(oRadio)
{
	var today = new Date();
//alert(oRadio.id);	
	if (oRadio.id == "sched_startnow")
	{
//alert(oRadio.id);		
		document.getElementById("sched_startcalendar").disabled = true;
		document.getElementById("sched_startdate").disabled = true;
		document.getElementById("sched_starthour").disabled = true;
		document.getElementById("sched_startmin").disabled = true;
//		document.getElementById("sched_startsec").disabled = true;
		document.getElementById("sched_startpm").disabled = true;
//		document.getElementById("sched_startmonth").disabled = true;
//		document.getElementById("sched_startday").disabled = true;		
//		document.getElementById("sched_startyear").disabled = true;
	}
	else
	{
		document.getElementById("sched_startcalendar").disabled = false;
		document.getElementById("sched_startdate").disabled = false;		
		document.getElementById("sched_starthour").disabled = false;
		document.getElementById("sched_startmin").disabled = false;
//		document.getElementById("sched_startsec").disabled = false;
		document.getElementById("sched_startpm").disabled = false;
//		document.getElementById("sched_startmonth").disabled = false;
//		document.getElementById("sched_startday").disabled = false;		
//		document.getElementById("sched_startyear").disabled = false;		


		if (trim(document.getElementById("sched_starthour").value) == "" || trim(document.getElementById("sched_startdate").value)  == "" || trim(document.getElementById("sched_startmin").value) == "")
		{
			
			hours = today.getHours();
			minutes = today.getMinutes();
			month = today.getMonth()+1;
			day = today.getDate();
			year = today.getFullYear();
			szdate = month + "/" + day + "/" + year;
<%if bIsIE then%>		
	vbscript:ToLocaleStartDate(year,month,day);
<%else%>
	document.getElementById("sched_startdate").value = szdate;
<%end if%>			
//document.getElementById("sched_startdate").value = szdate;
			document.getElementById("sched_starthour").value = HandleHour(hours.toString());
			document.getElementById("sched_startmin").value = minutes.toString();
//			document.getElementById("sched_startyear").value = year.toString();
//			document.getElementById("sched_startmonth").value = month.toString();
//			document.getElementById("sched_startday").value = day.toString();
			document.getElementById("sched_startpm").checked = HandlePM(hours.toString());
		//alert(today);
		}
	
	}
}

function LeavePage()
{
//alert("leavepag");
		//EVERY N INTERVALS
		if (!validateInt(document.getElementById("sched_everyiter").value, 1, 255))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_255%>");
			document.getElementById("sched_everyiter").focus();
			return false;
		}
		else
		//END AFTER N TIMES
		if (!validateInt(document.getElementById("sched_endafter").value, 1, 99999))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_99999%>");
			document.getElementById("sched_endafter").focus();
			return false;
		}
	if (document.getElementById("sched_startnow").checked == true)
		return true;
	else
	{
		szStartHour = document.getElementById("sched_starthour").value;
		if (!validateInt(szStartHour, 1, 12))
		{
			alert("<%=SC_INVALID_STARTTIME%>" + ": " + "<%=SC_HOUR_VALUE_MUST_BE_BETWEEN_1_AND_12%>");
			document.getElementById("sched_starthour").focus();
			return false;
		}
		szStartMin = document.getElementById("sched_startmin").value;
		if (!validateInt(szStartMin, 0, 59))
		{
			alert("<%=SC_INVALID_STARTTIME%>" + ": " + "<%=SC_MINUTE_VALUE_MUST_BE_BETWEEN_0_AND_59%>");
			document.getElementById("sched_startmin").focus();
			return false;
		}
<%if bIsIE then%>				
	vbscript:ToEnuStartDate();		
	szStartDate = document.getElementById("sched_startdatehidden").value;
<%else%>
	szStartDate = document.getElementById("sched_startdate").value;
<%end if%>		
//szStartDate = document.getElementById("sched_startdate").value;
		if (!validateDate(szStartDate))
		{
			alert("<%=SC_INVALID_STARTDATE%>");			
			return false;
		}
		else //format sched_startdate to mmddyyyy format
		{		
			formattedStartDate = formatDate(szStartDate);								
			nRet1 = compareDateToToday(formattedStartDate);
			if (nRet1 < 0)
			{
				if (confirm("<%=SC_START_DATE_IS_EARLIER_THAN_CURRENT_DATE_WANT_TO_CONTINUE%>") == false)
					return false;
			}
			if (nRet1 == 0)
			{
				if (document.getElementById("sched_startpm").checked)
					bAM = false;
				else
					bAM = true;
				nRet2 = compareTimeToToday(szStartHour, szStartMin, bAM);
				if (nRet2 < 0)
				{
					if (confirm("<%=SC_START_TIME_IS_EARLIER_THAN_CURRENT_TIME_WANT_TO_CONTINUE%>") == false)
						return false;
				}	
			}
			document.getElementById("sched_startdate").value = formattedStartDate;
		}
	}
	return true;
}

function validateDate(szDate)
{
	tmpDate = szDate;
	re = /-/g;
	formattedDate = tmpDate.replace(re, "/");

//alert(szDate);
	dateVal = Date.parse(formattedDate);
//alert(dateVal);
//oDate = new Date(dateVal)
	if (isNaN(dateVal))
		return false;
	else	
		return true;
		
}

function loadcalendar(textID)
{
//alert("load calendar");
<%if bIsIE then%>				
	vbscript:ToEnuStartDate();
<%end if%>
	szURL = '../wizards/wizard_frame.asp';
	szURL += "?wizard_title="+escape("<%=SC_CALENDAR%>")+"&wizard_frame1=../jobprop/datepicker/calendar.asp?datefield=" + textID;
	openPopupWindow(szURL, 'calendarwizard', 'scrollbars=yes, resizable=yes, width=205, height=230');

}

function updateDateField(textID, szDate)
{
	try
	{
		
		oDate = new Date(szDate);
		month = oDate.getMonth() + 1;
		day   = oDate.getDate();	
		year  = parseInt(parseYearString(szDate));
<%if bIsIE then%>						
		vbscript:ToLocaleStartDate(year,month,day);
<%else%>		
		document.getElementById(textID).value = szDate;
<%end if%>
	}
	catch(e) {}
}

function validateInt(szNum, min, max)
{
	var nNum, lfNum;
	if (isNaN(szNum))
		return false;
	nNum = parseInt(szNum,10); //must include radix
	if (isNaN(nNum))
		return false;
		
	//we should check for fractions and give an error
	lfNum = parseFloat(szNum);
	if (lfNum != nNum)
		return false;
	
	if (nNum < min || nNum > max)
		return false;
	return true;
}

//if date1 is after date2 return 1
//if date1 is before date2 return -1
//if date1 is equal date2 return 0
function compareDates(szDate1, szDate2)
{
	tmpDate = szDate1;
	re = /-/g;
	formattedDate = tmpDate.replace(re, "/");
	nDate1 = Date.parse(formattedDate);
	tmpDate = szDate2;
	formattedDate = tmpDate.replace(re, "/");
	nDate2 = Date.parse(formattedDate);
	
	if (nDate1 > nDate2)
		return 1;
	if (nDate2 > nDate1)
		return -1;
	else
		return 0;
}

function compareDateToToday(szDate)
{
	today = new Date();
	month = today.getMonth()+1;
	day = today.getDate();
	year = today.getFullYear();	
	
	szToday = month + "/" + day + "/" + year;
	return compareDates(szDate, szToday);
}

function compareTimeToToday(szHour1, szMin1, bAM1)
{
	today = new Date();
	hours = today.getHours();
	minutes = today.getMinutes();
		
	szHourToday = HandleHour(hours.toString());
	szMinutesToday = minutes.toString();
	bAMToday = true;
	if (HandlePM(hours.toString()))
		bAMToday = false;	
	return compareTimes(szHour1, szMin1, bAM1, szHourToday, szMinutesToday, bAMToday);
}
//if time1 is after time2 return 1
//if time1 is before time2 return -1
//if time1 is equal time2 return 0
function compareTimes(szHour1, szMin1, bAM1, szHour2, szMin2, bAM2)
{
	nHour1 = parseInt(szHour1);
	nMin1 = parseInt(szMin1);
	nHour2 = parseInt(szHour2);
	nMin2 = parseInt(szMin2);
	
	if (!bAM1 && bAM2)
		return 1;
	if (bAM1 && !bAM2)
		return -1;		
	if (nHour1 == 12)
		nHour1 = 0;
	if (nHour2 == 12)
		nHour2 = 0;
	
	if (nHour1 > nHour2)
		return 1;
	if (nHour1 < nHour2)
		return -1;
	if (nMin1 > nMin2)
		return 1;
	if (nMin1 < nMin2)
		return -1;
	return 0;
	
}

function formatDate(szDate)
{
	tmpDate = szDate;
	re = /-/g;
	formattedDate = tmpDate.replace(re, "/");
	
	oDate = new Date(formattedDate);
	szFormattedDate = (oDate.getMonth() + 1) + "/";
	szFormattedDate += oDate.getDate() + "/";
	
	//need to handle 2 digit years since javascript
	//Date constructor will interpret 12/31/03
	//as 12/31/1903
	szYear = parseYearString(szDate);
	szFormattedDate += szYear;

	return szFormattedDate;		
}

//this will always return a 4-digit year
function parseYearString(szDate)
{
	szTmpDate = szDate;
	szYear = "";
	nYear = 0;
	for (i = szDate.length - 1; i >= 0; i--)
	{
		ch = szTmpDate.charAt(i);
		val = parseInt(ch);				
		if (isNaN(val))
			break;
		szYear = val + szYear;
	}
	
	//handle 2-digit year input
	nYear = parseInt(szYear);
	if (nYear < 100)
	{
		if  (nYear < 70)		
			nYear = nYear + 2000;		
		else
			nYear = nYear + 1900;		
	}	
	return nYear.toString();
}

</SCRIPT>
<br><br>
<table id=table1 BORDER="0" width="445" height="170">
<tr><td width="65"><%=SC_EVERY%>:</td>
<td width="45" align=left><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>
<td align=left><SELECT id=sched_everytype name=sched_everytype>"
<OPTION selected><%=SC_SECONDS_CAPITALIZED%></OPTION>
<OPTION><%=SC_MINUTES_CAPITALIZED%></OPTION>
<OPTION><%=SC_HOURS_CAPITALIZED%></OPTION></SELECT>
</td></tr>
	
<tr><td width="65"><%=SC_END_AFTER%>:</td>
<td width="45" align=left><INPUT id=sched_endafter type=text name=sched_endafter size=5 maxlength=5></td>
<td align=left><%=SC_TIMES%>:</td></tr>
	
<tr align=right><td colspan=3 align=right>
<br><br><br><img border="0" src="../images/kpc_xtim.gif" ALT="<%=SC_NETIQ%>">
</td>
</tr>	
</table>

<table name=Starttime id=Starttime BORDER="0" width="445" height="10">
<tr><td colspan=3 bgcolor=#6666CC STYLE="color:white;">&nbsp;<b><%=SC_START_TIME%></b></td></tr>
<tr><td><INPUT id=sched_startnow type=radio name=sched_starttype value=sched_startnow onclick=javascript:startradio_onclick(this);><%=SC_NOW%>:</td></tr>
<tr>
<td><INPUT id=sched_startnotnow type=radio name=sched_starttype value=sched_startnotnow onclick=javascript:startradio_onclick(this);><%=SC_START_DATE%>:</td>

<td><INPUT id=sched_startdate type=text name=sched_startdate size=11 maxlength=10>
<INPUT id=sched_startcalendar type=button name=sched_startcalendar value=" V " onclick=javascript:loadcalendar('sched_startdate');>
</td>

<!--
<td>
<INPUT id=sched_startmonth type=text name=sched_startmonth size=2 maxlength=2>&nbsp;/
<INPUT id=sched_startday type=text name=sched_startday size=2 maxlength=2>&nbsp;/
<INPUT id=sched_startyear type=text name=sched_startyear size=5 maxlength=4>
</td>
-->
<td><%=SC_TIME%>:
<INPUT id=sched_starthour type=text name=sched_starthour size=2 maxlength=2>
<INPUT id=sched_startmin type=text name=sched_startmin size=2 maxlength=2>
<INPUT id=sched_startsec type=text name=sched_startsec size=2 maxlength=2>
<INPUT id=sched_startpm type=checkbox name=sched_startpm><%=SC_PM%></td>
</tr>
</table>
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<INPUT id=sched_startdatehidden type="hidden" name=sched_startdatehidden size=11 maxlength=10>
</form>
</BODY>

<SCRIPT language=javascript>
document.getElementById("sched_startsec").value = "00";
document.getElementById("sched_startsec").disabled = true;
<%'INITIALIZE THE SCHEDULE ELEMENTS%>
<%'EVERY N INTERVALS%>
document.getElementById("sched_everyiter").value = "<%=everyNTimes%>";
document.getElementById("sched_everytype").selectedIndex = <%=intervalUnit%>;
<%'END AFTER N TIMES%>
document.getElementById("sched_endafter").value = "<%=iteration%>";
<%'START DATE%>
<% if  startDate= "0" or startTime = "999999" then%>
//document.getElementById 
document.getElementById("sched_startnow").checked = true;
startradio_onclick(document.getElementById("sched_startnow"));
 <%else
	szdate = parseMonth(startDate) & "/" & parseDay(startDate) & "/" & parseYear(startDate)
 %>
document.getElementById("sched_startnotnow").checked = true;

	document.getElementById("sched_startnotnow").checked = true;
	<%if bIsIE then%>
		vbscript:ToLocaleStartDate(<%=parseYear(startDate)%>,<%=parseMonth(startDate)%>,<%=parseDay(startDate)%>);
	<%else%>
		document.getElementById("sched_startdate").value = "<%=szdate%>";
	<%end if%>
//document.getElementById("sched_startdate").value = "<%=szdate%>";
//document.getElementById("sched_startmonth").value = "<%=parseMonth(startDate)%>";
//document.getElementById("sched_startday").value = "<%=parseDay(startDate)%>";
//document.getElementById("sched_startyear").value = "<%=parseYear(startDate)%>";
<% end if%>

<%'START TIME%>
<% if  startDate= "0" or startTime = "999999" then%>
document.getElementById("sched_startnow").checked = true;
<%else%>
document.getElementById("sched_startnotnow").checked = true;

document.getElementById("sched_starthour").value = HandleHour("<%=parseHour(startTime)%>");
document.getElementById("sched_startmin").value = "<%=parseMinute(startTime)%>";
//document.getElementById("sched_startsec").value = "<%=parseSecond(startTime)%>";
document.getElementById("sched_startpm").checked = HandlePM("<%=parseHour(startTime)%>");
<% end if%>
</SCRIPT>
</HTML>
