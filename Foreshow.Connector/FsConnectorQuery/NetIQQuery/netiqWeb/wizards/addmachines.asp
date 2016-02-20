<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------
%>

<SCRIPT LANGUAGE="VBScript" RUNAT=Server>

'-------------------------------------------------------------------------------
' Purpose:  remove newlines inside a string
' Inputs:   string
' Returns:	string without newlines
'-------------------------------------------------------------------------------
Function StripNewlines(ByVal machnames)
	StripNewlines = Replace(machnames, vbNewline, "")
End Function

'-------------------------------------------------------------------------------
' Purpose:  Add machine to database
' Inputs:   debugging, username, password, machine, database, machinenames, discoverNT
' Returns:	Nothing
'-------------------------------------------------------------------------------
Sub AddMachines(ByVal debugging, ByVal username, ByVal password, ByVal machine, ByVal database, ByVal machine_names, ByVal discoverNT, ByVal parentObjID)   
	
	Dim str, last, max, newmachine, colIndex, KSfound
	str = machine_names
	last = 1
	max = Len(str)
	KSfound = false
	
	' ### CREATE NETIQOLE OBJECT
	Set AppObject = CreateObject("NETIQOLE.APPMANAGER")

	' ### ATTEMPT TO LOGON ON TO THE QDB	
	Response.Write "<BR>Connecting to QDB..."
	AppObject.Logon machine, database, username, password
	
	if not AppObject.Error then
		' ### SETUP ENHANCED DEBUGGING INFORMATION IN THE OBJECT
		If Len(debugging) > 0 then
			AppObject.Debugging = debugging
		end If
		
		Set MachObject = AppObject.Machines
		Set KSObject   = AppObject.KS
		
		'### SEEK TO THE RECORD AND FIND KS
		KSObject.MoveFirst
		colIndex = KSObject.Fields.IndexFromName("Name")
		KSObject.Search colIndex, "Discovery_NT"
		if not KSObject.Error then
			KSfound = true
		end if
		
		do while last <> 0 'LOOP UNTIL OUT OF TOKENS
			
			'### FIND FIRST POSITION WITH A COMMA
			last = InStr(1, str, ",", 1) 
			if last = 0 then
			    newmachine = str
			else
			    newmachine = Trim(Mid(str, 1, last - 1))
			end if
			
			'### REMOVE FIRST TOKEN AND COMMA FROM STR
			str = Right(str, max - last) 
			max = Len(str)
	    
			'### CHECK IF MACHINE ALREADY EXISTS IN DATABASE
			if Len(LTrim(newmachine)) > 0 then						
				Response.write "<BR>Adding machine '" & newmachine & "'"
				MachObject.SetFilter 2, Trim(newmachine), ""
				MachObject.MoveFirst

				' ### DID WE FIND OUR TARGET
				rowCount = MachObject.Count
				if rowCount > 0 then
					Response.Write "<BR>Result: Machine already exist."
				else
					
					'### ADD NEW MACHINE TO DATABASE
                                        MachObject.AddServer Trim(newmachine), parentObjID
					if MachObject.Error then
						Response.Write "<BR>Result: Could not add machine."
					else
						Response.Write "<BR>Result: Machine added successfully."
						
						'### DO AUTO DISCOVER NT IF SPECIFIED
						if discoverNT = "ON" and KSfound then
							Set KSProperties = KSObject.Parse(Trim(newmachine))
							newJobID = KSProperties.CreateNewJob()
							if KSObject.Error then
								Response.Write "Discovery_NT: Could not create new job."
							else
								Response.Write "Discovery_NT: Job #" & newJobID & " created on computer: " & newmachine & "."
							end if
							Set KSProperties = Nothing					
						end if
					end if
				end if
			end if
		loop
		
		Set KSObject     = Nothing
		Set MachObject   = Nothing				
	else		
		Response.Write "<BR>Error: Database Connection Failed!"
	end if
	
	' ### LOGOFF OF THE QDB
	Response.Write "<BR>Logging off the QDB..."
	AppObject.Logoff		
	Set AppObject    = Nothing
				
End Sub



</SCRIPT>

<HTML>
<HEAD>
<TITLE>ADDMACHINES.ASP</TITLE>
</HEAD>
<BODY bgcolor="#ffff99" onload="cmdOK.focus();">
<table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="#66ff33"><IMG border=0 height=28 src="..\images\netiqlogo.gif" width=58></td>
        <td width="540" height="17" align="middle" bgcolor="#66ff33">Status Screen</td>
      </tr>
</table>
<%
dim machine_names, username, database, debugFlag
machine_names = Trim(Request.Form("txtMachines"))

'### Extract the parameters from the command-line
machine     = Session("QDB_RuntimeMachineName")
username    = Session("QDB_RuntimeUserName")
database    = Session("QDB_RuntimeDatabase")
password    = Session("QDB_RuntimePassWord")
parentobjid = Session("rootID")
autoDiscNT  = Request.Form("chkAutoDiscNT")

if ltrim(machine_names) <> "" then
	machine_names = StripNewlines(machine_names)
	Response.Write "Machine Names: " & machine_names
	Response.Write "<BR>"
        Call AddMachines(debugFlag, username, password, machine, database, machine_names, autoDiscNT, parentobjid)
else
	Response.Write "No machine names entered."
end if
%>
<p><input type="button" value="OK" align="middle" name="cmdOK" onclick="self.close();" width="100"></p>
</BODY>
</HTML>
