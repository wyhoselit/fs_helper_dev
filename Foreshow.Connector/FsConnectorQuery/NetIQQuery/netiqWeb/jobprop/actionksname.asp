<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
	
<%
'szQuery = "select VirtualKSID, Name, Comment, Status from VirtualKS where Status & 0x8 > 0"
szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1"

Set recordset = GetUncachedRecordset(szQuery)

do while not recordSet.EOF
	Response.write(recordSet("VirtualKSID"))
	Response.write(" " & DELIMITER & recordSet("Name") & DELIMITER)
	'Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER & " ")
	Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER)
	Response.write(" " & recordSet("Status") & " ")
	recordSet.MoveNext
loop
recordSet.Close
%>