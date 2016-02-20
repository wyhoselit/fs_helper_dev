<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
szQuery = "SELECT c.name FROM CustomActionSchedule c order by c.id"
Set recordset = GetUncachedRecordset(szQuery)
do while not recordset.EOF
	Response.write DELIMITER & recordset("Name") & DELIMITER
    recordset.MoveNext()
'	if not recordset.EOF Then
'		Response.write " "
'	End if
loop
%>