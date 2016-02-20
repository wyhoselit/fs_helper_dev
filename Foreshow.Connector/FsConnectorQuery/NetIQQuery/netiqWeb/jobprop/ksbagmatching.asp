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

' assume that we're dealing with a ks bag
' return DELIMITER objectName DELIMITER DELIMTER objectName DELIMITER 

kpid = Request("kpid")
memberKSIndex = Request("MemberKSIndex") ' The ordinal number of the member ks

Set appObject = CreateAppObject()
Set ksObject = createKSObject(appObject)
numMemberKSs = KSObject.ParseKSBag()
machineCount = GetMachineCount
for i = 0 to machineCount - 1
'Response.write memberKSIndex
    Set ksMatching = KSObject.MemberMatching(memberKSIndex)
'Response.write "matchingCount: "&ksMatching.Count
'        Response.write ksObject.MemberName(memberKSIndex)
    numMatchedObject = ksMatching.CountMultiMachs(0)
'    Response.write numMatchedObject
    for j  = 0 to numMatchedObject - 1
        szObject = ksMatching.GetObjectNameMultiMachs(j, i)
	Response.write DELIMITER & szObject & DELIMITER
    Next
next

%>

