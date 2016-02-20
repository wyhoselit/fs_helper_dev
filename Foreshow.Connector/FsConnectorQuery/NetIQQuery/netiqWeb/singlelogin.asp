<%
' This logon page configures the SQL Server login, repository
' server, and repository name. In Microsoft Internet Explorer, 
' the user must specify the password of the SQL Server login
' account to start an Operator Web Console session. 
' Depending on the authentication methods your IIS administrator 
' has enabled for the NetIQ resource, the user may be prompted 
' for their Windows NT domain and user name (for example,
' netiq/bob smith), and password. For more information, contact
' your IIS administrator or see your IIS documentation. This page 
' is not supported in Netscape Navigator.

Name = "user_name"		' User name of the SQL Server 
				' login account used to access 
				' the AppManager repository

Computer = "server_name"	' Windows NT name of the server
				' where the AppManager repository
				' is installed

Repository = "repository_name"	' Name of the AppManager 
				' repository
%>

<%
Session("SingleRepository") = true
Session("QDB_RuntimeUserName") = Name
Session("QDB_RuntimeMachineName") = Computer
Session("QDB_RuntimeDatabase") = Repository
Response.Redirect("login.asp")
%>