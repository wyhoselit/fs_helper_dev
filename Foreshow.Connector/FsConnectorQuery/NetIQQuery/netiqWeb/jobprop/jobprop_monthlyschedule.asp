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
bIsIE = IsIEBrowser()
nAllocWidth1 = 215
nAllocWidth2 = 75
if bIsIE then 
	nAllocWidth1 = 200
	nAllocWidth2 = 65
end if

if len(submitAction) > 0 then
'Save data
	'EVERY N DAYS
		monthlyUnit = Request("sched_everytype")
		if monthlyUnit = SC_SUNDAY then
			monthlyUnitIdx = "0"
		elseif	monthlyUnit = SC_MONDAY then
			monthlyUnitIdx = "1"
		elseif	monthlyUnit = SC_TUESDAY then
			monthlyUnitIdx = "2"
		elseif	monthlyUnit = SC_WEDNESDAY then
			monthlyUnitIdx = "3"
		elseif	monthlyUnit = SC_THURSDAY then
			monthlyUnitIdx = "4"
		elseif	monthlyUnit = SC_FRIDAY then
			monthlyUnitIdx = "5"
		elseif	monthlyUnit = SC_SATURDAY then
			monthlyUnitIdx = "6"
		elseif	monthlyUnit = SC_SELECTEDDAYS then
			monthlyUnitIdx = "7"
		elseif	monthlyUnit = SC_WEEKDAY then
			monthlyUnitIdx = "8"
		else 'SC_WEEKEND
			monthlyUnitIdx = "9"
		end if
		Session("jobprop_MonthlyUnit_" & nCurrentVersID) = monthlyUnitIdx
		'SELECTED DAYS		
		everyNDays = Request("everyNDays")
		if monthlyUnitIdx = "7" then
			Session("jobprop_EveryNDays_" & nCurrentVersID) = everyNDays
		else
			Session("jobprop_RelativeInterval_" & nCurrentVersID) = everyNDays
		end if
		
	'EVERY N WEEKS
		everyNWeeks = Request("sched_everyiter")
		Session("jobprop_EveryNWeeks_" & nCurrentVersID) = everyNWeeks
	'START DATE
	if Request("sched_starttype") = "sched_startnow" then 'Start now
		Session("jobprop_StartDate_" & nCurrentVersID) = "0"
	else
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
		else 'could not translate the date
			Session("jobprop_StartDate_" & nCurrentVersID) = "0"
		end if		
	end if

	'START TIME		
	szhour = Request("sched_starthour")
	szmin = Request("sched_startmin")
	if Len(Request("sched_startpm")) > 0 then
		bpm = true
	else
		bpm = false
	end if
	Session("jobprop_StartTime_" & nCurrentVersID) = MakeNetiqTime(szhour,szmin,"00", bpm)

	
	'END DATE	
	if Request("sched_endtype") = "sched_noenddate" then 'no end time
		Session("jobprop_EndDate_" & nCurrentVersID) = "99991231"	
	else
		
		'enddate
		theenddate = Request("sched_theenddate")
		if IsDate(theenddate) then
			oDate = CDate(theenddate)
			szyear = Year(oDate)'Request("sched_startyear")
			szmonth = Month(oDate)'Request("sched_startmonth")
			szday = Day(oDate)'Request("sched_startday")
				
'		Response.Write "pm=" & bpm & chr(10)
'		Response.Write MakeNetiqTime(szhour,szmin,"00", bpm) & chr(10)
'		Response.Write MakeNetiqDate(szmonth,szday,szyear) & chr(10)
			Session("jobprop_EndDate_" & nCurrentVersID) = MakeNetiqDate(szmonth,szday,szyear)
		else 'could not translate the date
			Session("jobprop_EndDate_" & nCurrentVersID) = "99991231"
		end if
		
	end if

	'FREQUENCY
	if Request("sched_frequencytype") = "sched_freqonce" then 'no end time
		Session("jobprop_EndTime_" & nCurrentVersID) = "999999"
		Session("jobprop_EveryNTimes_" & nCurrentVersID) = "0"
	else
	'end time
		szhour = Request("sched_endhour")
		szmin = Request("sched_endmin")
		if Len(Request("sched_endpm")) > 0 then
			bpm = true
		else
			bpm = false
		end if
		Session("jobprop_EndTime_" & nCurrentVersID) = MakeNetiqTime(szhour,szmin,"00", bpm)				
	'EVERY N INTERVAL
		everyNTimes = Request("sched_everyiterx")
		intervalUnit = Request("sched_everytypex")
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
	end if
'	Response.Write everyNTimes & chr(10)
'	Response.Write intervalUnit & chr(10)
'	Response.End		

	Session("jobprop_ScheduleMode_" & nCurrentVersID) = "5"
	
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


'Response.Write "-" & Session("jobprop_ScheduleMode_" & nCurrentVersID)
'Response.Write "-" & SCHEDULE_MONTHLY_STRING
'Response.Write "-" & Session("jobprop_MonthlyUnit_" & nCurrentVersID)
	
if Session("jobprop_ScheduleMode_" & nCurrentVersID) = "5" Then
'Response.Write "-" & Session("jobprop_MonthlyUnit_" & nCurrentVersID)
	startDate = Session("jobprop_StartDate_" & nCurrentVersID)
	startTime = Session("jobprop_StartTime_" & nCurrentVersID)
	endDate = Session("jobprop_EndDate_" & nCurrentVersID)
	endTime = Session("jobprop_EndTime_" & nCurrentVersID)
	everyNTimes = Session("jobprop_EveryNTimes_" & nCurrentVersID)
	intervalUnit = Session("jobprop_IntervalUnit_" & nCurrentVersID)
	everyNWeeks = Session("jobprop_EveryNWeeks_" & nCurrentVersID)
	monthlyUnit = Session("jobprop_MonthlyUnit_" & nCurrentVersID)
	if monthlyUnit = "7" then
		everyNDays = Session("jobprop_EveryNDays_" & nCurrentVersID)
	else
		everyNDays = Session("jobprop_RelativeInterval_" & nCurrentVersID)
	end if
	
	

else 'JUST LOAD DEFAULTS
	startDate = "0"
	startTime = "000000"
	endDate = "99991231"
	endTime = "999999"
	everyNTimes = "5"
	intervalUnit = "1" 
	everyNWeeks = "1"
	monthlyUnit = "7"
	everyNDays = "1"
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
<SCRIPT language=javascript>
var g_selectedColor, g_unselectedColor;

g_selectedColor = "gray";
g_unselectedColor = "white";
var g_td1 = new Array(5);
var g_td2 = new Array(32);

function tdclick(oTd)
{
//alert("tdclick");
	if (eval(oTd.id))
	{
		eval(oTd.id + " = false");	
		oTd.style.backgroundColor = g_unselectedColor;
	}
	else
	{
		eval(oTd.id + " = true");
		oTd.style.backgroundColor = g_selectedColor;
	}
}

function tdmover(oTd)
{
//alert("mover");
//alert(oTd.id);
if (oTd.style.backgroundColor == g_unselectedColor)
	oTd.style.backgroundColor = g_selectedColor;
else
	oTd.style.backgroundColor = g_unselectedColor;

}
function tdmout(oTd)
{
//var x= eval(oTd.id);
//alert("mout");

	SetColor(oTd)
}

function tdclickEx()
{
	oTd = window.event.srcElement;
//alert(oTd.id);
	if (eval(oTd.id))
	{
		eval(oTd.id + " = false");	
		oTd.style.backgroundColor = g_unselectedColor;
	}
	else
	{
		eval(oTd.id + " = true");
		oTd.style.backgroundColor = g_selectedColor;
	}
}

function tdmoverEx()
{
oTd = window.event.srcElement;
//alert(oTd.id);
if (oTd.style.backgroundColor == g_unselectedColor)
	oTd.style.backgroundColor = g_selectedColor;
else
	oTd.style.backgroundColor = g_unselectedColor;

}
function tdmoutEx()
{
oTd = window.event.srcElement;
//alert(oTd.id);
	SetColor(oTd)
}

function SetColor(oTd)
{
	if (eval(oTd.id))
		oTd.style.backgroundColor = g_selectedColor;
	else
		oTd.style.backgroundColor = g_unselectedColor;
}

function initTd1()
{
//alert("initTd1");
	var i = 0;
	
	for (i = 0; i < g_td1.length; i++)
		g_td1[i] = false;
		
	i = 0;
//alert(g_td1.length);
	for (i = 0; i < g_td1.length; i++)
	{
		SetColor(document.getElementById("g_td1[" + i + "]"));
	}
}

function setSelectedTd1(szStatus)
{
//alert("initTd1");
	var i = 0;
	var nStatus = parseInt(szStatus);
	var nExp = 0;
	for (x = 4; x >= 0; x--)
	{
//	alert("document.getElementById(\"g_td[" + x + "]\")");
		nExp = Math.pow(2, x);
		if (nStatus >= nExp)
		{
			nStatus = nStatus - nExp;
			g_td1[x] = true;
			SetColor(document.getElementById("g_td1[" + x + "]"));
		}
	}

}
function getSelectedTd1()
{
	var nStatus = 0;
	var nExp = 0;
	for (x = 0; x < 5; x++)
	{
		if (g_td1[x])
			nStatus = nStatus + Math.pow(2,x);
	}
	return nStatus;

}

function initTd2()
{
//alert("initTd2");
	var i = 0;
	
	for (i = 0; i < g_td2.length; i++)
		g_td2[i] = false;
		
	i = 0;
//alert(g_td2.length);
	for (i = 0; i < g_td2.length; i++)
	{
		SetColor(document.getElementById("g_td2[" + i + "]"));
	}
}
function setSelectedTd2(szStatus)
{
//alert("initTd1");
	var i = 0;
	var nStatus = parseInt(szStatus);
//alert(nStatus);	
	if (nStatus < 0)
		nStatus = nStatus + 2147483648 + 2147483648;
//alert(nStatus);		
	var nExp = 0;
	for (x = 31; x >= 0; x--)
	{
//	alert("document.getElementById(\"g_td[" + x + "]\")");
		nExp = Math.pow(2, x);
//alert(nExp);		
		if (nStatus >= nExp)
		{
//alert(nStatus);		

			nStatus = nStatus - nExp;
			g_td2[x] = true;
			SetColor(document.getElementById("g_td2[" + x + "]"));
		}
	}
//alert("exit settd2");
}
function getSelectedTd2()
{
	var nStatus = 0;
	var nExp = 0;
	for (x = 0; x < 32; x++)
	{
		if (g_td2[x])
			nStatus = nStatus + Math.pow(2,x);
	}
	
	if (nStatus >= 2147483648)
		nStatus = nStatus - 2147483648 - 2147483648;
//alert(nStatus);
	return nStatus;
}

function UpdateTable(oSelect)
{
	nSelectedIndex = oSelect.selectedIndex;
	if (nSelectedIndex == 7)
	{		
		toCalendar();
	}
	else
	{
		toList();
	}
	
}

function toList()
{
// Declare theList data
var theList = new Array(5);

theList[0] = "<%=SC_THEFIRSTWEEK%>";
theList[1] = "<%=SC_THESECONDWEEK%>";
theList[2] = "<%=SC_THETHIRDWEEK%>";
theList[3] = "<%=SC_THEFOURTHWEEK%>";
theList[4] = "<%=SC_THELASTWEEK%>";

	var mybody=document.getElementById("oTableContainer");
	var t1 = document.getElementById("t1");
	var k = 0;
	mytable = document.createElement("TABLE");
    mytablebody = document.createElement("TBODY");
    
    for(j=0;j<5;j++) {
        mycurrent_row=document.createElement("TR");
        for(i=0;i<1;i++) {
            mycurrent_cell=document.createElement("TD");
            //mycurrent_anchor=document.createElement("A");
            currenttext=document.createTextNode(theList[k]);
            //mycurrent_anchor.appendChild(currenttext);
            //mycurrent_cell.appendChild(mycurrent_anchor);
            mycurrent_cell.appendChild(currenttext);
            mycurrent_cell.setAttribute("id","g_td1[" + k + "]");
            mycurrent_cell.setAttribute("name", "selectTd");
            mycurrent_cell.setAttribute("align", "center");

            //setup event handlers
            if (IsIE()) //Internet Explorer
            {
				
				mycurrent_cell.onclick = tdclickEx;
				mycurrent_cell.onmouseover = tdmoverEx;
				mycurrent_cell.onmouseout = tdmoutEx;
            }
            else //Netscape
            {
				mycurrent_cell.setAttribute("onclick", "javascript:tdclick(this);");
				mycurrent_cell.setAttribute("onmouseover", "javascript:tdmover(this);");
				mycurrent_cell.setAttribute("onmouseout", "javascript:tdmout(this);");
            }
            
            mycurrent_row.appendChild(mycurrent_cell);
            k++;
            
        }
        mytablebody.appendChild(mycurrent_row);
    }
    mytable.appendChild(mytablebody);
    //mybody.appendChild(mytable);
    //set table attributes
    mytable.setAttribute("border","1");
    mytable.setAttribute("id", "t1");
    mytable.setAttribute("width", "230");
    mytable.setAttribute("cellpadding", "0");
    mytable.setAttribute("cellspacing", "1");
    mybody.replaceChild(mytable, t1);
    initTd1();
}

function toCalendar()
{
	var calendar = new Array("1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "L", "", "", "");
	var mybody=document.getElementById("oTableContainer");
	var t1 = document.getElementById("t1");
	var k = 0;
	var szId = 0;
	mytable = document.createElement("TABLE");
    mytablebody = document.createElement("TBODY");
    for(j=0;j<5;j++) {
        mycurrent_row=document.createElement("TR");
        for(i=0;i<7;i++) {
            mycurrent_cell=document.createElement("TD");
            //mycurrent_anchor=document.createElement("A");
            currenttext=document.createTextNode(calendar[k]);
            //mycurrent_anchor.appendChild(currenttext);
            //mycurrent_cell.appendChild(mycurrent_anchor);
            mycurrent_cell.appendChild(currenttext);
            if (k != 31) //handle last day
            {
				szId = (k+1).toString();
				mycurrent_cell.setAttribute("id","g_td2[" + szId + "]");				
			}
			else
				mycurrent_cell.setAttribute("id","g_td2[" + "0" + "]");
				
            mycurrent_cell.setAttribute("name", "selectTd");
            mycurrent_cell.setAttribute("align", "center");

			if (k <= 31)
			{
				if (IsIE()) //Internet Explorer
				{
					
					mycurrent_cell.onclick = tdclickEx;
					mycurrent_cell.onmouseover = tdmoverEx;
					mycurrent_cell.onmouseout = tdmoutEx;
				}
				else //Netscape
				{
					mycurrent_cell.setAttribute("onclick", "javascript:tdclick(this);");
					mycurrent_cell.setAttribute("onmouseover", "javascript:tdmover(this);");
					mycurrent_cell.setAttribute("onmouseout", "javascript:tdmout(this);");
				}
			}            
            mycurrent_row.appendChild(mycurrent_cell);
            k++;
        }
        mytablebody.appendChild(mycurrent_row);
    }
    mytable.appendChild(mytablebody);
    mytable.width = "230";
       //set table attributes
    mytable.setAttribute("border","1");
    mytable.setAttribute("id", "t1");
    mytable.setAttribute("cellpadding", "0");
    mytable.setAttribute("cellspacing", "1");
    mytable.setAttribute("width", "230");
    mybody.replaceChild(mytable, t1);
    initTd2();
    //mybody.replaceChild(mytable, t1);
    
}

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
//alert(oRadio.id);	
	var today = new Date();
	if (oRadio.id == "sched_startnow")
	{
		document.getElementById("sched_startcalendar").disabled = true;
		document.getElementById("sched_startdate").disabled = true;
//		document.getElementById("sched_startmonth").disabled = true;
//		document.getElementById("sched_startday").disabled = true;		
//		document.getElementById("sched_startyear").disabled = true;
	}
	else
	{
		document.getElementById("sched_startcalendar").disabled = false;
		document.getElementById("sched_startdate").disabled = false;
//		document.getElementById("sched_startmonth").disabled = false;
//		document.getElementById("sched_startday").disabled = false;		
//		document.getElementById("sched_startyear").disabled = false;		
	
		if (trim(document.getElementById("sched_startdate").value) == "")
		{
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
//			document.getElementById("sched_startyear").value = year.toString();
//			document.getElementById("sched_startmonth").value = month.toString();
//			document.getElementById("sched_startday").value = day.toString();
			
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
//		document.getElementById("sched_endmonth").disabled = true;
//		document.getElementById("sched_endday").disabled = true;		
//		document.getElementById("sched_endyear").disabled = true;
	}
	else
	{
		document.getElementById("sched_endcalendar").disabled = false;
		document.getElementById("sched_theenddate").disabled = false;
//		document.getElementById("sched_endmonth").disabled = false;
//		document.getElementById("sched_endday").disabled = false;		
//		document.getElementById("sched_endyear").disabled = false;				
	
		if (document.getElementById("sched_theenddate").value == "")
		{
			month = tomorrow.getMonth()+1;
			day = tomorrow.getDate();
			year = tomorrow.getFullYear();
			szdate = month + "/" + day + "/" + year;
<%if bIsIE then%>		
	vbscript:ToLocaleEndDate(year,month,day);
<%else%>
	document.getElementById("sched_theenddate").value = szdate;
<%end if%>						
//document.getElementById("sched_theenddate").value = szdate;
//			document.getElementById("sched_endyear").value = year.toString();
//			document.getElementById("sched_endmonth").value = month.toString();
//			document.getElementById("sched_endday").value = day.toString();
			
		//alert(today);
		}

	}
}

function frequencyradio_onclick(oRadio) 
{
//alert(oRadio.id);	
		var today = new Date();
	if (oRadio.id == "sched_freqonce")
	{
		document.getElementById("sched_endhour").disabled = true;
		document.getElementById("sched_endmin").disabled = true;
//		document.getElementById("sched_endsec").disabled = true;
		document.getElementById("sched_endpm").disabled = true;
		document.getElementById("sched_everyiterx").disabled = true;
		document.getElementById("sched_everytypex").disabled = true;
		if (trim(document.getElementById("sched_starthour").value) == "" || trim(document.getElementById("sched_startmin").value) == "")
		{
			document.getElementById("sched_starthour").value = "12"
			document.getElementById("sched_startmin").value = "0"
		}	
	}
	else
	{
		document.getElementById("sched_endhour").disabled = false;
		document.getElementById("sched_endmin").disabled = false;
//		document.getElementById("sched_endsec").disabled = false;
		document.getElementById("sched_endpm").disabled = false;
		document.getElementById("sched_everyiterx").disabled = false;
		document.getElementById("sched_everytypex").disabled = false;
	
		//defaults for EveryNTimes and End date
		if (trim(document.getElementById("sched_endhour").value) == "" || trim(document.getElementById("sched_endmin").value) == "" || trim(document.getElementById("sched_everyiterx").value) == "")
		{
			//hours = today.getHours();
			//minutes = today.getMinutes();
			hours = 23;
			minutes = 59;
			
			document.getElementById("sched_endhour").value = HandleHour(hours.toString());
			document.getElementById("sched_endmin").value = minutes.toString();
			//document.getElementById("sched_endpm").checked = true;
			document.getElementById("sched_endpm").checked = HandlePM(hours.toString());
			document.getElementById("sched_everyiterx").value = "5"
			document.getElementById("sched_everytypex").selectedIndex = 1;
			
		//alert(today);
		}
	}
}

function LeavePage()
{
	bHaveStartDate = false;
	bHaveEndDate   = false;
	//EVERY N DAYS
	if (document.getElementById("sched_everytype").selectedIndex == 7)
	{
		nStatus = getSelectedTd2();
		if (nStatus == 0)
		{
			alert("<%=SC_SELECTONEDAY%>");
			return false;
		}
	}
	else
	{
		nStatus = getSelectedTd1();
		if (nStatus == 0)
		{
			alert("<%=SC_SELECTONEWEEK%>");
			return false;
		}
	}
	//if (nStatus != 0)
	document.getElementById("everyNDays").value = nStatus.toString();
	
	//EVERY N WEEKS
	if (!validateInt(document.getElementById("sched_everyiter").value, 1, 255))
	{
		alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_255%>");
		document.getElementById("sched_everyiter").focus();
		return false;
	}		
	//START TIME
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
	if (document.getElementById("sched_startpm").checked)
		bStartAM = false;
	else
		bStartAM = true;
	
	bHaveEndTime = false;
	
	if (document.getElementById("sched_freqonce").checked != true)
	{
		//EVERY N INTERVALS
		if (!validateInt(document.getElementById("sched_everyiterx").value, 1, 255))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_255%>");
			document.getElementById("sched_everyiterx").focus();
			return false;
		}
		bHaveEndTime = true;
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
		if (document.getElementById("sched_endpm").checked)
			bEndAM = false;
		else
			bEndAM = true;
	}
	bHaveStartDate = false;
	if (document.getElementById("sched_startnow").checked != true)
	{		
			//START DATE
			bHaveStartDate = true;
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
				bHaveStartDate = true;
//document.getElementById("sched_startdate").value = formattedStartDate;
			}

	}
	
	bHaveEndDate = false;
	if (document.getElementById("sched_noenddate").checked != true)
	{		
			bHaveEndDate = true;
<%if bIsIE then%>				
	vbscript:ToEnuEndDate();		
	szEndDate = document.getElementById("sched_theenddatehidden").value;
<%else%>
	szEndDate = document.getElementById("sched_theenddate").value;
<%end if%>								
//szEndDate = document.getElementById("sched_theenddate").value;
			//END DATE
			if (!validateDate(szEndDate))
			{
				alert("<%=SC_INVALID_ENDDATE%>");
				return false;
			}
			else //format sched_startdate to mmddyyyy format
			{
				formattedEndDate = formatDate(szEndDate);
				nRet2 = compareDateToToday(formattedEndDate);
				if (nRet2 == 0 && bHaveEndTime)
				{
					nRet1 = compareTimeToToday(szEndHour, szEndMin, bEndAM);
					if (nRet1 < 0)
					{
						alert("<%=SC_INVALIDSCHEDULE%>" + ": " + "<%=SC_STOP_TIME_IS_EARLIER_THAN_CURRENT_TIME%>");
						return false;
					}
				}
				
				if (bHaveStartDate)
				{
					nRet1 = compareDates(formattedEndDate, formattedStartDate);					
					if (nRet2 < 0)
					{
						alert("<%=SC_END_DATE_IS_EARLIER_THAN_CURRENT_DATE%>");
						return false;
					}						
					if (nRet1 == 0 && bHaveEndTime)
					{
						nRet3 = compareTimes(szEndHour, szEndMin, bEndAM, szStartHour, szStartMin, bStartAM);										
						if (nRet3 < 0)
						{
							alert("<%=SC_INVALIDSCHEDULE%>" + ": " + "<%=SC_STOP_TIME_IS_EARLIER_THAN_START_TIME%>");
							return false;
						}		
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
					if (document.getElementById("sched_freqonce").checked == true)
					{
						alert("<%=SC_INVALIDSCHEDULE%>" + ": " + "<%=SC_START_DATE_CANNOT_EQUAL_END_DATE%>");
						return false;
					}
				
					if (confirm("<%=SC_START_DATE_IS_EQUAL_TO_STOP_DATE_WANT_TO_CONTINUE%>") == false)
						return false;											
				}			
					bHaveEndDate = true;				
//document.getElementById("sched_theenddate").value = formattedEndDate;				
			}
	}
	//compare start time with end time
	//only necessary and enforce that they are not equal					
	if (bHaveEndTime)
	{
		nRet2 = compareTimes(szEndHour, szEndMin, bEndAM, szStartHour, szStartMin, bStartAM);										
		if (nRet2 == 0)
		{
			alert("<%=SC_DAILY_FREQUENCY_START_TIME_IS_EQUAL_TO_STOP_TIME%>");
			return false;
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
<br>

<table id=table1 BORDER="0" width="220">
<tr><td><%=SC_EVERY%>:</td>
<td><INPUT id=sched_everyiter type=text name=sched_everyiter size=8 maxlength=3></td>
<td><%=SC_MONTHS%>:</td></tr>

<tr><td><%=SC_ON%>:</td>
<td colspan=2><SELECT id=sched_everytype ONCHANGE="UpdateTable(this);" name=sched_everytype>
<OPTION selected><%=SC_SUNDAY%></OPTION>
<OPTION><%=SC_MONDAY%></OPTION>
<OPTION><%=SC_TUESDAY%></OPTION>
<OPTION><%=SC_WEDNESDAY%></OPTION>
<OPTION><%=SC_THURSDAY%></OPTION>
<OPTION><%=SC_FRIDAY%></OPTION>
<OPTION><%=SC_SATURDAY%></OPTION>
<OPTION>Selected Days</OPTION>
<OPTION><%=SC_WEEKDAY%></OPTION>
<OPTION><%=SC_WEEKEND%></OPTION>
</SELECT>
</td></tr>
</table>
<br>
<DIV ID="oTableContainer"><TABLE id=t1></TABLE></DIV>

<table name=StartEnddate id=StartEnddate BORDER="0" width="450" height="10">
<tr>

<td>
<table name=Startdate id=Startdate BORDER="0" height="10" width="450" CELLPADDING=0>
<tr>
<td colspan=2 bgcolor=#6666CC STYLE="color:white;">
&nbsp;<b><%=SC_START_DATE%></b></td></tr>
<tr><td colspan=2><INPUT id=sched_startnow type=radio value=sched_startnow name=sched_starttype onclick=javascript:startradio_onclick(this);><%=SC_NOW%></td></tr>
<tr>
<td width="100"><INPUT id=sched_startnotnow type=radio value=sched_startnotnow name=sched_starttype onclick=javascript:startradio_onclick(this);><%=SC_START_DATE%>:</td>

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
</tr>
</table>
</td>
</tr>

<tr>
<td>
<table name=Enddate id=Enddate BORDER="0" height="10" width="450" CELLPADDING=0>
<tr><td  colspan=2 bgcolor=#6666CC STYLE="color:white;">
&nbsp;<b><%=SC_END_DATE%></b></td></tr>
<tr><td colspan=2><INPUT id=sched_noenddate type=radio value=sched_noenddate name=sched_endtype onclick=javascript:endradio_onclick(this);><%=SC_NO_END_DATE%></td></tr>
<tr>
<td width="100"><INPUT id=sched_enddate type=radio value=sched_enddate name=sched_endtype onclick=javascript:endradio_onclick(this);><%=SC_END_DATE%>:</td>
<td><INPUT id=sched_theenddate type=text name=sched_theenddate size=11 maxlength=10>
<INPUT id=sched_endcalendar type=button name=sched_endcalendar value=" V " onclick=javascript:loadcalendar('sched_theenddate');>
</td>
</tr>
<!--
<td>
<INPUT id=sched_endmonth type=text name=sched_endmonth size=2 maxlength=2>&nbsp;/
<INPUT id=sched_endday type=text name=sched_endday size=2 maxlength=2>&nbsp;/
<INPUT id=sched_endyear type=text name=sched_endyear size=5 maxlength=4>
</td>
-->
</tr>
</table>

</td>
</tr>
</table>



<table name=Starttime id=Starttime BORDER="0" width="455" height="10">
<tr><td colspan=4 bgcolor=#6666CC STYLE="color:white;">&nbsp;<b><%=SC_FREQUENCY%></b></td></tr>

<tr>
<td width="<%=nAllocWidth1%>"><INPUT id=sched_freqonce value=sched_freqonce type=radio name=sched_frequencytype onclick=javascript:frequencyradio_onclick(this);><%=SC_ONCEFORSELECTED%></td>
<td ALIGN=left width="<%=nAllocWidth2%>"><%=SC_STARTINGAT%>:</td>
<td ALIGN=left>
<INPUT id=sched_starthour type=text name=sched_starthour size=2 maxlength=2>
<INPUT id=sched_startmin type=text name=sched_startmin size=2 maxlength=2>
<INPUT id=sched_startsec type=text name=sched_startsec size=2 maxlength=2>
<INPUT id=sched_startpm type=checkbox name=sched_startpm><%=SC_PM%></td>
</tr>
</table>
<table name=Starttime id=Starttime BORDER="0" width="455" height="10">
<tr>
<td width="<%=nAllocWidth1%>"><INPUT id=sched_freqevery value=sched_freqevery type=radio name=sched_frequencytype onclick=javascript:frequencyradio_onclick(this);><%=SC_EVERY%>&nbsp;&nbsp;
<INPUT id=sched_everyiterx type=text name=sched_everyiterx size=3 maxlength=3>
<SELECT id=sched_everytypex name=sched_everytypex>
<OPTION selected><%=SC_SECONDS_CAPITALIZED%></OPTION>
<OPTION><%=SC_MINUTES_CAPITALIZED%></OPTION>
<OPTION><%=SC_HOURS_CAPITALIZED%></OPTION></SELECT>
</td>
<td ALIGN=left width="<%=nAllocWidth2%>"><%=SC_ENDAT%>:</td>
<td ALIGN=left>
<INPUT id=sched_endhour type=text name=sched_endhour size=2 maxlength=2>
<INPUT id=sched_endmin type=text name=sched_endmin size=2 maxlength=2>
<INPUT id=sched_endsec type=text name=sched_endsec size=2 maxlength=2>
<INPUT id=sched_endpm type=checkbox name=sched_endpm><%=SC_PM%></td>
</tr>
</table>
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<input type="hidden" name="everyNDays" id="everyNDays" value="">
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
<%'EVERY N DAYS%>
document.getElementById("sched_everyiter").value = "<%=everyNWeeks%>";

<%'START DATE%>
<% if  startDate= "0" then%>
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
<% if  endDate= "99991231" then%>
//document.getElementById 
document.getElementById("sched_noenddate").checked = true;
endradio_onclick(document.getElementById("sched_noenddate"));
 <%else
	szdate = parseMonth(endDate) & "/" & parseDay(endDate) & "/" & parseYear(endDate)
 %>
	<%if bIsIE then%>
		vbscript:ToLocaleEndDate(<%=parseYear(endDate)%>,<%=parseMonth(endDate)%>,<%=parseDay(endDate)%>);
	<%else%>
		document.getElementById("sched_theenddate").value = "<%=szdate%>";
	<%end if%>  
//document.getElementById("sched_theenddate").value = "<%=szdate%>";
document.getElementById("sched_enddate").checked = true;
//document.getElementById("sched_endmonth").value = "<%=parseMonth(endDate)%>";
//document.getElementById("sched_endday").value = "<%=parseDay(endDate)%>";
//document.getElementById("sched_endyear").value = "<%=parseYear(endDate)%>";
<% end if%>

<%'START TIME%>
document.getElementById("sched_starthour").value = HandleHour("<%=parseHour(startTime)%>");
document.getElementById("sched_startmin").value = "<%=parseMinute(startTime)%>";
//document.getElementById("sched_startsec").value = "<%=parseSecond(startTime)%>";
document.getElementById("sched_startpm").checked = HandlePM("<%=parseHour(startTime)%>");

<%'End TIME%>
<% if  endTime = "999999" then%>
document.getElementById("sched_freqonce").checked = true;
frequencyradio_onclick(document.getElementById("sched_freqonce"));
<%else%>
document.getElementById("sched_freqevery").checked = true;
document.getElementById("sched_endhour").value = HandleHour("<%=parseHour(endTime)%>");
document.getElementById("sched_endmin").value = "<%=parseMinute(endTime)%>";
//document.getElementById("sched_endsec").value = "<%=parseSecond(endTime)%>";
document.getElementById("sched_endpm").checked = HandlePM("<%=parseHour(endTime)%>");
<%'EVERY N INTERVALS%>
document.getElementById("sched_everyiterx").value = "<%=everyNTimes%>";
document.getElementById("sched_everytypex").selectedIndex = <%=intervalUnit%>;
<% end if%>
<%'MONTHLY UNIT%>
document.getElementById("sched_everytype").selectedIndex = <%=monthlyUnit%>;
<%'SELECTED TDS%>
//do the initial setup here
<% if monthlyUnit = "7" then%>
toCalendar();
setSelectedTd2("<%=everyNDays%>");
//setSelectedTd2("-1");
<%else%>
toList();
setSelectedTd1("<%=everyNDays%>");
<% end if%>
</SCRIPT>
</HTML>
