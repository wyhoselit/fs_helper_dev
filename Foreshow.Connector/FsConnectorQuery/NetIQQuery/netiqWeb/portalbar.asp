<%
function CreateSpaces(n)
	dim i
	for i = 1 to n
		Response.write "&nbsp;"
	Next
End function
%>

<STYLE TYPE="text/css">
.VeryLarge
{
	FONT-FAMILY: Verdana, Arial;
	font-size: larger;
	font-style: italic;
}
.BoldLink
{
	FONT-FAMILY: Verdana, Arial;
	color: purple;
	font-size: larger;
	font-style: italic;
}
.Bold
{
	FONT-FAMILY: Verdana, Arial;
	font-size: smaller;
	font-style: italic;
	font-weight: bold;

}
.RegularLink
{
	font-size: smaller;
	color: purple
}
</STYLE>

<TABLE BORDER=0 CELLPADDING=1 CELLSPACING=0>
<TR>
<TD>
<IMG src="images/qlogo2.gif"></IMG>
</TD>
</TR>
<TR>
<TD>


<TABLE CELLBORDER=0 CELLPADDING=0 CELLSPACING=0 BGCOLOR=lightgrey WIDTH=100%>
<TR>
<TD class=VeryLarge colspan=2>QuickFind:
</TD>
</TR>
<TR>
<TD colspan=2>
<INPUT TYPE="text" SIZE=22></INPUT>
</TD>
<TR>
<TD>
for:
</TD>
<TD><select style="width=100%">
<option>Choose a criterion</option>
</select>
</TD>
</TR>
<TR>
<TD>
in:
</TD>
<TD> <select>
<option>Choose a repository</option>
</TD>
</TR>
<TR>
<TD class=BoldLink colspan=2 align=right>
go!
</TD>
</TR>
</TABLE>

</TD>
</TR>
<TR>
<TD>


<TABLE BGCOLOR=lightgrey width=100%>
<TR>
<TD class=VeryLarge>
Report Binders:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository A Binder
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository B Binder
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository C Binder
</TD>
</TR>
<TR>
<TD>
</TD>
</TR>
<TR>
<TD class=VeryLarge>
Event Shortcuts
</TD>
</TR>
<TR>
<TD class=Bold>
<%CreateSpaces(2)%>Repository A:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Agora Severe
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Any Exchange
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>All Open
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>This Week
</TD>
<TR>
<TD class=Bold>
<%CreateSpaces(2)%>Repository B:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Last 2 Hours
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Agora Severe
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Any Exchange
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>This Week
</TD>
</TR>
<TR>
<TD>
</TD>
</TR>
<TR>
<TD class=VeryLarge>
My Shortcuts
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>NetIQ Homepage
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>MS Knowledge Base
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Product Updates
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Tech Support
</TD>
</TR>

</TABLE>


</TD>
</TR>
</TABLE>