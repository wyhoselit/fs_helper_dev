<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%
if (Request.Form("submitAction") = "done") Then
	Dim szServer, szRepository, nStatus
	szSelectedRepositories = Request("selectedObjects")
	repositoryPathArray = Split(szSelectedRepositories, ",")
	Set appObject = GetHostAppObject()
	for i = LBound(repositoryPathArray) to UBound(repositoryPathArray)
		szRepositoryPath = repositoryPathArray(i)
		ParseRepositoryPath szRepositoryPath, szServer, szRepository
		nStatus = appObject.UnregisterRepository(szServer, szRepository)
	next
	Session("RepositoriesChanged") = True
End if

CheckLoginStatusFromWizard()

szTitle = Session("wizard_title")

Dim recordset, szOptions
szOptions = ""
Set recordset = GetRegisteredQDBRecordset()
while not recordset.EOF
	szKeyName = recordset("KeyName")
	ParseRepositoryKey szKeyName, szServer, szRepository
	szOptions = szOptions & "<OPTION>\\" & szServer & "\" & szRepository & "</OPTION>"
	recordset.MoveNext
Wend

CloseAppObject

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

function OpenLogonInfoDialog()
{
    szUrl = 'wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_ENTER_LOGON_INFORMATION%>")+"&wizard_frame1=LogonInfo.asp";
    openPopupWindow(szUrl, 'popup2', 'scrollbars=yes, resizable=yes, width=510, height=390'); 
}

function EnableAndDisableButtons()
{
   try
	{
 		//parent.frame2.done_button_span.style.display = "none";
 		parent.frame2.document.getElementById("done_button_span").style.display = "none";
		parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
		parent.frame2.document.form1.MiscButton.value = "<%=SC_ADD%>";
		parent.frame2.document.form1.Misc2Button.value = "<%=SC_REMOVE%>";		
		//parent.frame2.misc_button_span.style.display = "inline";
		parent.frame2.document.getElementById("misc_button_span").style.display = "inline";
		//parent.frame2.misc2_button_span.style.display = "inline";
		parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
<%if Len(szOptions) <= 0 then%>
		parent.frame2.document.form1.Misc2Button.disabled = true;		
<%else%>
		parent.frame2.document.form1.Misc2Button.disabled = false;		
<%end if%>
	}
	catch (e)
	{
	}
	return true;
}

function OnCancel()
{
	var szLocation;
	CloseGlobalWindows();

<%
	if Session("RepositoriesChanged") = True Then
		Session("RepositoriesChanged") = False
%>

	szLocation = new String(window.parent.window.opener.location);
	szLocation = szLocation.replace(/#/, "");
	szLocation = szLocation.replace(/\?.*/, "");
	parent.window.opener.location.replace(new String(szLocation));
	//window.parent.window.opener.location.replace("../portal.asp");
<%
	End if
%>
	self.close();

}

function window_onunload() 
{
	CloseGlobalWindows();
}


function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function OnMisc()
{
	OpenLogonInfoDialog();
}

function OnMisc2()
{
	repositorySelect = document.getElementById("RepositorySelect")	
	repositoryOptions = repositorySelect.options
	szSelectedRepositories = "";
	for (i = 0; i < repositoryOptions.length; i++)
	{
		repositoryOption = repositoryOptions.item(i);
		if (repositoryOption.selected) 
		{
			if (szSelectedRepositories.length > 0)
			{
				szSelectedRepositories = szSelectedRepositories + ", ";
			}
			szSelectedRepositories = szSelectedRepositories + repositoryOption.innerHTML;
		}
	}
	if (szSelectedRepositories.length == 0)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_REPOSITORY_TO_REMOVE%>");
		return;
	}
	bChoice = window.confirm("<%=SC_ARE_YOU_SURE_YOU_WANT_TO_REMOVE%> " + szSelectedRepositories + "?");
	if (!bChoice) 
	{
		return;
	}
	document.form1.submitAction.value = "done";
	document.form1.selectedObjects.value = szSelectedRepositories;
	OnSubmit();
}

</SCRIPT>
</head>
<body bgcolor="#E0DFEF" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();" onunload="return window_onunload();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="#6766CC"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="#6766CC"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>
      </tr>
    </table>
<p>
&nbsp;<%=SC_HOST_REPOSITORY%>:
&nbsp;<B><%="\\" & Session("QDB_RuntimeMachineName") & "\" & Session("QDB_RuntimeDatabase")%></B><BR>
&nbsp;
<TABLE>
<TR>
<TD valign=top>
<LABEL FOR="RepositorySelect">
<%=SC_CONNECTED_REPOSITORIES%>:
</LABEL>
</TD>
<TD>
<%
if Len(szOptions) > 0 Then
%>
<SELECT ID="RepositorySelect" name="RepositorySelect" MULTIPLE size=12>
<%=szOptions%>
</SELECT>
<%
else
	Response.write SC_NONE
End if
%>
</TD>
</TR>
</TABLE>
<br>
<br>
</form>
</body>
</html>
