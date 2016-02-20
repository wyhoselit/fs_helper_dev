<!-- #include File=..\Resources.inc -->
<!-- #include File=..\HelpContext.inc -->
<!-- #include File=..\netiqole.inc-->
<%
if CInt(Session("loginStatus")) = 1 Then
else
'    Response.Redirect "../autologoff.htm"
'Response.write("loginStatus: "&Session("loginStatus"))
End if
%>
<!-- #include File=ChartHeader.inc -->

<%
Session("Context") = HELP_GRAPHS
Session("debug") = 1
Set appObject = createAppObject()
'timezone = Application("timezone")
timezone = -appObject.misc.GetTimeZone()
'summer_time = netiqole_appmanager.misc.GetSummerTime()
summer_time = appObject.misc.GetSummerTIme()
'dst = netiqole_appmanager.misc.GetDST()
dst = appObject.misc.GetDST()
appObject.LogOff
Set appObject = Nothing
%>

<%
if (Session("java_plugin")) Then
%>

<!--"CONVERTED_APPLET"-->
<!-- CONVERTER VERSION 1.0 -->
<OBJECT classid="clsid:8AD9C840-044E-11D1-B3E9-00805F499D93"
WIDTH="100%" HEIGHT="90%" codebase=codebase="http://java.sun.com/products/plugin/1.2.2/jinstall-1_2_2-win.cab#Version=1,2,2,0">
<PARAM NAME = CODE VALUE=com.netiq.Chart.ChartView.class>
<PARAM NAME = CODEBASE VALUE = ../java/1.02 >
<PARAM NAME = ARCHIVE VALUE=chartview.jar>
<PARAM NAME = type VALUE="application/x-java-applet;version=1.1">
<PARAM NAME = "asp_path" VALUE ="chart">
<PARAM NAME = "graph_refreshrate" VALUE =<%=Session("graph_refreshrate")%>>
<PARAM NAME = "timezone" VALUE =<%=timezone%>>
<PARAM NAME = "summer_time" value="<%=summer_time%>">
<PARAM NAME = "connection_string" VALUE="">
<PARAM NAME = debug VALUE =<%=Session("debug")%>>
<COMMENT>
<EMBED type="application/x-java-applet;version=1.2.2" java_CODE=com/netiq.Chart.ChartView.class java_CODEBASE = ../java/1.02 java_ARCHIVE=chartview.jar WIDTH=630 HEIGHT=400 asp_path = "chart" graph_refreshrate = <%=Session("graph_refreshrate")%> timezone = <%=timezone%> summer_time = <%=summer_time%> connection_string = "" debug = <%=Session("debug")%>  pluginspage="http://java.sun.com/products/plugin/1.2.2/plugin-install.html"><NOEMBED></COMMENT>
</NOEMBED></EMBED>
</OBJECT>

<!--
<APPLET  CODEBASE = ../java/1.02 >
<PARAM NAME = "asp_path" VALUE ="chart">
<PARAM NAME = "graph_refreshrate" VALUE =<%Session("graph_refreshrate")%>>
<PARAM NAME = "timezone" VALUE =<%=timezone%>>
<PARAM NAME = debug VALUE =<%=Session("debug")%>>
archive=chartview.jar code=com.netiq.Chart.ChartView.class WIDTH="100%" HEIGHT="90%"

</APPLET>
-->
<!--"END_CONVERTED_APPLET"-->

<%
else
%>
<APPLET CODEBASE=../java/1.02 archive=chartview.jar code=com.netiq.Chart.ChartView.class WIDTH="100%" HEIGHT="90%">
<PARAM NAME = "asp_path" VALUE ="chart">
<PARAM NAME = "graph_refreshrate" VALUE =<%=Session("graph_refreshrate")%>>
<PARAM NAME = "timezone" VALUE =<%=timezone%>>
<PARAM NAME = "summer_time" value="<%=summer_time%>">
<PARAM NAME = "connection_string" VALUE="">
<PARAM NAME = debug VALUE =<%=Session("debug")%>>
</APPLET>

<%
End if
%>