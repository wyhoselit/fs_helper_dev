<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!-- #include File="../xml.inc" -->

<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "done") Then
	szSelectedObjects = Request.Form("selectedObjects")
	szSelectedObjectArray = Split(szSelectedObjects, ",")
	' todo: probably good to filter out unused QDB's if we have time
	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))
	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
'	Set oNodeList = oServersNode.childNodes
'	For i = 0 to oNodeList.length - 1
'		Set oServerNode = oNodeList.nextNode
'		if NodeExists(oServerNode, "Hidden") Then
'			Set oHidden = GetSelectedNode(oServerNode, "Hidden")
'			oServerNode.removeChild(oHidden)
'		End if
'		if NodeExists(oServerNode, "Views") Then
'			Set oViewsNode = GetSelectedNode(oServerNode, "Views")
'			RemoveChildrenNodes oViewsNode
'		End if
'	Next
	RemoveChildrenNodes(oServersNode)
	szDelimiter1 = "_server_repository_separater_"
	szDelimiter2 = "_repository_view_separater_"
	for i = LBound(szSelectedObjectArray) to UBound(szSelectedObjectArray)
		szSelectedObject = szSelectedObjectArray(i)
		szServerArray = Split(szSelectedObject, szDelimiter1)
		szServer = szServerArray(0)
		szServer = Replace(szServer, "_server_separater_", "\")
		szSelectedObject = szServerArray(1)
		szRepositoryArray = Split(szSelectedObject, szDelimiter2)
		szRepository = szRepositoryArray(0)
		if UBound(szRepositoryArray) = 0 Then
			szView = ""
		else
			szView = szRepositoryArray(1)
		End if
'		Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", szServer, "Repository", szRepository)
		Set oServerNode = GetSelectedNode2Attributes(oServersNode, "Server", "Name", UCase(szServer), "Repository", UCase(szRepository))
		if Len(szView) = 0 Then
			GetSelectedNode oServerNode, "Hidden"
		else
			Set oViewsNode = GetSelectedNode(oServerNode, "Views")
			GetSelectedNodeAttribute oViewsNode, "View", "Name", szView
		End if
	Next
	Session("XMLPortalFilterList") = oXMLDOMDocument.xml
	SaveXMLPortalSettings
	CloseWizardWindow()
	Response.end
End if

Function GetUncheckedViews()
	Dim oXMLDOMDocument, oServersNode, oNodeList, oServerNode, oViewsNodeList
	Dim szUncheckedViews, szUnchecked, szServer, szRepository, szView, i, j
	szUncheckedViews = ""
' quoc_server_repository_separater_QDB
' quoc_server_repository_separater_QDB_repository_view_separater_NT

	szDelimiter1 = "_server_repository_separater_"
	szDelimiter2 = "_repository_view_separater_"

	Set oXMLDOMDocument = GetXMLDOMDocument(Session("XMLPortalFilterList"))
	Set oServersNode = GetSelectedNode(oXMLDOMDocument, "Servers")
	Set oNodeList = oServersNode.ChildNodes
	For i = 0 to oNodeList.length - 1
		Set oServerNode = oNodeList.nextNode
		szServer = GetNodeAttributeValue(oServerNode, "Name")
		szRepository = GetNodeAttributeValue(oServerNode, "Repository")
		if NodeExists(oServerNode, "Hidden") Then
			szUnchecked = szServer & szDelimiter1 & szRepository
			szUncheckedViews = CreateCommaDelimitedString (szUncheckedViews, szUnchecked)
		End if
		if NodeExists(oServerNode, "Views") Then
			Set oViewsNode = GetSelectedNode(oServerNode, "Views")
			Set oViewsNodeList = oViewsNode.childNodes
			for j = 0 to oViewsNodeList.length - 1
				Set oViewNode = oViewsNodeList.nextNode
				szView = GetNodeAttributeValue(oViewNode, "Name")
				szUnchecked = szServer & szDelimiter1 & szRepository & szDelimiter2 & szView
				szUncheckedViews = CreateCommaDelimitedString (szUncheckedViews, szUnchecked)
			Next
		End if
	Next
'	Response.write szUncheckedViews
	GetUncheckedViews = szUncheckedViews
End Function

'GetUncheckedViews

Session("tree_unchecked") = GetUncheckedViews()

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
	var oDocument;
	try
	{
		//oDocument = document.frames.item(0).document;
		oDocument = window.frames[0].document;
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
//alert(document.form1.selectedObjects.value);		
	}
	catch (e)
	{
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
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
 
    </table>
<BR>
&nbsp;&nbsp;&nbsp;&nbsp;<%=SC_SELECT_VIEWS_TO_BE_DISPLAYED_IN_PORTAL_PAGE%>
<BR>
<BR>
<CENTER>
<IFRAME src="../tree.asp?mode=portal&Propagate=1&DontPropagateUp=1" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
</IFRAME>
</CENTER>
</form>
</body>
</html>


