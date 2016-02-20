<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager WebConsole
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

' return "0" if this isn't a ks bag
' return "1" KPID DELIMITER kpname DELIMITER KPID DELIMTER KPNAME DELIMITER  ... if it is a bag

kpid = Request("kpid")

Set appObject = CreateAppObject()
Set ksObject = createKSObject(appObject)
if ksObject.IsKSBag Then
Response.write "1 "
nMemberKSCount = ksObject.ParseKSBag()
'Response.write nMemberKSCount
for i = 0 to nMemberKSCount - 1
Response.write DELIMITER & ksObject.MemberName(i) & DELIMITER
Response.write DELIMITER & ksObject.MemberDesc(i) & DELIMITER
next
else
Response.write "0"
End if

%>

