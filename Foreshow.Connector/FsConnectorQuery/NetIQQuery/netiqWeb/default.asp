
<% 
	Response.CacheControl = "Private" 
	Response.Buffer = false
	Response.Expires = 0 
	Session("bAMReports") = false
	Response.Redirect "login.asp"
%>
<HTML>
<META HTTP-EQUIV="Refresh" Content="0; URL=login.asp"> 
<SPAN STYLE="text-align: left; font-size: 10pt">
<br>
NetIQ AppManager Operator Web Console <br>
Version 7.2<br>
&copy; 1995-2008 NetIQ Corporation, all rights reserved.<br>
<br>
<b>Loading Operator Web Console...</b><br>	
</SPAN>
