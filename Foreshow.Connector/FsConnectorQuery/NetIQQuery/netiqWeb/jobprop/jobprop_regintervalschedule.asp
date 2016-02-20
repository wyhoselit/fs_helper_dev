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
'Response.Write 	Request("sched_starttype")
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
	
	'END TIME AND END DATE
'Response.Write Request("sched_endtype")	
'Response.End
	if Request("sched_endtype") = "sched_noenddate" then 'no end time
		Session("jobprop_EndDate_" & nCurrentVersID) = "99991231"
		Session("jobprop_EndTime_" & nCurrentVersID) = "999999"
	else
		'end time
		szhour = Request("sched_endhour")
		szmin = Request("sched_endmin")
		if Len(Request("sched_endpm")) > 0 then
			bpm = true
		else
			bpm = false
		end if
		'enddate
		theenddate = Request("sched_theenddate")
'Response.Write theenddate

		if IsDate(theenddate) then
			oDate = CDate(theenddate)
			szyear = Year(oDate)'Request("sched_startyear")
			szmonth = Month(oDate)'Request("sched_startmonth")
			szday = Day(oDate)'Request("sched_startday")
'		Response.Write "pm=" & bpm & chr(10)
'		Response.Write MakeNetiqTime(szhour,szmin,"00", bpm) & chr(10)
'		Response.Write MakeNetiqDate(szmonth,szday,szyear) & chr(10)
			Session("jobprop_EndDate_" & nCurrentVersID) = MakeNetiqDate(szmonth,szday,szyear)
'Response.Write Session("jobprop_EndDate_" & nCurrentVersID)
'Response.End					
			Session("jobprop_EndTime_" & nCurrentVersID) = MakeNetiqTime(szhour,szmin,"00", bpm)				
		else 'could not translate the date
			Session("jobprop_EndDate_" & nCurrentVersID) = "99991231"
			Session("jobprop_EndTime_" & nCurrentVersID) = "999999"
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
	
'	Response.Write everyNTimes & chr(10)
'	Response.Write intervalUnit & chr(10)
'	Response.End		
'	Session("jobprop_Iteration_" & nCurrentVersID) = "0"
	Session("jobprop_ScheduleMode_" & nCurrentVersID) = "1"
	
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



if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "1" Then
	startDate = Session("jobprop_StartDate_" & nCurrentVersID)
	startTime = Session("jobprop_StartTime_" & nCurrentVersID)
	endDate = Session("jobprop_EndDate_" & nCurrentVersID)
	endTime = Session("jobprop_EndTime_" & nCurrentVersID)
	everyNTimes = Session("jobprop_EveryNTimes_" & nCurrentVersID)
	intervalUnit = Session("jobprop_IntervalUnit_" & nCurrentVersID)

else 'JUST LOAD DEFAULTS
	startDate = "0"
	startTime = "999999"
	endDate = "99991231"
	endTime = "999999"
	everyNTimes = "5"
	intervalUnit = "1" 
	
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
		document.form1.sched_theenddate.value = s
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

	localeDate = ""
	if Len(trim(document.form1.sched_theenddate.value)) > 0 then
		localeDate = document.form1.sched_theenddate.value
	else
		localeDate = Date()
		'st = CStr(localeDate)
		'MsgBox st
	end if

	'enuDate = # & enuDate & #
	dt = CDate(localeDate)  
	'dt = DateSerial(99,10,12)
	s = CStr(Month(dt) & "/" & Day(dt) & "/" & Year(dt))
	document.form1.sched_theenddatehidden.value = s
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
function CreateRegIntervalSchedule()
{
	//szHtml = "<tr><td><INPUT id=radio1 type=button name=radio1 ></td></tr>" + "\n";
	szHtml = "<tr><td><%=SC_EVERY%>:</td>";
	szHtml = szHtml + "<td><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>";
	szHtml = szHtml + "<td><SELECT id=sched_everytype name=sched_everytype>"
	szHtml = szHtml + "<OPTION selected><%=SC_SECONDS_CAPITALIZED%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_MINUTES_CAPITALIZED%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_HOURS_CAPITALIZED%></OPTION></SELECT>";
	szHtml = szHtml + "</td></tr>";
	document.getElementById("table1").innerHTML = szHtml;
}

function startradio_onclick(oRadio)
{
	var today = new Date();
//alert(oRadio.id);	
	if (oRadio.id == "sched_startnow")
	{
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
			document.getElementById("sched_starthour").value = HandleHour(hours.toString());
			document.getElementById("sched_startmin").value = minutes.toString();
<%if bIsIE then%>		
	vbscript:ToLocaleStartDate(year,month,day);
<%else%>
	document.getElementById("sched_startdate").value = szdate;
<%end if%>			
//			document.getElementById("sched_startyear").value = year.toString();
//			document.getElementById("sched_startmonth").value = month.toString();
//			document.getElementById("sched_startday").value = day.toString();
			document.getElementById("sched_startpm").checked = HandlePM(hours.toString());
		//alert(today);
		}
	
	}
}

function endradio_onclick(oRadio)
{
//alert(oRadio.id);	
	var tomorrow = getTomorrow();
	if (oRadio.id == "sched_noenddate")
	{
		document.getElementById("sched_endcalendar").disabled = true;
		document.getElementById("sched_theenddate").disabled = true;
		document.getElementById("sched_endhour").disabled = true;
		document.getElementById("sched_endmin").disabled = true;
//		document.getElementById("sched_endsec").disabled = true;
		document.getElementById("sched_endpm").disabled = true;
//		document.getElementById("sched_endmonth").disabled = true;
//		document.getElementById("sched_endday").disabled = true;		
//		document.getElementById("sched_endyear").disabled = true;
	}
	else
	{
		document.getElementById("sched_endcalendar").disabled = false;
		document.getElementById("sched_theenddate").disabled = false;
		document.getElementById("sched_endhour").disabled = false;
		document.getElementById("sched_endmin").disabled = false;
//		document.getElementById("sched_endsec").disabled = false;
		document.getElementById("sched_endpm").disabled = false;
		if (trim(document.getElementById("sched_endhour").value) == "" || trim(document.getElementById("sched_endmin").value)  == "" || trim(document.getElementById("sched_theenddate").value) == "")
		{
			hours = 23;
			minutes = 59;
			month = tomorrow.getMonth()+1;
			day = tomorrow.getDate();
			year = tomorrow.getFullYear();
			szdate = month + "/" + day + "/" + year;
<%if bIsIE then%>		
	vbscript:ToLocaleEndDate(year,month,day);
<%else%>
	document.getElementById("sched_theenddate").value = szdate;
<%end if%>			

			document.getElementById("sched_endhour").value = HandleHour(hours.toString());
			document.getElementById("sched_endmin").value = minutes.toString();
			document.getElementById("sched_endpm").checked = HandlePM(hours.toString());
		//alert(today);
		}
	
	}
}

function LeavePage()
{
//alert("leavepag");

	bHaveStartDate = false;
	bHaveEndDate   = false;
	//EVERY N INTERVALS
	if (!validateInt(document.getElementById("sched_everyiter").value, 1, 255))
	{
		alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_255%>");
		document.getElementById("sched_everyiter").focus();
		return false;
	}

	
	//START DATE AND TIME
	if (document.getElementById("sched_startnow").checked != true)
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
			if (document.getElementById("sched_startpm").checked)
				bStartAM = false;
			else
				bStartAM = true;
				
			if (nRet1 < 0)
			{
				if (confirm("<%=SC_START_DATE_IS_EARLIER_THAN_CURRENT_DATE_WANT_TO_CONTINUE%>") == false)
					return false;
			}
			if (nRet1 == 0)
			{				
				nRet2 = compareTimeToToday(szStartHour, szStartMin, bStartAM);
				if (nRet2 < 0)
				{
					if (confirm("<%=SC_START_TIME_IS_EARLIER_THAN_CURRENT_TIME_WANT_TO_CONTINUE%>") == false)
						return false;
				}	
			}
			bHaveStartDate = true;
//document.getElementById("sched_startdate").value = formattedStartDate;
		}
	}
	
	
	if (document.getElementById("sched_noenddate").checked != true)
	{
		//END TIME
		szEndHour = document.getElementById("sched_endhour").value;
		if (!validateInt(szEndHour, 1, 12))
		{
			alert("<%=SC_INVALID_STOPTIME%>" + ": " + "<%=SC_HOUR_VALUE_MUST_BE_BETWEEN_1_AND_12%>");
			document.getElementById("sched_endhour").focus();
			return false;
		}
		szEndMin = document.getElementById("sched_endmin").value;
		if (!validateInt(szEndMin, 0, 59))
		{
			alert("<%=SC_INVALID_STOPTIME%>" + ": " + "<%=SC_MINUTE_VALUE_MUST_BE_BETWEEN_0_AND_59%>");
			document.getElementById("sched_endmin").focus();
			return false;
		}
		//END DATE
<%if bIsIE then%>				
	vbscript:ToEnuEndDate();		
	szEndDate = document.getElementById("sched_theenddatehidden").value;
<%else%>
	szEndDate = document.getElementById("sched_theenddate").value;
<%end if%>		
//szEndDate = document.getElementById("sched_theenddate").value;

		if (!validateDate(szEndDate))
		{
			alert("<%=SC_INVALID_ENDDATE%>");
			return false;
		}
		else //format sched_enddate to mmddyyyy format
		{
			bHaveStartDateTime = !document.getElementById("sched_startnow").checked;
			formattedEndDate = formatDate(szEndDate);
			if (document.getElementById("sched_endpm").checked)
				bEndAM = false;
			else
				bEndAM = true;		
					
			if (bHaveStartDateTime)
			{
				nRet1 = compareDates(formattedEndDate, formattedStartDate);
				nRet2 = compareDateToToday(formattedEndDate);
				if (nRet2 < 0)
				{
					alert("<%=SC_END_DATE_IS_EARLIER_THAN_CURRENT_DATE%>");
					return false;
				}	
			}
			else
				nRet1 = compareDateToToday(formattedEndDate);
			if (nRet1 < 0)
			{
				alert("<%=SC_START_DATE_IS_LATER_THAN_STOP_DATE%>");
				return false;
			}
			
			if (nRet1 == 0)
			{
				//compare start time with end time
				//only necessary for interval scheduling					
				if (bHaveStartDateTime)
					nRet2 = compareTimes(szEndHour, szEndMin, bEndAM, szStartHour, szStartMin, bStartAM);
				else
					nRet2 = compareTimeToToday(szEndHour, szEndMin, bEndAM);
				
				if (nRet2 <= 0)
				{
					alert("<%=SC_START_TIME_IS_LATER_THAN_OR_EQUAL_STOP_TIME%>");
					return false;
				}	
			}
			bHaveEndDate = true;
//document.getElementById("sched_theenddate").value = formattedEndDate;							
		}			
	}
	if (bHaveStartDate)
		document.getElementById("sched_startdate").value = formattedStartDate;	
	if (bHaveEndDate)
		document.getElementById("sched_theenddate").value = formattedEndDate;							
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
	vbscript:ToEnuEndDate();
<%end if%>
szURL = '../wizards/wizard_frame.asp';
szURL += "?wizard_title="+escape("<%=SC_CALENDAR%>")+"&wizard_frame1=../jobprop/datepicker/calendar.asp?datefield=" + textID;
openPopupWindow(szURL, 'calendarwizard', 'scrollbars=yes, resizable=yes, width=205, height=230');

}

function updateDateField(textID, szDate)
{
	fieldID = textID;
	try
	{
		
		oDate = new Date(szDate);
		month = oDate.getMonth() + 1;
		day   = oDate.getDate();	
		year  = parseInt(parseYearString(szDate));
<%if bIsIE then%>						
		re = /start/i;
		if (fieldID.search(re) > 0)
			vbscript:ToLocaleStartDate(year,month,day);
		else
			vbscript:ToLocaleEndDate(year,month,day);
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
//alert("compareTimes");		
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

function getTomorrow()
{
	today = new Date();
	tomorrow = new Date();
	nDate = today.getDate();
	tomorrow.setDate(nDate+1);
	return tomorrow;
}

</SCRIPT>
<br><br>
<table id=table1 BORDER="0" width="445" height="170">
<tr><td width="45"><%=SC_EVERY%>:</td>
<td width="45" align=left><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>
<td align=left><SELECT id=sched_everytype name=sched_everytype>
<OPTION selected><%=SC_SECONDS_CAPITALIZED%></OPTION>
<OPTION><%=SC_MINUTES_CAPITALIZED%></OPTION>
<OPTION><%=SC_HOURS_CAPITALIZED%></OPTION></SELECT>
</td></tr>

<tr align=right><td colspan=3 align=right>
<br><br><br><img border="0" src="../images/kpc_intv.gif" ALT="<%=SC_NETIQ%>">
</td>
</tr>

</table>

<table name=Starttime id=Starttime BORDER=0" width="445" height="10">
<tr><td colspan=3 bgcolor=#6666CC STYLE="color:white;">&nbsp;<b><%=SC_START_TIME%></b></td></tr>
<tr><td colspan=3><INPUT id=sched_startnow value=sched_startnow type=radio name=sched_starttype onclick=javascript:startradio_onclick(this);><%=SC_NOW%>:</td></tr>
<tr>
<td width="90"><INPUT id=sched_startnotnow value=sched_startnotnow type=radio name=sched_starttype onclick=javascript:startradio_onclick(this);><%=SC_START_DATE%>:</td>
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

<table name=Endtime id=Endtime BORDER=0" width="445" height="10">
<tr><td colspan=3 bgcolor=#6666CC STYLE="color:white;">&nbsp;<b><%=SC_END_TIME%></b></td></tr>
<tr><td colspan=3><INPUT id=sched_noenddate type=radio value=sched_noenddate name=sched_endtype onclick=javascript:endradio_onclick(this);><%=SC_NO_END_DATE%>:</td></tr>
<tr>
<td width="90"><INPUT id=sched_enddate type=radio value=sched_enddate name=sched_endtype onclick=javascript:endradio_onclick(this);><%=SC_END_DATE%>:</td>
<td><INPUT id=sched_theenddate type=text name=sched_theenddate size=11 maxlength=10>
<INPUT id=sched_endcalendar type=button name=sched_endcalendar value=" V " onclick=javascript:loadcalendar('sched_theenddate');>
</td>

<!--
<td>
<INPUT id=sched_endmonth type=text name=sched_endmonth size=2 maxlength=2>&nbsp;/
<INPUT id=sched_endday type=text name=sched_endday size=2 maxlength=2>&nbsp;/
<INPUT id=sched_endyear type=text name=sched_endyear size=5 maxlength=4>
</td>
-->
<td><%=SC_TIME%>:
<INPUT id=sched_endhour type=text name=sched_endhour size=2 maxlength=2>
<INPUT id=sched_endmin type=text name=sched_endmin size=2 maxlength=2>
<INPUT id=sched_endsec type=text name=sched_endsec size=2 maxlength=2>
<INPUT id=sched_endpm type=checkbox name=sched_endpm><%=SC_PM%></td>
</tr>
</table>
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<INPUT id=sched_startdatehidden type="hidden" name=sched_startdatehidden size=11 maxlength=10>
<INPUT id=sched_theenddatehidden type="hidden" name=sched_theenddatehidden size=11 maxlength=10>
</form>
</BODY>
<SCRIPT language=javascript>
document.getElementById("sched_startsec").value = "00";
document.getElementById("sched_startsec").disabled = true;
document.getElementById("sched_endsec").value = "00";
document.getElementById("sched_endsec").disabled = true;
<%'INITIALIZE THE SCHEDULE ELEMENTS%>
<%'EVERY N INTERVALS%>
document.getElementById("sched_everyiter").value = "<%=everyNTimes%>";
document.getElementById("sched_everytype").selectedIndex = <%=intervalUnit%>;

<%'START DATE%>
<% if  startDate= "0" or startTime = "99991231" then%>
//document.getElementById 
document.getElementById("sched_startnow").checked = true;
startradio_onclick(document.getElementById("sched_startnow"));
 <%else
	szdate = parseMonth(startDate) & "/" & parseDay(startDate) & "/" & parseYear(startDate)
 %>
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

<%'end DATE%>
<% if  endDate= "99991231" or endTime = "999999" then%>
//document.getElementById 
document.getElementById("sched_noenddate").checked = true;
endradio_onclick(document.getElementById("sched_noenddate"));
 <%else
	szdate = parseMonth(endDate) & "/" & parseDay(endDate) & "/" & parseYear(endDate)
 %>
document.getElementById("sched_enddate").checked = true; 

	<%if bIsIE then%>
		vbscript:ToLocaleEndDate(<%=parseYear(endDate)%>,<%=parseMonth(endDate)%>,<%=parseDay(endDate)%>);
	<%else%>
		document.getElementById("sched_theenddate").value = "<%=szdate%>";
	<%end if%>
//document.getElementById("sched_theenddate").value = "<%=szdate%>";
//document.getElementById("sched_endmonth").value = "<%=parseMonth(endDate)%>";
//document.getElementById("sched_endday").value = "<%=parseDay(endDate)%>";
//document.getElementById("sched_endyear").value = "<%=parseYear(endDate)%>";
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

<%'End TIME%>
<% if  endDate= "99991231" or endTime = "999999" then%>
document.getElementById("sched_noenddate").checked = true;
<%else%>
document.getElementById("sched_enddate").checked = true;
document.getElementById("sched_endhour").value = HandleHour("<%=parseHour(endTime)%>");
document.getElementById("sched_endmin").value = "<%=parseMinute(endTime)%>";
//document.getElementById("sched_endsec").value = "<%=parseSecond(endTime)%>";
document.getElementById("sched_endpm").checked = HandlePM("<%=parseHour(endTime)%>");
<% end if%>
</SCRIPT>
</HTML>
