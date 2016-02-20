<!-- #include File=Resources.inc -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

 %>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

Function UpdateMonitorVars()
	severe		  = UCase(Trim(Request("C1")))
	warning		  = UCase(Trim(Request("C2")))
	informational = UCase(Trim(Request("C3")))
	diagnostic    = UCase(Trim(Request("C4")))
	
	if severe = "ON" then
		Session("monitor_severe") = TRUE
	else
		Session("monitor_severe") = FALSE
	end if

	if warning = "ON" then
		Session("monitor_warning") = TRUE
	else
		Session("monitor_warning") = FALSE
	end if

	if informational = "ON" then
		session("monitor_informational") = TRUE
	else
		session("monitor_informational") = FALE
	end if

	if diagnostic = "ON" then
		session("monitor_diagnostic") = TRUE
	else
		session("monitor_diagnostic") = FALSE
	end if
				
End Function
</SCRIPT>


<%
If Not IsEmpty(Request("DataAction")) Then
	strDataAction = Trim(Request("DataAction"))
end if

if CInt(Session("loginStatus")) = 0 then
	Response.Redirect "autologoff.htm"
end if


'------------------
' Action handler
'------------------
Select Case strDataAction
	case "Find"
		Session("machineFilterObjID") = Request("Bookmark")
		Session("machineFilterName") = Request("MachineName")
		Set Session("rseventEvent_Recordset") = Nothing		
		Session("rseventEvent_AbsolutePage") = 1
		Session("ExpandedEventID") = -1			
		Response.Redirect "eventList.asp"

	case SC_REQUERY
		UpdateMonitorVars
		Response.Redirect "monitor.asp"

End Select
%>

