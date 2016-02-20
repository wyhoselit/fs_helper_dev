<%
' Use this file to allow administrators 
' to specify a hard-coded machine and repository
' to log into.

Name = "sa"				' default SQL user name, such as "sa"
Computer = "quoc"			' Computer name containing NetIQ repository
Repository = "QDB"			' NetIQ repository name, such as "QDB"
%>

<%
Session("SingleRepository") = true
Session("QDB_RuntimeUserName") = Name
Session("QDB_RuntimeMachineName") = Computer
Session("QDB_RuntimeDatabase") = Repository
Response.Redirect("login.asp")
%>