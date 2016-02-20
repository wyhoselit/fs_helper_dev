<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../windowfunctions.inc" -->
<!-- #include File="../xml.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->

<html>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<%
Const NUM_OPTIONS = 5
'Response.write Server.HTMLEncode(Session("XMLJobFilterList"))

Dim g_szComputerList, g_szKSs, g_nPeriodQuantity, g_nPeriodUnit, g_szMessage

szTitle = SC_EDIT_JOB_FILTERS

Session("Filter_Mode") = "Job"

g_szSubmitAction = Request.Form("submitAction")

' Detect browser info
g_IEBrowser = IsIEBrowser()
If g_IEBrowser Then  'its a Microsoft Browser
	g_ckboxChange = "onpropertychange"
Else 'assume Netscape
	g_ckboxChange = "onchange"
End if

if (g_szSubmitAction = "done" or g_szSubmitAction = "Save") Then
' Load the xml document
	szSelectedFilter = Request("FilterSelect")
	Session("CurrentJobFilter") = szSelectedFilter
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLJobFilterList"))
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	Set oFilterNode = GetSelectedNodeAttribute(oFiltersNode, "Filter", "Name", szSelectedFilter)
	RemoveChildrenNodes(oFilterNode)

	if Len(Request("C1")) > 0 Then
		szValue1 = Request("value_1")
		stateArray = Split(szValue1)
		If UBound(stateArray) >= 0 Then
			Set oStatesNode = GetSelectedNode(oFilterNode, "States")
		End if
		for i = LBound(stateArray) to UBound(stateArray)
			nState = Trim(stateArray(i))
			Select Case nState
				Case 1
					AppendTag oStatesNode, "Running"
				Case 2
					AppendTag oStatesNode, "Pending"
				Case 3
					AppendTag oStatesNode, "Stopped"
				Case 4
					AppendTag oStatesNode, "Closed"
				Case 5
					AppendTag oStatesNode, "Error"
				Case Else
			End Select
		next
	End if
	if Len(Request("C3")) > 0 Then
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
	if Len(Request("C4")) Then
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
	Session("XMLJobFilterList") = oXMLDOMDocument.xml
'Response.write Server.HTMLEncode(Session("XMLJobFilterList"))
	SaveXMLJobSettings

	if g_szSubmitAction = "done" Then
		LoadXMLJobSettings
		CloseWizardWindow()
		Response.end
	End if
End if

if g_szSubmitAction = "Save" Then
	g_szMessage = SC_YOUR_FILTER_SETTINGS_FOR & " <B>" & Session("CurrentJobFilter") & "</B> " & SC_HAVE_BEEN_SAVED & "."
End if

if g_szSubmitAction = "FilterChange" Then
	szSelectedFilter = Request("FilterSelect")
	Session("CurrentJobFilter") = szSelectedFilter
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

LoadXMLJobSettings
g_szSelectOptions = GenerateJobFilterSelectOptions()

Dim g_szDisabled

if Session("CurrentJobFilter") = SC_SHOW_ALL Then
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
//CURRENTLY ASSUME vValues are arrays
	if(vValues.length > 0)
	{
		document.form1.vArg3.value = vValues[0].toString();
//alert("vValues[0]=" + vValues[0]);		
	}
	if(vValues.length > 1)		
	{
		document.form1.vArg4.value = vValues[1].toString();
//alert("vValues[1]=" +vValues[1]);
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
	vArg = new Array(opts.length / 2);
			
	for (i=0;i<vArg.length;i++)
	{
		vArg[i] = new Array(2);
		vArg[i][0] = opts[2*i];
		vArg[i][1] = opts[2*i+1];
	}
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
//alert(retValue);		
		// code fork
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

function OnPropertyChange(oCheckbox)
{
//	alert("OnPropertyChange");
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
//joe: this looks obsolete
{
   selEl = event.srcElement;
//   alert(selEl.id);
   if (selEl)
   {
      var vValueEls = document.getElementByName("value_" + selEl.id);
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
//	if (event == null)
//	{
//		oSpan.fireEvent("onresize");
//		return;
//	}
	g_srcElement = document.getElementById("1");
	var Options = new Array(5);
	Options[0] = new Array(2);
	Options[0][0] = 1;
	Options[0][1] = '<%=SC_RUNNING%>';
	Options[1] = new Array(2);
	Options[1][0] = 2;
	Options[1][1] = '<%=SC_PENDING%>';
	Options[2] = new Array(2);
	Options[2][0] = 3;
	Options[2][1] = '<%=SC_STOPPED%>';
	Options[3] = new Array(2);
	Options[3][0] = 4;
	Options[3][1] = '<%=SC_CLOSED%>';
	Options[4] = new Array(2);
	Options[4][0] = 5;
	Options[4][1] = '<%=SC_ERROR%>';
	OnClickN('<%=SC_JOB_STATUS%>', '<%=SC_SPECIFY_STATUS_TO_FILTER_BY%>', Options);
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
//	alert(theArguments[0]);
	retValue = ShowDialog("ks_checkboxes", "<%=SC_KNOWLEDGE_SCRIPTS%>", "<%=SC_SELECT_KNOWLEDGE_SCRIPTS_TO_FILTER_BY%>", theArguments, 400, 400);
//	alert(retValue);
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

function OnClick5()
{
	if (event == null)
	{
		oSpan = document.getElementById("5");
		oSpan.fireEvent("onresize");
		return;
	}
	OnClickDynTimeRange('<%=SC_DATE_AND_TIME_LOGGED%>', '<%=SC_SPECIFY_EVENTS_BASED_ON_DATE_AND_TIME%>:')
}

function Filter()
{
	document.form1.submitAction.value = "FilterChange";
	document.form1.submit();
}

function EnableAndDisableButtons()
{
//alert("EnableAndDisableButtons");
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
//	oCheckbox = event.srcElement;
	szValue = window.document.form1.value_3.value;
	if (oCheckbox.checked && szValue.length == 0)
	{
		oCheckbox.checked = false;
		oSpan = window.document.getElementById("3");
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
	<td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>

      </tr>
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
szState = SC_SPECIFIED
szStateText = ""

if Session("joblist_running") Then
	szStateText = CreateCommaDelimitedString(szStateText, SC_RUNNING)
End if
if Session("joblist_pending") Then
	szStateText = CreateCommaDelimitedString(szStateText, SC_PENDING)
End if
if Session("joblist_stopped") Then
	szStateText = CreateCommaDelimitedString(szStateText, SC_STOPPED)
End if
if Session("joblist_closed") Then
	szStateText = CreateCommaDelimitedString(szStateText, SC_CLOSED)
End if
if Session("joblist_error") Then
	szStateText = CreateCommaDelimitedString(szStateText, SC_ERROR)
End if

if Session("joblist_running") = false or Session("joblist_pending") = false or Session("joblist_stopped") = false or Session("joblist_closed") = false or Session("joblist_error") = false Then
	szChecked = " CHECKED"
	szState = szStateText
End if

'Response.write "szStateText: "&szStateText

%>
<BR>&nbsp;<input type="checkbox" name="C1" id="C1" <%=g_ckboxChange%>=OnPropertyChange(this) <%=szChecked%> <%=g_szDisabled%>><%=SC_OF%> <a <%if Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick1()"<%End if%>><SPAN ID=1 <%if Len(g_szDisabled)=0 Then%>class=hotlink onresize="OnClick1()"<%End if%>><%=szState%></SPAN></A> <%=SC_STATE%>
<%
stateArray = Array("joblist_running", "joblist_pending", "joblist_stopped", "joblist_closed", "joblist_error")
GenerateSelectedFields 1, stateArray, szStateText
%>

<%
szSpan = SC_SPECIFIED
szChecked = ""
g_szComputers = Session("joblist_computers")
if Len(g_szComputers) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_szComputers
End if
' value_3 is a comma delimited list of computer names
%>
<br>&nbsp;<input type="checkbox" name="C3" id="C3" <%=g_ckboxChange%>="OnComputersChange(this); " value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_RUNNING_ON%> <A <%If Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick3()"<%End if%>><SPAN ID=3 <%If Len(g_szDisabled)=0 Then%>class=hotlink onresize=OnClick3()<%End if%>><%=szSpan%></SPAN></A> <%=SC_SMALL_COMPUTERS%>
<INPUT TYPE=HIDDEN NAME=value_3 ID=value_3 VALUE="<%=g_szComputers%>"></INPUT>

<%
szSpan = SC_SPECIFIED
szChecked = ""
g_szKSs = Session("joblist_KSs")
if Len(g_szKSs) > 0 Then
	szChecked = " CHECKED"
	szSpan = g_szKSs
End if
%>
<br>&nbsp;<input type="checkbox" name="C4" id="C4" <%=g_ckboxChange%>="OnKSChange(this);" value="ON" <%=szChecked%> <%=g_szDisabled%>><%=SC_SMALL_RUNNING%> <A <%If Len(g_szDisabled)=0 Then%> HREF="JavaScript:OnClick4()"<%End if%>><SPAN ID=4 <%If Len(g_szDisabled)=0 Then%>class=hotlink onresize=OnClick4()<%End if%>><%=szSpan%></SPAN></A> <%=SC_KNOWLEDGE_SCRIPTS%>
<INPUT TYPE=HIDDEN NAME=value_4 ID=value_4 VALUE="<%=g_szKSs%>"></INPUT>
<br>&nbsp;
<INPUT TYPE=HIDDEN NAME=vArgTitle VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArgLabel VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg3 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=vArg4 VALUE=""></INPUT>
<INPUT TYPE=HIDDEN NAME=returnValue VALUE=""></INPUT>
</form>
</body>
</html>





