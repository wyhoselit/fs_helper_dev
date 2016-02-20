<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
'### Copyright (c) 1995, 1996, 1997, 1998 NetIQ Corporation.  
'### All rights reserved.
'###
'### ksvalue.asp
'###
' This is probably close enough to ksvalue that we can remove it
' This really can be removed

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties(appObject)
	set KSParameters = KSProperties.Parameters
	Response.write(DELIMITER & KSParameters.Description & DELIMITER)
	parmCount = KSParameters.Count
	for i = 0 to parmCount - 1
		Response.write DELIMITER & KSParameters.Message(i) & DELIMITER & DELIMITER & KSParameters.Value(i)
		Response.write(DELIMITER & DELIMITER & KSParameters.Units(i) & DELIMITER)
		Response.write(" " & KSParameters.Type(i))
		Response.write(" " & KSParameters.MinValue(i))
		Response.write(" " & KSParameters.MaxValue(i))
		Response.write(" " & DELIMITER & KSParameters.LegalCharacters(i) & DELIMITER)
		Response.write(" " & KSParameters.MaxSize(i))
		Response.write(" " & KSParameters.IsPassword(i))
		Response.write(" ")
	next
	AppObject.Logoff
%>