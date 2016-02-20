<%
'-------------------------------------------------------------------------------
' NetIQ AppManager WebConsole
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

if (Len(Session("QDB_ConnectionString")) = 0) then
	Session("QDB_ConnectionString") = Request("connectionString")
end if

If (Session("only_show_selected_dataids") = True) Then
    dataIdArray = Split(Session("GraphPersist"), ",")
    if UBound(dataIdArray) > -1 Then
        szCondition = " WHERE 1=0 "
        for i = LBound(dataIdArray) to UBound(dataIdArray)
	   szCondition = szCondition & "or DataID = " & dataIdArray(i) 
	Next
    End if    
End if
%>


<% 
Set QDB = Server.CreateObject("ADODB.Connection")
    QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
    QDB.CommandTimeout = Session("QDB_CommandTimeout")
QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
SQLQuery = "SELECT DataID, JobID, KPName, MachineName, LogLimit, PtCount, Legend, GraphID, StreamID, Interval from DataHeader d" & szCondition
Set recordSet = QDB.execute(SQLQuery)

Do While Not recordSet.EOF
	For i = 0 To recordSet.Fields.count-1
		On Error Resume Next
		blah = CDbl(recordSet(i))
		If (Err.Number = 0) Then
			Response.write(recordSet(i) & " ")
		else
		        szValue = recordSet(i)
			szValue = replace(szValue, "\", "\\")
			Response.write("|" & szValue & "| ")
		End If
	Next
	Response.write(vbNewLine)
	recordSet.MoveNext
Loop
%>

<%
recordSet.Close
Set record = nothing
QDB.Close
Set QDB = nothing
Response.write(" ")
%>






