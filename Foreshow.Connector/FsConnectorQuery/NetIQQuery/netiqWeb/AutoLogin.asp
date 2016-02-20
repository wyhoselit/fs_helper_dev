<%
' This logon page automatically connects the AppManager Operator
' Web Console user to the repository using the SQL Server login,
' password, repository server, and repository name specified here.
' Depending on the authentication methods your IIS administrator 
' has enabled for the NetIQ resource, the user may be prompted 
' for their Windows NT domain and user name (for example,
' netiq/bob smith), and password. For more information, contact
' your IIS administrator or see your IIS documentation.
' This page is supported in Microsoft Internet Explorer and
' Netscape Navigator.

Name = "sa"		' User name of the SQL Server 
				' login account used to access
				' the AppManager repository 

Password = ""	' Password of the SQL Server 
				' login account used to access 
				' the AppManager repository

Computer = "nodoubt"	' Windows NT name of the server 
				' where the AppManager repository 
				' is installed

Repository = "QDB"	' Name of the AppManager 
				' repository

NTAuthentication = 1	' Set to 1 if using NT Authentication, 0 otherwise
%>

<%
Session("autologin") = true
Session("UserName") = Name
Session("Password") = Password
Session("Machine") = Computer
Session("Repository") = Repository
Session("UseNTAuthentication") = NTAuthentication
Response.Redirect("loginhandler.asp")
%>