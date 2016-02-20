<!-- #include File="Resources.inc" -->
<!-- #include File="HelpContext.inc" -->
<% 
	Session("HelpContext") = HELP_GRAPHS
%>
	
<HTML>
<HEAD>
<TITLE><%=SC_COMPONENT_DOWNLOAD%></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
</HEAD>



<!--the is the main table:-->
	
	
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
  <TR> 
    <TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead1" HEIGHT="28"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" COLSPAN="2"> <B CLASS="white"><%=SC_COMPONENT_TO_DOWNLOAD%></B> </TD>
    <TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" width="268"> <B CLASS="white"><%=SC_RUNS_ON%></B> </TD>
    <TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" width="57"><NOBR> <B CLASS="white"><%=SC_28_8K%></B> 
    </TD>
    <TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" width="41"><NOBR> <B CLASS="white"><%=SC_56K%></B> 
    </TD>
    <TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" width="105"><NOBR> <B CLASS="white"><%=SC_ISDN_128K%></B> </TD>
    <TD WIDTH="9" CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
  </TR>
  <TR> 
    <TD class="normrow" width="10"></TD>
    <TD class="normrow" VALIGN="middle" WIDTH="32" ALIGN="left"><a href="download\NetIQAMChartComponent.exe"><img src="images/netiqicon2.gif" border="0" ></a></TD>
    <TD class="normrow" width="263"><a href="download\NetIQAMChartComponent.exe"><b><%=SC_APPMANAGER_CHART_COMPONENT_V_1_0%></b> 
      </a></TD>
    <TD class="normrow" width="11"></TD>
    <TD class="normrow" width="268"><b><%=SC_WINDOWS_95_98_NT_2000_SERVER%></b> </TD>
    <TD class="normrow" width="11"></TD>
    <TD class="normrow" ALIGN="right" width="57"><b><%=SC_11_MIN%></b></TD>
    <TD class="normrow" width="11"></TD>
    <TD class="normrow" ALIGN="right" width="41"><b><%=SC_6_MIN%></b></TD>
    <TD class="normrow" width="11"></TD>
    <TD class="normrow" ALIGN="right" width="105"><b><%=SC_2_MIN%></b></TD>
    <TD class="normrow" width="9"></TD>
  </TR>
  <TR> 
    <TD WIDTH="10" ALIGN="left" VALIGN="bottom" CLASS="tablehead1" HEIGHT="28"><img src="Images/c_bl_bl.gif" width="6" height="8"></TD>
    <TD CLASS="tablehead1" VALIGN="middle" COLSPAN="10"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
    <TD WIDTH="9" CLASS="tablehead1" VALIGN="bottom" ALIGN="right"><img src="Images/c_bl_br.gif" width="6" height="8"></TD>
  </TR>
</TABLE>
<br>
<table width="98%" border="0" align="center">
  <tr>
    <td>
	<b><%=SC_INSTALLATION_NOTE0%></b><br>
	<%=SC_INSTALLATION_NOTE1%><br>
	<br>
	<%=SC_INSTALLATION_STEP0%>
	<ol>
		<li><%=SC_INSTALLATION_STEP10%><b><%=SC_INSTALLATION_STEP11%></b><%=SC_INSTALLATION_STEP12%></li>
		<li><%=SC_INSTALLATION_STEP20%><b><%=SC_INSTALLATION_STEP21%></b><%=SC_INSTALLATION_STEP22%><b><%=SC_INSTALLATION_STEP23%></b><%=SC_INSTALLATION_STEP24%></li>
		<li><%=SC_INSTALLATION_STEP30%><b><%=SC_INSTALLATION_STEP31%></b><%=SC_INSTALLATION_STEP32%></li>
	</ol>
    </td>
  </tr>
</table>
</HTML>