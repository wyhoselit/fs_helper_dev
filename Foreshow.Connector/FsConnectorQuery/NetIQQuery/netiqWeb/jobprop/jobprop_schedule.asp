<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../GenericFunctions.inc" -->

<HTML>
<HEAD>

<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">

<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<TITLE></TITLE>
</HEAD>
<form id=form1 name=form1>
<BODY>
<SCRIPT language=javascript>
var g_selectedColor, g_unselectedColor;

g_selectedColor = "grey";
g_unselectedColor = "white";
var g_td = new Array(7);

function ScheduleType(oRadio)
{
	switch (oRadio.value)
	{
		case "runonce":
			CreateRunOnceSchedule();
			break;
		case "reginterval":
			CreateRegIntervalSchedule();
			break;
		case "xnum":
			CreateXNumSchedule();
			break;
		case "daily":
			CreateDailySchedule();
			break;
		case "weekly":
			CreateRunOnceSchedule();
			break;
		case "monthly":
			CreateRunOnceSchedule();
			break;
		case "async":
		alert("ScheduleType");
			CreateRunOnceSchedule();
			break;
	}			
}

function CreateRunOnceSchedule()
{
//alert("CreateRunOnceSchedule");
	//szHtml = "<tr><td>&nbsp;</td></tr>";
	szHtml = "<table id=table1 BORDER=0 width=200 height=10 bgcolor=#f0f8ff></table>";
//alert("ScheduleType1");	
	document.getElementById("td1").innerHTML = szHtml;
//alert("ScheduleType2");	
}

function CreateDailySchedule()
{
//alert("CreateDailySchedule");
	szHtml = "<table id=table1 BORDER=0 width=200 height=10 bgcolor=#f0f8ff></table>";
	szHtml = szHtml + "<tr><td align=right><%=SC_EVERY%>:</td>";
	szHtml = szHtml + "<td align=right><INPUT id=sched_everyiter type=text name=sched_everyiter size=8 maxlength=3></td>";
	szHtml = szHtml + "<td align=left><%=SC_DAYS%>:</td></tr>";
	szHtml = szHtml + "</table>";
	document.getElementById("table1").innerHTML = szHtml;
}

function CreateRegIntervalSchedule()
{
	//szHtml = "<tr><td><INPUT id=radio1 type=button name=radio1 ></td></tr>" + "\n";
	szHtml = "<tr><td><%=SC_EVERY%>:</td>";
	szHtml = szHtml + "<td><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>";
	szHtml = szHtml + "<td><SELECT id=sched_everytype name=sched_everytype>"
	szHtml = szHtml + "<OPTION selected><%=SC_SECOND%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_MINUTE%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_HOUR%></OPTION></SELECT>";
	szHtml = szHtml + "</td></tr>";
	document.getElementById("table1").innerHTML = szHtml;
}

function CreateXNumSchedule()
{
	//szHtml = "<tr><td><INPUT id=radio1 type=button name=radio1 ></td></tr>" + "\n";
	szHtml = "<tr><td><%=SC_EVERY%>:</td>";
	szHtml = szHtml + "<td><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>";
	szHtml = szHtml + "<td><SELECT id=sched_everytype name=sched_everytype>"
	szHtml = szHtml + "<OPTION selected><%=SC_SECOND%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_MINUTE%></OPTION>";
	szHtml = szHtml + "<OPTION><%=SC_HOUR%></OPTION></SELECT>";
	szHtml = szHtml + "</td></tr>";
	
	szHtml = szHtml + "<tr><td><%=SC_END_AFTER%>:</td>";
	szHtml = szHtml + "<td><INPUT id=sched_endafter type=text name=sched_endafter size=5 maxlength=5></td>";
	szHtml = szHtml + "<td><%=SC_TIMES%>:</td></tr>";
	document.getElementById("table1").innerHTML = szHtml;
}

function tdclick(oTd)
{
//alert(eval(oTd.id));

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
//	oTd.style.backgroundColor = "green";	
if (oTd.style.backgroundColor == g_unselectedColor)
	oTd.style.backgroundColor = g_selectedColor;
else
	oTd.style.backgroundColor = g_unselectedColor;

}
function tdmout(oTd)
{
//var x= eval(oTd.id);
//alert(x);

if (eval(oTd.id))
	oTd.style.backgroundColor = g_selectedColor;
else
	oTd.style.backgroundColor = g_unselectedColor;		
}

function initTds()
{
	var x = 0;
	var i = 0;
	tdlist = document.getElementsByName("selectTd");
	//alert(tdlist.length);
	for (x = 0; x < tdlist.length; x++)
	{
		tdlist[x].style.backgroundColor = g_unselectedColor;
	}
	for (i = 0; i < g_td.length; i++)
	{
		g_td[i] = false;
	}
}
</SCRIPT>
<%=SC_SCHEDULE_TYPE%>:
<table BORDER="0" CELLSPACING=0>
<tr>

<td>
<table BORDER="0" width=180" height="50" bgcolor=#f0f8ff>
<tr><td ><INPUT id=radio1 value=runonce type=radio onclick="javascript:ScheduleType(this);" name=schedtype checked><%=SC_RUN_ONCE%></td></tr>
<tr><td><INPUT id=radio1 value=reginterval type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_REGULAR_INTERVALS%></td></tr>
<tr><td><INPUT id=radio1 value=xnum type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_X_NUMBER_OF_TIMES%></td></tr>
<tr><td><INPUT id=radio1 value=daily type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_DAILY_SCHEDULE%></td></tr>
<tr><td><INPUT id=radio1 value=weekly type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_WEEKLY_SCHEDULE%></td></tr>
<tr><td><INPUT id=radio1 value=monthly type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_MONTHLY_SCHEDULE%></td></tr>
<tr><td><INPUT id=radio1 value=async type=radio onclick=javascript:ScheduleType(this); name=schedtype><%=SC_ASYNC%></td></tr>
</table>
</td>

<td id=td1 rowspan=7 valign=top>
<table id=table1 BORDER="0" width="200" height="10" bgcolor=#f0f8ff>
<tr><td align=right><%=SC_EVERY%>:</td>
<td align=right><INPUT id=sched_everyiter type=text name=sched_everyiter size=5 maxlength=3></td>
<td align=left><%=SC_WEEKS%>:</td></tr>



<td><tr><table id=table2 BORDER="1" width="200" height="40">
<tr bgcolor=silver><td id=g_td[0] name=selectTd onclick=javascript:tdclick(this); value="no"onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this);><a>Monday</a></td><td id=g_td[5] name=selectTd onclick=javascript:tdclick(this); onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this); value="no"><a>Saturday</a></td></tr>
<tr bgcolor=silver><td id=g_td[1] name=selectTd onclick=javascript:tdclick(this); value="no"onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this);><a>Tuesday</a></td><td id=g_td[6] name=selectTd onclick=javascript:tdclick(this); onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this); value="no"><a>Sunday</a></td></tr>
<tr bgcolor=silver><td id=g_td[2] name=selectTd onclick=javascript:tdclick(this); value="no"onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this);><a>Wednesday</a></td><td id=g_td[7] value="no">&nbsp;</td></tr>
<tr bgcolor=silver><td id=g_td[3] name=selectTd onclick=javascript:tdclick(this); value="no" onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this);><a>Thursday</a></td><td id=g_td[8] value="no">&nbsp;</td></tr>
<tr bgcolor=silver><td id=g_td[4] name=selectTd onclick=javascript:tdclick(this); value="no" onmouseover=javascript:tdmover(this); onmouseout=javascript:tdmout(this);><a>Friday</a></td><td id=g_td[9] value="no">&nbsp;</td></tr>
</table>
</tr></td>

</tr>

</table>
</td>

</tr>
</table>
</form>
<SCRIPT language=javascript>
initTds();
</SCRIPT>
</BODY>
</HTML>
