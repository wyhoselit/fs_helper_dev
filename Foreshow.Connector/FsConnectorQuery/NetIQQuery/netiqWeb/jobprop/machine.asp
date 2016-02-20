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

%>

<% 
KpId = Request("kpid")
'KpId = 190
nViewID = Session("currentViewID") 

'SQLQuery = "declare @vksid int, @viewid int, @status int  set @vksid = " & KpId & " set @viewid = " & nViewID & " SELECT @status = Status  FROM dbo.VirtualKS  WHERE VirtualKSID = @vksid IF (@status & 0x00000200 = 0x00000200) BEGIN /* this is a ks group */  SELECT distinct O.Name    FROM dbo.Object O, dbo.Object B, ViewServerObject v, VirtualKS vks    WHERE B.TypeID IN      (SELECT TypeID      FROM dbo.VirtualKS_ObjectType vkso      WHERE vkso.VirtualKSID=@vksid         AND B.RootMachineObjID=O.ObjID        AND O.Status&0x10000=0        AND O.Status&0x08000000=0        AND O.ObjID = v.MachObjID        AND v.ViewID = @viewid	AND vks.VirtualKSID=@vksid        AND ((vks.Platform = -1)	  OR (B.Platform & vks.Platform > 0))	) END  ELSE BEGIN /* not a ks group */    IF (@status & 0x00800000 = 0x00800000)  BEGIN /* this is an install related KS, so no need to match on MCVersion*/    SELECT DISTINCT E.Name    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID      AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END  ELSE  BEGIN /* this is not an install related KS*/    SELECT DISTINCT E.Name    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.MCVersLang D, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND B.VersID = D.VersID      AND D.MCMachineObjID = A.RootMachineObjID      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID       AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END END"
SQLQuery = "declare @vksid int, @viewid int, @status int  set @vksid = " & KpId & " set @viewid = " & nViewID & " SELECT @status = Status  FROM dbo.VirtualKS  WHERE VirtualKSID = @vksid IF (@status & 0x00000200 = 0x00000200) BEGIN /* this is a ks group */  SELECT distinct O.Name, m.VersID    FROM dbo.Object O, dbo.Object B, ViewServerObject v, VirtualKS vks, MCVersLang m    WHERE B.TypeID IN      (SELECT TypeID      FROM dbo.VirtualKS_ObjectType vkso      WHERE vkso.VirtualKSID=@vksid        AND B.RootMachineObjID=O.ObjID        AND O.Status&0x10000=0        AND O.Status&0x08000000=0        AND O.ObjID = v.MachObjID        AND v.ViewID = @viewid	AND vks.VirtualKSID=@vksid	AND O.ObjID = m.MCMachineObjID        AND ((vks.Platform = -1)	  OR (B.Platform & vks.Platform > 0))	) END ELSE BEGIN /* not a ks group */    IF (@status & 0x00800000 = 0x00800000)  BEGIN /* this is an install related KS, so no need to match on MCVersion*/    SELECT DISTINCT E.Name, m.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.Object E, ViewServerObject v, dbo.MCVersLang m    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID      AND v.ViewID = @viewid      AND E.ObjID = m.MCMachineObjID      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END  ELSE  BEGIN /* this is not an install related KS*/    SELECT DISTINCT E.Name, D.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.MCVersLang D, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND B.VersID = D.VersID      AND D.MCMachineObjID = A.RootMachineObjID      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID       AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END END"

'Response.write SQLQuery
'Response.end

Set record = GetUncachedRecordset(SQLQuery)
do while not record.EOF
%>

<%
Response.write("""" & record("Name") & """" &  " " & record("VersID") & " ")
%>

<% 
record.MoveNext
loop
record.close
Set record = nothing
%>