<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../xml.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "done") Then
' close the window and update the browser
	szSelected = Request("FilterSelect")
	select case Session("Filter_Mode")
		case "Event"
			szXMLFilterListName = "XMLEventFilterList"
			if szSelected = Session("CurrentEventFilter") Then
				Session("CurrentEventFilter") = ""
			End if
		case "Job"
			szXMLFilterListName = "XMLJobFilterList"
			if szSelected = Session("CurrentJobFilter") Then
				Session("CurrentJobFilter") = ""
			End if
		case "Computer"
			szXMLFilterListName = "XMLComputerFilterList"
			if szSelected = Session("CurrentComputerFilter") Then
				Session("CurrentComputerFilter") = ""
			End if
	End Select
	Set oXMLDOMDocument = GetXMLDOMDocument(Session(szXMLFilterListName))
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	RemoveNodeAttribute oFiltersNode, "Filter", "Name", szSelected
	Session(szXMLFilterListName) = oXMLDOMDocument.xml
	select case Session("Filter_Mode")
		case "Event"
			SaveXMLEventSettings()
		case "Job"
			SaveXMLJobSettings()
		case "Computer"
			SaveXMLComputerSettings()
	End Select
	CloseWizardWindow
	Response.end
End if

szTitle = Session("wizard_title")
Dim g_szSelectOptions

Select case Session("Filter_Mode")
	case "Event"
		g_szSelectOptions = GenerateEventFilterSelectOptionsWithoutShowAll()
	case "Job"
		g_szSelectOptions = GenerateJobFilterSelectOptionsWithoutShowAll()
	case "Computer"
		g_szSelectOptions = GenerateComputerFilterSelectOptionsWithoutShowAll()
End Select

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


function OnSubmit()
{
	var nSelectedIndex;
	nSelectedIndex = window.document.form1.FilterSelect.selectedIndex;
	if (nSelectedIndex < 0)
	{
		alert("<%=SC_THERE_ARE_NO_FILTERS_TO_DELETE%>");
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

function EnableAndDisableButtons()
{
	try
	{
		parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>"
	}
	catch (e)
	{
	}
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}

</SCRIPT>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="NetIQ"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
 
    </table>
    <CENTER>
    <table border="0" width = "95%">
    <TR>
    <TD>
<p>
<%=SC_SELECT_FILTER_TO_DELETE%>.
<br><BR>
	</TD>
	</TR>
	<TR>
	<TD>
<LABEL FOR="FilterSelect"><%=SC_FILTERS%>:</LABEL> 
<SELECT ID="FilterSelect" NAME="FilterSelect">
<%=g_szSelectOptions%>
</SELECT>
</table>
</CENTER>
</form>
</body>
</html>


