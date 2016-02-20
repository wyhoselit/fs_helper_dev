<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="ksdata.inc"-->
<!--#include File="Delimiter.inc"-->
<%
CheckLoginStatusFromWizard()
Session("bParamsOK") = true
nCurrentVersID = Session("jobprop_nCurrentVersID")

if (Request.Form("submitAction") = "previous") Then
	FreeKSProperties
	Response.redirect "new_job_wizard2.asp"
end if
bVerifyRequiredParams = false
if (Request.Form("submitAction") = "done") Then
	Session("bParamsOK") = VerifyRequiredParametersNotEmpty(nCurrentVersID)
	if Session("bParamsOK") then
		Response.Redirect "new_job_wizard4.asp"
	else
		bVerifyRequiredParams = true
	end if
End if

szTitle = Session("wizard_title")
Session("HelpContext") = HELP_NEW_JOB

bUnix = isUnixKS(Session("jobprop_ksstatus"))
nMCVersionCnt = Session("jobprop_nMCVersionCount")
nMCVersionBits = Session("jobprop_nMCVersionBits")
szSelectedIconV1 = ""
szUnselectedIconV1 = ""
szSelectedIconV2 = ""
szUnselectedIconV2 = ""
nCurrentVersion = 0
nVersion1 = 0
nVersion2 = 0

if bUnix then
	szV1Desc = SC_VERSIONSTR & " 1"
	szV2Desc = SC_VERSIONSTR & " 6"
else
	szV1Desc = SC_VERSIONSTR & " 3"
	szV2Desc = SC_VERSIONSTR & " 6"
end if
if nMCVersionCnt = 1 then
	if bUnix then
		if nMCVersionBits = UXMC_VERSION1 then
			nCurrentVersion = 1	
			szSelectedIconV1 = "../images/v1_selected.png"
		else
			nCurrentVersion = 2
			szSelectedIconV2 = "../images/v6_selected.png"
		end if
	else
		if nMCVersionBits = NTMC_VERSION1 then
			nCurrentVersion = 1
			szSelectedIconV1 = "../images/v3_selected.png"
		else
			nCurrentVersion = 2
			szSelectedIconV2 = "../images/v6_selected.png"
		end if
	end if
else
	if bUnix then
		if nCurrentVersID = UXMC_VERSION1 then
			nCurrentVersion = 1	
		else
			nCurrentVersion = 2
		end if
		nVersion1 = UXMC_VERSION1
		nVersion2 = UXMC_VERSION2
		szSelectedIconV1 = "../images/v1_selected.png"
		szUnselectedIconV1 = "../images/v1_unselected.png"
		szSelectedIconV2 = "../images/v6_selected.png"
		szUnselectedIconV2 = "../images/v6_unselected.png"
	else 'NT ks
		if nCurrentVersID = NTMC_VERSION1 then
			nCurrentVersion = 1	
		else
			nCurrentVersion = 2
		end if
		nVersion1 = NTMC_VERSION1
		nVersion2 = NTMC_VERSION2
		szSelectedIconV1 = "../images/v3_selected.png"
		szUnselectedIconV1 = "../images/v3_unselected.png"
		szSelectedIconV2 = "../images/v6_selected.png"
		szUnselectedIconV2 = "../images/v6_unselected.png"
	end if
end if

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

var g_nVersionCnt = <%=nMCVersionCnt%>;
var g_nCurrentVersion = <%=nCurrentVersion%>;
//var g_bUnixKS = <%=bUnix%>;

function OnSubmit()
{
//	oDocument = document.frames.item(0).document
//	document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
//	if (document.form1.selectedObjects.value.length == 0) 
//	{
//		alert("Please select at least one machine or group to delete.")
//		return;
//	}
//	document.form1.submit();

	try
	{
		CloseGlobalWindows();
	}
	catch (e)
	{
	}
	window.ksPropertiesPage.propmenu.GotoProperties('finished');
	document.form1.submitAction.value = "done";
	//document.form1.submit();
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

function OnMisc2() //previous button
{
	
   try {
		CloseGlobalWindows();
		//window.ksPropertiesPage.propmenu.GotoProperties('previous');
   		document.form1.submitAction.value = "previous";
		document.form1.submit();
		return true;
   }
   catch (e)
   {
		return false;		
   }
}
function EnableAndDisableButtons()
{
    try
    {
		parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
		parent.frame2.document.form1.Misc2Button.value = "<%=SC_PREVIOUS%>";
		parent.frame2.document.getElementById("done_button_span").style.display = "inline";
		parent.frame2.document.form1.DoneButton.value = "<%=SC_FINISH%>";
		parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
    }
    catch (e)
    {
    }
}

function OnLoad()
{
	EnableAndDisableButtons();
	if (g_nVersionCnt == 1)
	{
		if (g_nCurrentVersion == 1)
		{
			document.getElementById("v1selected").style.display = "inline";
			document.getElementById("v2selected").style.display = "none";			
		}
		else
		{
			document.getElementById("v2selected").style.display = "inline";
			document.getElementById("v1selected").style.display = "none";
		}
		document.getElementById("v1unselected").style.display = "none";		
		document.getElementById("v2unselected").style.display = "none";
	}
	else
	{
		SetVersionButtons(<%=nVersion2%>);
	}
}

function SetVersionButtons(nVersion)
{
//alert("test1");
	if (nVersion == <%=nVersion1%>)
	{
		document.getElementById("v1selected").style.display = "inline";
		document.getElementById("v2unselected").style.display = "inline";
		document.getElementById("v1unselected").style.display = "none";
		document.getElementById("v2selected").style.display = "none";
	}
	else //nVersion2
	{
		document.getElementById("v1unselected").style.display = "inline";
		document.getElementById("v2selected").style.display = "inline";
		document.getElementById("v1selected").style.display = "none";
		document.getElementById("v2unselected").style.display = "none";
	}
	
}

function version_onclick(nVersion)
{
	var retVal;
	retVal = false;
	try
	{
		retVal = window.ksPropertiesPage.propmenu.SwitchVersions(nVersion);
		
	}
	catch(e)
	{
	//	alert("in catch");
	}
	if (retVal)
		SetVersionButtons(nVersion);			
	
	//alert("exiting version_onclick");
	return false;
}

function VerifyRequiredParams()
{
	return <%=LCase(CStr(bVerifyRequiredParams))%>;
}

</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
<input type="hidden" name="currentVersion" value="">
     <table border="0"  height="11" cellspacing="0" width="100%">
      <tr>
        <td width="58" height="11" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif"  ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="11" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>

<table border="0" align=center valign=center cellspacing="0" cellpadding="0" width="100%" height="520">
<tr height=25><td align=left valign=bottom>
<%=SC_PROPERTIES_FOR%><%=" " & Session("jobprop_ksname")%>:</td>
<td align=right valign=middle height="20">
	<table border="0" align=right cellspacing="0" cellpadding="0">
	<tr valign=middle>
	<td width="200" height="20" align=right valign=middle>
	<span id=v1selected name=v1selected>
	<img border="1" height="20" src="<%=szSelectedIconV1%>" ALT="<%=szV1Desc%>" TITLE="<%=szV1Desc%>">
	</span>
	<span id=v1unselected name=v1unselected>
	<a href="#" onclick="javascript:version_onclick(<%=nVersion1%>);"><img border="1" height="20" src="<%=szUnselectedIconV1%>" ALT="<%=szV1Desc%>" TITLE="<%=szV1Desc%>"></a>
	</span>
	<span id=v2selected name=v2selected>
	<img border="1" height="20" src="<%=szSelectedIconV2%>" ALT="<%=szV2Desc%>" TITLE="<%=szV2Desc%>">
	</span>
	<span id=v2unselected name=v2unselected>
	<a href="#" onclick="javascript:version_onclick(<%=nVersion2%>);"><img border="1" height="20" src="<%=szUnselectedIconV2%>" ALT="<%=szV2Desc%>" TITLE="<%=szV2Desc%>"></a>
	</span>
	</td>
	</tr>
	</table>
</td>
</tr>
<%
'Session("java_plugin") = True
Session("debug") = 0
%>
<tr><td valign=top colspan=2>
<IFRAME NAME="ksPropertiesPage" src="ksproperties.asp" FRAMEBORDER="yes" height="491" width="100%">
</IFRAME>
</td></tr>
</table>

</form>
</body>
</html>
