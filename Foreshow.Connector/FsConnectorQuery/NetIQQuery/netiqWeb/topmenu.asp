<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc"-->
<!--#include File="sqlquery.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="secrights.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="chart_resource.inc"-->

<%
CheckLoginStatus

Dim recordset, szViewOptions, szRepositoryPath, bNeedRefresh, bViewFound, g_bCurrentRepositoryFound
bNeedRefresh = false
bViewFound = false

szRepositoryPath = Request("RepositoryPath")
if Len(szRepositoryPath) > 0 Then
	Dim szServer, szRepository
	bNeedRefresh = True
	ParseRepositoryPath szRepositoryPath, szServer, szRepository
	SwitchRepository szServer, szRepository
'Response.write "switching to " & szServer
'Response.write "current: " & Session("CurrentQDB_MachineName")
End if

szView = Request("View")
szViewID = Request("ViewID")

if Len(szViewID) > 0 Then
	nViewID = CInt(szViewID)
	bNeedRefresh = True
	SwitchViewByID(nViewID)
End if
if Len(szView) > 0 Then
	bNeedRefresh = True
	SwitchView(szView)
End if

' construct the repository combo
g_bCurrentRepositoryFound = false
szRepositoryOptions = szRepositoryOptions & "<OPTION>" & "\\" & Session("HostQDB_RuntimeMachineName") & "\" & Session("HostQDB_RuntimeDatabase") & "</OPTION>"
Set recordset = GetRegisteredQDBRecordset()
while not recordset.EOF
	szSelected = ""
	szKeyName = recordset("KeyName")
	ParseRepositoryKey szKeyName, szServer, szRepository
	if szServer = Session("CurrentQDB_MachineName") and szRepository = Session("CurrentQDB_RuntimeDatabase") Then
		szSelected = " SELECTED "
		g_bCurrentRepositoryFound = true
	End if
	szRepositoryOptions = szRepositoryOptions & "<OPTION" & szSelected & ">" & "\\" & szServer & "\" & szRepository
	recordset.MoveNext
Wend
szRepositoryOptions = szRepositoryOptions & "<OPTION>" & Server.HTMLEncode(SC_CONFIGURE) & "</OPTION>"
recordset.Close
if not g_bCurrentRepositoryFound Then
' if the current repository is the host, then it must have been deleted.  Switch the repository to the host
	If Session("HostQDB_RuntimeMachineName") <> Session("CurrentQDB_MachineName") or Session("HostQDB_RuntimeDatabase") <> Session("CurrentQDB_RuntimeDatabase") Then
		SwitchRepository Session("HostQDB_RuntimeMachineName"), Session("HostQDB_RuntimeDatabase")
		bNeedRefresh = True
	End if
End if

' construct the views combo
' todo: only go against the QDB if in security administration mode
' otherwise, use the session variable containing the allowedViews array

Function AddViewItem(ByVal szView, nViewID)
	Dim szSelected, sz
	if szView = Session("currentViewName") Then
		szSelected = " SELECTED "
	End if
	sz = "<OPTION VALUE=" & nViewID & szSelected & ">" & szView & "</OPTION>"
	AddViewItem = sz
End Function

allowedViewsArray = Session("AllowedViewsArray")

Set recordset = ViewNameFromViewIDRecordset(Session("currentViewID"))
Session("currentViewName") = recordset("Name")
recordset.Close

Set recordset = ViewsRecordset()
'szFirstView = recordset("name")
while not recordset.EOF
	bSecurityAllowed = true
	szView = recordset("Name")
	nViewID = CInt(recordset("ViewID"))
	if IsArray(allowedViewsArray) Then
		if not IsInArray(allowedViewsArray, nViewID) Then
			bSecurityAllowed = false
		End if
	else
	End if
	if bSecurityAllowed Then
		szViewOptions = szViewOptions & AddViewItem(szView, nViewID)
	End if
	recordset.MoveNext
Wend


CloseAppObject()
CloseConnection()
%>

<HTML>
<HEAD>

<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<SCRIPT LANGUAGE="JavaScript" SRC="./js/general.js">
</SCRIPT>

<SCRIPT LANGUAGE="JavaScript">

var g_nSelectedRepositoryIndex;
var g_szColor;

function SwitchColors(szMode)
{
	var szColor;
	if (szMode == g_szColor)
	{
		return;
	}
	g_szColor = szMode;
	if (szMode == "computers")
	{
		szColor = "bl";
		document.getElementById("computersimage").src = "images/h_computers_on.gif";
	}
	if (szMode == "events")
	{
		szColor = "or";
		document.getElementById("eventsimage").src = "images/h_events_on.gif";
	}
	if (szMode == "jobs") 
	{
		szColor = "gr";
		document.getElementById("jobsimage").src = "images/h_jobs_on.gif";
	}
	if (szMode == "graphs")
	{
		szColor = "bl"
		// CRS#15964
		document.getElementById("graphsimage").src = "images/h_chart_on.gif";
	}
	if (szMode == "reports")
	{
		szColor = "gr"
		document.getElementById("reportsimage").src = "images/h_reports_on.gif";
	}
	if (szMode == "preferences")
	{
		szColor = "bl"
		document.getElementById("preferencesimage").src = "images/h_prefs_on.gif"
	}
	document.getElementById("navhead").className = "navhead_" + szColor;
	document.getElementById("portalimage").src = "images/h_portal_" + szColor + ".gif";
	if (szMode != "computers")
	{
		document.getElementById("computersimage").src = "images/h_computers_" + szColor + ".gif";
	}
	if (szMode != "events")
	{
		document.getElementById("eventsimage").src = "images/h_events_" + szColor + ".gif";
	}
	if (szMode != "jobs")
	{
		document.getElementById("jobsimage").src = "images/h_jobs_" + szColor + ".gif";
	}
	if (szMode != "graphs")
	{
		// CRS#15964
		document.getElementById("graphsimage").src = "images/h_chart_" + szColor + ".gif";
	}
	if (szMode != "reports")
	{
		document.getElementById("reportsimage").src = "images/h_reports_" + szColor + ".gif";
	}
	if (szMode != "preferences")
	{
		document.getElementById("preferencesimage").src = "images/h_prefs_" + szColor + ".gif";
	}
	document.getElementById("helpimage").src = "images/h_help_" + szColor + ".gif";
	document.getElementById("logoutimage").src = "images/h_logout_" + szColor + ".gif";
}

function DisableQuickFind()
{	
	if (document.getElementById("blackout0").style.display == "") {
		try{
			document.getElementById("blackout0").style.display = "none";
			document.getElementById("blackout1").style.display = "none";
			document.getElementById("blackout2").style.display = "none";
			document.getElementById("blackout3").style.display = "none";
		}
		catch(e)
		{}
	}
	return true;
}

function EnableQuickFind()
{	
	if (document.getElementById("blackout0").style.display == "none"){
		try{
			document.getElementById("blackout0").style.display = "";
			document.getElementById("blackout1").style.display = "";
			document.getElementById("blackout2").style.display = "";
			document.getElementById("blackout3").style.display = "";
		}
		catch(e)
		{}
	}
	return true;
}

function computers()
{
	window.parent.bottom.location.replace(new String("ComputerList.asp?SRC=TopMenu"));
	EnableQuickFind();
	SwitchColors("computers");
}

function events()
{
	window.parent.bottom.location.replace(new String("ParentEventList.asp?SRC=TopMenu"));
	EnableQuickFind();
	SwitchColors("events");
}

function jobs()
{
	window.parent.bottom.location.replace(new String("ParentJobList.asp?SRC=TopMenu"));
	EnableQuickFind();
	SwitchColors("jobs");
}

function reports()
{
	window.parent.bottom.location.replace(new String("ReportBinder.asp"));
	DisableQuickFind();
	SwitchColors("reports");
}

function preferences()
{
	window.parent.bottom.location.replace(new String("Preferences.asp"));
	EnableQuickFind();
	SwitchColors("preferences");
}

function graphs()
{	
	var isIE = IsIE();
	if (isIE)
	{
		ActiveXGraph();
	}
	else
	{
		JavaGraph();
	}
	DisableQuickFind();
    SwitchColors("graphs");
}

function ActiveXGraph()
{
	var varRSCVerNum;
	var errmsg;
    try
    {
		// Check if Chart Host is installed
        if(document.getElementById("AMVersionChecker1").IsChartInstalled())
        {       
		// Check if Chart Host version matches with Version Checker        
		if(document.getElementById("AMVersionChecker1").IsAMChartHostLatestVersion(errmsg))
		{	
				// Check if RSC is installed
			if(document.getElementById("AMVersionChecker1").IsRSCInstalled())
			{
				varRSCVerNum = document.getElementById("AMVersionChecker1").GetRSCVersion();
				//Only when this condition is TRUE, user would get
                                    //redirected to the chart page!!!
				if(IsAMVersionChecker1.IsRSCLatestVersion(varRSCNum, "1.1.1.0"))
				{
					window.parent.bottom.location.replace(new String("AMChart.asp"));
					DisableQuickFind();
				}
				else
				{
					// If RSC is old version, redirect the page to download page.
					window.parent.bottom.location.replace(new String("download.asp"));
					DisableQuickFind();
				}
			}
			else
			{
				// If RSC is not installed, redirect the page to download page.
				window.parent.bottom.location.replace(new String("download.asp"));
				DisableQuickFind();
			}
		}
		else
		{
						// If AMChartHost is not the latest, redirect the page to download page.
			window.parent.bottom.location.replace(new String("download.asp"));
			DisableQuickFind();
		}
        }else{
		// If ChartHost is not installed, redirect the page to download page.
                window.parent.bottom.location.replace(new String("download.asp"));
                DisableQuickFind();
        }
    } catch (e) 
    {//alert("incatch");
            window.parent.bottom.location.replace(new String("AMChart.asp"));
            DisableQuickFind();
    }
}

function JavaGraph()
{
    window.parent.bottom.location.replace(new String("qchart/qchart.asp"));
}

function help()
{
	openPopupWindow("LaunchHelp.asp", 'help', 'scrollbars=yes, resizable=yes, width=810, height=600');
}

function ShowConfigureRepositoryWindow()
{
    szUrl = 'wizards/wizard_frame.asp';
    szUrl += "?wizard_title="+escape("<%=SC_CONFIGURE_REPOSITORIES%>")+"&wizard_frame1=ConfigureRepositories.asp";
    openPopupWindow(szUrl, 'blah', 'scrollbars=yes, resizable=yes, width=500, height=350'); 
}

function RepositoryChange(repositorySelect)
{
	try
	{
		window.parent.bottom.CloseGlobalWindows();
	} catch (e) {}

	var szConfigure = "<%=SC_CONFIGURE%>";
	//nn6 compliance
	//repositorySelect = window.event.srcElement;
	nIndex = repositorySelect.selectedIndex;
	szRepositoryPath = repositorySelect.options[nIndex].text;
	if (szRepositoryPath == szConfigure) 
	{	
		ShowConfigureRepositoryWindow();
		repositorySelect.selectedIndex = g_nSelectedRepositoryIndex; 
		return;
	}
	document.location.replace("topmenu.asp?RepositoryPath=" + szRepositoryPath);
}

function ViewChange(viewSelect)
{	
	try
	{
		window.parent.bottom.CloseGlobalWindows();
	} catch (e) {}
	try
	{
		//nn6 compliance
		//viewSelect = window.event.srcElement;
		nIndex = viewSelect.selectedIndex;
		szView = viewSelect.options[nIndex].text;
		szViewID = viewSelect.options[nIndex].value;		
//alert(szViewID);
		document.location.replace("topmenu.asp?ViewID=" + szViewID);
	} catch (e) {}
}

function OnLoad()
{
<%
if bNeedRefresh Then
%>
	szLocation = window.parent.bottom.location.pathname;
	if (szLocation.indexOf("ComputerDetailsFrame") > 0)
	{
		szLocation = "ComputerList.asp";
	}
	if (szLocation.indexOf("PortalChildrenEventFrame") > 0)
	{
		szLocation = "PortalChildrenEventFrame.asp";
	}
	else if (szLocation.indexOf("ChildrenEventFrame") > 0)
	{
		szLocation = "ParentEventList.asp?Mode=0";
	}
	if (szLocation.indexOf("ChildrenJobFrame") > 0)
	{
		szLocation = "ParentJobList.asp?Mode=0";
	}
	if (szLocation.indexOf("updateprefs") > 0)
	{
		szLocation = "Preferences.asp";
	}
<%
	If Session("SECRIGHT_CHARTCONSOLE_RUN") = 0 Then
		if Session("MainPage") = "AMChart.asp" Then
			Session("MainPage") = "ComputerList.asp"
		End if
%>
	if (szLocation.indexOf("AMChart.asp") > 0)
	{
		szLocation = "ComputerList.asp";
	}
<%
	End if
%>
	window.parent.bottom.location.replace(new String(szLocation));
<%
End if
%>
	//nn6 compatability
	g_nSelectedRepositoryIndex = document.getElementById("RepositorySelect").selectedIndex;
<%
	select case Session("MainPage")
		case "ComputerList.asp"
			szColor = "computers"
		case "ParentEventList.asp"
			szColor = "events"
		case "PortalChildrenEventFrame.asp"
			szColor = "events"
		case "ChildrenEventFrame.asp"
			szColor = "events"
		case "ParentJobList.asp"
			szColor = "jobs"
		case "ChildrenJobFrame.asp"
			szColor = "jobs"
		case "AMChart.asp"
			szColor = "graphs"
		case "ReportBinder.asp"
			szColor = "reports"
		case "Preferences.asp"
			szColor = "preferences"
	End Select
	if Len(szColor) > 0 Then
%>
	SwitchColors("<%=szColor%>");		
<%
	End if
%>
<%
' if we're coming in from the portal, we may need to disable the combo boxes
	if Session("MainPage") = "AMChart.asp" or Session("MainPage") = "ReportBinder.asp" Then
%>
	DisableQuickFind();
<%
	End if
%>
	
}

function SubmitXMLQueryOld(szQuery, szServer, szRepository)
{
	var szRequest;
	szQuery = xor_str(szQuery);	//ENG193508 [Diwakar]: Encrypt query string
	szQuery = escape(szQuery);
	szQuery = szQuery.replace("+","%2B"); //ENG193508: encode plus sign to hexadecimal to avoid conversion to space in URL query string 
	szRequest = "xmlRecordset.asp";
	szRequest += "?query=" + szQuery;
	if (szServer.length > 0)
	{
		szRequest += "&Server=" + szServer;
	}
	if (szRepository.length > 0)
	{
		szRequest += "&Repository=" + szRepository;
	}
	oXMLDOMDocument.async = false;
	oXMLDOMDocument.src = szRequest;
}

<%
CreateQuickFindHandler
%>

</SCRIPT>
<OBJECT CLASSID="clsid:1B9A6AB0-6D7D-11D4-9B05-00105AA28F52" id=AMVersionChecker1   codebase="download/AppManagerVersionChecker.cab#Version=<%=AMCHART_VERSION%>" VIEWASTEXT>
</OBJECT>

</HEAD>
<BODY MARGINWIDTH="0" MARGINHEIGHT="0" onload="graphs();">
<FORM NAME="quickfind" onsubmit="JavaScript:QuickFind(); return false;">

<!--define the global navigation space:-->
<TABLE WIDTH="100%" CELLSPACING="0" CELLPADDING="4" BORDER="0" HEIGHT="50">
<TR>
<%
' need to determine what page we're on, and change colors accordingly
szPortal = "portal.asp"
if Session("summary") = 1 Then
	szPortal = "summary.asp"
End if
%>
<TD id="navhead" CLASS="navhead_bl" HEIGHT="49" WIDTH="100%">
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0"><TR>
			<TD WIDTH="10%"><A HREF="<%=szPortal%>" TARGET="_parent" TITLE="<%=SC_PORTAL%>"><IMG name="portalimage" id="portalimage" SRC="images/h_portal_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
			<TD WIDTH="10%"><A href="#" TITLE="<%=SC_COMPUTERS%>" class="hotlink" onclick="JavaScript:computers();"><IMG name="computersimage" id="computersimage" SRC="images/h_computers_on.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
			<TD WIDTH="10%"><A href="#" TITLE="<%=SC_EVENTS%>" class="hotlink" onclick="JavaScript:events();"><IMG name="eventsimage" id="eventsimage" SRC="images/h_events_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
			<TD WIDTH="10%"><A href="#" TITLE="<%=SC_JOBS%>" class="hotlink" onclick="JavaScript:jobs();"><IMG name="jobsimage" id="jobsimage" SRC="images/h_jobs_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
<%
szChartStyle = ""
If Session("SECRIGHT_CHARTCONSOLE_RUN") = 0 Then
	szChartStyle = " style=""display=none"""
End if
%>			
			<TD WIDTH="10%"><A TITLE="<%=SC_CHARTS%>" class="hotlink" HREF="#" onclick="JavaScript:graphs();"><IMG name="graphsimage" id="graphsimage" SRC="images/h_chart_bl.gif" BORDER="0" HSPACE="7" VSPACE="0" <%=szChartStyle%>></A></TD>
			<TD WIDTH="10%"><A TITLE="<%=SC_REPORTS%>" class="hotlink" onclick="JavaScript:reports();" HREF="#"><IMG name="reportsimage" id="reportsimage" SRC="images/h_reports_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>			
			<TD WIDTH="50%">&nbsp;</TD>
			<TD WIDTH="10%"><A TITLE="<%=SC_PREFERENCES%>" class="hotlink" HREF="#" onclick="JavaScript:preferences();"><IMG name="preferencesimage" id="preferencesimage" SRC="images/h_prefs_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
			<TD WIDTH="10%"><A TITLE="<%=SC_HELP%>" class="hotlink" HREF="#" onclick="JavaScript:help();"><IMG name="helpimage" id="helpimage" SRC="images/h_help_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
			<TD WIDTH="10%"><A TITLE="<%=SC_LOGOUT%>" class="hotlink" HREF="Login.asp?DataAction=Logoff" TARGET="_top"><IMG name="logoutimage" id="logoutimage" SRC="images/h_logout_bl.gif" BORDER="0" HSPACE="7" VSPACE="0"></A></TD>
		</TR></TABLE>
</TD>		
</TR>
</TABLE>

<!--separator between topmenu and QuickFind table:-->
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0" HEIGHT="1">
<TR><TD></TD></TR></TABLE>

<!--define the QuickFind table:-->
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0" CLASS="quickfind" HEIGHT="30">
	<TR>
		<TD WIDTH="10" CLASS="quickfind" VALIGN="top" ALIGN="left"><IMG SRC="images/c_bk_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6" VALIGN="bottom"></TD>

		<TD CLASS="quickfind" ROWSPAN="2">
			<SPAN id="blackout0">
			<B><LABEL FOR="RepositorySelect"><NOBR><%=SC_REPOSITORY%>:&nbsp;</NOBR></LABEL></B>
			</SPAN>
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2">
			 <SPAN id="blackout1">
			 <SELECT ID="RepositorySelect" NAME="RepositorySelect" onChange="RepositoryChange(this);" VSPACE="4" HSPACE> 
<%=szRepositoryOptions%>
			</SELECT>
			</SPAN>
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="5">
			<IMG SRC="images/clear_dot.gif" BORDER="0" width="5" HEIGHT="5">
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2">
			<SPAN id="blackout2">
			<B><LABEL FOR="ViewSelect"><NOBR><%=SC_VIEW%>:&nbsp;</NOBR></LABEL></B>
			</SPAN>
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2">
			 <SPAN id="blackout3">
			 <SELECT id="ViewSelect" NAME="ViewSelect" onChange="ViewChange(this);" VSPACE="4" HSPACE> 
<%=szViewOptions%>
			</SELECT>
			</SPAN>
		</TD>
		
		
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="100%">
			<IMG SRC="images/clear_dot.gif" BORDER="0">
		</TD>
		
		
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="5">
			<IMG SRC="images/clear_dot.gif" BORDER="0" WIDTH="5" HEIGHT="5">
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2" NOWRAP>
			<B><LABEL FOR="QUICKFIND_VALUE"><%=SC_QUICKFIND%>:&nbsp;</LABEL></B>
		</TD>
	
		
		<TD CLASS="quickfind" ROWSPAN="2">
			<INPUT ID="QUICKFIND_VALUE" TYPE="text" SIZE="13" NAME="findvalue"> 
		</TD>
	
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="5">
			<IMG SRC="images/clear_dot.gif" BORDER="0" WIDTH="5" HEIGHT="5">
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2">
			<SELECT ID="CRITERIA" NAME="findcriteria" VSPACE="4" HSPACE> 
				<OPTION SELECTED><%=SC_SELECT_CRITERION%>
				<OPTION>-----------------
				<OPTION><%=SC_COMPUTER%>
				<OPTION><%=SC_EVENT_ID%>
				<OPTION><%=SC_JOB_ID%>
			</SELECT>
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="5">
			<IMG SRC="images/clear_dot.gif" BORDER="0" WIDTH="5" HEIGHT="26">
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2" VALIGN="middle">
			<INPUT Title="<%=SC_QUICKFIND%>" TYPE="image" SRC="images/gobutton.gif" BORDER="0">
		</TD>
		
		<TD CLASS="quickfind" ROWSPAN="2" WIDTH="2">
			<IMG SRC="images/clear_dot.gif" BORDER="0" WIDTH="2" HEIGHT="5">
		</TD>
		
		
		<TD WIDTH="10" CLASS="quickfind" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bk_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6" VALIGN="top"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" CLASS="quickfind" VALIGN="bottom" ALIGN="left"><IMG SRC="images/c_bk_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6" VALIGN="bottom"></TD>
		<TD WIDTH="10" CLASS="quickfind" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_bk_br.gif" BORDER="0" HEIGHT="8" WIDTH="6" VALIGN="bottom"></TD>
	</TR>
	</TABLE>

	
<SCRIPT LANGUAGE="JavaScript">
OnLoad();
</SCRIPT>
<XML ID="oXMLDOMDocument"></XML>


