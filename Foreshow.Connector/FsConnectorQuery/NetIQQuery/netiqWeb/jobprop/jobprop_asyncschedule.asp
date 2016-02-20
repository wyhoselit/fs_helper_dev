<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<%
submitAction = Request("submitAction")
if len(submitAction) > 0 then
'Response.write "test=" &submitAction
	Session("jobprop_ScheduleMode") = "6" 'SCHEDULE_RUNONCE	
%>
<script language=javascript>
parent.parent.propmenu.GotoCurrentPage('<%=submitAction%>');
</script>
<%	
Response.end
end if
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
<SCRIPT>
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
//alert(oTd.background);
oTd.background = "yellow";
}

function LeavePage()
{
return true;
}

</SCRIPT>
<table id=table1 BORDER="0" width="415" height="10">

<tr align=right><td align=right>
<br><br><br><br><br><br><br><br><img border="0" src="../images/kpc_asyn.gif" ALT="<%=SC_NETIQ%>">
</td>
</tr>
</table>
<input type="hidden" name="submitAction" id="submitAction" value="">
</form>
</BODY>
</HTML>
