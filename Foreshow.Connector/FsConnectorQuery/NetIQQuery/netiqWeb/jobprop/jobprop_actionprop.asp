<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
'CheckLoginStatusFromWizard()
'response.write "submitmode=" & Request("submitMode")
'response.write "data=" & Request("data")
submitMode = Request("submitMode")
nCurrentVersID = Session("jobprop_nCurrentVersID")
bAllAdvConf = HasAllAdvConf(nCurrentVersID)
if Session("jobprop_DefaultToMC_" & nCurrentVersID) = "1" then
	szDefaultToMC = "true"
else
	szDefaultToMC = "false"
end if
bUnix = isUnixKS(Session("jobprop_ksstatus"))
'Response.Write "versid=" & nCurrentVersID
if submitMode = "add" or submitMode = "edit" Then
	' update the action fields here

	submitName =  Request("submitName")
	submitLocation =  Request("submitLocation")
	submitType =  Request("submitType")
	submitSched =  Request("submitSched")
	submitProxy =  Request("submitProxy")
	submitRepeat =  Request("submitRepeat")

	if submitType <> "2" then
		submitRepeat = " "
	end if

	if submitLocation <> "3" then
		submitProxy = " "
	end if
'Response.Write "1=" & Session("jobprop_ActionProxy") & vbnewline
'Response.Write "2=" & Session("jobprop_ActionRepeat") & vbnewline
if submitMode = "add" Then
'Response.Write "versid=" & nCurrentVersID
		Session("jobprop_ActionName_" & nCurrentVersID) = addStringArray(submitName, Session("jobprop_ActionName_" & nCurrentVersID))
		Session("jobprop_ActionLoc_" & nCurrentVersID) = addStringArray(submitLocation, Session("jobprop_ActionLoc_" & nCurrentVersID))
		Session("jobprop_ActionProxy_" & nCurrentVersID) = addStringArray(submitProxy, Session("jobprop_ActionProxy_" & nCurrentVersID))
		Session("jobprop_ActionType_" & nCurrentVersID) = addStringArray(submitType, Session("jobprop_ActionType_" & nCurrentVersID))
		Session("jobprop_ActionRepeat_" & nCurrentVersID) = addStringArray(submitRepeat, Session("jobprop_ActionRepeat_" & nCurrentVersID))
		Session("jobprop_ActionSched_" & nCurrentVersID) = addStringArray(submitSched, Session("jobprop_ActionSched_" & nCurrentVersID))
		if Session("jobprop_tmpvalueIsLoaded") then
			if Session("jobprop_tmpActionName") = submitName then
				Session("jobprop_ActionParam_" & nCurrentVersID) = addStringArray(Session("jobprop_tmpKPPValues"),Session("jobprop_ActionParam_" & nCurrentVersID))
				Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID) = addStringArray(CStr(Session("jobprop_tmpOverridesEnabled")),Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID))
				Session("jobprop_ActionHasOverrides_" & nCurrentVersID) = addStringArray(CStr(Session("jobprop_tmpHasOverrides")),Session("jobprop_ActionHasOverrides_" & nCurrentVersID))
'Response.Write "-savingparams"				
'output = replace(Session("jobprop_ActionParam_" & nCurrentVersID), DELIMITER, "DELIMITER")
'output = replace(output, DELIMITER2, "DELIMITER2")
'Response.Write "-" & output

			else 'special condition
				Session("jobprop_ActionParam_" & nCurrentVersID) = addStringArray(" ",Session("jobprop_ActionParam_" & nCurrentVersID))	
				Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID) = addStringArray("false",Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID))
				Session("jobprop_ActionHasOverrides_" & nCurrentVersID) = addStringArray("false",Session("jobprop_ActionHasOverrides_" & nCurrentVersID))				
			end if
		else
			Session("jobprop_ActionParam_" & nCurrentVersID) = addStringArray(" ",Session("jobprop_ActionParam_" & nCurrentVersID))	
			Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID) = addStringArray("false",Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID))
			Session("jobprop_ActionHasOverrides_" & nCurrentVersID) = addStringArray("false",Session("jobprop_ActionHasOverrides_" & nCurrentVersID))			
		end if
FreeActionKSValues
'Session("jobprop_tmpActionCount") = -1
'Response.End		
end if		
'DONT WORRY ABOUT THIS FOR NOW
if submitMode = "edit" Then
		editIdx = Request("submitIndex")
		Session("jobprop_ActionName_" & nCurrentVersID) = editStringArray(submitName, editIdx ,Session("jobprop_ActionName_" & nCurrentVersID))
		Session("jobprop_ActionLoc_" & nCurrentVersID) = editStringArray(submitLocation, editIdx ,Session("jobprop_ActionLoc_" & nCurrentVersID))
		Session("jobprop_ActionProxy_" & nCurrentVersID) = editStringArray(submitProxy, editIdx ,Session("jobprop_ActionProxy_" & nCurrentVersID))
		Session("jobprop_ActionType_" & nCurrentVersID) = editStringArray(submitType, editIdx ,Session("jobprop_ActionType_" & nCurrentVersID))
		Session("jobprop_ActionRepeat_" & nCurrentVersID) = editStringArray(submitRepeat, editIdx ,Session("jobprop_ActionRepeat_" & nCurrentVersID))
		Session("jobprop_ActionSched_" & nCurrentVersID) = editStringArray(submitSched, editIdx ,Session("jobprop_ActionSched_" & nCurrentVersID))
		
		if Session("jobprop_tmpvalueIsLoaded") then
			if Session("jobprop_tmpActionName") = submitName then
				Session("jobprop_ActionParam_" & nCurrentVersID) = editStringArray(Session("jobprop_tmpKPPValues"), editIdx, Session("jobprop_ActionParam_" & nCurrentVersID))
				Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID) = editStringArray(CStr(Session("jobprop_tmpOverridesEnabled")), editIdx ,Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID))
				Session("jobprop_ActionHasOverrides_" & nCurrentVersID) = editStringArray(CStr(Session("jobprop_tmpHasOverrides")), editIdx ,Session("jobprop_ActionHasOverrides_" & nCurrentVersID))
				
			else 'special condition
				'Session("jobprop_ActionParam_" & nCurrentVersID) = editStringArray(" ", editIdx, Session("jobprop_ActionParam_" & nCurrentVersID))	
			end if
		else
			'Session("jobprop_ActionParam_" & nCurrentVersID) = editStringArray(" ", editIdx, Session("jobprop_ActionParam_" & nCurrentVersID))	
		end if
FreeActionKSValues
'Session("jobprop_tmpActionCount") = -1		
'end if	
end if		

'Response.Write "1=" & Session("jobprop_ActionProxy_" & nCurrentVersID) & vbnewline
'Response.Write "2=" & Session("jobprop_ActionRepeat_" & nCurrentVersID)  & vbnewline

FreeActionKSValues
'Session("jobprop_tmpActionCount") = -1
	' close the window and update the browser
	%>
<SCRIPT LANGUAGE="javascript">
//window.opener.location.replace(new String("/NETIQ/jobprop/jobprop_actions.asp"));
parent.window.opener.location.replace(new String("jobprop_actions.asp"));
//window.location.replace(
parent.close();
//-->
</SCRIPT>
<%
	Response.end
End if


if Request("data") = "add" then
	szmode = "add"
else
	szmode = "edit"
end if

szTitle = SC_ACTION_PROPERTIES'Session("wizard_title")
'if Session("jobprop_actionKSNamesIsLoaded") = false then
	FetchKSActionNames bUnix, nCurrentVersID
'end if
if Session("jobprop_AllMachinesIsLoaded") = false then
	FetchAllMachines
end if
'Response.Write "status=" & Session("jobprop_ksstatus")
Session("jobprop_tmpvalueIsLoaded") = false
Session("jobprop_tmpActionName") = ""

'if bUnix then
'Response.Write "unix ks"
'else
'Response.Write "winnt ks"
'end if

actionnameArray = Split(Session("jobprop_ActionKSNames"), DELIMITER)
actionstatusArray = Split(Session("jobprop_ActionKSStatus"), DELIMITER)
customschedArray = Split(Session("jobprop_ActionCustomSched_" & nCurrentVersID), DELIMITER)
allMachinesArray = Split(Session("jobprop_szAllMachines"), DELIMITER)
'Response.Write "---" & Session("jobprop_szAllMachines")
szSelected = ""
szNameOptions = ""
szProxyOptions = ""
szLocationNTOptions = ""
szLocationUnixOptions = ""
szTypeNTOptions = ""
szTypeUnixOptions = ""
szScheduleNTOptions = ""
szScheduleUnixOptions = ""


if szmode = "edit" then

	szIdx = Request("data")
	setIdx = CInt(szIdx)
'Response.Write "setidx"	& setidx
'Response.End
	nameArray = Split(Session("jobprop_ActionName_" & nCurrentVersID), DELIMITER)
	locArray = Split(Session("jobprop_ActionLoc_" & nCurrentVersID), DELIMITER)
	proxyArray = Split(Session("jobprop_ActionProxy_" & nCurrentVersID), DELIMITER)
	typeArray = Split(Session("jobprop_ActionType_" & nCurrentVersID), DELIMITER)
	repeatArray = Split(Session("jobprop_ActionRepeat_" & nCurrentVersID), DELIMITER)
	schedArray = Split(Session("jobprop_ActionSched_" & nCurrentVersID), DELIMITER)
	'customschedArray = Split(Session("jobprop_ActionCustomSched_" & nCurrentVersID), DELIMITER)
	szName = nameArray(setIdx)
	szLoc = locArray(setIdx)
	szType = typeArray(setIdx)
	if szLoc = CStr(LOC_PROXY) then
		szProxy = proxyArray(setIdx)
	else
		szProxy = ""
	end if
	szRepeat = repeatArray(setIdx)
	szSched = schedArray(setIdx)
'Response.Write "-" & szName & vbnewline
'Response.Write "-" & szLoc & vbnewline
'Response.Write "-" & szProxy & vbnewline
'Response.Write "-" & szType & vbnewline
'Response.Write "-" & szRepeat & vbnewline
'Response.Write "-" & szSched & vbnewline
	'actionCount = UBound(nameArray)+1
	
		
end if






'if mode is add
g_curActionArray = Split(Session("jobprop_ActionName_" & nCurrentVersID), DELIMITER)
for i = 0 to UBound(actionnameArray)

	if szmode = "edit" then
		if actionnameArray(i) = szName then
			if bUnix then
				if not isUnixKS(actionstatusArray(i)) then
					szNameOptions = szNameOptions & "<OPTION value=nt>" & actionnameArray(i)
				else
					szNameOptions = szNameOptions & "<OPTION value=unix>" & actionnameArray(i)
				end if
			else
				if not isUnixKS(actionstatusArray(i)) then
					szNameOptions = szNameOptions & "<OPTION value=nt>" & actionnameArray(i)	
				end if
			end if
		end if
	else
		if not ActionExist(actionnameArray(i)) then
'Response.Write actionnameArray(i) &" = " &ActionExist(actionnameArray(i))
			if bUnix then
				if not isUnixKS(actionstatusArray(i)) then
					szNameOptions = szNameOptions & "<OPTION value=nt>" & actionnameArray(i)
				else
					szNameOptions = szNameOptions & "<OPTION value=unix>" & actionnameArray(i)
				end if
			else
				if not isUnixKS(actionstatusArray(i)) then
					szNameOptions = szNameOptions & "<OPTION value=nt>" & actionnameArray(i)	
				end if
			end if
		end if
	end if
next

if bUnix then
	szLocationUnixOptions = szLocationUnixOptions & "<OPTION value=" & CStr(LOC_MC) & ">" & SC_MC
	szLocationNTOptions = szLocationNTOptions & "<OPTION value=" & CStr(LOC_MS) & ">" & SC_MS	
else
	szLocationNTOptions = szLocationNTOptions & "<OPTION value=" & CStr(LOC_MS) & ">" & SC_MS
	szLocationNTOptions = szLocationNTOptions & "<OPTION value=" & CStr(LOC_MC) & ">" & SC_MC
	szLocationNTOptions = szLocationNTOptions & "<OPTION value=" & CStr(LOC_PROXY) & ">" & SC_PROXY
end if

if bUnix then 
	if bAllAdvConf then
		szTypeUnixOptions = szTypeUnixOptions & "<OPTION value=" & CStr(TYPE_NewEvt) & ">" & SC_NEW_EVENT
		szTypeUnixOptions = szTypeUnixOptions & "<OPTION value=" & CStr(TYPE_StateChange) & ">" & SC_STATE_CHANGE
		szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_NewEvt) & ">" & SC_NEW_EVENT
		szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_StateChange) & ">" & SC_STATE_CHANGE
		szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_RepeatEvt) & ">" & SC_REPEAT_EVENT
	else
		szTypeUnixOptions = szTypeUnixOptions & "<OPTION value=" & CStr(TYPE_NewEvt) & ">" & SC_NEW_EVENT
		szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_NewEvt) & ">" & SC_NEW_EVENT
	end if
	
else
	szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_NewEvt) & ">" & SC_NEW_EVENT
	szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_StateChange) & ">" & SC_STATE_CHANGE
	szTypeNTOptions = szTypeNTOptions & "<OPTION value=" & CStr(TYPE_RepeatEvt) & ">" & SC_REPEAT_EVENT
end if

if bUnix then
	szScheduleUnixOptions = szScheduleUnixOptions & "<OPTION value=" & CStr(SCHED_Always) & ">" & SC_ALWAYS
end if

for i = 0 to UBound(customschedArray)
	szScheduleNTOptions = szScheduleNTOptions & "<OPTION value="& i+1 & ">" & customschedArray(i)
next

bFound = false 
'option values still missing
for i = 0 to UBound(allMachinesArray)
	szTmpProxy = allMachinesArray(i)
	szProxyOptions = szProxyOptions & "<OPTION value="& i+1 & ">" & szTmpProxy
	if (UCase(szProxy) = UCase(szTmpProxy)) then
		bFound = true
	end if
next

if szmode = "edit" and szLoc = CStr(LOC_PROXY) and not bFound then 'the default proxy no longer exist, so add it
	szProxyOptions = "<OPTION value=0>" & szProxy & szProxyOptions
end if


function ActionExist(szNewAction)
	retval = false	
	for iy = 0 to UBound(g_curActionArray)
		if  szNewAction = g_curActionArray(iy) then
			retval = true
		end if
	next
	ActionExist = retval
end function
%>
<html>
<head>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">

<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<title><%=szTitle%></title>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">

var bDefaultToMC = <%=szDefaultToMC%>;
function LoadUnix()
{
//alert("loadunix");
	//change location
	document.getElementById("SPANLOCNT").style.display = "none";
	document.getElementById("SPANLOCUNIX").style.display = "inline";
	
	document.getElementById("SPANSCHEDNT").style.display = "none";
	document.getElementById("SPANSCHEDUNIX").style.display = "inline";
	
	document.getElementById("SPANTYPENT").style.display = "none";
	document.getElementById("SPANTYPEUNIX").style.display = "inline";
}

function LoadNT()
{
//alert("loadnt");
	//change location
	document.getElementById("SPANLOCUNIX").style.display = "none";
	document.getElementById("SPANLOCNT").style.display = "inline";
	
	document.getElementById("SPANSCHEDUNIX").style.display = "none";
	document.getElementById("SPANSCHEDNT").style.display = "inline";
	
	document.getElementById("SPANTYPEUNIX").style.display = "none";
	document.getElementById("SPANTYPENT").style.display = "inline";

	//QDB Preference - action's default location MS or MC	
	if (bDefaultToMC)
		setByValue("2", document.getElementById("LocationSelectNT"));
}

function nameChange(oSelect)
{
	
	idx = oSelect.selectedIndex;
//alert(oSelect.options[idx].value);
	if (oSelect.options[idx].value == "unix")
		LoadUnix();
	if (oSelect.options[idx].value == "nt")
		LoadNT();
	// else dont load anything
}

function onLocation(oSelect)
{
//alert("onlocation");
	idx = oSelect.selectedIndex;
	if (oSelect.options[idx].value == "3")
	{
		//document.getElementById("ProxySelect").disabled = false;
		displayProxy(true);
	}
	else
	{
		//document.getElementById("ProxySelect").disabled = true;
		displayProxy(false);
	}
}

function onType(oSelect)
{
	idx = oSelect.selectedIndex;
	if (oSelect.options[idx].value == "2")
	{
		//document.getElementById("RepeatCnt").disabled = false;
		displayRepeatCnt(true);
	}
	else
	{
		//document.getElementById("RepeatCnt").disabled = true;
		displayRepeatCnt(false);
	}
}

function setByText(szName, oSelect)
{
	size = oSelect.options.length;
	newIdx = 0;
//alert(size);	
	for (i = 0; i < size; i++)
	{
//alert(oSelect.options[i].text);	
		if (oSelect.options[i].text == szName)
			newIdx = i;
	}
//alert(oSelect.selectedIndex);
//alert(newIdx);		
	oSelect.focus();
	oSelect.selectedIndex = newIdx;
//alert(oSelect.selectedIndex);	
}

function setByValue(szValue, oSelect)
{
	size = oSelect.options.length;
	newIdx = 0;
	for (i = 0; i < size; i++)
	{
		if (oSelect.options[i].value == szValue)
			newIdx = i;
	}
	oSelect.focus();
	oSelect.selectedIndex = newIdx;
}

function displayProxy(bShow)
{
	oRow = document.getElementById("ProxyRow");
	if (bShow)
	{

		 mycurrent_cell=document.createElement("TD");
		 mycurrent_cell.setAttribute("id","Proxy1");
	     mycurrent_cell.innerHTML = "<B><%=SC_PROXY%>:</B>";
	     oRow.appendChild(mycurrent_cell);
		 mycurrent_cell=document.createElement("TD");
		 mycurrent_cell.setAttribute("id","Proxy2");
	     mycurrent_cell.innerHTML = "<SELECT ID=ProxySelect NAME=ProxySelect VSPACE=4><%=szProxyOptions%></SELECT>"
	     oRow.appendChild(mycurrent_cell);            
		}
	else
	{
		oTD1 = document.getElementById("Proxy1");
		oTD2 = document.getElementById("Proxy2");
		if (oTD1)
			oRow.removeChild(oTD1);
		if (oTD2)
			oRow.removeChild(oTD2);
	}

}

function displayRepeatCnt(bShow)
{
	oRow = document.getElementById("RepeatCntRow");

	if (bShow)
	{

		 mycurrent_cell=document.createElement("TD");
		 mycurrent_cell.setAttribute("id","RepeatCnt1");
	     mycurrent_cell.innerHTML = "<B><%=SC_REPEATCNT%>:</B>";
	     oRow.appendChild(mycurrent_cell);
		 mycurrent_cell=document.createElement("TD");
		 mycurrent_cell.setAttribute("id","RepeatCnt2");
	     mycurrent_cell.innerHTML = "<INPUT TYPE=TEXT ID=RepeatCnt NAME=RepeatCnt MAXLENGTH=4 SIZE=10>"
	     oRow.appendChild(mycurrent_cell);            
	}
	else
	{
		oTD1 = document.getElementById("RepeatCnt1");
		oTD2 = document.getElementById("RepeatCnt2");
		if (oTD1)
			oRow.removeChild(oTD1);
		if (oTD2)
			oRow.removeChild(oTD2);
	}

}

function OnSubmit()
{
	
//alert("submit");
	idx = document.form1.NameSelect.selectedIndex;
//validation

	
	
//alert(document.getElementById("submitMode").value);
	
	if (document.form1.NameSelect.options[idx].value == "unix")
	{
		if (document.form1.TypeSelectUnix.options[document.form1.TypeSelectUnix.selectedIndex].value == "2")
		{
			if (!validateInt(document.form1.RepeatCnt.value, 1, 9999))
			{
				alert("<%=SC_INVALID_REPEATCOUNT%>");
				return false;
			}
		}
		document.form1.submitLocation.value = document.form1.LocationSelectUnix.options[document.form1.LocationSelectUnix.selectedIndex].value;
		document.form1.submitSched.value = document.form1.SchedSelectUnix.options[document.form1.SchedSelectUnix.selectedIndex].value;
		document.form1.submitType.value = document.form1.TypeSelectUnix.options[document.form1.TypeSelectUnix.selectedIndex].value;
	}
	else
	{
//alert(document.form1.LocationSelectNT.selectedIndex);	
//idx=document.form1.LocationSelectNT.selectedIndex;
//alert(document.form1.LocationSelectNT.options[idx].value);
		if (document.form1.TypeSelectNT.options[document.form1.TypeSelectNT.selectedIndex].value == "2")
		{
			if (!validateInt(document.form1.RepeatCnt.value, 1, 9999))
			{
				alert("<%=SC_INVALID_REPEATCOUNT%>");
				return false;
			}
		}
		document.form1.submitLocation.value = document.form1.LocationSelectNT.options[document.form1.LocationSelectNT.selectedIndex].value;
		document.form1.submitSched.value = document.form1.SchedSelectNT.options[document.form1.SchedSelectNT.selectedIndex].value;	
		document.form1.submitType.value = document.form1.TypeSelectNT.options[document.form1.TypeSelectNT.selectedIndex].value;
	}
//alert(document.getElementById("submitLocation").value);
//alert(document.getElementById("submitSched").value);		
	document.form1.submitName.value = document.form1.NameSelect.options[idx].text;	
	if (document.form1.submitLocation.value == "3")
		document.form1.submitProxy.value = document.form1.ProxySelect.options[document.form1.ProxySelect.selectedIndex].text;
	if (document.form1.submitType.value == "2")
		document.form1.submitRepeat.value = parseInt(document.form1.RepeatCnt.value, 10);
	document.form1.submit();
	//parent.frame2.document.form1.DoneButton.disabled = true;
	return true;
}

function validateInt(szNum, min, max)
{
	var nNum;
	if (isNaN(szNum))
		return false;
	nNum = parseInt(szNum,10); //must include radix
	if (isNaN(nNum))
		return false;
	if (nNum < min || nNum > max)
		return false;
	return true;
}
function OnCancel()
{
//alert("oncancel");
	CloseGlobalWindows();
	self.close();
}

function EnableAndDisableButtons()
{
//alert("enablebuttons");
	try
	{
		parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>"
		parent.frame2.document.form1.DoneButton.disabled = false;
	}
	catch (e)
	{}
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
	//SetDefaults();
}

function SetDefaults()
{
//setByText("<%=szName%>", document.getElementById("NameSelect"));
}
</SCRIPT>
<script language="JavaScript">
function ShowActionValuesWindow()
{
	if (document.form1.NameSelect.options.length > 0)
	{
		idx = document.form1.NameSelect.selectedIndex;
		actionname = document.form1.NameSelect.options[idx].text;
		if (document.getElementById("submitMode").value == "edit")
		{
			actionidx = document.getElementById("submitIndex").value;
		//alert(actionidx);	
			szURL = '../wizards/wizard_frame.asp';
			szURL += "?wizard_title="+escape("<%=SC_ACTION_VALUES%>")+"&wizard_frame1=../jobprop/jobprop_parameters.asp?sourceindex=" + actionidx;
			openPopupWindow(szURL, 'actionvalueswizard', 'scrollbars=yes, resizable=yes, width=470, height=500');
		}
		else
		{
		//alert(actionname);
			szURL = '../wizards/wizard_frame.asp';
			szURL += "?wizard_title="+escape("<%=SC_ACTION_VALUES%>")+"&wizard_frame1=../jobprop/jobprop_parameters.asp?source=" + actionname;
			openPopupWindow(szURL, 'actionvalueswizard', 'scrollbars=yes, resizable=yes, width=470, height=500');
		}
	}
}
</script>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr> 
    </table>

<br>

<TABLE border=0 cellpadding=5 cellspacing=5 id=MainTable width=100% height=80%>
<TR>
<TD><B><%=SC_ACTION%>:</B>
</TD>
<TD>
<SELECT ID="NameSelect" ONCHANGE="nameChange(this);" NAME="NameSelect" VSPACE="4"> 
<%=szNameOptions%>
</SELECT>
</TD>
</TR>
<TR>
<TD><B><%=SC_LOCATION%>:</B>
</TD>
<TD>
<SPAN ID=SPANLOCNT><SELECT ID="LocationSelectNT" ONCHANGE="javascript:onLocation(this)" NAME="LocationSelectNT" VSPACE="4"><%=szLocationNTOptions%></SELECT></SPAN>
<SPAN ID=SPANLOCUNIX><SELECT ID="LocationSelectUnix" ONCHANGE="javascript:onLocation(this)" NAME="LocationSelectUnix" VSPACE="4"><%=szLocationUnixOptions%></SELECT></SPAN>
</TD>
</TR>

<TR id=ProxyRow>
</TR>

<TR>
<TD><B><%=SC_TYPE%>:</B>
</TD>
<TD>
<SPAN ID=SPANTYPENT><SELECT ID="TypeSelectNT" NAME="TypeSelectNT" ONCHANGE="javascript:onType(this)" VSPACE="4"> <%=szTypeNTOptions%></SELECT></SPAN>
<SPAN ID=SPANTYPEUNIX><SELECT ID="TypeSelectUnix" NAME="TypeSelectUnix" ONCHANGE="javascript:onType(this)" VSPACE="4"> <%=szTypeUnixOptions%></SELECT></SPAN>

</TD>
</TR>
<TR id=RepeatCntRow>
</TR>
<TR>
<TD><B><%=SC_SCHEDULE%>:</B>
</TD>
<TD>
<SPAN ID=SPANSCHEDNT><SELECT ID="SchedSelectNT" NAME="SchedSelectNT" VSPACE="4"><%=szScheduleNTOptions%></SELECT></SPAN>
<SPAN ID=SPANSCHEDUNIX><SELECT ID="SchedSelectUnix" NAME="SchedSelectUnix" VSPACE="4"><%=szScheduleUnixOptions%></SELECT></SPAN>
</TD>
</TR>


<TR>
<TD colspan=2 align=right valign=bottom>
<TABLE WIDTH=150 CELLPADDING="0" CELLSPACING="0" BORDER="0">

		<TR class="nn_hotlink" onClick="Javascript:ShowActionValuesWindow();"><TD VALIGN="top" ALIGN="right"><IMG SRC="../images/button_left.gif" BORDER="0"></TD>
			<TD CLASS="button" VALIGN="middle" ALIGN="center"><NOBR><A href="Javascript:ShowActionValuesWindow();"><%=SC_EDIT_ACTION_PROPERTIES%></A></NOBR></TD>
			<TD VALIGN="top" ALIGN="left"><IMG SRC="../images/button_right.gif" BORDER="0"></TD>
		</TR>
</table>
</TD>
</TR>

</TABLE>


<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="submitIndex" id="submitIndex" value="">
<input type="hidden" name="submitMode" id="submitMode" value="">
<input type="hidden" name="submitName" id="submitName" value="">
<input type="hidden" name="submitLocation" id="submitLocation" value="">
<input type="hidden" name="submitType" id="submitType" value="">
<input type="hidden" name="submitSched" id="submitSched" value="">
<input type="hidden" name="submitProxy" id="submitProxy" value="">
<input type="hidden" name="submitRepeat" id="submitRepeat" value="">
</form>
</body>

<SCRIPT LANGUAGE="Javascript">
<%if szmode = "add" then%>
	if (document.getElementById("NameSelect").options.length > 0)
	{
		document.getElementById("NameSelect").selectedIndex = 0;
		if (document.getElementById("NameSelect").options[0].value == "unix")
		{
			LoadUnix();
			document.getElementById("LocationSelectUnix").selectedIndex = 0;
			document.getElementById("SchedSelectUnix").selectedIndex = 0;
			document.getElementById("TypeSelectUnix").selectedIndex = 0;
		}
		if (document.getElementById("NameSelect").options[0].value == "nt")
		{
			LoadNT();
			document.getElementById("LocationSelectNT").selectedIndex = 0;
			document.getElementById("SchedSelectNT").selectedIndex = 0;
			document.getElementById("TypeSelectNT").selectedIndex = 0;	
		}
	}
	else //There are no actions in the list
		LoadNT();			
	document.getElementById("submitMode").value = "add";
	
<%else%> //edit mode
	setByText("<%=szName%>", document.getElementById("NameSelect"));
	if (document.getElementById("NameSelect").options.length > 0)
	{
		if (document.getElementById("NameSelect").options[0].value == "unix")
		{
			LoadUnix();
			setByValue("<%=szLoc%>", document.getElementById("LocationSelectUnix"));
			setByValue("<%=szSched%>", document.getElementById("SchedSelectUnix"));
			setByValue("<%=szType%>", document.getElementById("TypeSelectUnix"));
		}
		if (document.getElementById("NameSelect").options[0].value == "nt")
		{
			LoadNT();
			setByValue("<%=szLoc%>", document.getElementById("LocationSelectNT"));		
			setByValue("<%=szSched%>", document.getElementById("SchedSelectNT"));
			setByValue("<%=szType%>", document.getElementById("TypeSelectNT"));
		}
	}
	<%if szType = "2" then%>
		displayRepeatCnt(true);		
		document.getElementById("RepeatCnt").value = "<%=szRepeat%>";
	<%end if%>
	<%if not bUnix then%>
		<%if szLoc = "3" then%>
			displayProxy(true);
			setByText("<%=szProxy%>", document.getElementById("ProxySelect"));
		<%end if%>
	<%end if%>
	
	document.getElementById("submitMode").value = "edit";
	document.getElementById("submitIndex").value = "<%=setIdx%>";
	
<%end if%>
//alert("init done");
//document.getElementById("loc1").style.display = "none";

</SCRIPT>
</html>


