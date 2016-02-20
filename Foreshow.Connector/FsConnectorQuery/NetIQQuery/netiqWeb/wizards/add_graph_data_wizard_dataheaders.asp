<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../qtable.inc" -->

<%
if (Request.Form("submitAction") = "done") Then
End if

szTitle = Session("wizard_title")
szTitle = "Data Headers"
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
// Verify that at least one object was selected
	oDocument = window.frames[0].document;
	document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
	if (document.form1.selectedObjects.value.length == 0)
	{
		alert("Please select at least one group or machine");
		return false;
	}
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
      <TD colspan="2" bgcolor="<%=Session("H2BhColor")%>">&nbsp;Select data
      headers to graph<%=szCurrentObjectPath%></td>
      </TR>
    </table>
<p>
<%
szQuery = "select MachineName, KPName, DataID, JobID, Interval, PtCount, LogLimit, Legend from DataHeader ORDER BY MachineName"
CreateQTable szQuery, "DataID"
%>
<br>
<br>
</form>
</body>
</html>
