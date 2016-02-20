<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%

Dim szCondition, objIDArray

CheckLoginStatusFromWizard()

objIDArray = Split(Session("SelectedSourceObjectIDs"), ",")
for i = LBound(objIDArray) to UBound(objIDArray)
	nObjID = objIDArray(i)
	szCondition = szCondition & " or o.ObjID = " & objIDArray(i)
Next


if (Request.Form("submitAction") = "done") Then

	szCondition = ""
	for i = LBound(objIDArray) to UBound(objIDArray)
		nObjID = objIDArray(i)
		DeleteObjectRecordset Session("currentViewID"), nObjID
	Next

%>
<SCRIPT LANGUAGE="javascript">
<!--
//parent.window.opener.document.form1.submit();
parent.window.opener.location = new String("/NETIQ/computerlist.asp");
parent.close();
//-->
</SCRIPT>
<%
	Response.End
End if

szTitle = Session("wizard_title")

szQuery = "select o.Name from Object o where 1=0 " & szCondition
Set recordset = GetRecordset(szQuery, "", TABID_NONE)
'Set recordset = GetDisconnectedRecordset(szQuery)
'CloseConnection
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
	//parent.frame2.previous_button_span.style.display = "inline";
	parent.frame2.document.getElementById("previous_button_span").style.display = "inline";
	parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>";
	parent.frame2.document.form1.DoneButton.disabled = false;
	parent.frame2.document.form1.PreviousButton.disabled = false;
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
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><%=szTitle%></td>
      </tr>
    </table>
        <CENTER>
    <table border="0" width = "95%">
    <TR>
    <TD>

<p><%=SC_APPMANAGER_WILL_DELETE%>&nbsp;
<%
while not recordset.EOF
	Response.write "<b>" & CheckLtGt(recordset("Name")) & "</b>"
	recordset.MoveNext
	if not recordset.EOF Then
		Response.write ", "
	End if
Wend
%>.
</td>
</tr>
</table>
</center>
</form>
</body>
</html>
