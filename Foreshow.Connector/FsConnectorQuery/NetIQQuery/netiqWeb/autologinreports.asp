<%
' Use this file to allow users to automatically login 
' to the NetIQ Operator Web Console using default 
' login parameters.  After login in, the Operator Web
' Console will display the event page

Name = "sa"					' SQL user name, such as "sa"
Password = ""				' Password of SQL user
Computer = "quoc"				' Computer name containing NetIQ repository
Repository = "QDB"			' NetIQ repository name, such as "QDB"
NTAuthentication = 1	' Set to 1 if using NT Authentication, 0 otherwise
%>

<%
Session("autologin") = true
Session("UserName") = Name
Session("Password") = Password
Session("Machine") = Computer
Session("Repository") = Repository
Session("MainPage") = "ReportBinder.asp"
Session("UseNTAuthentication") = NTAuthentication
Response.Redirect("loginhandler.asp")
%>



