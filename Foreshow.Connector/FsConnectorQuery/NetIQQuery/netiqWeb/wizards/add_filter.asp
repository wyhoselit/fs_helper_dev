<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!-- #include File="../xml.inc" -->

<%
Dim szFilterAlreadyExists

CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "done") Then
' close the window and update the browser
	Dim szXMLFilterList, szCurrentFilter, szFilterListName
	szFilterName = Request("FilterNameText")
	select case Session("Filter_Mode")
		case "Event"
			szXMLFilterListName = "XMLEventFilterList"
			szCurrentFilter = "CurrentEventFilter"
		case "Job"
			szXMLFilterListName = "XMLJobFilterList"
			szCurrentFilter = "CurrentJobFilter"
		case "Computer"
			szXMLFilterListName = "XMLComputerFilterList"
			szCurrentFilter = "CurrentComputerFilter"
	End Select
	szXMLFilterList = Session(szXMLFilterListName)
	Set oXMLDOMDocument = GetXMLDOMDocument(szXMLFilterList)
	Set oFiltersNode = GetSelectedNode(oXMLDOMDocument, "Filters")
	If NodeAttributeExists(oFiltersNode, "Filter", "Name", szFilterName) Then
		szFilterAlreadyExists = szFilterName
	Else
		Set oFilterNode = AppendTag(oFiltersNode, "Filter")
		AppendAttribute oFilterNode, "Name", szFilterName
		Session(szXMLFilterListName) = oXMLDOMDocument.xml
		Session(szCurrentFilter) = szFilterName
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
End if

szTitle = Session("wizard_title")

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
	var szFilterName
	szFilterName = document.form1.FilterNameText.value;
	szFilterName = szFilterName.replace(/^\s+/,"")
	szFilterName = szFilterName.replace(/\s+$/,"")
	if (szFilterName.length == 0)
	{
		alert("<%=SC_PLEASE_ENTER_A_FILTER_NAME%>");
		return -1;
	}
// xml can't handle multiple consecutive spaces well, so make sure
// the filter name contains no consecutive spaces
	if (szFilterName.match(/\s\s/) != null)
	{
		alert("<%=SC_FILTER_NAMES_CANNOT_CONTAIN_CONSECUTIVE_SPACES%>");
		return -1;
	}
	document.form1.FilterNameText.value = szFilterName;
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
<p>
    <CENTER>
    <table border="0" width = "95%">
<%
if Len(szFilterAlreadyExists) > 0 Then
%>
	<TR>
	<TD>
	<FONT COLOR=#ff0000>
	<%=szFilterAlreadyExists%>&nbsp;<%=SC_FILTER_ALREADY_EXISTS%>
	</FONT>
	</TD>
	</TR>
<%
End if
%>
    <TR>
    <TD>
<LABEL FOR="FilterNameText"><%=SC_FILTER_NAME%>:</LABEL>&nbsp
<INPUT ID="FilterNameText" TYPE="text" size="25" NAME="FilterNameText"></INPUT>
	</TD>
	</TR>
</table>
</CENTER>
</form>
</body>
</html>


