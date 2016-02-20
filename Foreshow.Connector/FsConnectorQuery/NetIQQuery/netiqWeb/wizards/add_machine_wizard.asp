<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../netiqole_errors.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!-- #include File="../rp.inc" -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------
Server.ScriptTimeout = Session("QDB_ScriptTimeout")
szTitle = Session("wizard_title")

'-------------------------------------------------------------------------------
' Purpose:  remove newlines inside a string
' Inputs:   string
' Returns:	string without newlines
'-------------------------------------------------------------------------------
Function StripNewlines(ByVal machnames)
	StripNewlines = Replace(machnames, vbNewline, "")
End Function

Dim szBadMachines, szMachinesThatAlreadyExist

szBadMachines = ""
szMachinesThatAlreadyExist = ""

Dim g_bHeaderAdded
g_bHeaderAdded = false

'-------------------------------------------------------------------------------
' Purpose:  Add machine to database
' Inputs:   debugging, username, password, machine, database, machinenames, discoverNT
' Returns:	Nothing
'-------------------------------------------------------------------------------
Sub AddMachines(ByVal debugging, ByVal username, ByVal password, ByVal machine, ByVal database, ByVal machine_names, ByVal discoverNT, ByVal parentObjID, ByVal nComputerType)
	if not g_bHeaderAdded Then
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
<SCRIPT LANGUAGE="JavaScript">
function EnableAndDisableButtons()
{
    try
	{
		//parent.frame2.done_button_span.style.display = "none";
		//parent.frame2.cancel_button_span.style.display = "none";
		parent.frame2.document.getElementById("done_button_span").style.display = "none";
		parent.frame2.document.getElementById("cancel_button_span").style.display = "none";
	}
	catch (e)
	{
	}
	return true;
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}
OnLoad();
</SCRIPT>
</head>
<body class="Wizard" bgcolor="<%=Session("tableBgColor")%>" topmargin="0" leftmargin="0">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><IMG border=0 src="..\images\appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="middle" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%>
 </td>
      </tr>
    </table>
<p>
<p>
<p>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
<%=SC_ADDING%>:
<B><SPAN ID="ProgressMachineName"></SPAN></B>
<CENTER>
<p>
<TABLE CELLSPACING="0" WIDTH="50%" HEIGHT=14>
<TR>
<TD ID="done" WIDTH="0%" style="BACKGROUND-COLOR=green" bgcolor="green">
<TD ID="notdone" WIDTH="100%" style="BACKGROUND-COLOR=red" bgcolor="red">
</TR>
</TABLE>
</CENTER>
<%
	End if
	g_bHeaderAdded = True
	Dim str, last, max, newmachine, colIndex, KSfound, nViewID, recordset, szCondition
	nViewID = Session("currentViewID")
	str = machine_names
	last = 1
	max = Len(str)
	KSfound = false
	
	' ### CREATE NETIQOLE OBJECT
	Set AppObject = getAppObject()
	if not AppObject.Error then
		' ### SETUP ENHANCED DEBUGGING INFORMATION IN THE OBJECT
		If Len(debugging) > 0 then
			AppObject.Debugging = debugging
		end If
		Set MachObject = AppObject.Machines
		if discoverNT = "ON" Then
			MachObject.NTAutoDiscovery = True
		End if
		if nComputerType <> MACHTYPE_NT Then
			MachObject.NewServerType = nComputerType
		End if
		Set oMachineDictionary = CreateObject("Scripting.Dictionary")
		szMachineArray = Split(machine_names, ",")
		for i = LBound(szMachineArray) to UBound(szMachineArray)
			szMachine = UCase(Trim(szMachineArray(i)))
			if not oMachineDictionary.Exists(szMachine) Then
				oMachineDictionary.Add szMachine, ""
			End if
		Next
		szMachineArray = oMachineDictionary.keys()
		szCondition = ""
		for i = LBound(szMachineArray) to UBound(szMachineArray)
			szMachine = szMachineArray(i)
			szCondition = szCondition & " or o.Name='" & szMachine & "'"
		Next
		Set recordset = ComputerExistInViewMultiRecordset(szCondition, nViewID)
		while not recordset.EOF
			szMachine = recordset("Name")
			szMachinesThatAlreadyExist = CreateCommaDelimitedString(szMachinesThatAlreadyExist, szMachine)
			oMachineDictionary.Remove(szMachine)
			recordset.MoveNext
		Wend
		
		szMachineArray = oMachineDictionary.keys()
		nUBound = UBound(szMachineArray)
		for i = LBound(szMachineArray) to Ubound(szMachineArray)
			szMachine = szMachineArray(i)
szJSMachine = Replace(szMachine, """", "\""")
			if nUBound > 0 Then
				nPercentDone = i / nUBound*100
			else
				nPercentDone = 100
			End if

			if nPercentDone < 1 Then
				nPercentDone = 1
			End if
			if nPercentDone > 99 Then
				nPercentDone = 99
			End if
			nPercentNotDone = 100-nPercentDone
%>
<SCRIPT LANGUAGE="JavaScript">
document.getElementById("ProgressMachineName").innerHTML = "<%=szJSMachine%>";
document.getElementById("done").width="<%=nPercentDone%>%";
document.getElementById("notdone").width="<%=nPercentNotDone%>%";
</SCRIPT>
<%
			If Response.Buffer Then
				Response.flush
			End if
			if nViewID = 0 Then
				MachObject.AddServer szMachine, parentObjID
			else
				MachObject.AddServerToSubView szMachine, parentObjID, nViewID
			End if
			if MachObject.Error Then
				szBadMachines = CreateCommaDelimitedString(szBadMachines, szMachine)
			End if
		Next
		Set MachObject   = Nothing
	end if
	CloseAppObject
End Sub

Function add_machines_main()
'Response.Write "in add_machines_main"
'Response.End

	Dim nComputerType
machine_names = Trim(Request.Form("txtMachines"))

'### Extract the parameters from the command-line
	machine     = Session("QDB_RuntimeMachineName")
	username    = Session("QDB_RuntimeUserName")
	database    = Session("QDB_RuntimeDatabase")
	password    = Session("QDB_RuntimePassWord")
	parentobjid = Session("rootID")

	szUnixComputers = Trim(StripNewlines(Request("unix_computers")))
	szWindowsComputers = Trim(StripNewlines(Request("windows_computers")))
	szDiscoverWindows = Request("discover_windows")
	szDiscoverUnix = Request("discover_unix")

	if Len(szWindowsComputers) > 0 Then
		nComputerType = MACHTYPE_NT
		autoDiscNT = ""
		if szDiscoverWindows = "true" Then
			autoDiscNT = "ON"
		End if
		machine_names = szWindowsComputers	
		Call AddMachines(debugFlag, username, password, machine, database, machine_names, autoDiscNT, parentobjid, nComputerType)
	End if

	if Len(szUnixComputers) > 0 Then
		nComputerType = MACHTYPE_UNIX
		autoDiscNT = ""
		if szDiscoverUnix = "true" Then
			autoDiscNT = "ON"
		End if
		machine_names = szUnixComputers
		Call AddMachines(debugFlag, username, password, machine, database, machine_names, autoDiscNT, parentobjid, nComputerType)
	End if

'	autoDiscNT  = Request.Form("chkAutoDiscNT")
'	nComputerType = Request("ComputerType")
'	if ltrim(machine_names) <> "" then
'		machine_names = StripNewlines(machine_names)
'			Call AddMachines(debugFlag, username, password, machine, database, machine_names, autoDiscNT, parentobjid, nComputerType)
'	end if
End Function

Dim g_szDisabled

if Request.Form("submitAction") = "done" Then
    add_machines_main
%>
<SCRIPT LANGUAGE="javascript">
//parent.window.moveTo(9999, 9999);
<%
szMessage = ""
if Len(szBadMachines) > 0 Then
	szJSBadMachines = Replace(szBadMachines, """", "\""")
	szMessage = SC_UNABLE_TO_ADD_COMPUTERS & ": " & szJSBadMachines & ".\n"
End if
if Len(szMachinesThatAlreadyExist) > 0 Then
	szJSMachinesThatAlreadyExist = Replace(szMachinesThatAlreadyExist, """", "\""")
	szMessage = szMessage & SC_THE_FOLLOWING_COMPUTERS_ALREADY_EXIST & ": " & szJSMachinesThatAlreadyExist & ". "
End if
if Len(szMessage) > 0 Then
%>
alert("<%=szMessage%>");
<%
End if
%>
parent.window.opener.location = new String("/NETIQ/computerlist.asp");
parent.close()
</SCRIPT>
<%
End if

CheckLoginStatusFromWizard()

g_szDisabled = ""
if Session("SECRIGHT_JOBSNEW_START") <> 1 Then
	g_szDisabled = " DISABLED "
End if

parentObjID = Session("rootID")
' determine the current object path	
	while not IsNull(parentObjID)
		Set recordset = ParentObjIDAndNameRecordset(Session("currentViewID"), parentObjID)

		szName = recordset("Name")
		if Len(szCurrentObjectPath) = 0 Then
			szCurrentObjectPath = szName
		else
			szCurrentObjectPath = szName & ":" & szCurrentObjectPath
		End if
		parentObjID = recordset("ParentObjID")
		recordset.Close
	Wend	
set recordset = Nothing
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

function ShowBrowseWindow()
{
    szUrl = 'wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_COMPUTER_BROWSER%>")+"&wizard_frame1=machine_browser.asp"
    openPopupWindow(szUrl, 'machine_browser', 'scrollbars=yes, resizable=yes, width=450, height=425'); 
}

function Trim(sz)
{
	sz = sz.replace(/^\s+/,"")
	sz = sz.replace(/\s+$/,"")
	return sz;
}

function OnSubmit()
{
	var szUnixComputers, szWindowsComputers;
	Persist();
	szUnixComputers = Trim(window.document.form1.unix_computers.value);
	szWindowsComputers = Trim(window.document.form1.windows_computers.value);
	if (szUnixComputers.length == 0 && szWindowsComputers.length == 0)
	{
		alert("<%=SC_NO_COMPUTER_NAMES_WERE_ENTERED%>");
		return false;
	}
    document.form1.submit();
	return true;	
}

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}

function window_onunload() 
{
	// ### Close all child windows if window closed by user
	CloseGlobalWindows();
}

function OnComputerTypeChange(srcElement)
{
//alert(window.form1.AUTO_DISCOVER.checked);
//alert(srcElement.id + <%=MACHTYPE_UNIX%>);
	if (srcElement.value == <%=MACHTYPE_UNIX%>)
	{
		//alert("unxi");
		//window.BrowseSpan.style.display = "none";
		document.getElementById("BrowseSpan").style.display = "none";
		//window.DiscoverAutomaticallySpan.innerHTML = "<%=SC_DISCOVER_UNIX_OBJECT_AUTOMATICALLY%>";
		document.getElementById("DiscoverAutomaticallySpan").innerHTML = "<%=SC_DISCOVER_UNIX_OBJECT_AUTOMATICALLY%>";
		PersistWindows();
		//window.form1.AUTO_DISCOVER.checked = window.form1.discover_unix.value == "true";
		//window.form1.txtMachines.value = window.form1.unix_computers.value;
		document.form1.AUTO_DISCOVER.checked = document.form1.discover_unix.value == "true";
		document.form1.txtMachines.value = document.form1.unix_computers.value;
	}
	else
	{
		//alert("window");
		document.getElementById("BrowseSpan").style.display = "inline";
		//window.BrowseSpan.style.display = "inline";
		//window.DiscoverAutomaticallySpan.innerHTML = "<%=SC_DISCOVER_WINDOWS_NT_OBJECT_AUTOMATICALLY%>";
		document.getElementById("DiscoverAutomaticallySpan").innerHTML = "<%=SC_DISCOVER_WINDOWS_NT_OBJECT_AUTOMATICALLY%>";
		PersistUnix();
		//window.form1.AUTO_DISCOVER.checked = window.form1.discover_windows.value == "true";
		//window.form1.txtMachines.value = window.form1.windows_computers.value;
		document.form1.AUTO_DISCOVER.checked = document.form1.discover_windows.value == "true";
		document.form1.txtMachines.value = document.form1.windows_computers.value;
	}
}

function PersistWindows()
{
	//window.form1.discover_windows.value = window.form1.AUTO_DISCOVER.checked;
	//window.form1.windows_computers.value = window.form1.txtMachines.value;
	document.form1.discover_windows.value = document.form1.AUTO_DISCOVER.checked;
	document.form1.windows_computers.value = document.form1.txtMachines.value;
}

function PersistUnix()
{
	//window.form1.discover_unix.value = window.form1.AUTO_DISCOVER.checked;
	//window.form1.unix_computers.value = window.form1.txtMachines.value;
	document.form1.discover_unix.value = document.form1.AUTO_DISCOVER.checked;
	document.form1.unix_computers.value = document.form1.txtMachines.value;
}

// persist depending upon which radio is selected
function Persist()
{
	if (document.form1.ComputerType[0].checked)
	{
		PersistWindows();
	}
	else
	{
		PersistUnix();
	}
}

</SCRIPT>

</head>
<body class="Wizard" bgcolor="<%=Session("tableBgColor")%>" topmargin="0" leftmargin="0" LANGUAGE=javascript onunload="return window_onunload()"  onload="document.form1.txtMachines.focus();">
<form action="add_machine_wizard.asp" method="post" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" >
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><IMG border=0 src="..\images\appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="middle" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%>
 </td>
      </tr>
      <TR>
      <TD colspan="2" bgcolor="<%=Session("H2BhColor")%>">&nbsp;<%=SC_CURRENT_OBJECT_PATH%>: <%=szCurrentObjectPath%></TD>
      </TR>
    </table>
&nbsp;<input ID="WINDOWS" type="radio" name="ComputerType" CHECKED value="<%=MACHTYPE_NT%>" onclick="JavaScript:OnComputerTypeChange(this)"><LABEL FOR="WINDOWS"><%=SC_WINDOWS_COMPUTERS%></LABEL></INPUT>
<BR>
&nbsp;<input ID="UNIX" type="radio" name="ComputerType" value="<%=MACHTYPE_UNIX%>" onclick="JavaScript:OnComputerTypeChange(this)"><LABEL FOR="UNIX"><%=SC_UNIX_COMPUTERS%></LABEL></INPUT>
  <p>&nbsp;&nbsp;&nbsp;<LABEL FOR="MACHINES"><%=SC_TYPE_NAMES_OF_COMPUTERS_YOU_WANT_TO_ADD%></LABEL><br>

  <br>&nbsp; 
  <TEXTAREA id="MACHINES" cols=36 name=txtMachines rows=5 value=""  tabIndex=0></TEXTAREA>
  <SPAN id="BrowseSpan">
  <input type="button" value="<%=SC_BROWSE%>" name="cmdBrowseNetwork" onclick="ShowBrowseWindow();"  tabIndex=1>
  </SPAN>
  <p>&nbsp; <input id="AUTO_DISCOVER" type="checkbox" name="chkAutoDiscNT" value="ON" tabIndex=2 <%=g_szDisabled %>><LABEL FOR="AUTO_DISCOVER"><SPAN id="DiscoverAutomaticallySpan"><%=SC_DISCOVER_WINDOWS_NT_OBJECT_AUTOMATICALLY%></SPAN></LABEL></p>
	<input type="hidden" name="unix_computers" value=""/>
	<input type="hidden" name="windows_computers" value=""/>
	<input type="hidden" name="discover_windows" value="false"/>
	<input type="hidden" name="discover_unix" value="false"/>
</form>
</body>
</html>
