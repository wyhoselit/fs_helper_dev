<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "previous") Then
	Response.redirect("move_machine_and_group2.asp?persist=1")
End if

if (Request.Form("submitAction") = "done") Then
' determine the objid of the parent
	nDestinationObjID = Session("selectedDestinationObjID")
	nParentObjID = nDestinationObjID
	objectArray = Split(Session("SelectedSourceObjectIDs"), ",")
	for i = LBound(objectArray) to UBound(objectArray)
		ObjID = objectArray(i)
		UpdateViewHierarchyRecordset Session("currentViewID"), ObjID, nParentObjID
	Next
	CloseConnection()
' close the window and update the browser
%>
<SCRIPT LANGUAGE="javascript">
<!--
parent.window.opener.location = new String("/NETIQ/computerlist.asp");
parent.close();
//-->
</SCRIPT>
<%
	Response.end
End if

szTitle = Session("wizard_title")

' Determine the name of the object to which we are moving
'Response.Write Session("selectedDestinationObjID")
	Set recordset = ObjectNameRecordset(Session("selectedDestinationObjID"))
	szDestinationObjectName = recordset("Name")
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
	document.form1.submit();
	parent.frame2.document.form1.DoneButton.disabled = true;
	return true;
}

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}

function EnableAndDisableButtons()
{
	parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
	parent.frame2.document.form1.Misc2Button.value = "<%=SC_PREVIOUS%>";
	parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>"
	parent.frame2.document.form1.DoneButton.disabled = false;
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function OnMisc2() //previous button
{
   try {
//dont worry about current selection		
		document.form1.submitAction.value = "previous";
		document.form1.submit();
		return true;
   }
   catch (e)
   {
		return false;
   }
}

</SCRIPT>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
 
    </table>
    <CENTER>
    <table border="0" width = "95%">
    <TR>
    <TD>
<p><%=SC_APPMANAGER_WILL_MOVE%>&nbsp<b><%=CheckLtGt(Session("selectedSourceObjectNames"))%></b>&nbsp;<%=SC_TO%>&nbsp;<b><%=CheckLtGt(szDestinationObjectName) %></b>.
	</TD>
	</TR>
</table>
</CENTER>
</form>
</body>
</html>


