<!-- #include File="Resources.inc" -->
<!-- #include File="GenericFunctions.inc" -->
<!-- #include File="HelpContext.inc" -->
<%
Dim g_nChartPersisted, g_IEBrowser

' Detect browser info
strUA = Request.ServerVariables("HTTP_USER_AGENT")
If InStr(strUA, "MSIE") Then  'its a Microsoft Browser
	g_IEBrowser = TRUE
Else 'assume Netscape
	g_IEBrowser = FALSE
End if

Function ProcessRequests()
	g_nChartPersisted = Request("ChartPersisted")
	RetrieveDefaultReportGrouping
End Function

'CheckLoginStatus
Session("MainPage") = "ReportBinder.asp"
Session("HelpContext") = HELP_REPORTS
ProcessRequests()

Function GetBaseDOSPath()
	strURL = Request.ServerVariables("URL")	
	strDOSPart = Server.MapPath(strURL)		
	nPos = InStrRev(strDOSPart, "\")	
	strPathPart = Left(strDOSPart, nPos)		' strip off the filename			
	GetBaseDOSPath = strPathPart
End Function

Function RetrieveDefaultReportGrouping()

	if Len(Session("ReportBinder_Grouping")) > 0 Then
		Exit Function
	End if
' Try retrieving from a file
'				Const REPORT_GROUPING_FILE = "ReportGrouping.xml"
'				Set oDocument = CreateObject("MSXML.DOMDocument")
'				bSuccess = oDocument.Load(GetBaseDOSPath & REPORT_GROUPING_FILE)
'				if (bSuccess = true) Then
'					nReportGrouping = oDocument.selectSingleNode("ReportGrouping").nodeTypedValue
'				End if 
' Try retrieving from a cookie
	nReportGrouping = Request.Cookies("ReportBinder_Grouping")
	if Len(nReportGrouping) = 0 Then
' By default, group by datasource
		nReportGrouping = 4
	End if
	Session("ReportBinder_Grouping") = nReportGrouping		
End Function

%>
<html>

<head>
<link MEDIA="print,screen" rel=Stylesheet href=".\shared\tree.css">

<title></title>
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<SCRIPT LANGUAGE="JavaScript">
<%
if Len(g_nChartPersisted) = 0 Then
%>
//window.location = "<%=Request.ServerVariables("URL")%>?ChartPersisted=1"
<%
End if
%>
</SCRIPT>
</head>

<frameset MARGINWIDTH="0" MARGINHEIGHT="0" 
LEFTMARGIN="0" TOPMARGIN="0" FRAMESPACING="0" BORDER="1" rows="0,28,*">
  <frame MARGINWIDTH="0" MARGINHEIGHT="0" 
LEFTMARGIN="0" TOPMARGIN="0" BORDER="0" FRAMEBORDER="no" name="top" scrolling="no" noresize="false" target="contents" src="ReportBinder_Top.htm">
<FRAME MARGINWIDTH="0" MARGINHEIGHT="0" LEFTMARGIN="0" 
TOPMARGIN="0" BORDER="0" FRAMEBORDER="0" SCROLLING="no" NORESIZE="false" 
SRC="Reportpanebar.asp" NAME="fraPaneBar" 
PADDING="0">
  <frameset id="thirdframe" MARGINWIDTH="0" MARGINHEIGHT="0" LEFTMARGIN="0" 
TOPMARGIN="0" FRAMESPACING="6" BORDER="1" FRAMEBORDER="1" cols="157,*">
<% if g_IEBrowser Then
%>
    <frame style="BORDER-RIGHT: #000000 1px solid; BORDER-TOP: #000000 1px solid" 
MARGINWIDTH="0" MARGINHEIGHT="0" LEFTMARGIN="0" TOPMARGIN="0" BORDER="0" 
FRAMEBORDER="0" SCROLLING="auto" BORDER="1" name="contents" target="main" src="reporttree.asp">
<% else
%>
<frame style="BORDER-RIGHT: #000000 1px solid; BORDER-TOP: #000000 1px solid" 
MARGINWIDTH="0" MARGINHEIGHT="0" LEFTMARGIN="0" TOPMARGIN="0" BORDER="0" 
FRAMEBORDER="yes" BORDERCOLOR="#000000" SCROLLING="auto" BORDER="1" name="contents" target="main" src="reporttree.asp">
<% end if
%>
    <frame style="BORDER-LEFT: #000000 2px groove; BORDER-TOP: #000000 1px solid" 
MARGINWIDTH="5" MARGINHEIGHT="5" LEFTMARGIN="0" TOPMARGIN="0" BORDER="0" FRAMEBORDER="no" SCROLLING="YES" BORDERCOLOR="#000000" name="main" 
src="ReportBlank.asp">


  </frameset>
  <noframes>
  <body>

  <p>This page uses frames, but your browser doesn't support them.</p>

  </body>
  </noframes>
</frameset>

</html>
