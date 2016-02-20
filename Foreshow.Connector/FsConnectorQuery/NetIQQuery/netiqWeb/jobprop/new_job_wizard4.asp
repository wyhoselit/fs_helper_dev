<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<!--#include File="KPCSchedule.inc"-->
<%
CheckLoginStatusFromWizard()
bKSBag = IsKSBag(Session("jobprop_ksstatus"))
Response.Buffer = true
'szTitle = Session("wizard_title")
szTitle = SC_CREATE_NEW_JOB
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
//alert("onload");    
	EnableAndDisableButtons();
}

</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0"  height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif"  ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>
<br>     
<%
Response.Write SC_ATTEMPTING_TOCREATEJOB & " "
szMachines = ""
machine = Session("jobprop_szMachines")
machVersIDs = Session("jobprop_szMachVersIDs")
bHaveFirstToken = false
machineArray = split(machine, DELIMITER)
versidArray = split(machVersIDs, DELIMITER)

	for i = LBound(machineArray) to UBound(machineArray)
		szVersid = versidArray(i)
		if not Session("jobprop_matchingIsLoaded_" & szVersid) then
			if bHaveFirstToken then
				szMachines = szMachines & ", " & machineArray(i)
			else
				szMachines = szMachines & machineArray(i)
				bHaveFirstToken = true
			end if
		elseif HasMatchingObjectSelected(machineArray(i)) then			
			if bHaveFirstToken then
				szMachines = szMachines & ", " & machineArray(i)
			else
				szMachines = szMachines & machineArray(i)
				bHaveFirstToken = true
			end if			
		end if
	Next
Response.Write Session("jobprop_ksname")
Response.Write " " & SC_ON_COMPUTER & " "
Response.Write szMachines
'Session("java_plugin") = True
'Session("debug") = 0
%>
<br>
<br>
</form>
<SCRIPT LANGUAGE=javascript for="window" event="onload">
	EnableAndDisableButtons();
//   OnInitDialog(); 
</SCRIPT>
</body>
</html>
<%
Response.Flush
if bKSBag then
	HtmlCreateKSBagJob
else
	HtmlCreateJob
end if
%>