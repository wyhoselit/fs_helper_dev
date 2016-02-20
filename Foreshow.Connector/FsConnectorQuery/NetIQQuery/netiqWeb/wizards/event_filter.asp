<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../windowfunctions.inc" -->
<!-- #include File="../xml.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<html>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<%

' need to persist these values into the QDB

Const NUM_OPTIONS = 6

'Response.write Server.HTMLEncode(Session("XMLEventFilterList"))

Session("Filter_Mode") = "Event"

Dim g_szComputerList, g_szKSs, g_nPeriodQuantity, g_nPeriodUnit, g_szMessage

stateArray = Array(SC_OPEN, SC_ACKNOWLEDGED, SC_CLOSED)
severityArray = Array(SC_SEVERE, SC_WARNING, SC_INFORMATIONAL, SC_DIAGNOSTIC)
szTitle = SC_EDIT_EVENT_FILTERS

' Detect browser info
g_IEBrowser = IsIEBrowser()
If g_IEBrowser Then  'its a Microsoft Browser
	g_ckboxChange = "onpropertychange"
Else 'assume Netscape
	g_ckboxChange = "onchange"
End if
g_szSubmitAction = Request.Form("submitAction")


if (g_szSubmitAction = "done" or g_szSubmitAction = "Save") Then
' Load the xml document
	szSelectedFilter = Request("FilterSelect")
	Session("CurrentEventFilter") = szSelectedFilter
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLEventFilterList"))
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szSelectedFilter)
	RemoveChildrenNodes(oFilterNode)
' need to check if we need the checkbox state stored in session variables
	for i = 1 to NUM_OPTIONS
		szCheckBox = "C" & i
		szValue = "value_" & i
		szEventFilterCheckbox = "event_filter_" & szCheckbox
		szEventFilterValue = "event_filter_" & szValue
		if Len(Request.Form(szCheckbox)) > 0 Then
			Session(szEventFilterCheckbox) = True
		else
			Session(szEventFilterCheckbox) = False
		End if
		Session(szEventFilterValue) = Request.Form(szValue)
	next
' customized code to link into eventlist.asp
' event state
	if Session("event_filter_C1") Then
' create the "states" node
		eventStateArray = Split(Session("event_filter_value_1"))
		If UBound(eventStateArray) >= 0 Then
			Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		End if
		for i = LBound(eventStateArray) to UBound(eventStateArray)
			nEventState = Trim(eventStateArray(i))
			Select Case nEventState
				Case 1
					AppendTag oStatesNode, "Open"
				Case 2
					AppendTag oStatesNode, "Acknowledged"
				Case 3
					AppendTag oStatesNode, "Closed"
				Case Else
			End Select
		next
	End if
' event severity
	if Session("event_filter_C2") Then
		eventSeverityArray = Split(Session("event_filter_value_2"))
		If UBound(eventSeverityArray) >= 0 Then
			Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		End if
		for i = LBound(eventSeverityArray) to UBound(eventSeverityArray)
			nEventSeverity = Trim(eventSeverityArray(i))
			Select Case nEventSeverity
				Case 1
					AppendTag oSeveritiesNode, "Severe"
				Case 2
					AppendTag oSeveritiesNode, "Warning"
				Case 3
					AppendTag oSeveritiesNode, "Informational"
				Case 4
					AppendTag oSeveritiesNode, "Diagnostic"
			End Select
		next
		' if there are none, set c2 to false
		if LBound(eventSeverityArray) >= UBound(eventSeverityArray) Then
			Session("event_filter_C2") = False
		End if
	Else
' depending on how we code eventlist, we may have to add something here
	End if
	if Session("event_filter_C3") Then
		szComputers = Request("value_3")
		szComputerArray = Split(szComputers, ",")
		if UBound(szComputerArray) >= 0 Then
			Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		End if
		for i = LBound(szComputerArray) to UBound(szComputerArray)
			szComputer = Trim(szComputerArray(i))
			AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
		Next
	End if
	if Session("event_filter_C4") Then
		szKSs = Request("value_4")
		szKSArray = Split(szKSs, ",")
		if UBound(szKSArray) >= 0 Then
			Set oKSNode = GetSelectedNode(oFilterNode, "KSs")
		End if
		for i = LBound(szKSArray) to UBound(szKSArray)
			szKS = Trim(szKSArray(i))
			AppendNodeWithAttribute oKSNode, "KS", "Name", szKS
		Next
	End if
	if Session("event_filter_C5") Then
		szPeriods = Request("value_5")
		szPeriodArray = Split(szPeriods, ",")
		if UBound(szPeriodArray) > 0 Then
			nQuantity = Trim(szPeriodArray(0))
			nUnit = Trim(szPeriodArray(1))
			Set oPeriodNode = GetSelectedNode(oFilterNode, "Period")
' stick attributes on this node
			AppendAttribute oPeriodNode, "Quantity", nQuantity
			AppendAttribute oPeriodNode, "Unit", nUnit
		End if
	End if
	if Session("event_filter_C6") Then
		szGroups = Request("value_6")
		szGroupArray = Split(szGroups, ",")
		if UBound(szGroupArray) >= 0 Then
			Set oGroupNode = GetSelectedNode(oFilterNode, "Groups")
		End if
		for i = LBound(szGroupArray) to UBound(szGroupArray)
			szGroup = Trim(szGroupArray(i))
			szGroupBlobArray = Split(szGroup, ";")
			szGroupID = szGroupBlobArray(0)
			szGroupName = szGroupBlobArray(1)
'			AppendNodeWithTwoAttributes oGroupNode, "Group", "ObjID", szGroupID, "Name", szGroupName
			AppendNodeWithAttribute oGroupNode, "Group", "Key", szGroup
		Next
	End if
	Session("XMLEventFilterList") = oXMLDOMDocument.xml
' todo:
' use CreateTextPt to obtain a textPointerid
' use FetchTextPtText to fetch
'Response.write Server.HTMLEncode(oXMLDOMDocument.xml)
'Response.flush
	SaveXMLEventSettings
	if g_szSubmitAction = "done" Then
		LoadXMLEventSettings
		CloseWizardWindow()
		Response.end
	End if
End if

if g_szSubmitAction = "Save" Then
	g_szMessage = SC_YOUR_FILTER_SETTINGS_FOR & " <B>" & Session("CurrentEventFilter") & "</B> " & SC_HAVE_BEEN_SAVED & "."
End if

if g_szSubmitAction = "FilterChange" Then
	szSelectedFilter = Request("FilterSelect")
	Session("CurrentEventFilter") = szSelectedFilter
'	Response.write Session("CurrentEventFilter")
'Response.write Server.HTMLEncode(Session("XMLEventFilterList"))
End if

function GenerateCommaDelimitedString(ByRef base, addition)
    if Len(base) > 0 Then
        base = base & ", "
    End if
    base = base & addition
End Function

function GenerateStringFromArray(vArray)
	szReturn = ""
	for i = LBound(vArray) to UBound(vArray)
		GenerateCommaDelimitedString szReturn, vArray(i)
	next
	GenerateStringFromArray = szReturn
End Function

function GenerateSelectedFields(id, vArray, selectedText)
%>
<SPAN ID=selected_<%=id%>>
<%
	for i = LBound(vArray) to UBound(vArray)
		If Session(vArray(i)) Then
'Response.write vArray(i)
%>	<INPUT TYPE=HIDDEN NAME=value_<%=id%> ID=value_<%=id%> VALUE='<%=i+1%>'></INPUT>
<%
		End if
	Next
%></SPAN>
<INPUT TYPE=HIDDEN NAME=value_<%=id%>_text ID=value_<%=id%>_text VALUE='<%=selectedText%>'></INPUT>
<%
End Function

Dim g_szSelectOptions

LoadXMLEventSettings
g_szSelectOptions = GenerateEventFilterSelectOptions()


for i = 1 to NUM_OPTIONS
	szEventFilterCheckbox = "event_filter_C" & i
	szEventFilterCheckboxChecked = szEventFilterCheckbox & "_checked"
	if Session(szEventFilterCheckbox) Then
		Session(szEventFilterCheckboxChecked) = "checked"
	else
		Session(szEventFilterCheckboxChecked) = ""
	End if
next

'event state
if Session("eventlist_open") Then
    GenerateCommaDelimitedString szEventState, SC_OPEN
End if
if Session("eventlist_acknowledged") Then
    GenerateCommaDelimitedString szEventState, SC_ACKNOWLEDGED
End if
if Session("eventlist_closed") Then
    GenerateCommaDelimitedString szEventState, SC_CLOSED
End if
szEventStateText = szEventState
if Len(szEventState) = 0 Then
	szEventState = SC_SPECIFIED
End if
if not Session("event_filter_C1") Then
	szEventState = SC_SPECIFIED
End if
if Len(szEventStateText) = 0 Then
'	szEventStateText = GenerateStringFromArray(stateArray)
End if

'event severity

if Session("eventlist_severity_severe") Then
	GenerateCommaDelimitedString szEventSeverity, "Severe"
End if
if Session("eventlist_severity_warning") Then
	GenerateCommaDelimitedString szEventSeverity, "Warning"
End if
if Session("eventlist_severity_informational") Then
	GenerateCommaDelimitedString szEventSeverity, "Informational"
End if
if Session("eventlist_severity_diagnostic") Then
	GenerateCommaDelimitedString szEventSeverity, "Diagnostic"
End if
szEventSeverityText = szEventSeverity
if Len(szEventSeverity) = 0 Then
	szEventSeverity = SC_SPECIFIED
End if
if not Session("event_filter_C2") Then
	szEventSeverity = SC_SPECIFIED
End if
if Len(szEventSeverityText) = 0 Then
	szEventSeverityText = GenerateStringFromArray(severityArray)
End if

'Response.write Session("event_filter_C1") 

Dim g_szDisabled

if Session("CurrentEventFilter") = SC_SHOW_ALL Then
	g_szDisabled = " DISABLED "
End if


%>
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<title><%=szTitle%></title>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<script for=window event=onunload>
	CloseGlobalWindows();
</script>
<SCRIPT LANGUAGE="Javascript">

g_handlingEvent = false;
g_srcElement = null;

function OnSubmit()
{
	oSelect = document.form1.FilterSelect;
	nSelectedIndex = oSelect.selectedIndex;
	if (nSelectedIndex < 0)
	{
		alert("<%=SC_PLEASE_ADD_A_FILTER%>");
		return false;
	}
	document.form1.submit();
	return true;
}

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}

function ShowDialog(dlgBox, dlgTitle, dlgLabel, vValues, dlgWidth, dlgHeight )
{
   var vArgs = new Array(3);
   vArgs[0] = dlgTitle;
   vArgs[1] = dlgLabel;
   vArgs[2] = vValues;
   var vArg = vArgs;
   
   	document.form1.vArgTitle.value = dlgTitle;
	document.form1.vArgLabel.value = dlgLabel;
//CURRENTLY ASSUME vValues are arrays, and max size is 2
	if(vValues.length > 0)
	{
		document.form1.vArg3.value = vValues[0].toString();
	}
	if(vValues.length > 1)		
	{
		document.form1.vArg4.value = vValues[1].toString();
	}

   szUrl = 'wizard_frame.asp';
   szUrl += "?wizard_title="+escape(dlgTitle)+"&wizard_frame1="+dlgBox+".asp";
//   alert (szUrl);
	//this is added so that nothing changes if user selects CANCEL
	document.form1.returnValue.value = "";
	
	//code fork
   if (IsIE()) //IE
		retVal = window.showModalDialog(szUrl, vArg, "dialogWidth:" + dlgWidth +"px;dialogHeight:" + dlgHeight + "px;center:yes;border:thin;scroll:no;toolbar=no;location=no;directories=no;resize=yes;status=no");
	else // Netscape
	{
		window.open(szUrl, dlgTitle, "width=" + dlgWidth + ",height=" + dlgHeight + ",center=yes,border=thin,scrollbars=no,toolbar=no,location=no,directories=no,resizable=yes,status=no,modal=yes");
		//retVal = RecreateOptionsArray(document.form1.returnValue.value);
		retVal = document.form1.returnValue.value;
	}
	CheckDialogReturnValue(retVal);
   return retVal;
}

function RecreateOptionsArray(szOptions)
{

	opts = szOptions.split(",");
//alert("opts=" + opts);	
	vArg = new Array(opts.length / 2);
			
	for (i=0;i<vArg.length;i++)
	{
		vArg[i] = new Array(2);
		vArg[i][0] = opts[2*i];
		vArg[i][1] = opts[2*i+1];
	}
//alert("vArg=" + vArg);	
	return vArg;
}

function OnClickN(dlgTitle, dlgLabel, arrPossibleValues)
{
//	selEl = event.srcElement;
	selEl = g_srcElement;
	if (selEl)
	{
		var vValueEls = document.getElementsByName("value_" + selEl.id);
		var vValues = new Array(2);
		i = 0;
		if (vValueEls)
		{
// case where only 1 is selected
			vValues[0] = new Array(1);
			vValues[0][0] = vValueEls.value;
// case where 2 or more are selected
			if (vValueEls.length > 0) 
			{
				vValues[0] = new Array(vValueEls.length);
				for (i = 0; i < vValueEls.length; i++)
				{
					vValues[0][i] = vValueEls[i].value;
				}
			}
		}
		vValues[1] = arrPossibleValues;

		retValue = ShowDialog("multilist", dlgTitle, dlgLabel, vValues, 355, 250);
		
		//code fork
         if (!IsIE()) //Netscape
			retValue = RecreateOptionsArray(retValue);

		if (retValue) 
		{
			vSpan = document.getElementById("selected_" + selEl.id);
			strValueLbl = "value_" + selEl.id;
			htmlSpan = "";
			strValue = "";
			for (i = 0; i < retValue.length; i++)
			{
				htmlSpan = htmlSpan + "<INPUT TYPE=HIDDEN NAME=" + strValueLbl + " VALUE=" + retValue[i][0] + ">";
				if (strValue)
					strValue = strValue + ", ";
				strValue = strValue + retValue[i][1];
			}
			vSpan.innerHTML = htmlSpan;
			selEl.innerHTML = strValue; //selEl.innerText = strValue;
			vCheckbox = document.getElementById("C" + selEl.id);
			g_handlingEvent = true;
			vCheckbox.checked = true;
			g_handlingEvent = false;		
		}
	}
}

//this function is for Netscape/Mozilla use
function UpdateOptionFilter(optionValues)
{
//alert("eventfilter");
	CheckDialogReturnValue(optionValues);
	retValue = RecreateOptionsArray(optionValues);
	selEl = g_srcElement;//document.getElementById("2");
	
	if (retValue) 
	{
		vSpan = document.getElementById("selected_" + selEl.id);
		strValueLbl = "value_" + selEl.id;
		htmlSpan = "";
		strValue = "";
		for (i = 0; i < retValue.length; i++)
		{
			htmlSpan = htmlSpan + "<INPUT TYPE=HIDDEN NAME=" + strValueLbl + " VALUE=" + retValue[i][0] + ">";
			if (strValue)
				strValue = strValue + ", ";
			strValue = strValue + retValue[i][1];
		}
		vSpan.innerHTML = htmlSpan;
		selEl.innerHTML = strValue; //selEl.innerText = strValue;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;		
	}
}

//this function is for Netscape/Mozilla use
function UpdateComputerFilter(computerValues)
{
//alert("UpdateComputerFilter("+ computerValues+")");
	CheckDialogReturnValue(computerValues);
	retValue = computerValues;
	selEl = document.getElementById("3");
	
	if (retValue) 
	{
		theArray = retValue.split("%%");
		szMachines = theArray[0];
//alert(szMachines);		
		selEl.innerHTML = szMachines; //selEl.innerText = szMachines;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_3.value = retValue;
	}
}

//this function is for Netscape/Mozilla use
function UpdateServerGroupFilter(groupValues)
{
//alert("UpdateServerGroupFilter("+ groupValues+")");
	CheckDialogReturnValue(groupValues);
	retValue = groupValues;
	selEl = document.getElementById("6");
	
	if (retValue) 
	{
		szNames = retValue.replace(/[0-9]+;/g, "");
//		selEl.innerText = retValue;
		selEl.innerHTML = szNames; //selEl.innerText = szNames;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_6.value = retValue;
	}
	
		
}

//this function is for Netscape/Mozilla use
function UpdateKSFilter(ksValues)
{
//alert("UpdateKSFilter("+ ksValues+")");
	CheckDialogReturnValue(ksValues);
	retValue = ksValues;
	selEl = document.getElementById("4");
	
	if (retValue) 
	{
//		alert(retValue);
		selEl.innerHTML = retValue;//selEl.innerText = retValue;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_4.value = retValue;
	}
}

//this function is for Netscape/Mozilla use
function UpdateDynTimeRangeFilter(timeValues)
{
//alert("UpdateDynTimeRangeFilter("+ timeValues+")");
	CheckDialogReturnValue(timeValues);
	retValue2 = timeValues;
	selEl = document.getElementById("5");
	var vValueEls = document.getElementsByName("value_" + selEl.id);
	if (retValue2.length > 0)
	{
		retValue = Array(2);
		retValue = retValue2.split(",");		
	}
	
	if (retValue) 
    {
         vValueEls[0].value = retValue[0];
         vValueEls[1].value = retValue[1];
//		html = " in the last " + retValue[0] + " ";
		html = retValue[0] + " ";
		if (retValue[1] == 0)
		   	html = html + "<%=SC_DAYS%>" + " ";
		else if (retValue[1] == 1) // hours
		   	html = html + "<%=SC_HOURS%>" + " ";
		else if (retValue[1] == 2) // minutes
		   	html = html + "<%=SC_MINUTES%>" + " ";
		else if (retValue[1] == 3) // seconds
		   	html = html + "<%=SC_SECONDS%>" + " ";
		selEl.innerHTML = html; //selEl.innerText = html;

		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;		
    }
}

function OnPropertyChange(oCheckbox)
{
	if (g_handlingEvent) 
	{
		return;
	}
	//nn6 does not support srcElement	
	//oCheckbox = event.srcElement;
	id = oCheckbox.name.substr(1);
	vValueText = document.getElementById("value_" + id + "_text");
	if (vValueText.value.length == 0) 
	{
		return;
	}
	oSpan = document.getElementById(id);
	oSpan.innerHTML = vValueText.value;
}

function ShowDynTimeRangeDlg(dlgTitle, dlgLabel, vValue, vUnits)
{
	var vValues = new Array(2);
    vValues[0] = vValue;
    vValues[1] = vUnits;
    
         
      retValue = ShowDialog("DynTimeRangeValue", dlgTitle, dlgLabel, vValues, 400, 200);
  
	return retValue;    
}

function OnClickDynTimeRange(dlgTitle, dlgLabel)
{
//   selEl = event.srcElement;
	selEl = g_srcElement
//   alert(selEl.id);
   if (selEl)
   {
      var vValueEls = document.getElementsByName("value_" + selEl.id);
//alert(vValueEls);
      
      retValue2 = ShowDynTimeRangeDlg(dlgTitle, dlgLabel, vValueEls[0].value, vValueEls[1].value);
      
      //code fork
		if (IsIE())
			retValue = retValue2;
		else
		{
			if (retValue2.length > 0)
			{
				retValue = Array(2);
				retValue = retValue2.split(",");		
			}
		}
			
      if (retValue) 
      {
         vValueEls[0].value = retValue[0];
         vValueEls[1].value = retValue[1];
//		html = " in the last " + retValue[0] + " ";
		html = retValue[0] + " ";
		if (retValue[1] == 0)
		   	html = html + "<%=SC_DAYS%>" + " ";
		else if (retValue[1] == 1) // hours
		   	html = html + "<%=SC_HOURS%>" + " ";
		else if (retValue[1] == 2) // minutes
		   	html = html + "<%=SC_MINUTES%>" + " ";
		else if (retValue[1] == 3) // seconds
		   	html = html + "<%=SC_SECONDS%>" + " ";
		selEl.innerHTML = html; //selEl.innerText = html;

		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;		
      }
   }
}

function OnClick1()
{
//	if (event == null && g_srcElement == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("1");	
	var Options = new Array(3);
	Options[0] = new Array(2);
	Options[0][0] = 1;
	Options[0][1] = '<%=SC_OPEN%>';
	Options[1] = new Array(2);
	Options[1][0] = 2;
	Options[1][1] = '<%=SC_ACKNOWLEDGED%>';
	Options[2] = new Array(2);
	Options[2][0] = 3;
	Options[2][1] = '<%=SC_CLOSED%>';
	OnClickN('<%=SC_EVENT_STATUS%>', '<%=SC_SPECIFY_STATUS_TO_FILTER_BY%>', Options);

}

function OnClick2()
{
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("2");
	var Options = new Array(4)
	Options[0] = new Array(2);
	Options[0][0] = 1;
	Options[0][1] = '<%=SC_SEVERE%>';
	Options[1] = new Array(2);
	Options[1][0] = 2;
	Options[1][1] = '<%=SC_WARNING%>';
	Options[2] = new Array(2);
	Options[2][0] = 3;
	Options[2][1] = '<%=SC_INFORMATIONAL%>';
	Options[3] = new Array(2);
	Options[3][0] = 4;
	Options[3][1] = '<%=SC_DIAGNOSTIC%>';
	OnClickN('<%=SC_EVENT_SEVERITY%>', '<%=SC_SPECIFY_SEVERITIES_TO_FILTER_BY%>', Options);
	
}

// This is the group browser
function OnClick6()
{
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("6");
	var szMachines;
//	selEl = event.srcElement;
	selEl = g_srcElement
	theArguments = new Array();
	theArguments[0] = document.form1.value_6.value;
//	szMachines = document.form1.value_6.value;
	retValue = ShowDialog("group_checkboxes", "<%=SC_CAPITAL_GROUPS%>", "<%=SC_SELECT_GROUPS_TO_FILTER_BY%>", theArguments, 355, 400);
	if (retValue) 
	{
// separate the values in the format of 1;name1,2;name2
//		szObjIDs = retValue.replace(/;[^,]*/g, "");
		szNames = retValue.replace(/[0-9]+;/g, "");
//		selEl.innerText = retValue;
		selEl.innerHTML = szNames; //selEl.innerText = szNames;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_6.value = retValue;
	}
}


function OnClick3()
{
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("3");
	var szMachines;
//	selEl = event.srcElement;
	selEl = g_srcElement;
	theArguments = new Array();
	theArguments[0] = document.form1.value_3.value;
//	alert(document.form1.value_3.value);
//	szMachines = document.form1.value_3.value;
	retValue = ShowDialog("machine_checkboxes", "<%=SC_COMPUTERS%>", "<%=SC_SELECT_COMPUTERS_TO_FILTER_BY%>", theArguments, 355, 400);
	if (retValue) 
	{
		selEl.innerHTML = retValue; //selEl.innerText = retValue;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_3.value = retValue;
	}
}

function OnClick4()
{
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("4");
//	selEl = event.srcElement;
	selEl = g_srcElement;
	theArguments = new Array();
	theArguments[0] = document.form1.value_4.value;
	retValue = ShowDialog("ks_checkboxes", "<%=SC_KNOWLEDGE_SCRIPTS%>", "<%=SC_SELECT_KNOWLEDGE_SCRIPTS_TO_FILTER_BY%>", theArguments, 400, 400);
	if (retValue) 
	{
		selEl.innerHTML = retValue; //selEl.innerText = retValue;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_4.value = retValue;
	}
}

function OnClick5()
{
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("5");
	OnClickDynTimeRange('<%=SC_DATE_AND_TIME_LOGGED%>', '<%=SC_SPECIFY_EVENTS_BASED_ON_DATE_AND_TIME%>:')
}

function Filter()
{
	document.form1.submitAction.value = "FilterChange";
	document.form1.submit();
}

function EnableAndDisableButtons()
{
    try
	{
		parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>";
		//parent.frame2.misc_button_span.style.display = "inline";
		parent.frame2.document.getElementById("misc_button_span").style.display = "inline";
		parent.frame2.document.form1.MiscButton.value = "<%=SC_ADD%>";
		//parent.frame2.misc2_button_span.style.display = "inline";
		parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
		parent.frame2.document.form1.Misc2Button.value = "<%=SC_DELETE%>";
		if (document.form1.FilterSelect.options.length <= 1) //always has 'Show All' option
			parent.frame2.document.form1.Misc2Button.disabled = true;
		else
			parent.frame2.document.form1.Misc2Button.disabled = false;
		
		//parent.frame2.misc3_button_span.style.display = "inline";
		parent.frame2.document.getElementById("misc3_button_span").style.display = "inline";
		parent.frame2.document.form1.Misc3Button.value = "<%=SC_SAVE%>";
	}
	catch (e)
	{
	}
	return true;
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function ShowAddFilterDialog()
{
	var szUrl;
    szUrl = 'wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_ADD_FILTER%>")+"&wizard_frame1=add_filter.asp";
    openPopupWindow(szUrl, 'popup2', 'scrollbars=yes, resizable=yes, width=300, height=170'); 
}

function ShowDeleteFilterDialog()
{
	var szUrl;
    szUrl = 'wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_DELETE_FILTER%>")+"&wizard_frame1=delete_filter.asp";
    openPopupWindow(szUrl, 'popup2', 'scrollbars=yes, resizable=yes, width=300, height=170'); 
}

function SaveFilterSettings()
{
	document.form1.submitAction.value = "Save";
	document.form1.submit();
}

function OnMisc()
{
	ShowAddFilterDialog();
}

function OnMisc2()
{
	ShowDeleteFilterDialog();
}

function OnMisc3()
{
	SaveFilterSettings()
}

var g_bInEventChange	 = false;

function OnComputersChange(oCheckbox)
{
	if (g_handlingEvent)
	{
		return false;
	}
	if (g_bInEventChange)
	{
		return false;
	}
	g_bInEventChange = true;
	//nn6 does not support srcElement
	//oCheckbox = event.srcElement;
	szValue = window.document.form1.value_3.value;
	if (oCheckbox.checked && szValue.length == 0)
	{
		oCheckbox.checked = false;
		oSpan = window.document.getElementById("3");
		oSpan.click();
	}
	g_bInEventChange = false;
}

function OnGroupsChange(oCheckbox)
{
	if (g_handlingEvent)
	{
		return false;
	}
	if (g_bInEventChange)
	{
		return false;
	}
	g_bInEventChange = true;
	//nn6 does not support srcElement
	//oCheckbox = event.srcElement;
	szValue = window.document.form1.value_6.value;
	if (oCheckbox.checked && szValue.length == 0)
	{
		oCheckbox.checked = false;
		oSpan = window.document.getElementById("6");
		oSpan.click();
	}
	g_bInEventChange = false;
}

function OnKSChange(oCheckbox)
{
	if (g_handlingEvent)
	{
		return false;
	}
	if (g_bInEventChange)
	{
		return false;
	}
	g_bInEventChange = true;
	//nn6 does not support srcElement
	//oCheckbox = event.srcElement;
	szValue = window.document.form1.value_4.value;
	if (oCheckbox.checked && szValue.length == 0)
	{
		oCheckbox.checked = false;

		oSpan = window.document.getElementById("4");
		oSpan.click();
	}
	g_bInEventChange = false;
}



</SCRIPT>
<body class="wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table class=heading border="0" width="100%" cellspacing="0">
      <tr>
        <td><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
<!--
       <TD class=heading width="540" align="center" ><%=szTitle%></td>
-->
	<td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>

      </tr>
<!--
      <TR>
      <TD class="subheading" colspan="2" bgcolor="<%=Session("headingBgColor")%>"> Select the
      filters to be applied </td>
      </TR>
-->
    </table>
<%
if Len(g_szMessage) > 0 Then
%>
<FONT size=-1 COLOR=#0000ff>&nbsp;
<%=g_szMessage%>
</FONT>
<BR>
<%
End if
%>

<BR>
&nbsp;&nbsp;<%=SC_FILTERS%>: 
<SELECT NAME="FilterSelect" ONCHANGE="Filter();">
<%=g_szSelectOptions%>
</SELECT>
<BR>
<%
szChecked = ""
szEventState = SC_SPECIFIED
if Session("eventlist_open") = false or Session("eventlist_acknowledged") = false or Session("eventlist_closed") = false Then
	szChecked = " CHECKED"
	szEventState = ""
	if Session("eventlist_open") Then
		szEventState = CreateCommaDelimitedString(szEventState, SC_OPEN)
	End if
	if Session("eventlist_acknowledged") Then
		szEventState = CreateCommaDelimitedString(szEventState, SC_ACKNOWLEDGED)
	End if
	if Session("eventlist_closed") Then
		szEventState = CreateCommaDelimitedString(szEventState, SC_CLOSED)
	End if
End if
%>
<BR>&nbsp;<input type="checkbox" name="C1" id="C1" <%=g_ckboxChange%>=OnPropertyChange(this) <%=szChecked%> <%=g_szDisabled%>><%=SC_OF%> <A <%if Len(g_szDisabled)=0 Then%> href="JavaScript:OnClick1()"<%end if%>><SPAN ID=1 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick1()"<%end if%>><%=szEventState%></SPAN></A> <%=SC_SMALL_STATUS%>
<%
stateArray = Array("eventlist_open", "eventlist_acknowledged", "eventlist_closed")
' maybe should replace this with:
' nah, the one below is wrong
' GenerateSelectedFields 1, stateArray, szEventState

GenerateSelectedFields 1, stateArray, szEventStateText
%>

<%
' if any of the severities are false, then make the checkbox checked
szChecked = ""
szEventSeverity = SC_SPECIFIED
if Session("eventlist_severity_severe") = false or Session("eventlist_severity_warning") = false or Session("eventlist_severity_informational") = false or Session("eventlist_severity_diagnostic") = false Then
	szChecked = " CHECKED"
	szEventSeverity = ""
	if Session("eventlist_severity_severe") Then
		szEventSeverity = CreateCommaDelimitedString(szEventSeverity, SC_SEVERE)
	End if
	if Session("eventlist_severity_warning") Then
		szEventSeverity = CreateCommaDelimitedString(szEventSeverity, SC_WARNING)
	End if
	if Session("eventlist_severity_informational") Then
		szEventSeverity = CreateCommaDelimitedString(szEventSeverity, SC_INFORMATIONAL)
	End if
	if Session("eventlist_severity_diagnostic") Then
		szEventSeverity = CreateCommaDelimitedString(szEventSeverity, SC_DIAGNOSTIC)
	End if
End if
%>
<br>&nbsp;<input type="checkbox" name="C2" id="C2" <%=g_ckboxChange%>=OnPropertyChange(this) <%=szChecked%> <%=g_szDisabled%>><%=SC_WITH%> <A <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick2()"<%end if%>><SPAN ID=2 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick2()"<%end if%>><%=szEventSeverity%></SPAN></A> <%=SC_SMALL_SEVERITY%>
<%
severityArray = Array("eventlist_severity_severe", "eventlist_severity_warning", "eventlist_severity_informational", "eventlist_severity_diagnostic")
GenerateSelectedFields 2, severityArray, szEventSeverityText
%>


<%
' Computer group stuff here
szSpan = SC_SPECIFIED
szChecked = ""
g_szGroups = Session("eventlist_groups")
if Len(g_szGroups) > 0 Then
	szChecked = " CHECKED"
' need to do something special here
	Set oRegExp = new RegExp
	oRegExp.pattern = "[0-9]+;"
	oRegExp.IgnoreCase = True
	oRegExp.Global = True
	szSpan = oRegExp.Replace(g_szGroups, "")
g_szGroups = Replace(g_szGroups, """", "\""")
szSpan = Replace(szSpan, """", "\""")

End if
%>
<br>&nbsp;<input type="checkbox" name="C6" id="C6" <%=g_ckboxChange%>="OnGroupsChange(this); " value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_FROM%> <A <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick6()"<%End if%>><SPAN ID=6 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick6()"<%End if%>>""</SPAN></A> <%=SC_GROUPS%>
<INPUT TYPE=HIDDEN NAME=value_6 ID=value_6 VALUE=""></INPUT>
<SCRIPT LANGUAGE="Javascript">
document.form1.value_6.value = "<%=g_szGroups%>";
document.getElementById("6").innerHTML = "<%=szSpan%>";
</SCRIPT>

<%
szSpan = SC_SPECIFIED
szChecked = ""
g_szComputers = Session("eventlist_computers")
if Len(g_szComputers) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_szComputers
End if
' value_3 is a comma delimited list of computer names
%>
<br>&nbsp;<input type="checkbox" name="C3" id="C3" <%=g_ckboxChange%>="OnComputersChange(this); " value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_FROM%> <A <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick3()"<%End if%>><SPAN ID=3 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick3()"<%End if%>><%=szSpan%></SPAN></A> <%=SC_SMALL_COMPUTERS%>
<INPUT TYPE=HIDDEN NAME=value_3 ID=value_3 VALUE="<%=g_szComputers%>"></INPUT>




<%
szSpan = SC_SPECIFIED
szChecked = ""
g_szKSs = Session("eventlist_KSs")
if Len(g_szKSs) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_szKSs
End if
%>
<br>&nbsp;<input type="checkbox" name="C4" id="C4" <%=g_ckboxChange%>="OnKSChange(this);" value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_FROM%> <A <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick4()"<%End if%>><SPAN ID=4 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick4()"<%End if%>><%=szSpan%></SPAN></A> <%=SC_KNOWLEDGE_SCRIPTS%>
<INPUT TYPE=HIDDEN NAME=value_4 ID=value_4 VALUE="<%=g_szKSs%>"></INPUT>


<%
szSpan = SC_SPECIFIED
szChecked = ""
g_nPeriodQuantity = Session("eventlist_period_quantity")
g_nPeriodUnit = Session("eventlist_period_unit")
if Len(g_nPeriodQuantity) > 0 and Len(g_nPeriodUnit) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_nPeriodQuantity & " "
	select case(g_nPeriodUnit)
		case 0
			szSpan = szSpan & SC_DAYS
		case 1
			szSpan = szSpan & SC_HOURS
		case 2
			szSpan = szSpan & SC_MINUTES
		case 3
			szSpan = szSpan & SC_SECONDS
	End select
End if
%>
<br>&nbsp;<input type="checkbox" name="C5" id="C5" value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_OCCURRING_WITHIN_THE_LAST%> <A <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick5()"<%End if%>><SPAN ID=5 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick5()"<%End if%>><%=szSpan%></SPAN></A> <%=SC_PERIOD%>

<INPUT TYPE=HIDDEN NAME=value_5 VALUE="<%=g_nPeriodQuantity%>"></INPUT>
<INPUT TYPE=HIDDEN NAME=value_5 VALUE="<%=g_nPeriodUnit%>"></INPUT>

<br>&nbsp;

<INPUT TYPE=HIDDEN NAME=vArgTitle VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArgLabel VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg3 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg4 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=returnValue VALUE=""></INPUT>
</form>
</body>
</html>



