<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
	
<%
' 7/24/99 - This file is no longer used.  Use noactionks.asp and actionks.asp instead.

'if (Len(Session("QDB_ConnectionString")) = 0) then
'	Session("QDB_ConnectionString") = Request("connectionString")
'end if
set appObject = createAppObject
set ksObject = AppObject.KS
kpidIndex = ksObject.Fields.IndexFromName("KPID")
nameIndex = ksObject.Fields.IndexFromName("Name")
commentIndex = ksObject.Fields.IndexFromName("Comment")
ksObject.SortIndex = nameIndex
rowcount = ksObject.count
ksObject.MoveFirst
for i = 1 to rowcount
        Response.write(ksObject.GetField(kpidIndex) & " ")
	Response.write(DELIMITER & ksObject.GetField(nameIndex) & DELIMITER & " ")
	Response.write(DELIMITER & ksObject.GetField(commentIndex) & DELIMITER & " ")
	ksObject.MoveNext
next
%>




