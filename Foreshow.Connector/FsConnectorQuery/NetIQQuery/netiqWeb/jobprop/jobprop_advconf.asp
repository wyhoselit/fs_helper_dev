<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<!--#include File="KPCSchedule.inc"-->
<%
'Response.write Session("jobprop_ksid") & chr(10)
CheckLoginStatusFromWizardFrame()
submitAction = Request("submitAction")
nCurrentVersID = Session("jobprop_nCurrentVersID")
bUnix = isUnixKS(Session("jobprop_ksstatus"))
if len(submitAction) > 0 then


	bAllAdvConf = HasAllAdvConf(nCurrentVersID)
	if Len(Request("advconf_collapseevt")) > 0 then
		Session("jobprop_CollapsingInterval_" & nCurrentVersID) = Request("advconf_collapseinterval")
		'the following options are not available for NT V1 KS
		if nCurrentVersID <> NTMC_VERSION1 then
			if Request("advconf_initoccur") = "advconf_initoccur" then
				Session("jobprop_UseLastEvent_" & nCurrentVersID)	= "0"
			else
				Session("jobprop_UseLastEvent_" & nCurrentVersID)	= "1"
			end if
		end if
	else
		Session("jobprop_CollapsingInterval_" & nCurrentVersID) = 0
		Session("jobprop_UseLastEvent_" & nCurrentVersID)	= "1"
	end if	

	if Len(Request("advconf_gennewevent")) > 0 then
		Session("jobprop_EventOccurrences_" & nCurrentVersID) = "1"
		Session("jobprop_EventInterval_" & nCurrentVersID) = "1"
	else
		Session("jobprop_EventOccurrences_" & nCurrentVersID) = Request("advconf_eventinterval")
		Session("jobprop_EventInterval_" & nCurrentVersID) = Request("advconf_jobiter")
	end if
				
	'the following options are not available for NT V1 KS
	if nCurrentVersID <> NTMC_VERSION1 then
		if bAllAdvConf then 'the following options are not available for Unix V2 KS
			if Len(Request("advconf_gennewevent")) > 0 then
				Session("jobprop_StateChange_" & nCurrentVersID) = "1"
				Session("jobprop_StateChangeSeverity_" & nCurrentVersID) = Request("advconf_neweventsev")
				if Len(Request("advconf_autoack")) > 0 then
					Session("jobprop_AutoAck_" & nCurrentVersID) = "1"
				else
					Session("jobprop_AutoAck_" & nCurrentVersID) = "0"
				end if
			else				
				Session("jobprop_StateChange_" & nCurrentVersID) = "0"
				Session("jobprop_StateChangeSeverity_" & nCurrentVersID) = "20"
				Session("jobprop_AutoAck_" & nCurrentVersID) = "0"
			end if
		end if
		if Request("advconf_getdatadetails") = "advconf_getdatadetails" then
			Session("jobprop_DataCollectCfg_" & nCurrentVersID) = "1"
		else
			Session("jobprop_DataCollectCfg_" & nCurrentVersID) = "0"
		end if

		Session("jobprop_DataCollectIter_" & nCurrentVersID) = Request("advconf_jobiter2")
		if Request("advconf_jobiter2") <> "1" then
			if Len(Request("advconf_calcaverage")) > 0 then
				Session("jobprop_DataCollectAverage_" & nCurrentVersID) = "1"
			else
				Session("jobprop_DataCollectAverage_" & nCurrentVersID) = "0"
			end if
		else
			Session("jobprop_DataCollectAverage_" & nCurrentVersID) = "0"
		end if


		if Len(Request("advconf_startcollect")) > 0 then
			Session("jobprop_DataCollectOnEvent_" & nCurrentVersID) = "1"
			if Len(Request("advconf_stopcollect")) > 0 then
				Session("jobprop_DataCollectOnEventStop_" & nCurrentVersID) = "1"
			else
				Session("jobprop_DataCollectOnEventStop_" & nCurrentVersID) = "0"
			end if
		else
			Session("jobprop_DataCollectOnEvent_" & nCurrentVersID) = "0"
			Session("jobprop_DataCollectOnEventStop_" & nCurrentVersID) = "0"
		end if


		'ENG204659 [Diwakar]: Remove an option to Uplead data to AC
		'if Len(Request("advconf_uploaddata")) > 0 then
			'Session("jobprop_DataUploadRDB_" & nCurrentVersID) = "1"
		'else
			'Session("jobprop_DataUploadRDB_" & nCurrentVersID) = "0"
		'end if
	end if
	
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
	parent.propmenu.GotoCurrentPage('<%=submitAction%>');
	</script>
	<%	
	
	Response.end
end if


'Response.write "test=" &submitAction
if not Session("jobprop_advconfIsLoaded_" & nCurrentVersID) then
	FetchKSAdvConf(nCurrentVersID)
end if
bAllAdvConf = HasAllAdvConf(nCurrentVersID)
szCollapsingInterval = Session("jobprop_CollapsingInterval_" & nCurrentVersID)
szUseLastEvent = Session("jobprop_UseLastEvent_" & nCurrentVersID)
szEventOccurrences = Session("jobprop_EventOccurrences_" & nCurrentVersID)
szEventInterval = Session("jobprop_EventInterval_" & nCurrentVersID)
szStateChange = Session("jobprop_StateChange_" & nCurrentVersID)
szStateChangeSeverity = Session("jobprop_StateChangeSeverity_" & nCurrentVersID)
szAutoAck = Session("jobprop_AutoAck_" & nCurrentVersID)
szDataCollectCfg = Session("jobprop_DataCollectCfg_" & nCurrentVersID)
szDataCollectIter = Session("jobprop_DataCollectIter_" & nCurrentVersID)
szDataCollectAverage = Session("jobprop_DataCollectAverage_" & nCurrentVersID)
szDataCollectOnEvent = Session("jobprop_DataCollectOnEvent_" & nCurrentVersID)
szDataCollectOnEventStop = Session("jobprop_DataCollectOnEventStop_" & nCurrentVersID)
szDataUploadRDB = Session("jobprop_DataUploadRDB_" & nCurrentVersID)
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
<SCRIPT language="JavaScript">

function HandleCheckBox(value)
{
	if (value == "1")
		return true;
	else
		return false;
}
function SecondsToMinutes(szSeconds)
{
	nVal = parseInt(szSeconds);
	nVal = nVal / 60;
	return nVal.toString();
	
}

function MinutesToSeconds(szMinutes)
{
	nVal = parseInt(szMinutes);
	nVal = nVal * 60;
	return nVal.toString();
	
}
function CollapseEvt(oCheck)
{
//alert("CollapseEvt");
	if (!oCheck.checked)
	{
		document.getElementById("advconf_collapseinterval").disabled = true;
		<%'the following options are not available for NT V1 KS%>
		<%if nCurrentVersID <> NTMC_VERSION1 then%>
			document.getElementById("advconf_initoccur").disabled = true;
			document.getElementById("advconf_mostrecent").disabled = true;
		<%end if%>
	}
	else
	{
		//disable Generate a new event section		
		document.form1.advconf_gennewevent.checked = false;
		ShowGenNewEventSection(false);
		ShowCollapseEventSection(true);
	
		document.getElementById("advconf_collapseinterval").disabled = false;
		<%'the following options are not available for NT V1 KS%>
		<%if nCurrentVersID <> NTMC_VERSION1 then%>
			document.getElementById("advconf_initoccur").disabled = false;
			document.getElementById("advconf_mostrecent").disabled = false;
		<%end if%>
		if (document.getElementById("advconf_collapseinterval").value.length == 0)
		{
			document.getElementById("advconf_collapseinterval").value = "20";
			<%'the following options are not available for NT V1 KS%>
			<%if nCurrentVersID <> NTMC_VERSION1 then%>
				document.getElementById("advconf_mostrecent").checked = true;
				document.getElementById("advconf_initoccur").checked = false;
			<%end if%>
		}
		if (document.getElementById("advconf_eventinterval").value.length == 0)
			document.form1.advconf_eventinterval.value = "1";
		if (document.getElementById("advconf_jobiter").value.length == 0)
			document.form1.advconf_jobiter.value = "1";
		
	}
}

function GenNewEvent(oCheck)
{
//alert("GenNewEvent");
	if (!oCheck.checked)
	{
		try 
		{
			document.getElementById("advconf_neweventsev").disabled = true;
			document.getElementById("advconf_autoack").disabled = true;
			document.getElementById("advconf_eventinterval").disabled = false;
			document.getElementById("advconf_jobiter").disabled = false;
			if (document.getElementById("advconf_eventinterval").value.length == 0)
				document.form1.advconf_eventinterval.value = "1";
			if (document.getElementById("advconf_jobiter").value.length == 0)
				document.form1.advconf_jobiter.value = "1";
		}
		catch(e){}
	}
	else
	{
		//disable Collapse duplicate event section		
		document.form1.advconf_collapseevt.checked = false;
		ShowGenNewEventSection(true);
		ShowCollapseEventSection(false);
		
		document.getElementById("advconf_neweventsev").disabled = false;
		document.getElementById("advconf_autoack").disabled = false;
		if (document.getElementById("advconf_neweventsev").value.length == 0)
			document.getElementById("advconf_neweventsev").value = "20";
	}
}

function ShowGenNewEventSection(bShow)
{
	if (bShow)
	{
		try 
		{
			document.getElementById("advconf_neweventsev").disabled = false;
			document.getElementById("advconf_autoack").disabled = false;
		}
		catch(e) {}
	}
	else
	{
		try 
		{	
			document.getElementById("advconf_neweventsev").disabled = true;
			document.getElementById("advconf_autoack").disabled = true;
		}
		catch(e) {}			
	}
}

function ShowCollapseEventSection(bShow)
{
	if (bShow)
	{
		try
		{
			document.getElementById("advconf_collapseinterval").disabled = false;
			document.getElementById("advconf_initoccur").disabled = false;
			document.getElementById("advconf_mostrecent").disabled = false;
			document.getElementById("advconf_eventinterval").disabled = false;
			document.getElementById("advconf_jobiter").disabled = false;			
		}
		catch(e) {}
	}
	else
	{
		try
		{
			document.getElementById("advconf_collapseinterval").disabled = true;
			document.getElementById("advconf_initoccur").disabled = true;
			document.getElementById("advconf_mostrecent").disabled = true;
			document.getElementById("advconf_eventinterval").disabled = true;
			document.getElementById("advconf_jobiter").disabled = true;
		}
		catch(e) {}
	}
	
}

function StartCollecting(oCheck)
{
	if (!oCheck.checked)
	{
		document.getElementById("advconf_stopcollect").disabled = true;
	}
	else
	{
		document.getElementById("advconf_stopcollect").disabled = false;
	}
}

function jobiter2changed(oText)
{
//if collecting data every 1 job iteration then disable calculate average feature
//alert(oText.value);
	//var val = parseInt(oText.value);
	if (!validateInt(oText.value, 2, 99999))
		document.getElementById("advconf_calcaverage").disabled = true;
	else
		document.getElementById("advconf_calcaverage").disabled = false;
/*		
	if (!isNaN(val))
	{
		if (val > 1)
			document.getElementById("advconf_calcaverage").disabled = false;
		else
			document.getElementById("advconf_calcaverage").disabled = true;
	}
*/		
}

function LeavePage()
{

		if (document.form1.advconf_collapseevt.checked)
		{
			if (!validateInt(document.getElementById("advconf_collapseinterval").value, 10, 32767))
			{
				alert("<%=SC_EVENT_COLLAPSING_INTERVAL_VALID_RANGE_IS_10_TO_32767%>");
				document.getElementById("advconf_collapseinterval").focus();
				return false;
			}
		}
		
	if (!document.form1.advconf_gennewevent.checked)
	{		
		if (!validateInt(document.getElementById("advconf_eventinterval").value, 1, 32767))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_32767%>");
			document.getElementById("advconf_eventinterval").focus();
			return false;
		}
		if (!validateInt(document.getElementById("advconf_jobiter").value, 1, 32767))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_32767%>");
			document.getElementById("advconf_jobiter").focus();
			return false;
		}
		nNum1 = parseInt(document.getElementById("advconf_jobiter").value);
		nNum2 = parseInt(document.getElementById("advconf_eventinterval").value);
		if (nNum1 < nNum2)
		{
			alert("<%=SC_THE_NUMBER_OF_JOB_ITERATIONS_MUST_BE_EQUALTO_GREAT_THAN_NUMBER_OF_EVENT_CONDITION%>");
			document.getElementById("advconf_jobiter").focus();
			return false;
		}
	}

//the following options are not available for NT V1 KS
<%	if nCurrentVersID <> NTMC_VERSION1 then		%>
<%  if bAllAdvConf then 'the following options are not available for Unix V2 KS %>
		if (document.form1.advconf_gennewevent.checked)
		{
			if (!validateInt(document.getElementById("advconf_neweventsev").value, 1, 40))
			{
				alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_40%>");
				document.getElementById("advconf_neweventsev").focus();
				return false;
			}
		}
<%  end if 'bAllAdvConf%>		

		if (!validateInt(document.getElementById("advconf_jobiter2").value, 1, 32767))
		{
			alert("<%=SC_INVALID_VALUE%>" + ": " + "<%=SC_PLEASE_ENTER_VALUE_BETWEEN_1_AND_32767%>");
			document.getElementById("advconf_jobiter2").focus();
			return false;
		}
<%	end if	%>
	szMinutes = document.form1.advconf_collapseinterval.value;
	document.form1.advconf_collapseinterval.value = MinutesToSeconds(szMinutes);
						
	return true;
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
</SCRIPT>
<table height="12" CELLSPACING=0 CELLPADDING=0>
<tr><td>
</td></tr>
</table>

<table id=table1 BORDER="0" width="100%" height="10" CELLSPACING=0 CELLPADDING=1>
<tr><td bgcolor=#6666CC colspan=2 STYLE="color:white;">&nbsp;<b><%=SC_EVENTOPTIONS%></b>&nbsp;&nbsp;<%=SC_EVENTOPTIONINSTRUCT%></td></tr>
<tr><td colspan=2><INPUT id=advconf_collapseevt type=checkbox name=advconf_collapseevt onclick=javascript:CollapseEvt(this);><%=SC_COLLAPSEEEVENTS%></td></tr>
<tr><td width=20></td><td ALIGN=left><%=SC_TIMEINTERVAL%>&nbsp;&nbsp;<INPUT id=advconf_collapseinterval type=text name=advconf_collapseinterval size=5 maxlength=5>&nbsp;&nbsp;<%=SC_MINUTES2%></td></tr>
<%'the following options are not available for NT V1 KS%>
<%if nCurrentVersID <> NTMC_VERSION1 then%>
	<tr><td></td><td><%=SC_TIMEINTERVALTYPE%>:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<INPUT id=advconf_initoccur value=advconf_initoccur type=radio name=advconf_initoccur><%=SC_INITOCCUR%>&nbsp;&nbsp;<INPUT id=advconf_mostrecent value=advconf_mostrecent type=radio name=advconf_initoccur><%=SC_MOSTRECENTOCCUR%></td></tr>
<%end if%>
</table>

<table id="blueSeparator" BORDER="0" width="100%" height="15" CELLSPACING=0 CELLPADDING=0>
<tr><td height="4"></td></tr>
<tr><td height="3" bgcolor=#6666CC></td></tr>
<tr><td height="8"></td></tr></table>


<table id=table2 BORDER="0" width="100%" height="10" CELLSPACING=0 CELLPADDING=0>
<tr><td colspan=2><%=SC_RAISEEVENT%>&nbsp;&nbsp;<INPUT id=advconf_eventinterval type=text name=advconf_eventinterval size=5 maxlength=5>&nbsp;<%=SC_TIMES2%></td></tr>
<%'the following options are not available for NT V1 KS%>
<%if nCurrentVersID <> NTMC_VERSION1 then%>
	<tr><td width=20></td><td ALIGN=left><%=SC_WITHIN%>&nbsp;&nbsp;<INPUT id=advconf_jobiter type=text name=advconf_jobiter size=5 maxlength=5>&nbsp;<%=SC_JOBITERATIONS%>.</td></tr>
<%end if%>	
</table>

<table id="blueSeparator" BORDER="0" width="100%" height="15" CELLSPACING=0 CELLPADDING=0>
<tr><td height="4"></td></tr>
<tr><td height="3" bgcolor=#6666CC></td></tr>
<tr><td height="8"></td></tr></table>


<%'the following options are not available for NT V1 KS
	if nCurrentVersID <> NTMC_VERSION1 then		%>
<%'the following options are not available for UNIX V2 KS
	if bAllAdvConf then
%>	
<table id=table3 BORDER="0" width="100%" height="10" CELLSPACING=0 CELLPADDING=0>
<tr><td colspan=2><INPUT id=advconf_gennewevent type=checkbox name=advconf_gennewevent onclick=javascript:GenNewEvent(this);><%=SC_GENNEWEVENT%></td></tr>
<tr><td width=20></td><td ALIGN=left><%=SC_NEWEVENTSEV%>&nbsp;&nbsp;<INPUT id=advconf_neweventsev type=text name=advconf_neweventsev size=2 maxlength=2></td></tr>
<tr><td width=20></td><td ALIGN=left><INPUT id=advconf_autoack type=checkbox name=advconf_autoack><%=SC_AUTOACK%></td></tr>
</table>
<br>
<% end if 'bAllAdvConf%>
<table name=table4 id=table4 BORDER="0" width="100%" height="10"  CELLSPACING=0 CELLPADDING=1>
<tr><td bgcolor=#6666CC STYLE="color:white;" colspan=5>&nbsp;<b><%=SC_DATAOPTIONS%></b>&nbsp;&nbsp;<%=SC_DATAOPTIONINSTRUCT%></td></tr>
<tr><td COLSPAN=5><INPUT id=advconf_getdatadetails value=advconf_getdatadetails type=radio name=advconf_getdatadetails><%=SC_DATADETAILS%></td></tr>
<tr><td COLSPAN=5><INPUT id=advconf_getdatapoints value=advconf_getdatapoints type=radio name=advconf_getdatadetails><%=SC_DATAPOINTSONLY%></td></tr>
<tr><td width=20></td><td colspan=3><%=SC_COLLECTDATAEVERY%>&nbsp;<INPUT id=advconf_jobiter2 type=text name=advconf_jobiter2 onkeyup="javascript:jobiter2changed(this);" onchange=javascript:jobiter2changed(this); size=5 maxlength=5>&nbsp;<%=SC_JOBITERATIONS%>.</td></tr>
<tr><td></td><td colspan=4><INPUT id=advconf_calcaverage type=checkbox name=advconf_calcaverage><%=SC_CALCAVERAGE%></td></tr>
<tr><td colspan=4><INPUT id=advconf_startcollect type=checkbox name=advconf_startcollect  onclick=javascript:StartCollecting(this);><%=SC_STARTCOLLECTING%></td></tr>
<tr><td></td><td colspan=4><INPUT id=advconf_stopcollect type=checkbox name=advconf_stopcollect><%=SC_STOPCOLLECTING%></td></tr>
</table>

<table id="blueSeparator" BORDER="0" width="100%" height="15" CELLSPACING=0 CELLPADDING=0>
<tr><td height="4"></td></tr>
<tr><td height="3" bgcolor=#6666CC></td></tr>
<tr><td height="8"></td></tr></table>
<!-- ENG204659 [Diwakar]: Remove an option to Uplead data to AC
<table name=table5 id=table5 BORDER="0" width="100%" height="10"  CELLSPACING=0 CELLPADDING=0>
<tr><td colspan=4><INPUT id=advconf_uploaddata type=checkbox name=advconf_uploaddata><%=SC_UPLOADDATA%></td></tr>
</table> -->
<%end if%>
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<script language="javascript">

<% if szCollapsingInterval = "0" then %>
	document.form1.advconf_collapseevt.checked = false;
	<%'the following options are not available for NT V1 KS%>
	<%if nCurrentVersID <> NTMC_VERSION1 then%>
		document.getElementById("advconf_mostrecent").disabled = true;
		document.getElementById("advconf_initoccur").disabled = true;		
	<%end if%>
	document.form1.advconf_collapseinterval.disabled = true;
<%else%>
	document.form1.advconf_collapseevt.checked = true;
	document.form1.advconf_collapseinterval.value = SecondsToMinutes("<%=szCollapsingInterval%>");
	<%'the following options are not available for NT V1 KS%>
	<%if nCurrentVersID <> NTMC_VERSION1 then%>
		<% if szUseLastEvent = "0" then %>
			document.getElementById("advconf_mostrecent").checked = false;
			document.getElementById("advconf_initoccur").checked = true;		
		<%else%>
			document.getElementById("advconf_mostrecent").checked = true;
			document.getElementById("advconf_initoccur").checked = false;		
		<% end if%>	
	<% end if%>
<% end if%>

document.form1.advconf_eventinterval.value = "<%=szEventOccurrences%>";
<%'the following options are not available for NT V1 KS%>
<%if nCurrentVersID <> NTMC_VERSION1 then%>
	document.form1.advconf_jobiter.value = "<%=szEventInterval%>";
<% end if%>	

<%'the following options are not available for NT V1 KS
if nCurrentVersID <> NTMC_VERSION1 then		%>
<%'the following options are not available for UNIX V2 KS
	if bAllAdvConf then %>	
		<% if szStateChange = "0" then %>
			document.form1.advconf_gennewevent.checked = false;
			document.form1.advconf_neweventsev.disabled = true;
			document.form1.advconf_autoack.disabled = true;	
		<%else%>
			document.form1.advconf_gennewevent.checked = true;
			document.form1.advconf_neweventsev.value = "<%=szStateChangeSeverity%>";
			document.form1.advconf_autoack.checked = HandleCheckBox("<%=szAutoAck%>");
			document.getElementById("advconf_eventinterval").disabled = true;
			document.getElementById("advconf_jobiter").disabled = true;
		<% end if%>
	<%end if 'bAllAdvConf%>

	<% if szDataCollectCfg = "1" then %>
	document.getElementById("advconf_getdatapoints").checked = false;
	document.getElementById("advconf_getdatadetails").checked = true;
	<%else%>
	document.getElementById("advconf_getdatapoints").checked = true;
	document.getElementById("advconf_getdatadetails").checked = false;
	<% end if%>

	document.form1.advconf_jobiter2.value = "<%=szDataCollectIter%>";

	<% if szDataCollectIter = "1" then %>
	document.form1.advconf_calcaverage.checked = false;
	document.form1.advconf_calcaverage.disabled = true;
	<%else%>

	document.form1.advconf_calcaverage.checked = HandleCheckBox("<%=szDataCollectAverage%>");
	<% end if%>

	<% if szDataCollectOnEvent = "0" then %>
		document.form1.advconf_startcollect.checked = false;
		document.form1.advconf_stopcollect.disabled = true;	
	<%else%>
		document.form1.advconf_startcollect.checked = true;
		document.form1.advconf_stopcollect.checked = HandleCheckBox("<%=szDataCollectOnEventStop%>");
	<% end if%>

	//ENG204659 [Diwakar]: Remove an option to Uplead data to AC
	//document.form1.advconf_uploaddata.checked = HandleCheckBox("<%=szDataUploadRDB%>");
<% end if%>
</script>
</form>
</BODY>
</HTML>
