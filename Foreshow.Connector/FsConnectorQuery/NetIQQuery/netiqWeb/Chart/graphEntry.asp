<%
'-------------------------------------------------------------------------------
' NetIQ AppManager WebConsole
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

if (Len(Session("QDB_ConnectionString")) = 0) then
	Session("QDB_ConnectionString") = Request("connectionString")
end if
%>

<% 
DataID = Request("DataID")
UTCTime = Request("UTCTime")
'DataID = 239
%>

<% 
Set QDB = Server.CreateObject("ADODB.Connection")
    QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
    QDB.CommandTimeout = Session("QDB_CommandTimeout")
'QDB.Open connectionString, "sa", "" 
QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
SQLQuery = "SELECT Value, Time, Detailshort, Detaillong FROM Data WHERE DataID = " & DataID & " AND Time > " & UTCTime & " order by Time"
Set record = QDB.execute(SQLQuery)
do while not record.EOF
%>

<%=record("Time")&" "%> 
<%=record("Value")&" "%>
<%
detailshort = record("Detailshort")
detaillong = record("Detaillong")
Response.write("|")
if (isNull(detailshort)) then
    detail = detaillong
else
    detail = detailshort
End if
if (not isNull(detail)) Then
    detail = Replace (detail, chr(10), chr(11))
    detail = Replace (detail, chr(13), chr(12))
	detail = replace(detail, "\", "\\")
end if
Response.write(detail)
Response.write("| ")
%>

    
  
<%'=record("Detailshort")%>

<% 
record.MoveNext
loop
record.close
Set record = nothing
Set QDB = nothing
%>