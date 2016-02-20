<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
CheckLoginStatusFromWizard()
if (Request.Form("submitAction") = "previous") Then
	Response.redirect "new_job_wizard2.asp"
end if

if (Request.Form("submitAction") = "done") Then
'	Session("SelectedSourceObjectIDs") = Request.Form("selectedObjects")
'Response.Write "submitaction=done"
		szoldMemberIdx = Request("oldMemberIndex")
		szoldMemberVersID = Request("oldMemberVersID")
		szSelectedObjects = Request("selectedObjects")
'Response.Write szoldMemberIdx
'Response.Write "   " &szSelectedObjects
'Response.Write "SaveObjectSelectionState(" & szoldMemberIdx & ", " & szSelectedObjects & ", " & szoldMemberVersID & ")"
'Response.End


		if Len(szoldMemberIdx) > 0 and Len(szSelectedObjects) > 0 and Len(szoldMemberVersID) > 0 Then
			'need to save old ksg's member selection string				
			SaveObjectSelectionState szoldMemberIdx, szSelectedObjects, szoldMemberVersID
'Response.Write "SaveObjectSelectionState(" & szoldMemberIdx & ", " & szSelectedObjects & ", " & szoldMemberVersID & ")"
'Response.End			
		End if
			
		
				
		Response.Redirect "new_job_wizard4.asp"
End if



nMCVersionCnt = 2'Session("jobprop_nMCVersionCount")
nCurrentVersID = 2'Session("jobprop_nCurrentVersID")
nMCVersionBits = 3'Session("jobprop_nMCVersionBits")

szSelectedIconV1 = ""
szUnselectedIconV1 = ""
szSelectedIconV2 = ""
szUnselectedIconV2 = ""
nCurrentVersion = 0
nVersion1 = 0
nVersion2 = 0

	ux_szV1Desc = SC_VERSIONSTR & " 1"
	ux_szV2Desc = SC_VERSIONSTR & " 6"
	nt_szV1Desc = SC_VERSIONSTR & " 3"
	nt_szV2Desc = SC_VERSIONSTR & " 6"

	'nVersion1 = UXMC_VERSION1
	'nVersion2 = UXMC_VERSION2
	ux_szSelectedIconV1 = "../images/v1_selected.png"
	ux_szUnselectedIconV1 = "../images/v1_unselected.png"
	ux_szSelectedIconV2 = "../images/v6_selected.png"
	ux_szUnselectedIconV2 = "../images/v6_unselected.png"
	'nVersion1 = NTMC_VERSION1
	'nVersion2 = NTMC_VERSION2
	nt_szSelectedIconV1 = "../images/v3_selected.png"
	nt_szUnselectedIconV1 = "../images/v3_unselected.png"
	nt_szSelectedIconV2 = "../images/v6_selected.png"
	nt_szUnselectedIconV2 = "../images/v6_unselected.png"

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

var g_nVersionCnt = <%=nMCVersionCnt%>;

function OnSubmit()
{
//	oDocument = document.frames.item(0).document
//	document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
//	if (document.form1.selectedObjects.value.length == 0) 
//	{
//		alert("Please select at least one machine or group to delete.")
//		return;
//	}
	//we need to save the current changes as well, so get info
	try
	{
		oWindow = window.KSBagePane.main;
		if (oWindow.GetSelectionStringFromTree())
		{
			document.form1.selectedObjects.value = oWindow.document.form1.selectedObjects.value;
			document.form1.oldMemberIndex.value = oWindow.document.form1.oldMemberIndex.value;
			document.form1.oldMemberVersID.value = oWindow.document.form1.oldMemberVersID.value;						
		}
		else
			return false;
//alert(document.form1.selectedObjects.value);
//alert(document.form1.oldMemberIndex.value);
	}
	catch (e)
	{	
		return false;
	}
	document.form1.submitAction.value = "done";
	document.form1.submit();
//alert("onsubmit");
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
//alert("EnableAndDisableButtons");    
    try
    {
		parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
		parent.frame2.document.form1.Misc2Button.value = "<%=SC_PREVIOUS%>";
		parent.frame2.document.getElementById("done_button_span").style.display = "inline";
		//parent.frame2.document.getElementById("done_button_span").value = "Finish";
		parent.frame2.document.form1.DoneButton.value = "<%=SC_FINISH%>";
		parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
    }
    catch (e)
    {
    }
}

function HideVersionButtons()
{
	document.getElementById("nt_v1selected").style.display = "none";
	document.getElementById("nt_v1unselected").style.display = "none";
	document.getElementById("nt_v2selected").style.display = "none";
	document.getElementById("nt_v2unselected").style.display = "none";
	document.getElementById("ux_v1selected").style.display = "none";
	document.getElementById("ux_v1unselected").style.display = "none";
	document.getElementById("ux_v2selected").style.display = "none";
	document.getElementById("ux_v2unselected").style.display = "none";
}

function OnLoad()
{
	EnableAndDisableButtons();
	
//	SetVersionButtons(true, 2, 2)
/*	if (g_nVersionCnt == 1)
	{
		document.getElementById("v1selected").style.display = "inline";
		document.getElementById("v1unselected").style.display = "none";
		document.getElementById("v2selected").style.display = "none";
		document.getElementById("v2unselected").style.display = "none";
	}
	else
	{
		SetVersionButtons(<%=nCurrentVersion%>);
	}
*/
}

function SetVersionButtons(bUnix, nVersionCnt, nVersID)
{
//alert(nVersionCnt);
	if (nVersionCnt <= 0)
		HideVersionButtons();
	else
	{
		if (bUnix)
		{
			document.getElementById("nt_v1selected").style.display = "none";
			document.getElementById("nt_v1unselected").style.display = "none";
			document.getElementById("nt_v2selected").style.display = "none";
			document.getElementById("nt_v2unselected").style.display = "none";	
			if (nVersionCnt == 1)
			{
				document.getElementById("ux_v1unselected").style.display = "none";
				document.getElementById("ux_v2unselected").style.display = "none";
				if(nVersID == <%=UXMC_VERSION1%>)
				{
					document.getElementById("ux_v1selected").style.display = "inline";
					document.getElementById("ux_v2selected").style.display = "none";
				}
				else
				{
					document.getElementById("ux_v1selected").style.display = "none";
					document.getElementById("ux_v2selected").style.display = "inline";
				}
			}
			else //multiple versions
			{
				if(nVersID == <%=UXMC_VERSION1%>)
				{
					document.getElementById("ux_v1selected").style.display = "inline";
					document.getElementById("ux_v2selected").style.display = "none";
					document.getElementById("ux_v1unselected").style.display = "none";
					document.getElementById("ux_v2unselected").style.display = "inline";
					
				}
				else
				{
					document.getElementById("ux_v1selected").style.display = "none";
					document.getElementById("ux_v2selected").style.display = "inline";
					document.getElementById("ux_v1unselected").style.display = "inline";
					document.getElementById("ux_v2unselected").style.display = "none";
				}
			}
		}
		else
		{
			document.getElementById("ux_v1selected").style.display = "none";
			document.getElementById("ux_v1unselected").style.display = "none";
			document.getElementById("ux_v2selected").style.display = "none";
			document.getElementById("ux_v2unselected").style.display = "none";
			if (nVersionCnt == 1)
			{
				document.getElementById("nt_v1unselected").style.display = "none";
				document.getElementById("nt_v2unselected").style.display = "none";
				if(nVersID == <%=NTMC_VERSION1%>)
				{
					document.getElementById("nt_v1selected").style.display = "inline";
					document.getElementById("nt_v2selected").style.display = "none";
				}
				else
				{
					document.getElementById("nt_v1selected").style.display = "none";
					document.getElementById("nt_v2selected").style.display = "inline";
				}
			}
			else //multiple versions
			{
				if(nVersID == <%=NTMC_VERSION1%>)
				{
					document.getElementById("nt_v1selected").style.display = "inline";
					document.getElementById("nt_v2selected").style.display = "none";
					document.getElementById("nt_v1unselected").style.display = "none";
					document.getElementById("nt_v2unselected").style.display = "inline";
					
				}
				else
				{
					document.getElementById("nt_v1selected").style.display = "none";
					document.getElementById("nt_v2selected").style.display = "inline";
					document.getElementById("nt_v1unselected").style.display = "inline";
					document.getElementById("nt_v2unselected").style.display = "none";
				}
			}
		}	
	}	
	
}

function version_onclick(nVersion)
{
//alert(nVersion);
	var retVal;
	retVal = false;
	try
	{
		retVal = window.KSBagePane.main.SwitchVersions(nVersion);
		
	}
	catch(e)
	{
	//	alert("in catch");
	}
	//if (retVal)
	//	SetVersionButtons(nVersion);			
	
	//alert("exiting version_onclick");
	return false;
}
</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" id="selectedObjects" value="">
<input type="hidden" name="machName" id="machName" value="">
<input type="hidden" name="oldMemberIndex" id="oldMemberIndex" value="">
<input type="hidden" name="oldMemberVersID" id="oldMemberVersID" value="">

<input type="hidden" name="submitAction" value="">
     <table border="0"  height="17" cellspacing="0" width="100%">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif"  ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>

<CENTER>
<table border="0" align=center valign=center cellspacing="0" cellpadding="0" width="95%">
<tr height=28><td align=left valign=bottom>
<%=SC_PROPERTIES_FOR & " "%><%=Session("jobprop_ksname")%>:
</td>
<td align=right valign=bottom height="20" width="50%">
	<table border="0" align=right cellspacing="0" cellpadding="0">
	<tr valign=bottom>
	<td width="200" height="20" align=right valign=bottom>
	<span id=nt_v1selected name=nt_v1selected style="display=none">
	<img border="1" height="20" src="<%=nt_szSelectedIconV1%>" ALT="<%=nt_szV1Desc%>" TITLE="<%=nt_szV1Desc%>">
	</span>
	<span id=nt_v1unselected name=nt_v1unselected style="display=none">
	<a href="#" onclick="javascript:version_onclick(<%=NTMC_VERSION1%>);"><img border="1" height="20" src="<%=nt_szUnselectedIconV1%>" ALT="<%=nt_szV1Desc%>" TITLE="<%=nt_szV1Desc%>"></a>
	</span>
	<span id=nt_v2selected name=nt_v2selected style="display=none">
	<img border="1" height="20" src="<%=nt_szSelectedIconV2%>" ALT="<%=nt_szV2Desc%>" TITLE="<%=nt_szV2Desc%>">
	</span>
	<span id=nt_v2unselected name=nt_v2unselected style="display=none">
	<a href="#" onclick="javascript:version_onclick(<%=NTMC_VERSION2%>);"><img border="1" height="20" src="<%=nt_szUnselectedIconV2%>" ALT="<%=nt_szV2Desc%>" TITLE="<%=nt_szV2Desc%>"></a>
	</span>
	<span id=ux_v1selected name=ux_v1selected style="display=none">
	<img border="1" height="20" src="<%=ux_szSelectedIconV1%>" ALT="<%=ux_szV1Desc%>" TITLE="<%=ux_szV1Desc%>">
	</span>
	<span id=ux_v1unselected name=ux_v1unselected  style="display=none">
	<a href="#" onclick="javascript:version_onclick(<%=UXMC_VERSION1%>);"><img border="1" height="20" src="<%=ux_szUnselectedIconV1%>" ALT="<%=ux_szV1Desc%>" TITLE="<%=ux_szV1Desc%>"></a>
	</span>
	<span id=ux_v2selected name=ux_v2selected style="display=none">
	<img border="1" height="20" src="<%=ux_szSelectedIconV2%>" ALT="<%=ux_szV2Desc%>" TITLE="<%=ux_szV2Desc%>">
	</span>
	<span id=ux_v2unselected name=ux_v2unselected style="display=none">
	<a href="#" onclick="javascript:version_onclick(<%=UXMC_VERSION2%>);"><img border="1" height="20" src="<%=ux_szUnselectedIconV2%>" ALT="<%=ux_szV2Desc%>" TITLE="<%=ux_szV2Desc%>"></a>
	</span>
	</td>
	</tr>
	</table>
</TD>
</tr>

<%
'Session("java_plugin") = True
Session("debug") = 0
%>
<tr><td COLSPAN=2>
<IFRAME name="KSBagePane" src="ksbagpane.asp" width=100% style="height: 480px;" FRAMEBORDER="yes">
</IFRAME>
</td></tr>
</table>
</CENTER>
</form>
</body>
</html>
