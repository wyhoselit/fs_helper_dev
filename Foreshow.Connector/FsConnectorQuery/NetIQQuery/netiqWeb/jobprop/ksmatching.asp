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
if (Len(Session("QDB_ConnectionString")) = 0) then
	Session("QDB_ConnectionString") = Request("connectionString")
end if

'parameters are:
'kpid, machine, MemberKS

MemberKS = Request("MemberKS")
set appObject = CreateAppObject()
Set ksObject = createKSObject(appObject)
if ksObject.IsKSBag Then
numMemberKSs = KSObject.ParseKSBag()
machineCount = GetMachineCount
' there should only be 1
for i = 0 to numMemberKSs - 1
szMemberKS = ksObject.MemberName(i)
if szMemberKS = MemberKS Then
Set ksMatching = KSObject.MemberMatching(i)
numMatchedObject = ksMatching.CountMultiMachs(0)
for j = 0 to numMatchedObject - 1
szObject = ksMatching.getObjectNameMultiMachs(j, 0)
Response.write DELIMITER & szObject & DELIMITER
Next
End if
next
Else
Set KSProperties = CreateProperties(appObject)
set KSMatching = KSProperties.Matching
	matchingCount = KSMatching.Count
	for i = 0 to matchingCount-1
		Response.write(KSMatching.GetObjectId(i) & " ")
		Response.write(DELIMITER & KSMatching.GetObjectName(i) & DELIMITER & " ")
	next
End if	
AppObject.Logoff
%>
