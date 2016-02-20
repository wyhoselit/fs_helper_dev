<!-- #include File="Resources.inc" -->

<%
	Response.CacheControl = "Private"
	Response.Buffer = FALSE
	Response.Expires = 0
' expire in a year
	response.cookies("ReportBinder_Grouping").Expires = date + 365
	Response.Cookies("ReportBinder_Grouping") = Session("ReportBinder_Grouping")
%>

<SCRIPT RUNAT="SERVER" LANGUAGE="VBScript">
</SCRIPT>

<html>
<head>
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<title>Report Binder</title>
<style>
.folder
{
    COLOR: black;
    FONT-FAMILY: arial;
    FONT-SIZE: xsmall;
    FONT-WEIGHT: normal;
    MARGIN-LEFT: 0px;
    MARGIN-RIGHT: 0px;
    MARGIN-TOP: 0px
}

</style>
</head>


<BODY bgColor=#ffffff leftMargin=5 text=#000000 topMargin=5 MARGINWIDTH="2" MARGINHEIGHT="0">
<NOBR>
<SCRIPT LANGUAGE="JavaScript" src="js/foldernavexplorer.js">
</SCRIPT>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

	Function MakeBaseURL()
		Dim serverName, bHTTPs

		serverName = Request.ServerVariables("SERVER_NAME")
		bHTTPS = Request.ServerVariables("HTTPS")
		strProtocol = "HTTP://"
		If UCase(bHTTPS) = UCase("On") Then
			strProtocol = "HTTPS://"
		End If

		' Get the sub-folder part
		Dim strPart
		strPart = ""
		strURL = Request.ServerVariables("URL")
		nPos = InStrRev(strURL, "/")
		strPart = Left(strURL, nPos)

		MakeBaseURL = strProtocol & serverName & strPart
	End Function

	Function GetBaseDOSPath()
		strURL = Request.ServerVariables("URL")
		strDOSPart = Server.MapPath(strURL)
		nPos = InStrRev(strDOSPart, "\")
		strPathPart = Left(strDOSPart, nPos)		' strip off the filename
		GetBaseDOSPath = strPathPart
	End Function

	'======================================================
	' Dynamically find all reports and render a DHTML tree

	Dim layoutObj
	Set layoutObj = CreateObject("AMLAYOUT.Layout")

	' ### Setup the layout object
	layoutObj.GenerateEndTags = false
	layoutObj.BufferedMode = true
	layoutObj.GenerateHeaderTemplate = false
	layoutObj.EmbedStyleSheet = false

	Set BinderObj = layoutObj.Binder
	BinderObj.DefaultFolderIcon = ".\images\tree\foldericon.gif"
	BinderObj.DefaultItemIcon = ".\images\tree\htmlicon.gif"
	BinderObj.RootImage = ".\images\tree\topopen.gif"
	BinderObj.TargetFrame = "main"
	BinderObj.ImagePath = "./images/tree/"

	BinderObj.OnlyAddReportsWithData = true
	BinderObj.GenerateBinderOutputFile = false
	BinderObj.RootText = SC_REPORTS
	BinderObj.GroupingType = Session("ReportBinder_Grouping")

	' ### Setup the translation paths
	'ENG222120 - Reports not displayed by Web Console on one machine installations
	BinderObj.URLBaseMapping = "/Report"
	strDOSPath = Server.MapPath("/Report")
	BinderObj.SearchPath = strDOSPath
	BinderObj.DOSBaseMapping = strDOSPath

	BinderObj.BuildBinder
	Set xmlDOC = BinderObj.GetXMLBinder()

	' ### Generate a DHTML tree from the binder
	layoutobj.BeginReport ""
	Set TreeObject = layoutObj.TreeGenerator
	TreeObject.CheckURLValidity = true
	TreeObject.ParseXMLBinder(xmlDOC)
	TreeObject.Attach
	layoutObj.EndReport

	' ### Dump the output to the clients browser
	Response.Write layoutObj.Buffer
</SCRIPT>
</BODY>

<HEAD>
<META HTTP-EQUIV="PRAGMA" CONTENT="NO-CACHE">
</HEAD>
<SCRIPT LANGUAGE="JavaScript" src="js/general.js"></SCRIPT>
<SCRIPT LANGUAGE="JavaScript">

function Respond(nStatus, szURL)
{
//alert("reporttree:respond");
	if (nStatus != 200)
	{
		alert("<%=SC_REPORT_NO_LONGER_EXISTS%>");
		window.location = new String(window.location);
		return;
	}
	window.parent.main.location.replace(szURL);

}

function ShowURLIfItExists(szURL)
{

	var oXMLHTTP, oDate;
	var nStatus, nPos, sDate;
//		oXMLHTTP = new ActiveXObject("Microsoft.XMLHTTP");
	// We need this date in URL to avoid stupid caching issues Microsoft XMLHTTP has.
    oDate = new Date();
    sDate = oDate.toUTCString();
	nPos = szURL.indexOf("?");
	if (nPos == -1)
	{
		szURL = szURL + "?";
	}
	else
	{
		szURL = szURL + "&"
	}
	szURL = szURL + sDate;
//alert(oXMLHTTP);
//alert(szURL);
//alert(window.location.pathname);

	//code fork
	if (IsIE())
	{
		try {
			oXMLHTTP = new ActiveXObject("Microsoft.XMLHTTP");
			oXMLHTTP.Open("GET", szURL, false);
			oXMLHTTP.setRequestHeader("Cache-Control","no-cache");
		   	oXMLHTTP.send();
			nStatus = oXMLHTTP.status;
			oXMLHTTP = null;
			if (nStatus != 200)
			{
				alert("<%=SC_REPORT_NO_LONGER_EXISTS%>");
				window.location = new String(window.location);
				return;
			}
		} catch (e) {}
		window.parent.main.location = szURL;
	}
	else
	{
		szRequest = "ReportExists.asp?szURL=" + szURL;
		window.top.ProcessExistQuery(4, 0, szRequest, "", "", szURL);
	}
}

</SCRIPT>

<BODY bgColor=#ffffff leftMargin=5 text=#000000 topMargin=5 MARGINWIDTH="2" MARGINHEIGHT="0">
<NOBR>
<SCRIPT LANGUAGE="JavaScript" src="js/foldernavexplorer.js">
</SCRIPT>



<SCRIPT RUNAT="SERVER" LANGUAGE="VBScript">
    response.Buffer  = False
</SCRIPT>


</html>

