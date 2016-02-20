<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
' This is used to select the MC proxy for actions
szQuery = "SELECT o.Name from Object o where o.TypeID=2 AND o.Status&0x10000=0 AND o.Status&0x08000000=0"
Set recordset = GetUncachedRecordset(szQuery)
do while not recordset.EOF
%>
"<%=recordset("Name")%>" 
<%
    recordset.MoveNext()
loop
%>