<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../cachedrecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%
if (Request.Form("submitAction") = "done") Then
	Session("SelectedSourceObjectIDs") = Request.Form("selectedObjects")
	Response.redirect("delete_machine_and_group2.asp")
End if

CheckLoginStatusFromWizard()

szTitle = Session("wizard_title")

Dim recordset, g_szDisabledIDs
g_szDisabledIDs = "1"

if Session("SECRIGHT_TREEVIEW_DELETEMACHINEGROUP") = 0 Then
	Set recordset = GroupIDsInViewRecordset(Session("currentViewID"))
	while not recordset.EOF
		nObjID = recordset("ObjID")
		if Len(g_szDisabledIDs) > 0 Then
			g_szDisabledIDs = g_szDisabledIDs & ","
		End if
		g_szDisabledIDs = g_szDisabledIDs & nObjID
		recordset.MoveNext
	Wend
	recordset.Close
End if

if Session("SECRIGHT_TREEVIEW_DELETEMACHINE") = 0 Then
	Set recordset = ComputerIDsInViewRecordset(Session("currentViewID"))
	while not recordset.EOF
		nObjID = recordset("ObjID")
		if Len(g_szDisabledIDs) > 0 Then
			g_szDisabledIDs = g_szDisabledIDs & ","
		End if
		g_szDisabledIDs = g_szDisabledIDs & nObjID
		recordset.MoveNext
	Wend
	recordset.Close
' this returns all the groups that have machines, which also should be disabled
	Set recordset = FetchDescendantMachGrpRecordset(Session("currentViewID"))
	while not recordset.EOF
		nObjID = recordset("ObjID")
		if Len(g_szDisabledIDs) > 0 Then
			g_szDisabledIDs = g_szDisabledIDs & ","
		End if
		g_szDisabledIDs = g_szDisabledIDs & nObjID
		recordset.MoveNext
	Wend
End if

' disable any groups that have monitoring policies
Set recordset = GroupsWithMonitorPolicyRecordset(Session("currentViewID"))
while not recordset.EOF
	nObjID = recordset("ObjID")
	g_szDisabledIDs = CreateCommaDelimitedString(g_szDisabledIDs, nObjID)
	recordset.MoveNext
Wend
recordset.Close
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
	try
	{
		oDocument = window.frames[0].document;
		window.frames[0].UpdateForm();		
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
	}
	catch (e)
	{
		return false;
	}
	if (document.form1.selectedObjects.value.length == 0) 
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_SERVER_OR_GROUP_TO_DELETE%>")
		return;
	}
	parent.frame2.document.form1.DoneButton.disabled = true;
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
		//parent.frame2.previous_button_span.style.display = "none";
		parent.frame2.document.getElementById("previous_button_span").style.display = "none";
		parent.frame2.document.form1.DoneButton.value = "<%=SC_NEXT%>";
	}
	catch (e)
	{
	}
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
<p>&nbsp;&nbsp;<%=SC_SELECT_GROUPS_AND_SERVERS_TO_BE_DELETED%>:
<br>&nbsp;
<CENTER>
<%
Session("tree_szDisabledID") = g_szDisabledIDs
%>
<IFRAME src="../tree.asp?mode=checkbox&Propagate=1&DontPropagateUp=1" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
</IFRAME>
</CENTER>
<!--
<BR>
  <div align="left">

    <table border="0" width="100%" height="20" cellspacing="0" cellpadding="3" bgcolor="#66FF33">
      <tr>

        <td width="100%" height="20" align="right">
        
<table width=100%>
<TR>
<TD align=right width=100% colspan="2">
 &nbsp; <input type="button" value="Cancel" name="CancelButton" onclick="Javascript:OnCancel();">&nbsp; 
 <input type="button" value="Done" name="DoneButton" onclick="Javascript:document.form1.submitAction.value='done';OnSubmit();">
</TD>
</TR>
</table>
 </td>
      </tr>
    </table>
  </div>
-->
</form>
</body>
</html>
