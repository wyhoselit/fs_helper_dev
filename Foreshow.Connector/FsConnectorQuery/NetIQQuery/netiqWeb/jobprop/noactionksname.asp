<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
	
<%
'Set connection = Server.CreateObject("ADODB.Connection")
'connection.Open Session("QDB_ConnectionString")
if Len(Session("currentViewID")) = 0 Then
	Session("currentViewID") = 0
End if
' no actions or reports
szKsId = "VirtualKSID"
szQuery = "DECLARE @viewID int  select @viewID=" & Session("currentViewID") & " DECLARE @rc int, @mapID int, @KP_ADMIN_ONLY int, @KP_DISCOVERYKP int  select @mapID=MapID  from Views  where ViewID=@viewID  if @mapID IS NULL  BEGIN  select @mapID = @viewID  END  exec @rc = ifadmin   if (@rc = 1)  BEGIN   select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN   select @KP_ADMIN_ONLY = 0x1  END  if (@mapID = 0)  BEGIN   select @KP_DISCOVERYKP = 0x0  END  ELSE  BEGIN   select @KP_DISCOVERYKP = 0x10  END  select distinct k.VirtualKSID, k.Name, k.Comment, k.Status   from VirtualKS k, VirtualKS_ObjectType t, ViewHierarchy v, Object o  where k.VirtualKSID = t.VirtualKSID  and t.TypeID = o.TypeID  and o.Status & 0x08000000 <> 0x08000000  and o.Status & 0x00010000 <> 0x00010000    and v.Status & 0x08000000 <> 0x08000000 and o.ObjID = v.ObjID  and v.ViewID = @viewID  and k.Status & 0x8 = 0  and k.Status & 0x8000=0  and ParentVKSID IS NULL  and k.Name <> 'Discovery_ReportAgent' and k.Name <> 'AMAdmin_ChangeFooter' and k.Name <> 'AMAdmin_ConcurrentRpt' and k.Name <> 'AMAdmin_SetReportPaths' and k.Name <> 'AMAdmin_DeleteExpiredReports' and k.Status & @KP_ADMIN_ONLY <> 0x1  and k.Status & @KP_DISCOVERYKP <> 0x10  and ((k.Platform = -1)    OR (o.Platform & k.Platform > 0))   order by k.Name"

Set recordset = GetUncachedRecordset(szQuery)
szPrevName = ""
do while not recordSet.EOF
	szName = recordset("Name")
	nPos = Instr(szName, ":")
	if nPos > 0 Then
' hide ks bags
		szName = Left(szName, nPos - 1)
	End if
' filter out duplicate ks group names
	if szName <> szPrevName Then
		Response.write(recordSet(szKsId))
		Response.write(" " & DELIMITER & szName & DELIMITER)
'		Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER & " ")
		Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER & " ")
		Response.write(recordSet("Status") & " ")
		szPrevName = szName
	End if
	recordSet.MoveNext
loop
recordSet.Close
%>