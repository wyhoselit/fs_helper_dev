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

'Response.write Session("jobprop_ksname")

Function IsInArray(theArray, theElement)
	for i = LBound(theArray) to UBound(theArray)
		' CRS 20383, case 41212 change Cint to Clng, avoid overflow
		if CLng(theElement) = CLng(theArray(i)) Then
			IsInArray = True
			Exit Function
		End if
	next
	IsInArray = false
End Function

function GetHighestVersionOfKS(szKSVersID, isUnixKS)
	nKSVersID = CLng(szKSVersID)
	if isUnixKS then
		if (nKSVersID and UXMC_VERSION2) > 0 then
			GetHighestVersionOfKS = UXMC_VERSION2
		else
			GetHighestVersionOfKS = UXMC_VERSION1
		end if
	else
		if (nKSVersID and NTMC_VERSION2) > 0 then
			GetHighestVersionOfKS = NTMC_VERSION2
		else
			GetHighestVersionOfKS = NTMC_VERSION1
		end if
	end if
end function

function SaveData()
	dim szValue, szMachs, szVersIds, idArray
	szValue = Request.Form("selectedObjects")	
	'szValue = RemoveLastDelimiter(szValue)
	selectedArray = Split(szValue, ",")
	szMachs = ""
	szVersIds = ""
	szObjectIDs = ""
	machArray = Split(Session("jobprop_szMatchingMachines"), DELIMITER)
	machVersArray = Split(Session("jobprop_szMatchingMachVersIDs"), DELIMITER)
	objIDArray = Split(Session("jobprop_szMatchingMachObjIDs"), DELIMITER)

	bInstallKS = IsInstallKS(Session("jobprop_ksstatus"))
	bUnix = isUnixKS(Session("jobprop_ksstatus"))	
	
	if bInstallKS then
		nKSVersHigh = GetHighestVersionOfKS(Session("jobprop_ksversid"), bUnix)
		szKSVersHigh = CStr(nKSVersHigh)
	end if
	
	for ix = LBound(objIDArray) to UBound(objIDArray)
		if IsInArray(selectedArray, objIDArray(ix)) then
			szMachs = szMachs & machArray(ix) & DELIMITER
			'if install KS, set a virtual MC version
			if bInstallKS then 
				szVersIds = szVersIds & szKSVersHigh & DELIMITER
			else
				szVersIds = szVersIds & machVersArray(ix) & DELIMITER
			end if				
			szObjectIDs = szObjectIDs & objIDArray(ix) & DELIMITER
		end if
	next
	szMachs = RemoveLastDelimiter(szMachs)
	szVersIds = RemoveLastDelimiter(szVersIds)
	szObjectIDs = RemoveLastDelimiter(szObjectIDs)
	versIDArray = Split(szVersIds, DELIMITER)
	tmpDistinctVersArray = Array()
	
	for ix = 0 to UBound(versIDArray)
		tmpVersID = versIDArray(ix)
		AddToDistinctArray tmpDistinctVersArray, tmpVersID

	next
	numAgentVersions = UBound(tmpDistinctVersArray)+1
	
'	Response.Write szValue	
'	Response.Write szMachs & chr(10)
'	Response.Write szVersIds & chr(10)
	
	if numAgentVersions = 1 then
		mcVersionBits = CInt(tmpDistinctVersArray(0))
		nCurrentVersID = mcVersionBits
	else 'if numAgentVersions = 2
		if bUnix then
			mcVersionBits = UXMC_VERSION1 + UXMC_VERSION2
			nCurrentVersID = UXMC_VERSION2
		else
			mcVersionBits = NTMC_VERSION1 + NTMC_VERSION2
			nCurrentVersID = NTMC_VERSION2
		end if	
	end if
	Session("jobprop_nCurrentVersID") = nCurrentVersID
	Session("jobprop_nMCVersionCount") = numAgentVersions
	Session("jobprop_nMCVersionBits") = mcVersionBits	
	Session("jobprop_szMachines") = szMachs
	Session("jobprop_szMachVersIDs") = szVersIds
	Session("jobprop_szMachObjIDs") = szObjectIDs
	
End function

if (Request.Form("submitAction") = "previous") Then
	'SaveData
	FreeSelectedMachines
	Session("jobpropstate_selectedmachines") = ""
	Response.redirect "new_job_wizard.asp"
end if

if (Request.Form("submitAction") = "done") Then

	SaveData
	
	'### always free ksproperties
	FreeKSProperties	
	
	Session("jobpropstate_selectedmachines") = Session("jobprop_szMachines")	
'Response.Write "numAgentVersions=" &numAgentVersions
'Response.Write "mcVersionBits=" &mcVersionBits
'Response.Write "szVersIDs=" &szVersIDs

	'CHECK IF SELECTED KS IS A KSBAG 
	szStatus = Session("jobprop_ksstatus")
'Response.Write szStatus
'Response.Write isKSBag(szStatus)
'Response.End
	if isKSBag(szStatus) = false then
		Response.redirect "new_job_wizard3.asp"
	else
		Response.Redirect "new_job_wizard3b.asp"
	end if	
	

End if

szTitle = Session("wizard_title")
Session("HelpContext") = HELP_NEW_JOB

'Response.write "mcversBits="&Session("jobprop_nMCVersionBits")
'Response.write "stateKS="&Session("jobpropstate_ksname")
'Response.write "actualKS="&Session("jobprop_ksname")
if Len(Session("jobprop_szMatchingMachines")) <= 0 or Len(Session("jobpropstate_ksname")) <= 0 Then
'first time loading matching machines info
	FetchMachinesForKS
	Session("jobpropstate_ksname") = Session("jobprop_ksname")
	Session("jobpropstate_selectedmachines") = ""
else
	if Session("jobprop_ksname") <> Session("jobpropstate_ksname") Then
	'the user has selected a new KS so remove old matching
	'machines info and refetch for new KS
		FreeMatchingMachines
		FreeSelectedMachines
		FetchMachinesForKS
		FreeKSProperties
		Session("jobpropstate_ksname") = Session("jobprop_ksname")
		Session("jobpropstate_selectedmachines") = ""
		
	else
	'the selected KS is unchanged so try to use the 
	'selected machines state variable to set checkmarks on tree

	end if
end if


machArray = Split(Session("jobprop_szMatchingMachines"), DELIMITER)
machVersArray = Split(Session("jobprop_szMatchingMachVersIDs"), DELIMITER)
objIDArray = Split(Session("jobprop_szMatchingMachObjIDs"), DELIMITER)
szObjectIDs = Replace(Session("jobprop_szMatchingMachObjIDs"), DELIMITER, ",")

'szSelectedMachines = Replace(Session("jobpropstate_selectedmachines"), DELIMITER, ",")
szSelectedMachines = Replace(Session("jobprop_szMachines"), DELIMITER, ",")
'Response.Write Session("jobprop_szMatchingMachines")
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

function OnInitDialog()
{
//   vArgs = window.dialogArguments;
//   document.title = vArgs[0];

	//code fork
//   vSelected = vArgs[2][0];
//   vOptions = vArgs[2][1];

//   vSpan = document.getElementById("headingSpan")
  // vSpan.innerHTML = vArgs[0];
//   vSpan = document.getElementById("subheadingSpan");
//   vSpan.innerHTML = vArgs[1];
//   alert(vSpan.nodeName);
   
//   alert (vArgs);
//   alert(vOptions.length);
	var vOptions, count;
   var html = "";
   count = 6;
   vOpt = new Array(2);
   vOpt[0] = new Array(count);
   vOpt[1] = new Array(count);
   for (i = 0; i < count; i++)
   {
      vOpt[0] = (i+1).toString();//vOptions[i];
	  vOpt[1] = "computer" + (i+1).toString();      
      html = html + "<OPTION VALUE=" + vOpt[0];
//      if (IsSelected(vOpt[0], vSelected))
//      {
//        html = html + " SELECTED";
//      }
      html = html + ">" + vOpt[1] + "<BR>";
   }
   //document.getElementById("List").innerHTML = "<SELECT class=\"formText\" style=\"WIDTH: 498; HEIGHT: 510px\" ID=ListCtrl MULTIPLE>" + html + "</SELECT>";

}

function OnSubmit()
{
    szSelected = "";
	try
	{
		oDocument = window.frames[0].document;
		szSelected = oDocument.form1.selectedObjects.value;
	}
	catch (e)
	{
		return false;
	}
	if (szSelected.length == 0) 
	{
		alert("<%=SC_PLEASE_SELECT_ONE_COMPUTER%>");
		return false;
	}
	else
	{
		document.form1.submitAction.value = "done";
		document.form1.selectedObjects.value = szSelected;
//alert(szSelected);	
		document.form1.submit();
		return true;
	}
	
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
		oDocument = window.frames[0].document;
		szSelected = oDocument.form1.selectedObjects.value;
		document.form1.selectedObjects.value = szSelected;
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
		parent.frame2.document.form1.DoneButton.value = "<%=SC_NEXT%>";
		parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
    }
    catch (e)
    {
    }
}


function OnLoad()
{
//alert("onload");    
	EnableAndDisableButtons();
}

function SetCheck()
{
	var g_szComputerArray = Array();
	var szComputerList = "<%=szSelectedMachines%>";
	g_szComputerArray = szComputerList.split(",");
//alert("setcheck");
	//code fork
	if (!IsIE())
	{
		for (i = 0; i < g_szComputerArray.length; i++)
		{
			szComputer = g_szComputerArray[i];
			szComputer = szComputer.replace(/^\s+/,"")
			szComputer = szComputer.replace(/\s+$/,"")
			window.frame1.SetCheckByName(szComputer, true);
		}
	}
}
</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0"  height="17" cellspacing="0" width="100%">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif"  ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>
<br>    
<CENTER>
<table border="0" cellspacing="0" width=95%>
<tr><td align=left>
<%=SC_PLEASE_SELECT_A_COMPUTER_FOR & " " & Session("jobprop_ksname")& " " & SC_TO_RUN_ON%>:
</td></tr>
<tr><td WIDTH=100%>


<%
'Session("java_plugin") = True
Session("debug") = 0
%>


<IFRAME src="../tree.asp?mode=checkbox&Propagate=1&HideAllObjects=1&SetCheck=1&ViewableIDs=<%=szObjectIDs%>" WIDTH="100%" style="height: 455px;" FRAMEBORDER="yes" id=frame1 name=frame1>
</IFRAME>
<br><br>

</td></tr>
</table>
</CENTER>
</form>
<SCRIPT LANGUAGE=javascript for="window" event="onload">
	EnableAndDisableButtons();
//   OnInitDialog(); 
</SCRIPT>
</body>
</html>
