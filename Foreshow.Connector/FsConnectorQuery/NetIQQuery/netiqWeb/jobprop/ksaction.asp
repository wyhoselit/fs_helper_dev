<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->


<%
'### Copyright (c) 1995, 1996, 1997, 1998 NetIQ Corporation.  
'### All rights reserved.
'###
'### ksaction.asp
'###

'if (Len(Session("QDB_ConnectionString")) = 0) then
'	Session("QDB_ConnectionString") = Request("connectionString")
'end if

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties(appObject)
	set KSActions = KSProperties.Actions
'	Response.write("|" & KSActions.Description & "|")
	actionCount = KSActions.Count
	for i = 0 to actionCount - 1
'		Response.write "|" & KSActions.Message(i) & "| |" & KSActions.Value(i) & "| " & KSActions.IsMCLocalAction(i)
	next
	' ### LOGOFF OF THE QDB
	AppObject.Logoff
	Response.write DELIMITER & "PlaceHolder description" & DELIMITER & " " & DELIMITER & "PlaceHolder Message" & DELIMITER & "	" & DELIMITER & "PlaceHolder value" & DELIMITER & " 0"
%>
