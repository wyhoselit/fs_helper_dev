<%
Dim g_szStartingPage, g_szHideTopMenu, g_szHidePortalMenu, g_szUser, g_szPassword, g_szServer, g_szRepository, g_szUseNTAuthentication

Function ProcessRequests
	g_szStartingPage = Request("STARTINGPAGE")
	g_szHideTopMenu = Request("HIDETOPMENU")
	g_szHidePortalMenu = Request("HIDEPORTALMENU")
	g_szUser = Request("USER")
	g_szPassword = Request("PASSWORD")
	g_szServer = Request("SERVER")
	g_szRepository = Request("REPOSITORY")
	g_szUseNTAuthentication = Request("USENTAUTHENTICATION")
End Function

ProcessRequests

'Response.write "<BR>WebPage: " & g_szWebPage
'Response.write "<BR>User: " & g_szUser
'Response.write "<BR>Password: " & g_szPassword
'Response.write "<BR>Server: " & g_szServer
'Response.write "<BR>Repository: " & g_szRepository
'Response.write "<BR>StartingPage: " & g_szStartingPage
'Application.lock
Session("UserName") = g_szUser
Session("PassWord") = g_szPassword
Session("Machine") = g_szServer
Session("Repository") = g_szRepository
Session("autologin") = True
Session("MainPage") = g_szStartingPage
if g_szHideTopMenu = "1" Then
	Session("HideTopMenu") = True
else
	Session("HideTopMenu") = False
End if
if g_szHidePortalMenu = "1" Then
	Session("HidePortalMenu") = True
Else
	Session("HidePortalMenu") = False
End if
Session("UseNTAuthentication") = g_szUseNTAuthentication
Response.write Session("MainPage")
'Response.write "MainPage: " & g_szStartingPage
'Response.end
'Application.unlock
Response.redirect "LoginHandler.asp"


%>