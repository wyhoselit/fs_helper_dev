<%
	Response.CacheControl = "Private" 
	Response.Buffer = FALSE
	Response.Expires = 0 

	Session("bAMReports") = true
'	Session("ReportBinder_Grouping") = 4	
%>

<HTML>
<META HTTP-EQUIV="Refresh" Content="0; URL=reportbinder.asp"> 


<SPAN STYLE="text-align: left; font-size: 10pt">
<br>
NetIQ AppManager Report Viewer <br>
Version 7.2<br>
Copyright &copy; 1995-2008 NetIQ Corporation<br>
<br>
<b>Loading Report Viewer...</b><br>	
</SPAN>