<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="ksdata.inc"-->

<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "done") Then
'	Session("SelectedSourceObjectIDs") = Request.Form("selectedObjects")
	Session("jobprop_ksid") = Request.Form("ksid")
	Session("jobprop_ksname") = Request.Form("ksname")
	Session("jobprop_ksstatus") = Request.Form("ksstatus")
	Session("jobprop_ksversid") = Request.Form("ksversid")

	'FreeKSList

	Response.Redirect "new_job_wizard2.asp"
	
'	Response.write Session("jobprop_ksid")
'	Response.write Session("jobprop_ksname")
'	Response.write Session("jobprop_ksstatus")

End if

szMode = Request("mode")
'Response.Write "szmode=" & szMode
if szMode = "init" Then
	InitKSPropData()
End if	
szTitle = Session("wizard_title")
Session("HelpContext") = HELP_NEW_JOB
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
//	oDocument = document.frames.item(0).document
//	document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
//	if (document.form1.selectedObjects.value.length == 0) 
//	{
//		alert("Please select at least one machine or group to delete.")
//		return;
//	}
	document.form1.submitAction.value = "done";
	document.form1.submit();
	return true;
}


function OnCancel()
{
	try
	{
		CloseGlobalWindows();
	}
	catch (e)
	{
	}
	try
	{
		parent.window.opener.location = new String(CreateCleanURL(parent.window.opener.location));
	}
	catch (e)
	{
	}
	try
	{
		self.close();
	}
	catch (e)
	{
	}
}


function EnableAndDisableButtons()
{
//alert("EnableAndDisableButtons");    
    try
    {
		parent.frame2.document.getElementById("misc2_button_span").style.display = "none";
		parent.frame2.document.getElementById("done_button_span").style.display = "none";
		parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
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
<input type="hidden" name="ksid" value="">
<input type="hidden" name="ksname" value="">
<input type="hidden" name="ksstatus" value="">
<input type="hidden" name="ksversid" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0"  height="17" cellspacing="0" width="100%">
      <tr>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>
<br>
<CENTER>
<table border="0" cellspacing="0" WIDTH=98%>
<tr><td align=left>
<%=SC_SELECT_A_KS%>:
</td></tr>



<%
'Session("java_plugin") = True
Session("debug") = 0
%>
<tr>
<td>
<IFRAME src="kspane.asp"  WIDTH=100% style="height: 480px;" FRAMEBORDER="yes">
</IFRAME>
</td>
</tr>
</table>
</CENTER>
</form>
</body>
</html>
