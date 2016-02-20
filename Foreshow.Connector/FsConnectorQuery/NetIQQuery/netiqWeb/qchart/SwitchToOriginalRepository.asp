<!-- #include file="../adofunctions.inc" -->
<!-- #include file="../sqlquery.inc" -->
<!-- #include file="../cachedrecordset.inc" -->
<!-- #include file="../genericfunctions.inc" -->
<!-- #include file="../netiqole.inc" -->
<!-- #include file="../xml.inc" -->

<%
Function ProcessRequests()
	Dim szRequestedServer, szRequestedRepository
	szServer = Session("OriginalQDB_MachineName")
	szRepository = Session("OriginalQDB_RuntimeDatabase")
	SwitchRepositoryFast szServer, szRepository
End Function

ProcessRequests()
%>