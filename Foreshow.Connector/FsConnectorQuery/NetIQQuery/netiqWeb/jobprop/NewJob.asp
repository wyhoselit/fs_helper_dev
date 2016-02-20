<!-- #include File=..\Resources.inc -->
<!-- #include File=..\HelpContext.inc -->

<%
	Session("Context") = HELP_NEW_JOB 
%>

<!---------------------------- Heading Section ------------------------------->
<BODY BGCOLOR=White>

<% Response.Write "<FORM ACTION=../jobAction.asp METHOD=""POST"">" %>
<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
	<TR>
		<TH NOWRAP BGCOLOR=<%=Session("headingBgColor")%> ALIGN=Left>
			<FONT COLOR="#FFFFFF" SIZE=6>&nbsp;<%=SC_NEW_JOB%></FONT>						
		</TH>
		
		<TD BGCOLOR=<%=Session("headingBgColor")%> VALIGN=Middle ALIGN=Right WIDTH=100%>
			<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
			&nbsp;<INPUT TYPE="SUBMIT" NAME="DataAction" VALUE="<%=SC_JOBS_LIST%>">&nbsp;			
		</TD>
   </TR></TABLE>
</FORM>


	
<%
'Session("java_plugin") = True
Session("debug") = 1
%>

<%
if Session("java_plugin") Then
%>

<!--"CONVERTED_APPLET"-->
<!-- CONVERTER VERSION 1.0 -->
<OBJECT classid="clsid:8AD9C840-044E-11D1-B3E9-00805F499D93"
WIDTH = 500 HEIGHT = 450  codebase="http://java.sun.com/products/plugin/1.2/jinstall-12-win32.cab#Version=1,2,0,0">
<PARAM NAME = CODE VALUE = com.netiq.jobs.NewJob >
<PARAM NAME = CODEBASE VALUE = ../java/1.02 >
<PARAM NAME = ARCHIVE VALUE = Jobs.jar >
<PARAM NAME="type" VALUE="application/x-java-applet;version=1.2">
<PARAM NAME = asp_path VALUE =jobprop>
<PARAM NAME = "connection_string" VALUE="">
<PARAM NAME = debug VALUE =<%=Session("debug")%>>
<COMMENT>
<EMBED type="application/x-java-applet;version=1.2" java_CODE = com.netiq.jobs.NewJob java_CODEBASE = ../java/1.02 java_ARCHIVE = Jobs.jar WIDTH = 500 HEIGHT = 450  asp_path = jobprop connection_string="" debug=<%=Session("debug")%> pluginspage="http://java.sun.com/products/plugin/1.2/plugin-install.html"><NOEMBED></COMMENT>

</NOEMBED></EMBED>
</OBJECT>

<!--
<APPLET  CODE = com.netiq.jobs.NewJob CODEBASE = ../java/1.02 ARCHIVE = Jobs.jar WIDTH = 500 HEIGHT = 450 >
<PARAM NAME = asp_path VALUE =jobprop>
<PARAM NAME = debug VALUE =<%=Session("debug")%>>


</APPLET>
-->
<!--"END_CONVERTED_APPLET"-->

<%
else
%>
&nbsp;
<APPLET  CODE = com.netiq.jobs.NewJob CODEBASE = ../java/1.02 ARCHIVE=Jobs.jar WIDTH = 500 HEIGHT = 450 >
<PARAM NAME = asp_path VALUE =jobprop>
<PARAM NAME = "connection_string" VALUE="">
<PARAM NAME = debug VALUE =<%=Session("debug")%>>
</APPLET>
<%
End if
%>
</BODY>