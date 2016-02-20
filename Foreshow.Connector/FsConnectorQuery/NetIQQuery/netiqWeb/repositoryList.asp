<%
Function DisplaySummary(szViewName, nServers, nJobs, nEvents, nStatus)
%>
<TABLE CELLSPACING=0>
<TR>
<TD align="CENTER">
<image src="images/mac-ani.gif">
</TD>
</TR>
<TR>
<TD>
<TABLE width=100% BORDER=0 CELLSPACING=0>
<TD bgcolor=#ff3333 h4>
<image src="shim.gif" height=8 width=<%=nStatus%>>
</TD>
<TD bgcolor=#cccccc>
<image src="shim.gif" height=8 width=<%=100-nStatus%>>
</td>
</TR>
</TABLE>
</TD>
<TR>
<TD align="CENTER" bgcolor="#205050"><a href="blah"><FONT
COLOR="#ffffff"><%=szViewName%></font><a></TD>
</TR>
<TR><TD>
<TABLE BGCOLOR="#fafae6" BORDER=0>
<TR>
<TD align="LEFT" NOWRAP><a href="blah"><%=nServers%> discovered servers</a></TD>
</TR>
<TR>
<TD align="LEFT" NOWRAP><a href="blah"><%=nJobs%> running jobs</a></td>
</TR>
<TR>
<TD align="LEFT" NOWRAP><a href="blah"><%=nEvents%> open events</a></td>
</TR>
</TABLE>
</TD>
</TR>
</TABLE>
<%
End Function
%>
	
<HTML>
<HEAD>
<STYLE TYPE="text/css">
A:link
{
color:#fffff5;
}
</STYLE>
</HEAD>
<BODY>
<TABLE WIDTH=100%>
<TR>
<TD>
<image src="images/th_netiq.jpg"></image>
</TD>
<TD NOWRAP>
<a href="blah"><b>Customize</b></a>
&nbsp;|&nbsp;&nbsp;<a href="blah"><b>Reports</b></a>
</TD>
<td align=right NOWRAP>
<a href="blah"><b>Help</b></a>
&nbsp;|&nbsp;&nbsp;<a href="blah"><b>About</b></a>
&nbsp;|&nbsp;&nbsp;<a href="blah"><b>Log out</b></a>
</td>
</TABLE>
<TABLE CELLSPACING=10 name="tab">
<%for j = 1 to 1%>
<TR>
<%
for i = 1 to 1
%>
<td>
<%DisplaySummary "\\quoc\QDB\Master", 100, 52, 78, 78%>
</td>
<td>
<%DisplaySummary "\\quoc\QDB\Exch", 14, 20, 8, 8%>
</td>
<td>
<%DisplaySummary "\\hchin\QDB\Exch", 16, 22, 8, 15%>
</td>

<%
next
%>
</TR>
<%
next
%>
</TABLE>
<TABLE>
<TR>
<TD>
<image src="pie.gif"/>
</TD>
<TD>
<image src="eventlist-small.gif"/>
</TD>
</TR>
</TABLE>
</BODY>
</HTML>

