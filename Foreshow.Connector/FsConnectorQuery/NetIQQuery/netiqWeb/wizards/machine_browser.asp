<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../genericfunctions.inc" -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------
%>

<%
CheckLoginStatusFromDialog()
szTitle = Session("wizard_title")
        Dim queryDomain
	queryDomain = ""
' by default, set the domain to the domain of IIS
	if Len(Session("MachArrayDomain")) = 0 Then
'		Session("MachArrayDomain") = GetDefaultDomain
		queryDomain = GetDefaultDomain
	End if
	if Request.QueryString("domain") <> "" then
		queryDomain = Request.QueryString("domain")
	end if
%>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

Function GetDefaultDomain()
	Dim WshShell, szDomain
	szDomain = ""
	Set WshShell = CreateObject("WScript.Shell")
	On Error Resume Next
	szDomain = WshShell.RegRead("HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\WinLogon\DefaultDomainName") 

	GetDefaultDomain = szDomain
End Function

'-------------------------------------------------------------------------------
' Purpose:  Get all domain names and write them out as options to a Select object
' Inputs:   debugging, username, password, server, database
' Returns:	Nothing
'-------------------------------------------------------------------------------
Function GetDomains(ByVal debugging, ByVal username, ByVal password, ByVal server, ByVal database)
	
	' ### CREATE NETIQOLE OBJECT
'	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	
	
	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
'	AppObject.Logon server, database, username, password
	Set appObject = GetAppObject()
	if not AppObject.Error then 
        Set NTAdminObject = AppObject.NTAdmin
		
		'### GET THE NUMBER OF DOMAINS
		n = NTAdminObject.GetNumberOfDomains()
		
		'*** TODO: should be calliing NTAdminObject.Error - AfxMessageBox currently in GetError code
		if not AppObject.Error and n > 0 then			
			for i = 0 to n-1 
				domainName = NTAdminObject.GetDomainAt(i)
				szSelected = ""
				if domainName = queryDomain Then
					szSelected = " SELECTED"
				End if
			    Response.Write "<option" & szSelected & ">" & domainName & "</option>"
			next
		end if							
	
		Set NTAdminObject = Nothing
	end if
	
	' ### LOGOFF OF THE REPOSITORY
'	AppObject.Logoff
'	Set AppObject = Nothing
End Function

Function StripUNCHeader(machinename)
' Purpose:  Remove the UNC header '\\' from a machine name
	Dim tempstr
	
	' ### CHECK IF HEADER IS IN machinename
	tempstr = Left(machinename, 2)
	if tempstr = "\\" then
		StripUNCHeader = Right(machinename, len(machinename)-2)
	else
		StripUNCHeader = machinename
	end if
End Function

Function StripComments(machinename)
' Purpose:  Remove comments (marked by ' - ') from a machine name
	Dim index, tmpstr
	
	index = InStr(1, machinename, " - ")
	if index > 0 then
		tmpstr = Left(machinename, index-1)
		StripComments = tmpstr
	else
		StripComments = machinename
	end if
End Function

'-------------------------------------------------------------------------------
' Purpose:  Get all machine names and write them out as options to a Select object
' Inputs:   debugging, username, password, server, database
'			domain - used to query the machines
' Returns:	Nothing
'-------------------------------------------------------------------------------
Function GetMachines(ByVal debugging, ByVal username, ByVal password, ByVal server, ByVal database, ByVal domain)
	
	Dim mach_array()
	Dim mach_index
	
	mach_index = 0
	
	' ### CREATE NETIQOLE OBJECT
'	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
'	AppObject.Logon server, database, username, password
	Set appObject = GetAppObject()
'	Set appObject = CreateHostAppObject()
	if not AppObject.Error then
       	Set NTAdminObject  = AppObject.NTAdmin
		Set MachinesObject = AppObject.Machines
		
		' ### GET NUMBER OF MACHINES IN SPECIFIED DOMAIN 
		n = NTAdminObject.GetNumberOfMachines(domain)
		Redim mach_array(n)
	
		'*** TODO: should be - if NTAdminObject.Error then
		if not AppObject.Error and n > 0 then		
			for i = 0 to n-1 
				machineName = NTAdminObject.GetMachineNameAt(i)				
				comment     = NTAdminObject.GetMachineCommentAt(i)
				tempName    = StripUNCHeader(machineName)
				
				' ### FIND MACHINE IN DATABASE
				MachinesObject.SetFilter 2, tempName, ""
				MachinesObject.MoveFirst
				rowCount = MachinesObject.Count
				
				if rowCount > 0 then 
				' ### MACHINE ALREADY EXIST IN DATABASE - ADD A * TO MACHINE'S NAME
					if Trim(comment) = "" then
				        Response.Write "<option>* " & machineName & "</option>"
				        mach_array(mach_index) = machineName
					else
						Response.Write "<option>* " & machineName & " - " & comment & "</option>"
						mach_array(mach_index) = machineName & " - " & comment
					end if
					
				else '### MACHINE IS NOT IN DATABASE
					
					if Trim(comment) = "" then
					    Response.Write "<option>" & machineName & "</option>"
					    mach_array(mach_index) = machineName
					else
						Response.Write "<option>" & machineName & " - " & comment & "</option>"
						mach_array(mach_index) = machineName & " - " & comment
					end if
				end if
				mach_index = mach_index + 1
			next
			Session("MachArray")       = mach_array
			Session("MachArrayDomain") = domain
			Session("MachArrayCount")  = mach_index
		end if
		Set NTAdminObject  = Nothing
		Set MachinesObject = Nothing
	end if
	
	' ### LOGOFF OF THE REPOSITORY
'	AppObject.Logoff					
'	Set AppObject = Nothing
End Function

Function LoadStoredDomain(ByVal debugging, ByVal username, ByVal password, ByVal server, ByVal database)
	
	dim i, count, tmpmach
	
	' ### CREATE NETIQOLE OBJECT
'	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
'	AppObject.Logon server, database, username, password
	Set appObject = GetAppObject()
	
	if not AppObject.Error then
		Set MachinesObject = AppObject.Machines
		count = Session("MachArrayCount")
		for i = 0 to count-1		
			tmpmach = StripComments(Session("MachArray")(i))
			tmpmach = StripUNCHeader(tmpmach)
			MachinesObject.SetFilter 2, tmpmach, ""
			MachinesObject.MoveFirst
			rowCount = MachinesObject.Count
			if rowCount > 0 then
				Response.Write "<option>* " & Session("MachArray")(i) & "</option>"	
			else
				Response.Write "<option>" & Session("MachArray")(i) & "</option>"	
			end if
		next
		Set MachinesObject = Nothing
	end if
'	AppObject.Logoff
'	Set Appobject = Nothing
End Function
</SCRIPT>

<html>
<head>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">

function ParseMachineName(strMach)
// ### STRIP OUT HEADERS AND COMMENTS
{
	var head, x, tempname;
	
	// ### IF MACHINE SELECTED IS ALREADY IN DATABASE 
	//     THEN RETURN AN EMPTY STRING
	head = "* ";
	x = strMach.indexOf(head);
	if (x != -1)
		return "";

	// ### STRIP UNC HEADER OUT		
	head = "\\" + "\\";
	x = strMach.indexOf(head);
	if (x == 0)
		tempname = strMach.slice(2);
	else
		tempname = strMach;
		
	// ### STRIP COMMENTS OUT
	head = " -";
	x = tempname.indexOf(head);
	if (x != -1)
	{
		tempname = tempname.substr(0, x);
		return tempname;
	}
	else
		return tempname;
}

function CollectMachines()
// ### COLLECT ALL SELECTED MACHINES AND RETURN THEM IN A STRING
{
	var i, size, index;
	var machnames;
	var temp, machine;
	machnames = "";
	size = document.form1.MachSelect.length;
	
	// ### LOOP THROUGH OPTIONS AND FIND SELECTED MACHINES
	for (i=0;i < size; i++)
	{
		if (document.form1.MachSelect.options[i].selected == true)
		{
			machine = ParseMachineName(document.form1.MachSelect.options[i].text);
			if (machine != "")
			{	
				// ### CHECK IF MACHINE IS ALREADY IN MACHINE LIST OF WIZARD
				temp = parent.window.opener.document.form1.txtMachines.value;
				x = temp.indexOf(machine);
				if (x == -1)
				{
					machnames += machine;
					machnames += ", ";	
				} 
			}
		}
	}
	
	// ### REMOVE ENDING COMMAS
	if (machnames != "")
		machnames = machnames.substr(0, machnames.length-2)
	return machnames;
}

function AddMachines()
{
	var machines;
	
	// ### GET STRING OF MACHINE NAMES SELECTED
	machines = CollectMachines();
	CloseGlobalWindows();

	if (machines != "")
	{
		if  (parent.window.opener.document.form1.txtMachines.value == "" )
		// ### CHECK IF THE MACHINES LIST IN WIZARD IS CURRENTLY EMPTY
			parent.window.opener.document.form1.txtMachines.value = machines;
		else
		// ### IF NOT THEN APPEND TO LIST
			parent.window.opener.document.form1.txtMachines.value = parent.window.opener.document.form1.txtMachines.value + ", " + machines;
	}
}

function OnSubmit()
{
        AddMachines();
	// ### CLOSE THIS WINDOW AND SET FOCUS BACK TO WIZARD
	parent.window.opener.focus();
	parent.close();

	// ### DO NOT MAKE A REQUEST TO SERVER
	return false;
}

function QueryMachines()
// ### RELOAD THIS PAGE AND PASS IT THE DOMAIN NAME TO QUERY MACHINES
{
	var domain, nSelectedIndex;
	nSelectedIndex = document.form1.DmnSelect.selectedIndex;
	if (nSelectedIndex < 0)
	{
		return false;
	}
	document.form1.DmnSelect.disabled = true;
    domain = document.form1.DmnSelect.options[nSelectedIndex].text;
	window.location.replace(new String("machine_browser.asp?domain=" + domain));
	//window.navigate("machine_browser.asp?domain=" + domain);
	return true;
}

function SetIndex(domain)
// ### SET THE VALUE IN domain TO SELECTED
{
	var i, domainCount;
	if (domain != "")
	{
		domainCount = document.form1.DmnSelect.length;
		for ( i=0; i<domainCount; i++)
		{
			if (document.form1.DmnSelect.options[i].text == domain)
			{
				document.form1.DmnSelect.selectedIndex = i;
				break;	
			}
		}
	}
	document.form1.DmnSelect.focus();
}

function OnMisc()
{
    AddMachines();
}

function OnButtonBarLoad()
{
//alert("onbuttonbarload");	
	try
	{
	 parent.frame2.document.getElementById("misc_button_span").style.display = "inline";
     parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>"
     parent.frame2.document.form1.MiscButton.value = "<%=SC_ADD%>"
     //parent.frame2.misc_button_span.style.display = "inline"
//     parent.frame2.document.getElementById("misc_button_span").style.display = "inline";
	}
	catch (e)
	{
	}
//     parent.frame2.misc_button_span.style.display = "block"
}

function OnLoad()
{
     SetIndex('<%if queryDomain <> "" then Response.Write queryDomain else Response.Write Session("MachArrayDomain")%>');
	OnButtonBarLoad();
     return 
}
</SCRIPT>

</head>

<%
	
	machine    = Session("QDB_RuntimeMachineName")
	username   = Session("QDB_RuntimeUserName")
	database   = Session("QDB_RuntimeDatabase")
	password   = Session("QDB_RuntimePassWord")
%>

<body class="Wizard" topmargin="0" leftmargin="0" LANGUAGE=javascript onload="OnLoad();">
<form method="post" name="form1" onSubmit="OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><IMG border=0 src="..\images\appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="middle" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>
<P>&nbsp; <LABEL FOR="DmnSelect"><%=SC_DOMAIN%>:</LABEL>&nbsp;&nbsp; <select id="DmnSelect" size="1" name="DmnSelect" style="HEIGHT: 22px; LEFT: 78px; TOP: 51px; WIDTH: 146px" LANGUAGE=javascript onchange="return QueryMachines()" tabIndex=0>
    <%
		GetDomains "", username, password, machine, database
	%>
</select>&nbsp;&nbsp;&nbsp;&nbsp;</P>
<P>&nbsp<LABEL FOR="MachSelect"><%=SC_COMPUTERS%>:</LABEL></P>


<P>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

<select id="MachSelect" size="1" name="MachSelect" multiple style="HEIGHT: 190px; WIDTH: 210px" tabIndex=1>
<%if queryDomain <> "" then
	GetMachines "", username, password, machine, database, queryDomain
  else
	LoadStoredDomain "", username, password, machine, database
  end if
	CloseAppObject
%>
</select> </P>
  <P>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; *&nbsp;<%=SC_COMPUTER_ALREADY_EXISTS_IN_REPOSITORY%></P>
<!--
  <div align="left">
    <table border="0" width="100%" height="20" cellspacing="0" cellpadding="3" bgcolor="#66ff33">
      <tr>
        <td width="100%" height="20" align="right">
	<table width="100%">
	  <TR>
		<TD align=right width="100%" colspan="2">
 &nbsp; <input type="button" value="Cancel" name="cmdCancel" onclick="self.close();" tabIndex=2>&nbsp; <input type="submit" value="Done" name="cmdSubmit" tabIndex=3>
		</TD>
	  </TR>
	</table>
		</td>
      </tr>
   </table>  
  </div>
-->
</form>
</body>
</html>
