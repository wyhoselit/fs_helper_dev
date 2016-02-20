<!-- #include File="GenericFunctions.inc" -->
<%
' Used by the XMP AppManager part to verify login information
Dim g_bSuccess
Function ProcessRequests()
	Set oDocument = Server.CreateObject("MSXML.DOMDocument")
	oDocument.Load(Request)
	Set oLoginNode = oDocument.selectSingleNode("LOGIN")
	szUser = oLoginNode.selectSingleNode("USER").nodeTypedValue
	szPassword = oLoginNode.selectSingleNode("PASSWORD").nodeTypedValue
	szServer = oLoginNode.selectSingleNode("SERVER").nodeTypedValue
	szRepository = oLoginNode.selectSingleNode("REPOSITORY").nodeTypedValue
	szUseNTAuthentication = oLoginNode.selectSingleNode("USENTAUTHENTICATION").nodeTypedValue
	g_bSuccess = VerifyConnection(szUser, szPassword, szServer, szRepository, szUseNTAuthentication)
End Function

ProcessRequests()
%>
<SUCCESS>
<%=g_bSuccess%>
</SUCCESS>