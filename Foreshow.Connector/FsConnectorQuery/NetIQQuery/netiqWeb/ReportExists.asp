<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->

<%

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

Function ProcessRequests()
	szBaseURL = MakeBaseURL
	szRelativeURL = Trim(Request("szURL"))
	nPos = InStr(szRelativeURL, "/")		
	nLen = Len(szRelativeURL)
	szTargetURL = Right(szRelativeURL, nLen-nPos)		
	szURL = szBaseURL & szTargetURL
	nStatus = 0
	'szURL = "netiq.com"
	set oXMLHTTP = Server.CreateObject("Microsoft.XMLHTTP")
	On Error Resume Next
		oXMLHTTP.Open "GET", szURL, false
	'If Err.Number <> 0 Then

	oXMLHTTP.setRequestHeader "Cache-Control","no-cache"
	oXMLHTTP.send
	nStatus = oXMLHTTP.status
	set oXMLHTTP = Nothing
	
	'If nStatus <> 200 Then
	'	 errorStr = "SC_REPORT_NO_LONGER_EXISTS"
	'End if
		
	g_IEBrowser = IsIEBrowser()
	'should never be called with IE
	If g_IEBrowser Then  'its a Microsoft Browser
		Response.End
	Else 'assume Netscape
	%>
	<SCRIPT LANGUAGE="javascript">		
	var nStatus;
		nStatus = <%=nStatus%>;
//alert("nStatus=" + nStatus);
		window.top.Respond(nStatus);
	</SCRIPT>
	<%
		Response.end
	End if
End Function

ProcessRequests
%>