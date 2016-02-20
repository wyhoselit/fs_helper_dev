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

Const NUM_OPTIONS = 5

'Response.write Server.HTMLEncode(Session("XMLComputerFilterList"))

Session("Filter_Mode") = "Computer"

Dim g_szComputerList, g_szKSs, g_nPeriodQuantity, g_nPeriodUnit, g_szMessage

stateArray = Array(SC_OPEN, SC_ACKNOWLEDGED, SC_CLOSED)
severityArray = Array(SC_SEVERE, SC_WARNING, SC_INFORMATIONAL, SC_DIAGNOSTIC)
szTitle = SC_EDIT_COMPUTER_FILTERS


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
	Session("CurrentComputerFilter") = szSelectedFilter
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLComputerFilterList"))
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szSelectedFilter)
	RemoveChildrenNodes(oFilterNode)
' event severity
	if Len(Request("C2")) > 0 Then
		szValue2 = Request("value_2")
		severityArray = Split(szValue2)
		If UBound(severityArray) >= 0 Then
			Set oSeveritiesNode = GetSelectedNode(oFilterNode, "Severities")
		End if
		for i = LBound(severityArray) to UBound(severityArray)
			nSeverity = Trim(severityArray(i))
			Select Case nSeverity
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
	End if
	if Len(Request("C3")) > 0 Then
		szComputers = Request("value_3")
' szComputers is something like "nodoubt, q%%134,56" and contains both groups and computers
		szPercentArray = Split(szComputers, "%%")
		szComputers = szPercentArray(0)
		szObjIDs = szPercentArray(1)
		szComputerArray = Split(szComputers, ",")
		szObjIDArray = Split(szObjIDs, ",")
		if UBound(szComputerArray) >= 0 Then
			Set oComputersNode = GetSelectedNode(oFilterNode, "Computers")
		End if
		for i = LBound(szComputerArray) to UBound(szComputerArray)
			szComputer = Trim(szComputerArray(i))
			szObjID = Trim(szObjIDArray(i))
'			AppendNodeWithAttribute oComputersNode, "Computer", "Name", szComputer
			AppendNodeWithTwoAttributes oComputersNode, "Computer", "Name", szComputer, "ObjID", szObjID
		Next
	End if
	Session("XMLComputerFilterList") = oXMLDOMDocument.xml
	SaveXMLComputerSettings
'Response.write Server.HTMLEncode(Session("XMLComputerFilterList"))
	if g_szSubmitAction = "done" Then
		LoadXMLComputerSettings
		CloseWizardWindow()
		Response.end
	End if
End if

if g_szSubmitAction = "Save" Then
	g_szMessage = SC_YOUR_FILTER_SETTINGS_FOR & " <B>" & Session("CurrentComputerFilter") & "</B> " & SC_HAVE_BEEN_SAVED & "."
End if

if g_szSubmitAction = "FilterChange" Then
	szSelectedFilter = Request("FilterSelect")
	Session("CurrentComputerFilter") = szSelectedFilter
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
'Response.write "ick"
%>
<SPAN ID=selected_<%=id%>>
<%
	for i = LBound(vArray) to UBound(vArray)
		If Session(vArray(i)) Then
'Response.write vArray(i)
%>	<INPUT TYPE=HIDDEN NAME=value_<%=id%> VALUE='<%=i+1%>'></INPUT>
<%
		End if
	Next
%></SPAN>
<%
'Response.write "blah"
%>
<INPUT TYPE=HIDDEN NAME=value_<%=id%>_text ID=value_<%=id%>_text VALUE='<%=selectedText%>'></INPUT>
<%
End Function

LoadXMLComputerSettings

Dim g_szDisabled

if Session("CurrentComputerFilter") = SC_SHOW_ALL Then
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
	document.form1.vArgTitle.value = dlgTitle;
	document.form1.vArgLabel.value = dlgLabel;
//CURRENTLY ASSUME vValues HAS A MAX SIZE OF 2
	if(vValues.length > 0)
	{
		document.form1.vArg3.value = vValues[0].toString();
//alert("vValues[0]=" + vValues[0]);		
	}
	if(vValues.length > 1)		
	{
		document.form1.vArg4.value = vValues[1].toString();
///alert("vValues[1]=" +vValues[1]);
	}
   var vArg = vArgs;
   
   szUrl = 'wizard_frame.asp';
   szUrl += "?wizard_title="+escape(dlgTitle)+"&wizard_frame1="+dlgBox+".asp";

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
//alert("retVal="+retVal);		
	}
	CheckDialogReturnValue(retVal);
   return retVal;
   //   return window.showModalDialog(dlgBox + ".asp?title=" + escape(dlgTitle), vArg, "dialogWidth:" + dlgWidth +"px;dialogHeight:" + dlgHeight + "px;center:yes;border:thin;scroll:no;toolbar=no;location=no;directories=no;resize=yes;status=no");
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

function OnPropertyChange(oCheckbox)
//joe: this method looks obsolete
{
	//alert("OnPropertyChange");
	if (g_handlingEvent) 
	{
		return;
	}	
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
   selEl = event.srcElement; //this will not work in netscape, should use 'this'
//   alert(selEl.id);
   if (selEl)
   {
      var vValueEls = document.getElementsByName("value_" + selEl.id);
//alert(vValueEls);
      
      retValue = ShowDynTimeRangeDlg(dlgTitle, dlgLabel, vValueEls[0].value, vValueEls[1].value);
      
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
//alert("OnClick2");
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

function OnClick3()
{
//alert("OnClick3");
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("3");
	var szMachines;
//	selEl = event.srcElement;1
	selEl = g_srcElement;
	theArguments = new Array();
	theArguments[0] = document.form1.value_3.value;
//alert(document.form1.value_3.value);
//	szMachines = document.form1.value_3.value;
	retValue = ShowDialog("machine_group_checkboxes", "<%=SC_COMPUTERS%>", "<%=SC_SELECT_COMPUTERS_AND_GROUPS_TO_FILTER_BY%>", theArguments, 355, 400);
	
// retValue is an array.  The 1st element is a list of comma delimited computer names.
// the 2nd value is an comma delimitted list of objids
	if (retValue) 
	{
		theArray = retValue.split("%%");
		szMachines = theArray[0];
//alert(szMachines);		
		selEl.innerHTML = szMachines; //selEl.innerText = szMachines;
//		selEl.innerText = retValue;
		vCheckbox = document.getElementById("C" + selEl.id);
		g_handlingEvent = true;
		vCheckbox.checked = true;
		g_handlingEvent = false;
		document.form1.value_3.value = retValue;
	}
}

function OnClick4(selEl)
{
	//selEl = event.srcElement; //this will not work in netscape, should use 'this'
	theArguments = new Array();
	theArguments[0] = document.form1.value_4.value;
//	alert(theArguments[0]);
	retValue = ShowDialog("ks_checkboxes", "<%=SC_KNOWLEDGE_SCRIPTS%>", "<%=SC_SELECT_KNOWLEDGE_SCRIPTS_TO_FILTER_BY%>", theArguments, 400, 400);
//	alert(retValue);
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

function OnSeverityChange(oCheckbox)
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
	szValue = "";
	nLength = 0;
	try
	{
		szValue = window.document.form1.value_2.value;
		nLength = szValue.length
	}
	catch (e)
	{
	}
	if (oCheckbox.checked && nLength == 0)
	{
		oCheckbox.checked = false;
		oSpan = window.document.getElementById("2");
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
	<td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="4"><B><%=szTitle%></td>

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
<%=GenerateComputerFilterSelectOptions()%>
</SELECT>
<BR>
<%
' if any of the severities are false, then make the checkbox checked
szChecked = ""
szSeverity = SC_SPECIFIED
szSeverityText = ""
if Session("computerlist_severity_severe") Then
	szSeverityText = CreateCommaDelimitedString(szSeverityText, SC_SEVERE)
End if
if Session("computerlist_severity_warning") Then
	szSeverityText = CreateCommaDelimitedString(szSeverityText, SC_WARNING)
End if
if Session("computerlist_severity_informational") Then
	szSeverityText = CreateCommaDelimitedString(szSeverityText, SC_INFORMATIONAL)
End if
if Session("computerlist_severity_diagnostic") Then
	szSeverityText = CreateCommaDelimitedString(szSeverityText, SC_DIAGNOSTIC)
End if
if Session("computerlist_severity_severe") = false and Session("computerlist_severity_warning") = false and Session("computerlist_severity_informational") = false and Session("computerlist_severity_diagnostic") = false Then
	szSeverityText = SC_SEVERE & ", " & SC_WARNING & ", " & SC_INFORMATIONAL & ", " & SC_DIAGNOSTIC
End if

if Session("computerlist_severity_severe") = true or Session("computerlist_severity_warning") = true or Session("computerlist_severity_informational") = true or Session("computerlist_severity_diagnostic") = true Then
	szChecked = " CHECKED"
	szSeverity = szSeverityText
End if
%>
<br>&nbsp;<input type="checkbox" name="C2" id="C2" <%=g_ckboxChange%>="OnSeverityChange(this);" <%=szChecked%> <%=g_szDisabled%>><%=SC_WITH%> <A <%if Len(g_szDisabled) = 0 Then%> HREF="JavaScript:OnClick2()"<%End if%>><SPAN ID=2 <%if Len(g_szDisabled) = 0 Then%> class=hotlink onresize="OnClick2()" <%End if%>><%=szSeverity%></SPAN></A> <%=SC_SMALL_OPEN_EVENTS%>
<%
severityArray = Array("computerlist_severity_severe", "computerlist_severity_warning", "computerlist_severity_informational", "computerlist_severity_diagnostic")
GenerateSelectedFields 2, severityArray, SC_SPECIFIED
%>

<%
szSpan = SC_SPECIFIED
szChecked = ""
g_szComputers = Session("computerlist_computers")
g_szObjIDs = Session("computerlist_objids")

g_szComputers = Replace(g_szComputers, """", "\""")
g_szValue3 = g_szComputers & "%%" & g_szObjIDs
if Len(g_szComputers) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_szComputers
'Response.Write szSpan
End if
' value_3 is a comma delimited list of computer names
%>
<br>&nbsp;<input type="checkbox" name="C3" id="C3" <%=g_ckboxChange%>="OnComputersChange(this);" value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_FROM%> <A <%if Len(g_szDisabled) = 0 Then%> HREF="JavaScript:OnClick3()"<%End if%>><SPAN ID=3 <%if Len(g_szDisabled) = 0 Then%> class=hotlink onresize=OnClick3()<%End if%>>""</SPAN></A> <%=SC_COMPUTERS_AND_GROUPS%>
<INPUT TYPE=HIDDEN NAME=value_3 VALUE=""></INPUT>
<script language="JavaScript">
document.form1.value_3.value = "<%=g_szValue3%>";
document.getElementById("3").innerHTML = "<%=szSpan%>";
</script>

<INPUT TYPE=HIDDEN NAME=vArgTitle VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArgLabel VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg3 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg4 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=returnValue VALUE=""></INPUT>
</form>
</body>
</html>















