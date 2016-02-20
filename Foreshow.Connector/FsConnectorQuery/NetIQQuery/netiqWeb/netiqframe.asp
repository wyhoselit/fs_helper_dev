<!-- #include File=Resources.inc -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------
%>


<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'-------------------------------------------------------------------------------
' Purpose:  Kills the Connection & Session Objects for the machinelist
' Inputs:   None
' Returns:	Nothing (Sets session info associated with view)
'-------------------------------------------------------------------------------
Function ResetView()			
End Function


'-------------------------------------------------------------------------------
' Purpose:  Sets the current view session information
' Inputs:   strViewName - text name of the view
' Returns:	Nothing (Sets session info associated with view)
'-------------------------------------------------------------------------------
Function SetCurrentView(strViewName)
	
	'ENG193537 [Diwakar]: Exit function is the view name contains ';'. Avoid SQL injection
	if len(vbTextCompare) > 0 and InStr(1,strViewName,";", vbTextCompare) > 0 then
		exit function
		
	Session("currentViewName") = strViewName	

	Set QDB = Server.CreateObject("ADODB.Connection")
	QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
	QDB.CommandTimeout = Session("QDB_CommandTimeout")
	QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
'Response.write(Session("QDB_ConnectionString"))
	Set cmdTemp = Server.CreateObject("ADODB.Command")
	cmdTemp.CommandTimeout = Session("QDB_CommandTimeout")		
	sql = "Select Name, RootObjID, ViewID from Views where Name='" & strViewName & "'"	
	set rs = qdb.execute(sql)

	v = rs.getrows(100)
	Session("currentViewID") = v(2,0)
	Session("rootID") = v(1,0)	' resets the machine view if we were previously in a group

	Session("topLevel_currentViewID") = CLng(v(2,0))
	Session("topLevel_rootID") = CLng(v(1,0))
	Session("Context") = 1

	' reset the current page variables for all views
	Session("rsdf1Job_AbsolutePage") = 1
	Session("rsmachineObject_AbsolutePage") = 1
	Session("rsgraphmanDataHeader_AbsolutePage") = 1
	Session("rseventEvent_AbsolutePage") = 1
	Session("ExpandedEventID") = -1

	rs.close	
	qdb.close	

	' must clear this session variable so that the page
	' will regenerate a recordset
	ResetView
	NetIQMenuNav = "navmenu.asp"
		
	
End Function
</SCRIPT>

<%
NavMenu = "navmenu.asp"
TopPane = "optionspane.asp" 

If Not IsEmpty(Request("DataAction")) Then
	SetCurrentView(Trim(Request("DataAction")))
end if
%>

<HTML>
<HEAD>

<%
szTitle = "<TITLE>" & SC_NETIQ_APPMANAGER_OPERATOR_WEB_CONSOLE
if Session("LicenseExpiration") > -1 Then
	szTitle = szTitle & " (" & SC_EVALUATION & ")"
End if
szTitle = szTitle & " " & SC_ON & " \\" & Session("QDB_RuntimeMachineName") & "\" & Session("QDB_RuntimeDatabase") & " (" & Session("QDB_RuntimeUserName") & ")</TITLE>"
Response.Write szTitle
%>

</HEAD>

<FRAMESET FRAMEBORDER="0" BORDER=NO FRAMESPACING="0" ROWS="30,*" > 
	<FRAME MARGINWIDTH="0" MARGINHEIGHT="0" SRC=<%=TopPane%> NAME="NetIQMarquee"  SCROLLING="no">   
    <FRAME MARGINWIDTH="6" MARGINHEIGHT="8" SRC=<%=Session("MainPage")%> NAME="NetIQBody" BASE TARGET="_SELF" > 
</FRAMESET> 

<%
	Session("MainPage") = "machineList.asp"
%>
<NOFRAMES>

<BODY BGCOLOR=BLACK>

<P>
<b>NetIQ Appmanager</b>
<P>
Your browser does not support frames. You must use a frame-capable browser, such as Microsoft <a href="/ie/">Internet Explorer version 3.0 or higher</A><IMG SRC="/sitebuilder/graphics/leave-site.gif" WIDTH="17" HEIGHT="11" BORDER="0" ALT="">.
<P>
<HR>
<P>

</BODY>
</NOFRAMES>
</FRAMESET>
</HTML>

