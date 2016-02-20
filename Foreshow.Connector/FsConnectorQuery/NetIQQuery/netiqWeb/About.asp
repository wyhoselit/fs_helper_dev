<!-- #include File=Resources.inc -->
<!-- #include File=HelpContext.inc -->
<!-- #include File=netiqole.inc -->

<%

Session("Context") = HELP_ABOUT 

Function UTCToDate(utcTime)	
	if len(utcTime) > 0 then
		Set appObject = createAppObject
		dtemp = appObject.misc.UTCtoDate(utcTime)
		appObject.LogOff
		Set appObject = Nothing			
'		dtemp = netiqole_appmanager.misc.UTCtoDate(utcTime)
		dt = FormatDateTime(dtemp, vbLongDate)
		retValue = dt
	else
		retValue = Server.HTMLEncode("<None>")
	end if
	UTCToDate = retValue
End Function
%>
<!DOCTYPE HTML PUBLIC "-//IETF//DTD HTML//EN">
<html>

<head>
<meta name="GENERATOR" content="Microsoft FrontPage 2.0">
<title><%=SC_ABOUT%></title>
</head>

<!--<BASEFONT FACE="Tahoma, Arial, Helvetica, sans-serif">-->
<body bgcolor="#FFFFFF" text="#000000" link="#000066" vlink="#666666" topmargin="0" leftmargin="0">

<p align="center">
<% if Session("LicenseExpiration") > -1 Then %>
<font size = -1>
<%=SC_EXPIRES_ON%>&nbsp;<%=UTCToDate(Session("LicenseExpiration"))%>
</font>
<% End if %>
<br>
<img src="images\animnetiq.gif" width="537" height="334"> </p>
<CENTER><B><%=SC_VERSION%></B>
<BR>
<BR>
<font size=1 face="Arial, Helvetica">
<%=SC_COPYRIGHT%>
</font>
<hr><P>
<CENTER>
<FONT COLOR="BLACK" SIZE=+1>
<%=SC_FOR_MORE_INFORMATION%> <B><A HREF=<%=SC_REGISTRATION_URL%> target=_top><%=SC_REGISTER_ONLINE%></A></B>.
<BR>
<BR> 
<%=SC_PLEASE_EMAIL%> <B>: <A HREF="mailto:support@netiq.com">support@netiq.com</A></B> <BR>
<%=SC_OR_CALL%>&nbsp;<B>(408) 330-7000</B>&nbsp;<%=SC_BETWEEN_THE_HOURS_OF%><BR>
<%=SC_SUPPORT_HOURS%><BR>
</B> <P></font>
</CENTER>

</body>
</html>

