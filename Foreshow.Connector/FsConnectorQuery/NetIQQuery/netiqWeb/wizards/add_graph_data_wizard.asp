<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->

<%
if (Request.Form("submitAction") = "done") Then
End if

'szTitle = Session("wizard_title")
szTitle = "Add Graph Data Wizard"
%>

<html>
<head>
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
	return true;
}

function EnableAndDisableButtons()
{
        try
	{
		//parent.frame2.previous_button_span.style.display = "none";
		parent.frame2.document.getElementById("previous_button_span").style.display = "none";
		parent.frame2.document.form1.DoneButton.value = "Next";
	}
	catch (e)
	{
	}
	return true;
}

function OnCancel()
{
	self.close();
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
<body bgcolor="<%=Session("tableBgColor")%>" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>
      </tr>
      <TR>
      <TD colspan="2" bgcolor="<%=Session("H2BhColor")%>">&nbsp;What type
      of data do you want to graph?</td>
      </TR>
    </table>
<BR>
<FIELDSET align="CENTER" style="width=300">
<LEGEND>Choose data by</LEGEND>
<BR>
<input type="radio" name="r1" value="All available data" CHECKED>All available data</input><BR><BR>
<input type="radio" name="r1" value="Computers">Computers</input><BR><BR>
<input type="radio" name="r1" value="Jobs">Jobs</input><BR><BR>
<input type="radio" name="r1" value="Knowledge Scripts">Knowledge Scripts</input><BR><BR>
</FIELDSET>
<br>
<br>
</form>
</body>
</html>

