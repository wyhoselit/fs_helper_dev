<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<%

if (Request.Form("submitAction") = "done") Then
End if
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

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}


function EnableAndDisableButtons()
{

}

function OnLoad()
{
	EnableAndDisableButtons();
}

</SCRIPT>
</head>
<body bgcolor="#FFFF99" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="#66FF33"><img border="0" src="../images/netiqlogo.gif" width="58" height="28"></td>
        <td width="540" height="17" align="center" bgcolor="#66FF33"><%=szTitle%></td>
      </tr>
      <TR>
      <TD colspan="2" bgcolor="#FFDD55">&nbsp;Current object path: <%=szCurrentObjectPath%></td>
      </TR>
    </table>
<p>&nbsp;
<br>&nbsp;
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
</form>
</body>
</html>
