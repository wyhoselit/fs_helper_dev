<!-- #include file="../adofunctions.inc" -->
<!-- #include file="../sqlquery.inc" -->
<!-- #include file="../cachedrecordset.inc" -->
<!-- #include file="../genericfunctions.inc" -->
<!-- #include file="../netiqole.inc" -->
<!-- #include file="../xml.inc" -->

<%
Function ProcessRequests()
	szServer = Trim(Request("Server"))
	szRepository = Trim(Request("Repository"))
	SwitchRepositoryFast szServer, szRepository
End Function

ProcessRequests()
%>