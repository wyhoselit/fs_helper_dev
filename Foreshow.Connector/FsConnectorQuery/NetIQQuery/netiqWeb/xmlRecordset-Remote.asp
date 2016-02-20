<%@ LANGUAGE="VBScript" %>

<!-- #include File="adofunctions.inc"-->
<!-- %include File="sqlquery.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- %include File="cachedrecordset.inc" -->
<!-- %include File="GenericFunctions.inc" -->

<%
Dim varInit
varInit = Request.Form

szQuery = Request("Query")


Dim AppObject
set AppObject = CreateObject("NETIQOLE.APPMANAGER")
AppObject.Component = LICENSE_COMPONENT_NORMAL_WEB_CONSOLE

Dim recordset
Set recordset = AppObject.ProcessEx( varInit, szQuery )


If recordset Is Nothing Then
	Response.Write "No Recordset" & chr(10)
Else
	Dim objStm
	Dim lCount
	Set objStm = CreateObject("ADODB.Stream")
	recordset.Save objStm, adPersistXML
	strXML = objStm.ReadText
	objStm.Close
	Set objStm = Nothing
	Response.write strXml
	recordset.Close
End if

Set recordset = Nothing
%>







