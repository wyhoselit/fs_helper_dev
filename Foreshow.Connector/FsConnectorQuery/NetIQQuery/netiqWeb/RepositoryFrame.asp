<!-- #include File="Resources.inc" -->

<%
Dim szUser, g_szRows
'Response.write Session("MainPage")
'Response.end
if Len(Session("MainPage")) = 0 Then
	Session("MainPage") = "ComputerList.asp"
End if
szUser = Session("QDB_RuntimeUserName")
if Session("NTAuthentication") = True Then
	Set oNetwork = CreateObject("WScript.Network")
	szUser = oNetwork.UserName
	Session("szUser") = szUser
	Set oNetwork = Nothing
End if
szTitle = SC_NETIQ_APPMANAGER_OPERATOR_WEB_CONSOLE & " " & SC_ON & " \\" & Session("QDB_RuntimeMachineName") & "\" & Session("QDB_RuntimeDatabase") & " (" & szUser & ")"
if Session("HideTopMenu") = True Then
	g_szRows = "0, *, 0"
else
	g_szRows = "88, *, 0"
End if
%>
<TITLE>
<%=szTitle%>
</TITLE>
<SCRIPT>
var g_szRequest, g_szServer, g_szRepository, g_szInput, g_nValue, g_mode, g_bQuerying, g_clientFrame;
InitVars();

function InitVars()
{
	//g_Exist = false;
	g_szRequest = "";
	g_szServer = "";
	g_szRepository = "";
	g_szInput = "";
	g_nValue = "";
	g_mode = "";
	g_bQuerying = false;
	g_clientFrame = 0; //topwindow=0, bottom=1
}


function Respond(szValue)
{
	if (g_bQuerying)
	{
//alert("Respond");
		g_nValue = parseInt(szValue);
//alert("szValue=" + szValue);
		if (g_clientFrame == 0) //topwindow
			window.topwindow.RespondTop(g_mode, g_szServer, g_szRepository, g_szInput, g_nValue);
		if (g_clientFrame == 1)  //bottom
			window.bottom.RespondBottom(g_mode, g_nValue, g_szInput);			
		if (g_clientFrame == 2) //EventListFrame or JobListFrame
			window.bottom.frames[0].RespondBottom(g_mode, g_nValue, g_szInput);
		if (g_clientFrame == 3) //EventDetailsFrame or JobDetailsFrame
			window.bottom.frames[1].RespondBottom(g_mode, g_nValue, g_szInput);
		if (g_clientFrame == 4)  //ReportTree.asp
		{	
			window.bottom.contents.Respond(g_nValue, g_szInput);			
			//alert(szValue);
		}
		InitVars();
	}
}
function ProcessExistQuery(clientFrame, mode, szRequest, szServer, szRepository, szInput)
{
	InitVars();
	g_bQuerying = true;
	g_szRequest = szRequest;
	g_mode = mode;
	g_szServer = szServer;
	g_szRepository = szRepository;
	g_szInput = szInput;
	g_clientFrame = clientFrame;
//alert("ProcessExistQuery="+szRequest);
	window.queryframe.location.replace(szRequest);
}
</SCRIPT>
<FRAMESET FRAMEBORDER="0" BORDER="YES" FRAMESPACING="0" ROWS="<%=g_szRows%>">
<FRAME NAME="topwindow" MARGINWIDTH="0" MARGINHEIGHT="0" SRC="topmenu.asp"
FRAMEBORDER="no" NORESIZE SCROLLING="no" TITLE="<%=SC_NAVIGATIONAL_FRAME%>">
<FRAME NAME="bottom" MARGINWIDTH="12" MARGINHEIGHT="0" SRC="<%=Session("MainPage")%>" TITLE="<%=SC_CONTENTS_FRAME%>">
<FRAME NAME="queryframe" MARGINWIDTH="0" MARGINHEIGHT="0"></FRAME>
</FRAMESET>