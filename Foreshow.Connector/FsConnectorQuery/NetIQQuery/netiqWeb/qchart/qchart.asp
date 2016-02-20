<!-- #include File="../HelpContext.inc" -->
<%
If Len (Session("QDB_RuntimeMachineName")) = 0 Then
	Session("QDB_RuntimeMachineName") = "sjcnguyenq03"
	Session("QDB_RuntimeUserName") = "sa"
	Session("QDB_RuntimeDatabase") = "QDB"
	Session("QDB_RuntimePassword") = ""
	Session("HostQDB_RuntimeMachineName") = Session("QDB_RuntimeMachineName")
	Session("HostQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
	Session("CurrentQDB_MachineName") = Session("QDB_RuntimeMachineName")
	Session("CurrentQDB_RuntimeDatabase") = Session("QDB_RuntimeDatabase")
	connectionString = "Provider=SQLOLEDB;User ID=" & g_szUser & ";Password=" & g_szPassword & ";Data Source=" & g_szComputer & ";Initial Catalog=" & g_szDatabase
	Session("QDB_ConnectionString") = connectionString
	Session("HostQDB_ConnectionString") = connectionString
	Session("NTAuthentication") = False
connectionString = "Provider=SQLOLEDB;User ID=" & Session("QDB_RuntimeUserName") & ";Password=" & Session("QDB_RuntimePassword") & ";Data Source=" & Session("QDB_RuntimeMachineName") & ";Initial Catalog=" & Session("QDB_RuntimeDatabase")
Session("QDB_ConnectionString") = connectionString
Session("HostQDB_ConnectionString") = connectionString


End if

Session("HelpContext") = HELP_JAVA_CHART
' These will be restored later when the chart exits
Session("OriginalQDB_MachineName") = Session("CurrentQDB_MachineName")
Session("OriginalQDB_RuntimeDatabase") = Session("CurrentQDB_RuntimeDatabase")

'g_szJars = "../java/QChart.jar,dom4j-full.jar"
g_szJars = "../java/QChart.jar,../java/dom4j-full.jar"
%>
<HEAD>
<SCRIPT language="javascript">
function onUnload()
{
// Restore the original QDB
// hmm. this isn't working fast enough, but will serve as a backup just in case
// user switches while java is querying a remote repository
// symptom: computers, events and jobs will appear from the remote repository
// until next refresh
	window.top.queryframe.location = "SwitchRepository.asp?Server=<%=Session("CurrentQDB_MachineName")%>&Repository=<%=Session("CurrentQDB_RuntimeDatabase")%>";
}
</SCRIPT>
</HEAD>
<BODY onUnload="onUnload()" LEFTMARGIN="0" TOPMARGIN="0" MARGINWIDTH="0" MARGINHEIGHT="0">
	      <!--"CONVERTED_APPLET"-->
<!-- HTML CONVERTER -->
<OBJECT 
    classid="clsid:8AD9C840-044E-11D1-B3E9-00805F499D93"
    WIDTH = 100% HEIGHT = 100%  
    codebase="http://java.sun.com/products/plugin/autodl/jinstall-1_4_2-windows-i586.cab#Version=1,4,2,0">
    <PARAM NAME = CODE VALUE = com.netiq.QChart.QChart.class >
<PARAM NAME = ARCHIVE VALUE = <%=g_szJars%> >

    <PARAM NAME="type" VALUE="application/x-java-applet;version=1.4.2">
    <PARAM NAME="scriptable" VALUE="false">
    <PARAM NAME = model VALUE =models/HyaluronicAcid.xyz>

    <COMMENT>
	<EMBED 
            type="application/x-java-applet;version=1.4.2" 
            CODE = com.netiq.QChart.QChart.class
            ARCHIVE = <%=g_szJars%>
            WIDTH = 100%
            HEIGHT = 100% 
            model = models/HyaluronicAcid.xyz 
	    scriptable=false 
	    pluginspage="http://java.sun.com/products/plugin/index.html#download">
	        <NOEMBED>
		
		</NOEMBED>
	</EMBED>
    </COMMENT>
</OBJECT>

<!--
<APPLET CODE = com.netiq.QChart.QChart.class ARCHIVE = <%=g_szJars%> WIDTH = 100% HEIGHT = 100%>
<PARAM NAME = model VALUE =models/HyaluronicAcid.xyz>


</APPLET>
-->


<!--"END_CONVERTED_APPLET"-->

</BODY>