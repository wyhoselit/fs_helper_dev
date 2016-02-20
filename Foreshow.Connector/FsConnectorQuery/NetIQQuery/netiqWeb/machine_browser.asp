<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------
%>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'-------------------------------------------------------------------------------
' Purpose:  Get all domain names and write them out as options to a Select object
' Inputs:   debugging, username, password, server, database
' Returns:	Nothing
'-------------------------------------------------------------------------------
Function GetDomains(ByVal debugging, ByVal username, ByVal password, ByVal server, ByVal database)
	
	' ### CREATE NETIQOLE OBJECT
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	
	
	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
	AppObject.Logon server, database, username, password
	
	if not AppObject.Error then 
        Set NTAdminObject = AppObject.NTAdmin
		
		'### GET THE NUMBER OF DOMAINS
		n = NTAdminObject.GetNumberOfDomains()
		
		'*** TODO: should be calliing NTAdminObject.Error - AfxMessageBox currently in GetError code
		if not AppObject.Error and n > 0 then			
			for i = 0 to n-1 
				domainName = NTAdminObject.GetDomainAt(i)
			    Response.Write "<option>" & domainName & "</option>"
			next
		end if							
	
		Set NTAdminObject = Nothing
	end if
	
	' ### LOGOFF OF THE REPOSITORY
	AppObject.Logoff
	Set AppObject = Nothing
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
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
	AppObject.Logon server, database, username, password
	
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
	AppObject.Logoff					
	Set AppObject = Nothing
End Function

Function LoadStoredDomain(ByVal debugging, ByVal username, ByVal password, ByVal server, ByVal database)
	
	dim i, count, tmpmach
	
	' ### CREATE NETIQOLE OBJECT
	set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	' ### ATTEMPT TO LOGON ON TO THE REPOSITORY
	AppObject.Logon server, database, username, password
	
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
	AppObject.Logoff
	Set Appobject = Nothing
End Function
</SCRIPT>

<html>
<head>
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<title>Add Machine Wizard</title>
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
	size = document.frmNetBrowser.MachSelect.length;
	
	// ### LOOP THROUGH OPTIONS AND FIND SELECTED MACHINES
	for (i=0;i < size; i++)
	{
		if (document.frmNetBrowser.MachSelect.options(i).selected == true)
		{
			machine = ParseMachineName(document.frmNetBrowser.MachSelect.options(i).text);
			if (machine != "")
			{	
				// ### CHECK IF MACHINE IS ALREADY IN MACHINE LIST OF WIZARD
				temp = window.opener.document.frmAddMachines.txtMachines.value;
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

function OnSubmit()
{
	var machines;
	
	// ### GET STRING OF MACHINE NAMES SELECTED
	machines = CollectMachines();
	CloseGlobalWindows();

	if (machines != "")
	{
		if  (window.opener.document.frmAddMachines.txtMachines.value == "" )
		// ### CHECK IF THE MACHINES LIST IN WIZARD IS CURRENTLY EMPTY
			window.opener.document.frmAddMachines.txtMachines.value = machines;
		else
		// ### IF NOT THEN APPEND TO LIST
			window.opener.document.frmAddMachines.txtMachines.value = window.opener.document.frmAddMachines.txtMachines.value + ", " + machines;
	}
	// ### CLOSE THIS WINDOW AND SET FOCUS BACK TO WIZARD
	window.opener.focus();
	self.close();

	// ### DO NOT MAKE A REQUEST TO SERVER
	return false;
}

function QueryMachines()
// ### RELOAD THIS PAGE AND PASS IT THE DOMAIN NAME TO QUERY MACHINES
{
	var domain;
	
	domain = document.frmNetBrowser.DmnSelect.options(document.frmNetBrowser.DmnSelect.selectedIndex).text;
	window.navigate("machine_browser.asp?domain=" + domain);
	return true;
}

function SetIndex(domain)
// ### SET THE VALUE IN domain TO SELECTED
{
	var i, domainCount;
	
	if (domain != "")
	{
		domainCount = document.frmNetBrowser.DmnSelect.length;
		for ( i=0; i<domainCount; i++)
		{
			if (document.frmNetBrowser.DmnSelect.options(i).text == domain)
			{
				document.frmNetBrowser.DmnSelect.selectedIndex = i;
				break;	
			}
		}
	}
	document.frmNetBrowser.DmnSelect.focus();
}
</SCRIPT>

</head>

<%	Dim queryDomain
	queryDomain = ""
	
	if Request.QueryString("domain") <> "" then
		queryDomain = Request.QueryString("domain")
	end if
	
	machine    = Session("QDB_RuntimeMachineName")
	username   = Session("QDB_RuntimeUserName")
	database   = Session("QDB_RuntimeDatabase")
	password   = Session("QDB_RuntimePassWord")
%>

<body bgcolor="#ffff99" topmargin="0" leftmargin="0" LANGUAGE=javascript onload="return SetIndex('<%if queryDomain <> "" then Response.Write queryDomain else Response.Write Session("MachArrayDomain")%>')">
<form method="post" name="frmNetBrowser" onSubmit="OnSubmit();">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="#66ff33"><IMG border=0 height=28 src="..\images\netiqlogo.gif" width=58></td>
        <td width="540" height="17" align="middle" bgcolor="#66ff33">Machine
          Browser</td>
      </tr>
    </table>
<P>&nbsp; Domain:&nbsp;&nbsp; <select id="DmnSelect" size="1" name="DmnSelect" style="HEIGHT: 22px; LEFT: 78px; TOP: 51px; WIDTH: 146px" LANGUAGE=javascript onchange="return QueryMachines()" tabIndex=0>
    <option></option>
    <% 		
		GetDomains "", username, password, machine, database
	%>
</select>&nbsp;&nbsp;&nbsp;&nbsp;</P>
<P>&nbsp; Machines:</P>


<P>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; 
<select id="MachSelect" size="1" name="MachSelect" multiple style="HEIGHT: 190px; WIDTH: 210px" tabIndex=1>
<%if queryDomain <> "" then
	GetMachines "", username, password, machine, database, queryDomain
  else
	LoadStoredDomain "", username, password, machine, database
  end if
%>
</select> </P>
  <P>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; * Machine already exist in database.</P>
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
</form>
</body>
</html>
