<HEAD>
	<META HTTP-EQUIV="Refresh" Content="10;URL=sessummary.asp">
</HEAD>
<%
' Seskin: fill out these parameters to log into the QDB
userName = "sa"
passWord = ""
machine = "quoc"
database = "QDB"

Const adUseClient = 3
strConnection = "DRIVER={SQL Server};SERVER=" & machine & ";UID=" & userName & ";PWD=" & passWord & ";APP=WebConsole;LANGUAGE=us_english;DATABASE=" & database
Set connection = Server.CreateObject("ADODB.Connection")
connection.Open strConnection
szQuery = "SELECT SUM(C1EventCount), SUM(C2EventCount), SUM(C3EventCount), SUM(C4EventCount) from Object"
Set recordSet = Server.CreateObject("ADODB.RecordSet")
recordSet.cursorLocation = adUseClient
recordSet.Open szQuery, connection 
Set recordSet.ActiveConnection = Nothing
connection.Close
%>
<TABLE CELLSPACING=1 CELLPADDING=1 BORDER=1 WIDTH=100%>
	<TR>
		<TD BGCOLOR=#FFFFCC NOWRAP>
		<img src=images\sev-red.gif></img>&nbsp
		Severe: &nbsp<%=recordSet(0)%>
		</TD>
		<TD BGCOLOR=#FFFFCC NOWRAP>
		<img src=images\sev-yellow.gif></img>&nbsp
		Warning: &nbsp<%=recordSet(1)%>
		</TD>
		<TD BGCOLOR=#FFFFCC NOWRAP>
		<img src=images\sev-blue.gif></img>&nbsp
		Informational: &nbsp<%=recordSet(2)%> 
		</TD>
		<TD BGCOLOR=#FFFFCC NOWRAP>
		<img src=images\sev-magenta.gif></img>&nbsp
		Diagnostic: &nbsp<%=recordSet(3)%>
		</TD>
	</TR>
</TABLE>
<BR>
<CENTER>
<a target = "_parent" href="autologin.asp">Click here for more info</a>
</CENTER>
