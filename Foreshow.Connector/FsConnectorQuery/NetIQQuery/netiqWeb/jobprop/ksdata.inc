<%

Const UXMC_VERSION1 = 2
Const UXMC_VERSION2 = 4
Const NTMC_VERSION1 = 1
Const NTMC_VERSION2 = 2
Const NTMACHINE_TYPE = 2
Const UXMACHINE_TYPE = 16

Const UXAGENT_BUILD_ALL_ADVCONF = 6

'Session("jobprop_ksid") 
'Session("jobprop_ksname")
'Session("jobprop_ksstatus")


function KSCategoryAllowed(szCat)

	bAccessToKSCategory = false

	'load security by KS Category info
	allowedKSCategoryArray = Session("AllowedKSCategoriesArray")
	if IsArray(allowedKSCategoryArray) then
		if IsInArray(allowedKSCategoryArray, szCat) then
			bAccessToKSCategory = true
		else
			if UBound(allowedKSCategoryArray) < 0 then
				bAccessToKSCategory = true
			end if
		end if
	else 'Session("AllowedKSCategoriesArray") = "", the user has access to all KSs
		bAccessToKSCategory = true
	end if
	KSCategoryAllowed = bAccessToKSCategory 
'	KSCategoryAllowed = true
end function

function FetchKSs()

'Set connection = Server.CreateObject("ADODB.Connection")
'connection.Open Session("QDB_ConnectionString")
if Len(Session("currentViewID")) = 0 Then
	Session("currentViewID") = 0
End if
' no actions or reports
szKsId = "VirtualKSID"
szQuery = "DECLARE @viewID int  select @viewID=" & Session("currentViewID") & " DECLARE @rc int, @mapID int, @KP_ADMIN_ONLY int, @KP_DISCOVERYKP int  select @mapID=MapID  from Views  where ViewID=@viewID  if @mapID IS NULL  BEGIN  select @mapID = @viewID  END  exec @rc = ifadmin   if (@rc = 1)  BEGIN   select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN   select @KP_ADMIN_ONLY = 0x1  END  if (@mapID = 0)  BEGIN   select @KP_DISCOVERYKP = 0x0  END  ELSE  BEGIN   select @KP_DISCOVERYKP = 0x10  END  select distinct k.VirtualKSID, k.Name, k.Comment, k.Status , k.VersID  from VirtualKS k, VirtualKS_ObjectType t, ViewHierarchy v, Object o  where k.VirtualKSID = t.VirtualKSID  and t.TypeID = o.TypeID  and o.Status & 0x08000000 <> 0x08000000  and o.Status & 0x00010000 <> 0x00010000    and v.Status & 0x08000000 <> 0x08000000 and o.ObjID = v.ObjID  and v.ViewID = @viewID  and k.Status & 0x8 = 0  and k.Status & 0x8000=0  and ParentVKSID IS NULL   and k.Name <> 'AMAdmin_ChangeFooter' and k.Name <> 'AMAdmin_ConcurrentRpt' and k.Name <> 'AMAdmin_SetReportPaths' and k.Name <> 'AMAdmin_DeleteExpiredReports' and k.Status & @KP_ADMIN_ONLY <> 0x1  and k.Status & @KP_DISCOVERYKP <> 0x10  and ((k.Platform = -1)    OR (o.Platform & k.Platform > 0))   order by k.Name"

Set recordset = GetUncachedRecordset(szQuery)
szPrevName = ""
szPrevCat = ""
szCategories = ""
szKSNames = ""
szKSIDs = ""
szComments = ""
szStatus = ""
szVersIDs = ""

'response.write recordset.count


do while not recordSet.EOF

''FILTER OUT KSBAGS FOR NOW
'nStatus = CLng(recordSet("Status"))
'if (nStatus and 512) <= 0 then

	szName = recordset("Name")

	nPos = Instr(szName, ":")
	if nPos > 0 Then
' hide ks bags
		szName = Left(szName, nPos - 1)
	End if

	szComment = recordset("Comment")
'Response.write TypeName(szComment)
'	Response.write "szComment: " & szComment
'	Response.flush
	if Len(szComment) > 0 Then
		szComment = Replace(szComment, Chr(10), "")
		szComment = Replace(szComment, Chr(13), "")
	End if


	szCat = GetCategory(szName)

'Check if the user has rights to this KS Category
	if KSCategoryAllowed(szCat) then
' filter out duplicate ks categories
		if UCase(szCat) <> UCase(szPrevCat) Then
			szCategories = szCategories & szCat & DELIMITER
			szPrevCat = szCat
		End if
	
' filter out duplicate ks group names
		if szName <> szPrevName Then
			szKSIDs = szKSIDs & recordSet(szKsId) & DELIMITER
			szKSNames = szKSNames & szName & DELIMITER
			szComments = szComments & szComment & DELIMITER
			szStatus = szStatus & recordSet("Status") & DELIMITER
			szVersIDs = szVersIDs & recordSet("VersID") & DELIMITER		
			szPrevName = szName
		End if
	else
	End if

	recordSet.MoveNext
loop

'I18N
set appObject = CreateAppObject()
szComments = appObject.TranslateKP( szKSNames, szComments, DELIMITER )
Set AppObject = Nothing
recordSet.Close


Session("jobprop_szKSNames") = RemoveLastDelimiter(szKSNames)
Session("jobprop_szCategories") = RemoveLastDelimiter(szCategories)
Session("jobprop_szKSIDs") = RemoveLastDelimiter(szKSIDs)
Session("jobprop_szKSVersIDs") = RemoveLastDelimiter(szVersIDs)
Session("jobprop_szComments") = RemoveLastDelimiter(szComments)
Session("jobprop_szStatus") = RemoveLastDelimiter(szStatus)
end function


function FetchMachinesForKS()
KpId = Session("jobprop_ksid")
'KpId = 190
nViewID = Session("currentViewID") 
'Response.write "KPID=" & kpid
'SQLQuery = "declare @vksid int, @viewid int, @status int  set @vksid = " & KpId & " set @viewid = " & nViewID & " SELECT @status = Status  FROM dbo.VirtualKS  WHERE VirtualKSID = @vksid IF (@status & 0x00000200 = 0x00000200) BEGIN /* this is a ks group */  SELECT distinct O.Name    FROM dbo.Object O, dbo.Object B, ViewServerObject v, VirtualKS vks    WHERE B.TypeID IN      (SELECT TypeID      FROM dbo.VirtualKS_ObjectType vkso      WHERE vkso.VirtualKSID=@vksid         AND B.RootMachineObjID=O.ObjID        AND O.Status&0x10000=0        AND O.Status&0x08000000=0        AND O.ObjID = v.MachObjID        AND v.ViewID = @viewid	AND vks.VirtualKSID=@vksid        AND ((vks.Platform = -1)	  OR (B.Platform & vks.Platform > 0))	) END  ELSE BEGIN /* not a ks group */    IF (@status & 0x00800000 = 0x00800000)  BEGIN /* this is an install related KS, so no need to match on MCVersion*/    SELECT DISTINCT E.Name    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID      AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END  ELSE  BEGIN /* this is not an install related KS*/    SELECT DISTINCT E.Name    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.MCVersLang D, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND B.VersID = D.VersID      AND D.MCMachineObjID = A.RootMachineObjID      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID       AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END END"
SQLQuery = "declare @vksid int, @viewid int, @status int  set @vksid = " & KpId & " set @viewid = " & nViewID & " SELECT @status = Status  FROM dbo.VirtualKS  WHERE VirtualKSID = @vksid IF (@status & 0x00000200 = 0x00000200) BEGIN /* this is a ks group */  SELECT distinct O.Name, m.VersID    FROM dbo.Object O, dbo.Object B, ViewServerObject v, VirtualKS vks, MCVersLang m    WHERE B.TypeID IN      (SELECT TypeID      FROM dbo.VirtualKS_ObjectType vkso      WHERE vkso.VirtualKSID=@vksid        AND B.RootMachineObjID=O.ObjID        AND O.Status&0x10000=0        AND O.Status&0x08000000=0        AND O.ObjID = v.MachObjID        AND v.ViewID = @viewid	AND vks.VirtualKSID=@vksid	AND O.ObjID = m.MCMachineObjID        AND ((vks.Platform = -1)	  OR (B.Platform & vks.Platform > 0))	) END ELSE BEGIN /* not a ks group */    IF (@status & 0x00800000 = 0x00800000)  BEGIN /* this is an install related KS, so no need to match on MCVersion*/    SELECT DISTINCT E.Name, m.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.Object E, ViewServerObject v, dbo.MCVersLang m    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID      AND v.ViewID = @viewid      AND E.ObjID = m.MCMachineObjID      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END  ELSE  BEGIN /* this is not an install related KS*/    SELECT DISTINCT E.Name, D.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.MCVersLang D, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND B.VersID = D.VersID      AND D.MCMachineObjID = A.RootMachineObjID      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID       AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END END"

SQLQuery = "declare @vksid int, @viewid int, @status int  set @vksid = " & KpId & " set @viewid = " & nViewID & " SELECT @status = Status  FROM dbo.VirtualKS  WHERE VirtualKSID = @vksid IF (@status & 0x00000200 = 0x00000200) BEGIN /* this is a ks group */  SELECT distinct O.Name, m.VersID    FROM dbo.Object O, dbo.Object B, ViewServerObject v, VirtualKS vks, MCVersLang m    WHERE B.TypeID IN      (SELECT TypeID      FROM dbo.VirtualKS_ObjectType vkso      WHERE vkso.VirtualKSID=@vksid        AND B.RootMachineObjID=O.ObjID        AND O.Status&0x10000=0        AND O.Status&0x08000000=0        AND O.ObjID = v.MachObjID        AND v.ViewID = @viewid	AND vks.VirtualKSID=@vksid	AND O.ObjID = m.MCMachineObjID 	AND m.VersID & vks.VersID > 0       AND ((vks.Platform = -1)	  OR (B.Platform & vks.Platform > 0))	) END ELSE BEGIN /* not a ks group */    IF (@status & 0x00800000 = 0x00800000)  BEGIN /* this is an install related KS, so no need to match on MCVersion*/    SELECT DISTINCT E.Name, m.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.Object E, ViewServerObject v, dbo.MCVersLang m    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID      AND v.ViewID = @viewid      /*AND E.ObjID = m.MCMachineObjID      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0)) */ END  ELSE  BEGIN /* this is not an install related KS*/    SELECT DISTINCT E.Name, D.VersID    FROM dbo.Object A, dbo.KS B, dbo.KS_ObjectType C, dbo.MCVersLang D, dbo.Object E, ViewServerObject v    WHERE B.VirtualKSID = @vksid      AND B.KSID = C.KSID      AND C.TypeID = A.TypeID      AND A.Status & 0x08000000 = 0      AND B.VersID & D.VersID > 0     AND D.MCMachineObjID = A.RootMachineObjID      AND A.RootMachineObjID = E.ObjID      AND E.ObjID = v.MachObjID       AND v.ViewID = @viewid      AND ((B.Platform = -1)	OR (A.Platform & B.Platform > 0))  END END"

'Response.write SQLQuery
'Response.end

szMachines = ""
szVersIDs = ""
szObjIDs = ""
'Set record = GetUncachedRecordset(SQLQuery)
Set record = WebFetchComputersMatchingKSRecordset(nViewID, KpId)
do while not record.EOF
	szMachines = szMachines &  record("Name") & DELIMITER
	szVersIDs = szVersIDs & record("VersID") & DELIMITER
	szObjIDs = szObjIDs & record("ObjID") & DELIMITER
	record.MoveNext
loop
record.close
Set record = nothing
Session("jobprop_szMatchingMachines") = RemoveLastDelimiter(szMachines)
Session("jobprop_szMatchingMachVersIDs") = RemoveLastDelimiter(szVersIDs)
Session("jobprop_szMatchingMachObjIDs") = RemoveLastDelimiter(szObjIDs)

end function

'Only select NT machines because this is used to determine the location
'of an action
function FetchAllMachines()
	szMachines = ""
	szQuery = "SELECT o.Name from Object o, fnListAllMachineType(3) f where o.TypeID=f.TypeID AND o.Status&0x10000=0 AND o.Status&0x08000000=0"
	Set recordset = GetUncachedRecordset(szQuery)
	do while not recordset.EOF
		szMachines = szMachines & recordset("Name") & DELIMITER
		recordset.MoveNext()
	loop
	recordset.close
	Set recordset = nothing
	Session("jobprop_szAllMachines") = RemoveLastDelimiter(szMachines)
	Session("jobprop_AllMachinesIsLoaded") = true
end function

function IsKSBag(szStatus)

	nStatus = CLng(szStatus)
	if (nStatus and 512) <= 0 then
		IsKSBag = FALSE		
	else
		IsKSBag = TRUE
	end if
end function

function FetchKSBagMembers()

	machine = ""
	szKSNames = ""
	szComments = ""
	szIsLoaded = ""
	kpid = Session("jobprop_ksid")'Request("kpid")
	set appObject = CreateAppObject()
	Set KSObject = createKSObject2(AppObject, kpid, machine)
	if ksObject.IsKSBag Then

	nMemberKSCount = ksObject.ParseKSBag()
	'Response.write nMemberKSCount
	for i = 0 to nMemberKSCount - 1		
		szKSNames = szKSNames & ksObject.MemberName(i) & DELIMITER
		szIsLoaded = szIsLoaded & "FALSE" & DELIMITER	
		szIsUnix = szIsUnix & ksObject.MemberIsUnix(i) & DELIMITER
'		szComments = szComments & ksObject.MemberDesc(i) & DELIMITER
		numVersions = KSObject.MemberVersionCount(i)
		szVersionIDs = ""
		for iVersion = 0 to numVersions-1
			nVersionID = KSObject.MemberVersionIDByIndex(i, iVersion)
			szVersionIDs = szVersionIDs & CStr(nVersionID) & DELIMITER		
		next
		Session("jobprop_KSBagMemberVersIDs_" & i) = RemoveLastDelimiter(szVersionIDs)
	next
	End if

Session("jobprop_szKSBagMemberNames") = RemoveLastDelimiter(szKSNames)
Session("jobprop_KSBagMemberIsLoaded") = RemoveLastDelimiter(szIsLoaded)
Session("jobprop_KSBagMemberIsUnix") = RemoveLastDelimiter(szIsUnix)
'response.write Session("jobprop_KSBagMemberIsUnix")
'response.write Session("jobprop_szKSBagMemberNames")
'Session("jobprop_szComments") = RemoveLastDelimiter(szComments)

end function

function FetchMemberKSMatching(nMemberIdx)
	Dim KSMatching, szMatchingMachines
	memberindex = CInt(nMemberIdx) ' The ordinal number of the member ks
	machines = Session("jobprop_szMachines")
	kpid = Session("jobprop_ksid")

	Set appObject = CreateAppObject()

	Set KSObject = appObject.KS
	KSObject.SetFilter KSFILTER_KPID, kpid, ""

	KSObject.CommitKS()

'	Set ksObject = createKSObject2(appObject, kpid, machine)

	machineArray = split(machines, DELIMITER)
	for i = LBound(machineArray) to UBound(machineArray)
		szMachine = machineArray(i)
'Response.Write "adding " & szMachine
		KSObject.addMachName(szMachine)
	Next

'Response.Write "memberindex=" & memberindex
	numMemberKSs = KSObject.ParseKSBag()
	numVersions = KSObject.MemberVersionCount(memberindex)
	szVersionIDs = ""
'Response.write "numVersions="&numVersions
	redim KSMatching(numVersions)
	
	for iVersion = 0 to numVersions-1
		nVersionID = KSObject.MemberVersionIDByIndex(memberindex, iVersion)
'szVersionIDs = szVersionIDs & CStr(nVersionID) & DELIMITER
		
'Response.write "nVersionID="&nVersionID		
		KSObject.MemberVersionID(memberindex) = nVersionID
	
		szMatchingMachines = ""
		Set KSMatching(iVersion) = KSObject.MemberMatching(memberindex)
'Response.Write ksObject.MemberName(memberindex)		
		machineCount = UBound(machineArray) + 1
		nMatchedMachines = KSMatching(iVersion).GetMachineCount()
'Response.Write "nMatchedMachines=" & nMatchedMachines

		for i = 0 to machineCount - 1
		   szMachine = machineArray(i)
		   objids = ""
		   objnames = ""
		   szobjselect = ""
		    'TRY TO FIND THE MACHINE IN THE MATCHING LIST
		    for j  = 0 to nMatchedMachines - 1
'Response.Write UCase(KSMatching(iVersion).GetMachineName(j))		    
	        	if UCase(szMachine) = UCase(KSMatching(iVersion).GetMachineName(j)) then

				exit for
			end if
		    Next
		    
		    'THE MACHINE WAS FOUND IN THE MATCHING LIST, NOW COLLECT OBJECT INFO
		    if j < nMatchedMachines then
'Response.Write "szMachine="&szMachine

				szMatchingMachines = szMatchingMachines & szMachine & DELIMITER
				numMatchedObject = KSMatching(iVersion).CountMultiMachs(j)
'Response.Write "numMatchedObject="&numMatchedObject						
		        for k  = 0 to numMatchedObject - 1
	        	    szObject = KSMatching(iVersion).GetObjectNameMultiMachs(k, j)
			    szObjectID = KSMatching(iVersion).GetObjectIDMultiMachs(k, j)
					objids  = objids & CStr(szObjectID) & DELIMITER
					objnames = objnames & szObject & DELIMITER
					szobjselect = szobjselect & "1" & DELIMITER
		        Next

				Session("jobprop_KSGMatchingName_" & memberindex & "_" & szMachine) = RemoveLastDelimiter(objnames)
				Session("jobprop_KSGMatchingObjID_" & memberindex & "_" & szMachine) = RemoveLastDelimiter(objids)
				Session("jobprop_KSGMatchingSelected_" & memberindex & "_" & szMachine) = RemoveLastDelimiter(szobjselect)
'Response.Write "jobprop_KSGMatchingName_" & memberindex & "_" & szMachine & "=" & Session("jobprop_KSGMatchingName_" & memberindex & "_" & szMachine)
'Response.Write "jobprop_KSGMatchingSelected_" & memberindex & "_" & szMachine & "=" & Session("jobprop_KSGMatchingSelected_" & memberindex & "_" & szMachine)				
		    end if		    
		next	  
		Session("jobprop_KSGMatchingMachines_"  & memberindex & "_" & nVersionID) = RemoveLastDelimiter(szMatchingMachines) 
'Response.Write "jobprop_KSGMatchingMachines_" & memberindex & "_" & nVersionID & "=" & Session("jobprop_KSGMatchingMachines_" & memberindex & "_" & nVersionID)		
	next
	Session("jobprop_KSBagMemberIsLoaded") = editStringArray("TRUE", memberindex ,Session("jobprop_KSBagMemberIsLoaded"))
	'Session("jobprop_KSBagMemberVersIDs_" & memberindex) = RemoveLastDelimiter(szVersionIDs)
'Response.Write "szVersionIDs="&Session("jobprop_KSBagMemberVersIDs_" & memberindex)
end function

function GetHighestVersID(memberIdx)
	Dim versIDHigh, versIDArray
	versIDHigh = 0
	versIDArray = Split(Session("jobprop_KSBagMemberVersIDs_" & memberIdx), DELIMITER)
	for i = LBound(versIDArray) to UBound(versIDArray)
		nVersID = CInt(versIDArray(i))
		if nVersID > versIDHigh then
			versIDHigh = nVersID
		end if
	next

	GetHighestVersID = versIDHigh	
end function

function GetMachineIdxByName(machName)
'Response.Write "in"
	machines = Session("jobprop_szMachines")
	machineArray = split(machines, DELIMITER)
'Response.Write "for"
	for i = LBound(machineArray) to UBound(machineArray)
		szMachine = machineArray(i)
		if UCase(machName) = UCase(szMachine) then
			exit for
		end if
	Next

	if i > UBound(machineArray) then
		GetMachineIdxByName  = -1
	else
		GetMachineIdxByName = i
	end if
'Response.Write "out"
end function

function FetchKSSchedule(versid)
	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties2(appObject, versid)
	Session("jobprop_ScheduleMode_" & versid) = KSProperties.ScheduleMode
	Session("jobprop_Iteration_" & versid) = KSProperties.Iteration
	Session("jobprop_MonthlyUnit_" & versid) = KSProperties.MonthlyUnit
	Session("jobprop_IntervalUnit_" & versid) = KSProperties.IntervalUnit
	Session("jobprop_EveryNTimes_" & versid) = KSProperties.EveryNTimes
	Session("jobprop_EveryNDays_" & versid) = KSProperties.EveryNDays
	Session("jobprop_EveryNWeeks_" & versid) = KSProperties.EveryNWeeks
	Session("jobprop_StartDate_" & versid) = KSProperties.StartDate	
	Session("jobprop_EndDate_" & versid) = KSProperties.EndDate
	Session("jobprop_StartTime_" & versid) = CStr(KSProperties.StartTime)
	Session("jobprop_EndTime_" & versid) = CStr(KSProperties.EndTime)
	Session("jobprop_RelativeInterval_" & versid) = KSProperties.RelativeInterval
	Session("jobprop_CollapsingInterval_" & versid) = KSProperties.CollapsingInterval
	Session("jobprop_EventOccurrences_" & versid) = KSProperties.EventOccurrences
	Session("jobprop_RunOnceAllowed_" & versid) = KSProperties.IsTypeAllowed(1)
	Session("jobprop_RegIntAllowed_" & versid) = KSProperties.IsTypeAllowed(128)
	Session("jobprop_DailyAllowed_" & versid) = KSProperties.IsTypeAllowed(4)
	Session("jobprop_WeeklyAllowed_" & versid) = KSProperties.IsTypeAllowed(8)
	if KSProperties.IsTypeAllowed(16) or KSProperties.IsTypeAllowed(32) then
		Session("jobprop_MonthlyAllowed_" & versid) = true
	else
		Session("jobprop_MonthlyAllowed_" & versid) = false
	end if
	Session("jobprop_AsyncAllowed_" & versid) = KSProperties.IsTypeAllowed(64)
	Session("jobprop_schedIsLoaded_" & versid) = true
	' ### LOGOFF OF THE QDB
	AppObject.Logoff
	Set AppObject = Nothing

	strSeparator = ""
	strOrder     = ""

'	GetLocaleDateInfo strSeparator, strOrder
'	Session("jobprop_locale_separator") = strSeparator
'	Session("jobprop_locale_orderstring") = strOrder
	
end function

Function GetLocaleDateInfo(ByRef separator, ByRef orderString)
  ' FormatDateTime formats Date in long date. 
  
  dt = CDate("5/15/99")
  
  s = CStr(FormatDateTime(dt,2))
'msgbox(s)
  strlen = Len(s)
'msgbox(strlen)
  for i = 1 to strlen
	charVal = Mid(s, i, 1)
	if not isnumeric(charVal) then
		separator = charVal		
		Exit for
	end if
  next
  
  dataArray = Split(s, separator)
  strArray = ""
'msgbox Ubound(dataArray)
'msgbox (separator)
  for i = Lbound(dataArray) to Ubound(dataArray)
	nVal = CInt(dataArray(i))
	if (nVal < 10) then '5
		strArray = strArray & "0" 'month
	elseif (nVal < 20) then '15
		strArray = strArray & "1" 'day
	else
		strArray = strArray & "2" 'year
	end if
	if i < Ubound(dataArray) then
		strArray = strArray & ","
	end if	
  next
  if strArray = "012" and separator <> "." then 'English format
	separator = ""
  end if
  orderString = strArray
  'msgbox(strArray)
End Function


function FetchKSValues(versid)

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties2(appObject, versid)
	set KSParameters = KSProperties.Parameters
	szDescription = KSParameters.Description
	szDescription = replace(szDescription, Chr(10), Chr(11))
	szDescription = replace(szDescription, Chr(13), Chr(12))
'Response.write(DELIMITER & szDescription&DELIMITER)
	Session("jobprop_Description") = szDescription
	bHasOverrides = false
	bHasOverrides = KSParameters.HasOverrides
	
	parmCount = KSParameters.Count
'Response.write(DELIMITER & KSParameters.Count&DELIMITER)

szKPPNames = ""
szKPPMsgs = ""
szKPPValues = ""
szKPPOverrides = ""
szKPPUnits = ""
szKPPTypes = ""
szKPPMinVals = ""
szKPPMaxVals = ""
szKPPLegalChars = ""
szKPPMaxSizes = ""
szKPPIsPwds = ""
szKPPIsRequireds = ""
szKPPControlTypes = ""
szKPPItemLists = ""
szKPPParents = ""
szKPPFolderTypes = ""

'response.write "here-" & szKPPTypes
'response.end

	'special condition
	if parmCount = 1 then
		i = 0
		value = KSParameters.Value(i)
		'value = replace (value, "\", "\\")

		szKPPNames = szKPPNames & KSParameters.Name(i)
		if Len(szKPPNames) <= 0 then
			szKPPNames= DELIMITER3 & DELIMITER
		else
			szKPPNames = szKPPNames & DELIMITER
		end if
		szKPPMsgs = szKPPMsgs & KSParameters.Message(i)
		if Len(szKPPMsgs) <= 0 then
			szKPPMsgs= DELIMITER3 & DELIMITER
		else
			szKPPMsgs = szKPPMsgs & DELIMITER
		end if
		szKPPValues = szKPPValues & value
		if Len(szKPPValues) <= 0 then
			szKPPValues = DELIMITER3 & DELIMITER
		else
			szKPPValues = szKPPValues & DELIMITER
		end if		
		szKPPOverrides = szKPPOverrides & KSParameters.OverrideValue(i)
		if Len(szKPPOverrides) <= 0 then
			szKPPOverrides = DELIMITER3 & DELIMITER
		else
			szKPPOverrides = szKPPOverrides & DELIMITER
		end if						
		szKPPUnits = szKPPUnits & KSParameters.Units(i)
		if Len(szKPPUnits) <= 0 then
			szKPPUnits= DELIMITER3 & DELIMITER
		else
			szKPPUnits = szKPPUnits & DELIMITER
		end if
		szKPPTypes = szKPPTypes & KSParameters.Type(i)
		if Len(szKPPTypes) <= 0 then
			szKPPTypes= DELIMITER3 & DELIMITER
		else
			szKPPTypes= szKPPTypes & DELIMITER
		end if
		szKPPMinVals = szKPPMinVals & KSParameters.MinValue(i)
		if Len(szKPPMinVals) <= 0 then
			szKPPMinVals = DELIMITER3 & DELIMITER
		else
			szKPPMinVals = szKPPMinVals & DELIMITER
		end if
		szKPPMaxVals = szKPPMaxVals & KSParameters.MaxValue(i)
		if Len(szKPPMaxVals) <= 0 then
			szKPPMaxVals= DELIMITER3 & DELIMITER
		else
			szKPPMaxVals = szKPPMaxVals & DELIMITER
		end if
		szKPPLegalChars = szKPPLegalChars & KSParameters.LegalCharacters(i)
		if Len(szKPPLegalChars) <= 0 then
			szKPPLegalChars= DELIMITER3 & DELIMITER
		else
			szKPPLegalChars = szKPPLegalChars & DELIMITER
		end if
		szKPPMaxSizes = szKPPMaxSizes & KSParameters.MaxSize(i)
		if Len(szKPPMaxSizes) <= 0 then
			szKPPMaxSizes= DELIMITER3 & DELIMITER
		else
			szKPPMaxSizes = szKPPMaxSizes & DELIMITER
		end if
		szKPPIsPwds = szKPPIsPwds & KSParameters.IsPassword(i)
		if Len(szKPPIsPwds) <= 0 then
			szKPPIsPwds= DELIMITER3 & DELIMITER
		else
			szKPPIsPwds = szKPPIsPwds & DELIMITER
		end if
		szKPPIsRequireds = szKPPIsRequireds & KSParameters.IsRequired(i)
		if Len(szKPPIsRequireds) <= 0 then
			szKPPIsRequireds= DELIMITER3 & DELIMITER
		else
			szKPPIsRequireds = szKPPIsRequireds & DELIMITER
		end if
		szKPPControlTypes = szKPPControlTypes & KSParameters.ControlType(i)
		if Len(szKPPControlTypes) <= 0 then
			szKPPControlTypes = DELIMITER3 & DELIMITER
		else
			szKPPControlTypes = szKPPControlTypes & DELIMITER
		end if
		szKPPItemLists = szKPPItemLists & KSParameters.ItemList(i)
		if Len(szKPPItemLists) <= 0 then
			szKPPItemLists = DELIMITER3 & DELIMITER
		else
			szKPPItemLists = szKPPItemLists & DELIMITER
		end if
		szKPPParents = szKPPParents & KSParameters.GetParent(i)
		if Len(szKPPParents) <= 0 then
			szKPPParents = DELIMITER3 & DELIMITER
		else
			szKPPParents = szKPPParents & DELIMITER
		end if
		szKPPFolderTypes = szKPPFolderTypes & KSParameters.FolderType(i)
		if Len(szKPPFolderTypes) <= 0 then
			szKPPFolderTypes = DELIMITER3 & DELIMITER
		else
			szKPPFolderTypes = szKPPFolderTypes & DELIMITER
		end if
	else

	for i = 0 to parmCount - 1
		value = KSParameters.Value(i)
		'value = replace (value, "\", "\\")
		if not KSParameters.IsHidden(i) then
			szKPPNames = szKPPNames & KSParameters.Name(i)&DELIMITER
			szKPPMsgs = szKPPMsgs & KSParameters.Message(i)&DELIMITER
			szKPPOverrides = szKPPOverrides & KSParameters.OverrideValue(i)&DELIMITER
			szKPPValues = szKPPValues & value&DELIMITER
			szKPPUnits = szKPPUnits & KSParameters.Units(i)&DELIMITER
			szKPPTypes = szKPPTypes & KSParameters.Type(i)&DELIMITER
			szKPPMinVals = szKPPMinVals & KSParameters.MinValue(i)&DELIMITER
			szKPPMaxVals = szKPPMaxVals & KSParameters.MaxValue(i)&DELIMITER
			szKPPLegalChars = szKPPLegalChars & KSParameters.LegalCharacters(i) & DELIMITER
			szKPPMaxSizes = szKPPMaxSizes & KSParameters.MaxSize(i)&DELIMITER
			szKPPIsPwds = szKPPIsPwds & KSParameters.IsPassword(i)&DELIMITER
			szKPPIsRequireds = szKPPIsRequireds & KSParameters.IsRequired(i)&DELIMITER
			szKPPControlTypes = szKPPControlTypes & KSParameters.ControlType(i)&DELIMITER
			szKPPItemLists = szKPPItemLists & KSParameters.ItemList(i)&DELIMITER
			szKPPParents = szKPPParents & KSParameters.GetParent(i)&DELIMITER
			szKPPFolderTypes = szKPPFolderTypes & KSParameters.FolderType(i)&DELIMITER
		end if
	next
	end if

	AppObject.Logoff
	Set appObject = Nothing

Session("jobprop_KPPNames_" & versid) = RemoveLastDelimiter(szKPPNames)
Session("jobprop_KPPMsgs_" & versid) = RemoveLastDelimiter(szKPPMsgs)
Session("jobprop_KPPOverrides_" & versid) = RemoveLastDelimiter(szKPPOverrides)
Session("jobprop_KPPValues_" & versid) = RemoveLastDelimiter(szKPPValues)
Session("jobprop_KPPUnits_" & versid) = RemoveLastDelimiter(szKPPUnits)
Session("jobprop_KPPTypes_" & versid) = RemoveLastDelimiter(szKPPTypes)
Session("jobprop_KPPMinVals_" & versid) = RemoveLastDelimiter(szKPPMinVals)
Session("jobprop_KPPMaxVals_" & versid) = RemoveLastDelimiter(szKPPMaxVals)
Session("jobprop_KPPLegalChars_" & versid) = RemoveLastDelimiter(szKPPLegalChars)
Session("jobprop_KPPMaxSizes_" & versid) = RemoveLastDelimiter(szKPPMaxSizes)
Session("jobprop_KPPIsPwds_" & versid) = RemoveLastDelimiter(szKPPIsPwds)
Session("jobprop_KPPIsRequireds_" & versid) = RemoveLastDelimiter(szKPPIsRequireds)
Session("jobprop_KPPControlTypes_" & versid) = RemoveLastDelimiter(szKPPControlTypes)
Session("jobprop_KPPItemLists_" & versid) = RemoveLastDelimiter(szKPPItemLists)
Session("jobprop_KPPParents_" & versid) = RemoveLastDelimiter(szKPPParents)
Session("jobprop_KPPFolderTypes_" & versid) = RemoveLastDelimiter(szKPPFolderTypes)
Session("jobprop_AgentBuildHigh_" & versid) = KSProperties.AgentBuildHigh()
Session("jobprop_HasOverrides_" & versid) = bHasOverrides
Session("jobprop_OverridesEnabled_" & versid) = bHasOverrides
'response.write "Agent=" &Session("jobprop_AgentBuildHigh_" & versid)
Session("jobprop_valueIsLoaded_" & versid) = true
end function



function FetchKSAdvConf(versid)

'virtualKSID = Request("KPID")
' testing

set appObject = CreateAppObject()
Set KSProperties = CreateProperties2(appObject, versid)
'Set Preferences = appObject.Preferences
Session("jobprop_CollapsingInterval_" & versid) = KSProperties.CollapsingInterval
Session("jobprop_UseLastEvent_" & versid) = KSProperties.UseLastEvent
Session("jobprop_EventOccurrences_" & versid) = KSProperties.EventOccurrences

'' this has been added recently, need to change java parsing that the right place
Session("jobprop_EventInterval_" & versid) = KSProperties.EventInterval
''

Session("jobprop_StateChange_" & versid) = KSProperties.StateChange

Session("jobprop_StateChangeSeverity_" & versid) = KSProperties.StateChangeSeverity

Session("jobprop_AutoAck_" & versid) = KSProperties.AutoAck


Session("jobprop_DataCollectCfg_" & versid) = KSProperties.DataCollectCfg
Session("jobprop_DataCollectIter_" & versid) = KSProperties.DataCollectIter
Session("jobprop_DataCollectAverage_" & versid) = KSProperties.DataCollectAverage
Session("jobprop_DataCollectOnEvent_" & versid) = KSProperties.DataCollectOnEvent
Session("jobprop_DataCollectOnEventStop_" & versid) = KSProperties.DataCollectOnEventStop
Session("jobprop_DataUploadRDB_" & versid) = KSProperties.DataUploadRDB

Session("jobprop_advconfIsLoaded_" & versid) = true

' DefaultMCActionLocation is really a ks property, do parsing here'
'nDefaultToMCAction = 0
'if (Preferences.DefaultToMCAction) Then
'	nDefaultToMCAction = 1
'End if
'Response.write nDefaultToMCAction

end function




function FetchKSActions(versid)


	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties2(appObject, versid)
	Set Preferences = appObject.Preferences
	set KSActions = KSProperties.Actions

'	Response.write("|" & KSActions.Description & "|")
	actionCount = KSActions.Count

szName = ""
szLoc = ""
szProxy = ""
szType = ""
szRepeat = ""
szSched = ""
szParams = ""
szOveridesEnabled = ""
szHasOverrides = ""
szCustomSched = ""

	for i = 0 to actionCount - 1

	szName = szName & KSActions.Value(i) & DELIMITER
	szLoc = szLoc & KSActions.ActionLocation(i) & DELIMITER
	szProxy = szProxy & KSActions.ActionHost(i) & DELIMITER
	szType = szType & KSActions.ActionType(i) & DELIMITER
	szRepeat = szRepeat & KSActions.RepeatCnt(i) & DELIMITER
	szSched = szSched & KSActions.ActionSchedule(i) & DELIMITER
	szParams = szParams & " " & DELIMITER
	szOveridesEnabled = szOveridesEnable & "false" & DELIMITER
	szHasOverrides = szHasOverrides & "false" & DELIMITER	
	
	next

	Session("jobprop_ActionName_" & versid) = RemoveLastDelimiter(szName)
	Session("jobprop_ActionLoc_" & versid) = RemoveLastDelimiter(szLoc)
	Session("jobprop_ActionProxy_" & versid) = RemoveLastDelimiter(szProxy)
	Session("jobprop_ActionType_" & versid) = RemoveLastDelimiter(szType)
	Session("jobprop_ActionRepeat_" & versid) = RemoveLastDelimiter(szRepeat)
	Session("jobprop_ActionSched_" & versid) = RemoveLastDelimiter(szSched)
	Session("jobprop_ActionParam_" & versid) = RemoveLastDelimiter(szParams)
	Session("jobprop_ActionOverridesEnabled_" & versid) = RemoveLastDelimiter(szOveridesEnabled)
	Session("jobprop_ActionHasOverrides_" & versid) = RemoveLastDelimiter(szHasOverrides)	
	csCount = ksactions.CustomScheduleCount
	for ix = 1 to csCount
		szCustomSched = szCustomSched & KSActions.CustomScheduleName(ix) & DELIMITER
	next
	Session("jobprop_ActionCustomSched_" & versid) = RemoveLastDelimiter(szCustomSched)
	
	if (Preferences.DefaultToMCAction) Then
		Session("jobprop_DefaultToMC_" & versid) = "1"
	else
		Session("jobprop_DefaultToMC_" & versid) = "0"
	End if

	Session("jobprop_actionIsLoaded_" & versid) = true
	' ### LOGOFF OF THE QDB
	AppObject.Logoff




end function

function FetchMatching(versid)

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties2(appObject, versid)
	set oMatching = KSProperties.Matching
'response.write "versid=" & versid
	szmachine = ""
	szobjname = ""
	szobjselect = ""
	szobjID = ""
	machCount = oMatching.GetMachineCount()
'response.write "machs=" & machCount
	for i = 0 to machCount - 1
		tmpMachine = oMatching.GetMachineName(i)
'response.write "mach=" & tmpMachine
		szmachine = szmachine & oMatching.GetMachineName(i) & DELIMITER
		nCount = oMatching.CountMultiMachs(i)
'WScript.echo "Matching Count: "&nCount
		for j = 0 to nCount - 1
		    szobjname = szobjname & oMatching.GetObjectNameMultiMachs(j, i) & DELIMITER
		    szobjID = szobjID & CStr(oMatching.GetObjectIDMultiMachs(j, i)) & DELIMITER
		    szobjselect = szobjselect & "1"  & DELIMITER
		Next
	Session("jobprop_objname_" & tmpMachine) = RemoveLastDelimiter(szobjname)
	Session("jobprop_objid_" & tmpMachine) = RemoveLastDelimiter(szobjID)
	Session("jobprop_objselect_" & tmpMachine) = RemoveLastDelimiter(szobjselect)		
	szobjname = ""
	szobjselect = ""
	Next		
	Session("jobprop_MatchingMachines_" & versid) = RemoveLastDelimiter(szmachine)
	Session("jobprop_matchingIsLoaded_" & versid) = true
end function


function FetchKSActionValues(kpname, versid)

	set appObject = CreateAppObject()
	Set KSProperties = CreateProperties3(appObject, kpname, versid)
	set KSParameters = KSProperties.Parameters
	'Response.write(DELIMITER2 & KSParameters.Description&DELIMITER2)
	'Session("jobprop_Description") = KSParameters.Description
	bHasOverrides = false
	bHasOverrides = KSParameters.HasOverrides
	
	parmCount = KSParameters.Count
'Response.write(DELIMITER2 & KSParameters.Count&DELIMITER2)

szKPPNames = ""
szKPPMsgs = ""
szKPPValues = ""
szKPPOverrides = ""
szKPPUnits = ""
szKPPTypes = ""
szKPPMinVals = ""
szKPPMaxVals = ""
szKPPLegalChars = ""
szKPPMaxSizes = ""
szKPPIsPwds = ""
szKPPIsRequireds = ""
szKPPControlTypes = ""
szKPPItemLists = ""
szKPPParents = ""
szKPPFolderTypes = ""

	'special condition
	if parmCount = 1 then
		i = 0
		value = KSParameters.Value(i)
		'value = replace (value, "\", "\\")

		szKPPNames = szKPPNames & KSParameters.Name(i)
		if Len(szKPPNames) <= 0 then
			szKPPNames= DELIMITER3 & DELIMITER
		else
			szKPPNames = szKPPNames & DELIMITER
		end if
		szKPPMsgs = szKPPMsgs & KSParameters.Message(i)
		if Len(szKPPMsgs) <= 0 then
			szKPPMsgs= DELIMITER3 & DELIMITER
		else
			szKPPMsgs = szKPPMsgs & DELIMITER
		end if
		szKPPValues = szKPPValues & value
		if Len(szKPPValues) <= 0 then
			szKPPValues = DELIMITER3 & DELIMITER
		else
			szKPPValues = szKPPValues & DELIMITER
		end if
		szKPPOverrides = szKPPOverrides & KSParameters.OverrideValue(i)
		if Len(szKPPOverrides) <= 0 then
			szKPPOverrides = DELIMITER3 & DELIMITER
		else
			szKPPOverrides = szKPPOverrides & DELIMITER
		end if
		szKPPUnits = szKPPUnits & KSParameters.Units(i)
		if Len(szKPPUnits) <= 0 then
			szKPPUnits= DELIMITER3 & DELIMITER
		else
			szKPPUnits = szKPPUnits & DELIMITER
		end if
		szKPPTypes = szKPPTypes & KSParameters.Type(i)
		if Len(szKPPTypes) <= 0 then
			szKPPTypes= DELIMITER3 & DELIMITER
		else
			szKPPTypes= szKPPTypes & DELIMITER
		end if
		szKPPMinVals = szKPPMinVals & KSParameters.MinValue(i)
		if Len(szKPPMinVals) <= 0 then
			szKPPMinVals = DELIMITER3 & DELIMITER
		else
			szKPPMinVals = szKPPMinVals & DELIMITER
		end if
		szKPPMaxVals = szKPPMaxVals & KSParameters.MaxValue(i)
		if Len(szKPPMaxVals) <= 0 then
			szKPPMaxVals= DELIMITER3 & DELIMITER
		else
			szKPPMaxVals = szKPPMaxVals & DELIMITER
		end if
		szKPPLegalChars = szKPPLegalChars & KSParameters.LegalCharacters(i)
		if Len(szKPPLegalChars) <= 0 then
			szKPPLegalChars= DELIMITER3 & DELIMITER
		else
			szKPPLegalChars = szKPPLegalChars & DELIMITER
		end if
		szKPPMaxSizes = szKPPMaxSizes & KSParameters.MaxSize(i)
		if Len(szKPPMaxSizes) <= 0 then
			szKPPMaxSizes= DELIMITER3 & DELIMITER
		else
			szKPPMaxSizes = szKPPMaxSizes & DELIMITER
		end if
		szKPPIsPwds = szKPPIsPwds & KSParameters.IsPassword(i)
		if Len(szKPPIsPwds) <= 0 then
			szKPPIsPwds= DELIMITER3 & DELIMITER
		else
			szKPPIsPwds = szKPPIsPwds & DELIMITER
		end if
		szKPPIsRequireds = szKPPIsRequireds & KSParameters.IsRequired(i)
		if Len(szKPPIsRequireds) <= 0 then
			szKPPIsRequireds= DELIMITER3 & DELIMITER
		else
			szKPPIsRequireds = szKPPIsRequireds & DELIMITER
		end if
		szKPPControlTypes = szKPPControlTypes & KSParameters.ControlType(i)
		if Len(szKPPControlTypes) <= 0 then
			szKPPControlTypes = DELIMITER3 & DELIMITER
		else
			szKPPControlTypes = szKPPControlTypes & DELIMITER
		end if
		szKPPItemLists = szKPPItemLists & KSParameters.ItemList(i)
		if Len(szKPPItemLists) <= 0 then
			szKPPItemLists = DELIMITER3 & DELIMITER
		else
			szKPPItemLists = szKPPItemLists & DELIMITER
		end if
		szKPPParents = szKPPParents & KSParameters.GetParent(i)
		if Len(szKPPParents) <= 0 then
			szKPPParents = DELIMITER3 & DELIMITER
		else
			szKPPParents = szKPPParents & DELIMITER
		end if
		szKPPFolderTypes = szKPPFolderTypes & KSParameters.FolderType(i)
		if Len(szKPPFolderTypes) <= 0 then
			szKPPFolderTypes = DELIMITER3 & DELIMITER
		else
			szKPPFolderTypes = szKPPFolderTypes & DELIMITER
		end if
	else

	for i = 0 to parmCount - 1
		value = KSParameters.Value(i)
		'value = replace (value, "\", "\\")

		szKPPNames = szKPPNames & KSParameters.Name(i)&DELIMITER2
		szKPPMsgs = szKPPMsgs & KSParameters.Message(i)&DELIMITER2
		szKPPValues = szKPPValues & value&DELIMITER2
		szKPPOverrides = szKPPOverrides & KSParameters.OverrideValue(i)&DELIMITER2
		szKPPUnits = szKPPUnits & KSParameters.Units(i)&DELIMITER2
		szKPPTypes = szKPPTypes & KSParameters.Type(i)&DELIMITER2
		szKPPMinVals = szKPPMinVals & KSParameters.MinValue(i)&DELIMITER2
		szKPPMaxVals = szKPPMaxVals & KSParameters.MaxValue(i)&DELIMITER2
		szKPPLegalChars = szKPPLegalChars & KSParameters.LegalCharacters(i) & DELIMITER2
		szKPPMaxSizes = szKPPMaxSizes & KSParameters.MaxSize(i)&DELIMITER2
		szKPPIsPwds = szKPPIsPwds & KSParameters.IsPassword(i)&DELIMITER2
		szKPPIsRequireds = szKPPIsRequireds & KSParameters.IsRequired(i)&DELIMITER2
		szKPPControlTypes = szKPPControlTypes & KSParameters.ControlType(i)&DELIMITER
		szKPPItemLists = szKPPItemLists & KSParameters.ItemList(i)&DELIMITER
		szKPPParents = szKPPParents & KSParameters.GetParent(i)&DELIMITER
		szKPPFolderTypes = szKPPFolderTypes & KSParameters.FolderType(i)&DELIMITER
	next
	end if

	AppObject.Logoff
	Set appObject = Nothing

	Session("jobprop_tmpKPPNames") = RemoveLastDelimiter(szKPPNames)
	Session("jobprop_tmpKPPMsgs") = RemoveLastDelimiter(szKPPMsgs)
	Session("jobprop_tmpKPPValues") = RemoveLastDelimiter(szKPPValues)
	Session("jobprop_tmpKPPOverrides") = RemoveLastDelimiter(szKPPOverrides)
	Session("jobprop_tmpKPPUnits") = RemoveLastDelimiter(szKPPUnits)
	Session("jobprop_tmpKPPTypes") = RemoveLastDelimiter(szKPPTypes)
	Session("jobprop_tmpKPPMinVals") = RemoveLastDelimiter(szKPPMinVals)
	Session("jobprop_tmpKPPMaxVals") = RemoveLastDelimiter(szKPPMaxVals)
	Session("jobprop_tmpKPPLegalChars") = RemoveLastDelimiter(szKPPLegalChars)
	Session("jobprop_tmpKPPMaxSizes") = RemoveLastDelimiter(szKPPMaxSizes)
	Session("jobprop_tmpKPPIsPwds") = RemoveLastDelimiter(szKPPIsPwds)
	Session("jobprop_tmpKPPIsRequireds") = RemoveLastDelimiter(szKPPIsRequireds)
	Session("jobprop_tmpKPPControlTypes") = RemoveLastDelimiter(szKPPControlTypes)
	Session("jobprop_tmpKPPItemLists") = RemoveLastDelimiter(szKPPItemLists)
	Session("jobprop_tmpKPPParents") = RemoveLastDelimiter(szKPPParents)
	Session("jobprop_tmpKPPFolderTypes") = RemoveLastDelimiter(szKPPFolderTypes)
	Session("jobprop_tmpvalueIsLoaded") = true
	Session("jobprop_tmpActionName") = kpname
	Session("jobprop_tmpHasOverrides") = bHasOverrides
	Session("jobprop_tmpOverridesEnabled") = bHasOverrides
end function



function FetchKSActionNames(bUnix, versid)
if bUnix then
	if versid = UXMC_VERSION1 then
	
		'szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and ((v.VersID & 0x2 > 0 and v.Status & 0x100000 = 0) or (v.VersID & 0x2 > 0 and v.Status & 0x100000 > 0))"
		szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and v.VersID & 0x2 > 0"
	else
		szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and ((v.VersID & 0x2 > 0 and v.Status & 0x100000 = 0) or (v.VersID & 0x4 > 0 and v.Status & 0x100000 > 0))"
		'szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and v.VersID & 0x4 > 0 and v.Status & 0x100000 > 0"
	end if
	
else
	if versid = NTMC_VERSION1 then
		szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and v.VersID & 0x1 > 0 and v.Status & 0x100000 = 0"
	else
		szQuery = "DECLARE @KP_ADMIN_ONLY int, @rc int  exec @rc = ifadmin  if (@rc = 1)  BEGIN    select @KP_ADMIN_ONLY = 0x0  END  ELSE  BEGIN    select @KP_ADMIN_ONLY = 0x1  END  select v.VirtualKSID, v.Name, v.Comment, v.Status  from VirtualKS v  where v.Status & 0x8 > 0  and v.Status & @KP_ADMIN_ONLY <> 0x1 and v.VersID & 0x2 > 0 and v.Status & 0x100000 = 0"
	end if
end if

szName = ""
szStatus = ""
Set recordset = GetUncachedRecordset(szQuery)

do while not recordSet.EOF
	
	szName = szName & recordSet("Name") & DELIMITER
	szStatus = szStatus & recordSet("Status") & DELIMITER
	'Response.write(recordSet("VirtualKSID"))
	'Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER & " ")
	'Response.write(" " & DELIMITER & recordSet("Comment") & DELIMITER)

	recordSet.MoveNext
loop
Session("jobprop_ActionKSNames") = RemoveLastDelimiter(szName)
Session("jobprop_ActionKSStatus") = RemoveLastDelimiter(szStatus)
Session("jobprop_actionKSNamesIsLoaded") = true
recordSet.Close
end function

function VerifyRequiredParametersNotEmpty(nVersID)
'Check if required parameters have actual values
	retVal = true
	valArray = Split(Session("jobprop_KPPValues_" & nVersID), DELIMITER)
	requiredArray = Split(Session("jobprop_KPPIsRequireds_" & nVersID), DELIMITER)
	propCount = UBound(valArray) + 1
	for iprop = 0 to propCount-1 
		if UCase(requiredArray(iprop)) = "TRUE" then
			szVal = valArray(iprop)
			if Len(szVal) <= 0 or szVal = DELIMITER3 then
				retVal = false
				exit for
			end if
		end if
	next
	VerifyRequiredParametersNotEmpty = retVal	
end function 

function HasAllAdvConf(versid)
	retVal = true
	bUnix = isUnixKS(Session("jobprop_ksstatus"))
	agentBuildHigh = CInt(Session("jobprop_AgentBuildHigh_" & versid))
	if bUnix and agentBuildHigh < UXAGENT_BUILD_ALL_ADVCONF then
		retVal = false
	end if
'response.write "HasAllAdvConf="&retVal& " agent="&agentBuildHigh
	HasAllAdvConf = retVal
end function

function GetCategory(szName)
	nPos = Instr(szName, "_")
	szCat = ""
	if nPos > 0 Then
' hide ks bags
		szCat = Left(szName, nPos - 1)
	End if
	GetCategory = szCat
end function

function StripCategory(szName)
	nPos = Instr(szName, "_")
	size = Len(szName)
	szVal = ""
	if nPos > 0 Then
' hide ks bags
		szVal = Right(szName, size-nPos)
	End if
	StripCategory = szVal
end function

function QDebug(string)
	newLine = chr(10)
	If (Session("debug")) then
        Response.write(string & newLine)
	End if
End function


function QDebug2(string)
	newLine = chr(10)
'	If (Session("debug")) then
        Response.write(string & newLine)
'	End if
End function


function HtmlCreateKSBagJob()

	Dim KSMatching()
	Dim ix, iy, iz
	machines = Session("jobprop_szMachines")
	kpid = Session("jobprop_ksid")

	Set appObject = CreateAppObject()

	Set KSObject = appObject.KS
	KSObject.SetFilter KSFILTER_KPID, kpid, ""

	KSObject.CommitKS()

	machineArray = split(machines, DELIMITER)
	for i = LBound(machineArray) to UBound(machineArray)
		szMachine = machineArray(i)
		KSObject.addMachName(szMachine)
	Next


	numMemberKSs = KSObject.ParseKSBag()
	'machineArray = GetMachineArray
	'machineCount = GetMachineCount
	redim KSMatching(numMemberKSs, 2)
	memberLoadedArray = Split(Session("jobprop_KSBagMemberIsLoaded"), DELIMITER)
	For ix = 0 to numMemberKSs-1
		if  ix <= Ubound(memberLoadedArray) Then
			if memberLoadedArray(ix) = "TRUE" then
				numVersions = KSObject.MemberVersionCount(ix)
				
				for iVersion = 0 to numVersions-1
					nVersionID = KSObject.MemberVersionIDByIndex(ix, iVersion)
					KSObject.MemberVersionID(ix) = nVersionID
			
					szKSName = KSObject.MemberName(ix)
					Set KSMatching(ix, iVersion) = KSObject.MemberMatching(ix)
					machineCount = KSMatching(ix, iVersion).GetMachineCount()
			
			

					For iy = 0 to machineCount-1
						szMachine = KSMatching(ix, iVersion).GetMachineName(iy)
						numMatchedObject = KSMatching(ix, iVersion).CountMultiMachs(iy)
'response.write "numMatchedObject=" & numMatchedObject
						selArray = Split(Session("jobprop_KSGMatchingSelected_" & ix & "_" & szMachine), DELIMITER)
'response.write "selArray=" & ubound(selArray)
						for iz = 0 to numMatchedObject-1
'we have bug here because 0 object matches for mts yet we still get into this for loop
							if iz <= UBound(selArray) then
								szRequestValue = selArray(iz)
								if szRequestValue = "0" Then
									'QDebug szRequest & "=" & szRequestValue
									KSMatching(ix, iVersion).SelectionStateMultiMachs(iz, iy) = szRequestValue
								End if
							End if
						Next
					Next
				Next
			end if
		end if
	Next


	lastJobId = KSObject.CreateNewJob()
	if (KSObject.Error) Then
		Response.write SC_CREATEJOB_FAILED
	else
	
		Response.write SC_JOB_SUCCESSFULLY_CREATED & "<br><br>"
		%>
		<DIV id="floatingdiv" style="width=550;height=450; overflow:auto">
		<TABLE WIDTH="520" CELLPADDING="0" CELLSPACING="0" BORDER="0">
			<TR>		
				<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead1" HEIGHT="28"><IMG SRC="../images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="../images/clear_dot.gif" BORDER="0" HEIGHT="20" WIDTH="6"></TD>
				<TD CLASS="tablehead1" VALIGN="middle"><B CLASS=white>Parent JobID</B></TD>
				<TD CLASS="tablehead1" VALIGN="middle"><B CLASS=white><%=SC_KNOWLEDGE_SCRIPT%></B></TD>		
				<TD CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="../images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
			</TR><%
		
			szParentJobIDs = ""
			for i = 0 to numMemberKSs - 1
				if len(szParentJobIDs) > 0 Then
					szParentJobIDs = szParentJobIDs
				End if
				'szParentJobIDs = szParentJobIDs & "Parent JobID" & " " & KSObject.MemberJobID(i) & " - " & KSObject.MemberName(i) & chr(10)
				
				if (i mod 2) = 0 then
					szClass = "normrow"
				else
					szClass = "altrow1"
				end if 
				%>
				<TR>
					<TD CLASS=<%=szClass%>>&nbsp;</TD>
					<TD CLASS=<%=szClass%> VALIGN="middle"><%=KSObject.MemberJobID(i)%></TD>
					<TD CLASS=<%=szClass%> VALIGN="middle"><%=KSObject.MemberName(i)%></TD>
					<TD CLASS=<%=szClass%>>&nbsp;</TD>
				</TR><%
			Next
			'Response.write SC_JOB_SUCCESSFULLY_CREATED & ": " & chr(10) & szParentJobIDs
			%>
			<TR>
				<TD CLASS="tablehead1" VALIGN="bottom" ALIGN="left"><IMG SRC="../images/c_gy_bl.gif" BORDEr="0"></TD>
				<TD CLASS="tablehead1" VALIGN="middle">&nbsp;</TD>
				<TD CLASS="tablehead1" VALIGN="middle">&nbsp;</TD>		
				<TD WIDTH="6"  CLASS="tablehead1" VALIGN="bottom" ALIGN="right"><IMG SRC="../images/c_gy_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
			</TR>
		<Table></DIV><%
	End if

End function

function HtmlCreateJob()
	
	Session("debug") = false	
	'Session("debug") = true
	Dim machineArray, nMCVersionCnt, nCurrentVersID, nMCVersionBits, bUnix, nVersID1, nVersID2
	
	'DETERMINE THE VERSID's OF THE KS THAT WE NEED
	bUnix = isUnixKS(Session("jobprop_ksstatus"))
	nMCVersionCnt = Session("jobprop_nMCVersionCount")
	nCurrentVersID = Session("jobprop_nCurrentVersID")
	nMCVersionBits = Session("jobprop_nMCVersionBits")
	
	if nMCVersionCnt > 1 then 'MULTIPLE VERSIONS REQUIRED
		if bUnix then
			nVersID1 = UXMC_VERSION1
			nVersID2 = UXMC_VERSION2
		else
			nVersID1 = NTMC_VERSION1
			nVersID2 = NTMC_VERSION2
		end if
	else
		nVersID1 = nCurrentVersID 
	end if
	
	set appObject = CreateAppObject()

	kpid = Session("jobprop_ksid")'Request("kpid")
	machine = Session("jobprop_szMachines")'Request("machine")

	szParentJobIDs = ""

	 Set KSObject = AppObject.KS
	 KSObject.SetFilter KSFILTER_KPID, kpid, ""
		if (KSObject.Error) then
			Response.write SC_COULD_NOT_LOCATE_KS & "!"
		end if


	KSObject.CommitKS
	nColumn = KSObject.Fields.IndexFromName("Name")
	szKSName = KSObject.GetField(nColumn)

	machineArray = split(machine, DELIMITER)
	for i = LBound(machineArray) to UBound(machineArray)
		szMachine = machineArray(i)
		machine = right(machine, Len(machine) - nPos)
		KSObject.addMachName szMachine
	Next

	Set KSProperties = KSObject.ParseMultiMachs()

'SET THE VERSION ID, IF MULTIPLE VERSIONS IS NEEDED, USE THE LATEST VERSION FIRST 
'if nMCVersionCnt > 1 then 'MULTIPLE VERSIONS REQUIRED
KSProperties.VersionID = nVersID1

'DO SCHEDULING
if Session("jobprop_schedIsLoaded_" & nVersID1) then
	scheduleMode = Session("jobprop_ScheduleMode_" & nVersID1) 
	iteration = Session("jobprop_Iteration_" & nVersID1) 
	monthlyUnit = Session("jobprop_MonthlyUnit_" & nVersID1) 
	intervalUnit = Session("jobprop_IntervalUnit_" & nVersID1) 
	everyNTimes = Session("jobprop_EveryNTimes_" & nVersID1) 
	everyNDays = Session("jobprop_EveryNDays_" & nVersID1) 
	everyNWeeks = Session("jobprop_EveryNWeeks_" & nVersID1) 
	startDate = Session("jobprop_StartDate_" & nVersID1) 
	startTime = Session("jobprop_StartTime_" & nVersID1) 
	endDate = Session("jobprop_EndDate_" & nVersID1) 
	endTime = Session("jobprop_EndTime_" & nVersID1) 
	relativeInterval = Session("jobprop_RelativeInterval_" & nVersID1) 
'response.write "endDate="&endDate

	nScheduleMode = CInt(scheduleMode)
'response.write nScheduleMode
		if nScheduleMode <= SCHEDULE_XTIMES Then
			if ((startDate = "0") and (startTime = "0")) Then
				bStartNow = true
			else
				bStartNow = false
			End if
		Else
			if ((startDate = "0") and (startTime = "999999")) Then
				bStartNow = true
			else
				bStartNow = false
			End if
			if startTime = "999999" Then
			   startTime = 0
			End if
			if endTime = "999999" Then
			   endTime = 0
			End if
		End if


	if endDate = CStr(STOP_NEVER_DATE) Then
		nStopType = STOP_TIME_NEVER
		QDebug("STOP_TIME_NEVER")
	elseif CStr(iteration) <> CStr(NEVER_ITERATIONS) Then
		if nScheduleMode = SCHEDULE_INTERVAL then
			nStopType = STOP_TIME_ON
		else
			nStopType = STOP_TIME_ITERATION
		end if
		QDebug("STOP_TIME_ITERATION")
	else
		nStopType = STOP_TIME_ON
		QDebug("STOP_TIME_ON")
	End if

	nEveryNTimes = CInt(everyNTimes)
	if (nEveryNTimes = 0) Then
		nDailyFreq = DAILY_FREQ_ONCE
	else
		nDailyFreq = DAILY_FREQ_EVERY
	End if



	Select Case (nScheduleMode)
		case SCHEDULE_RUNONCE
			KSProperties.SetRunOnceScheduling bStartNow, startDate, startTime
			QDebug("KSProperties.SetRunOnceScheduling " & bStartNow & ", " & startDate & ", " & startTime)
		case SCHEDULE_INTERVAL
			'KSProperties.SetIntervalScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
			KSProperties.SetIntervalScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
			QDebug("KSProperties.SetIntervalScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
		case SCHEDULE_XTIMES
			KSProperties.SetXTimesScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
			QDebug("KSProperties.SetXTimesScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
		case SCHEDULE_DAILY
			KSProperties.SetDailyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNTimes, Startdate, Enddate, startTime, endTime
			QDebug("KSProperties.SetDailyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNTimes & ", " & Startdate & ", " & Enddate & ", " & startTime & ", " & endTime)
		case SCHEDULE_WEEKLY
			KSProperties.SetWeeklyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
			QDebug("KSProperties.SetWeeklyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
		case SCHEDULE_MONTHLY
			KSProperties.SetMonthlyScheduling bStartNow, nStopType, monthlyUnit, nDailyFreq, intervalUnit, everyNDays, relativeInterval, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
			QDebug("KSProperties.SetMonthlyScheduling " & bStartNow & ", " & nStopType & ", " & monthlyUnit & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & relativeInterval & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
	End Select

end if 'END SCHEDULING


'DO PARAMETERS
if Session("jobprop_valueIsLoaded_" & nVersID1) then
	set KSParameters = KSProperties.Parameters
	parmCount = KSParameters.Count
	valArray = Split(Session("jobprop_KPPValues_" & nVersID1), DELIMITER)
	
	'visibleParmCount can be less that parmCount if some of the params are hidden
	visibleParmCount = UBound(valArray)+1 

	if parmCount = 1 then 'special cond
		if valArray(0) = DELIMITER3 then
			valArray(0) = ""
		end if
	end if

	visibleValueIdx = 0
	for valueCount = 0 to parmCount - 1
		if not KSParameters.IsHidden(valueCount) then
			if visibleValueIdx < visibleParmCount then
				valueRequest = "value"&visibleValueIdx
				value = valArray(visibleValueIdx)
				QDebug(valueRequest & ": "&value)
				KSParameters.Value(valueCount) = value
				'DISABLE OVERRIDES
				if Session("jobprop_HasOverrides_" & nVersID1) then
					if not Session("jobprop_OverridesEnabled_" & nVersID1) then
						KSParameters.SetOverrideValue valueCount, "", ""
'Response.write "overtest4"								
					end if
				end if
				visibleValueIdx = visibleValueIdx + 1
			end if
		end if
	next
end if'END PARAMETERS




' DO ACTIONS
if Session("jobprop_actionIsLoaded_" & nVersID1) then
	set KSActions = KSProperties.Actions
	
	'DELETE ALL DEFAULT ACTIONS FIRST
	oldactCount = KSActions.Count
	for actidx = 0 to oldactCount-1
		KSActions.Value(actidx) = "AKP_NULL"
	next

	nameArray = Split(Session("jobprop_ActionName_" & nVersID1), DELIMITER)
	locArray = Split(Session("jobprop_ActionLoc_" & nVersID1), DELIMITER)
	proxyArray = Split(Session("jobprop_ActionProxy_" & nVersID1), DELIMITER)
	typeArray = Split(Session("jobprop_ActionType_" & nVersID1), DELIMITER)
	repeatArray = Split(Session("jobprop_ActionRepeat_" & nVersID1), DELIMITER)
	schedArray = Split(Session("jobprop_ActionSched_" & nVersID1), DELIMITER)
	actparamArray = Split(Session("jobprop_ActionParam_" & nVersID1), DELIMITER)
	overridesEnabledArray = Split(Session("jobprop_ActionOverridesEnabled_" & nVersID1), DELIMITER)
	hasOverridesArray = Split(Session("jobprop_ActionHasOverrides_" & nVersID1), DELIMITER)
	
	newactCount = UBound(nameArray)+1

	for actidx = 0 to newactCount-1	
	Action = nameArray(actidx)
	ActionLocation = locArray(actidx)	
	if 	ActionLocation = "3" then
		ActionLocationProxy = proxyArray(actidx)
'response.write "ActionLocationProxy="&ActionLocationProxy	
	else
		ActionLocationProxy = ""
	end if	
	ActionType = typeArray(actidx)
	if ActionType = "2" then
		ActionTypeRepeat = repeatArray(actidx)		
	else
		ActionTypeRepeat = 0
	end if
	
	ActionSchedule = schedArray(actidx)
	ActionParameterCount = 0'Request("ActionParameterCount" & i)
'response.write "Action="&Action
'response.write "ActionLocation="&ActionLocation
'response.write "ActionType="&ActionType
'response.write "ActionSchedule="&ActionSchedule

	nIndex = KSActions.AddAction(Action)
'response.write "nIndex="&nIndex
	If nIndex >= 0 Then
		KSActions.ActionLocation(nIndex) = ActionLocation
		KSActions.ActionHost(nIndex) = ActionLocationProxy
		KSActions.ActionType(nIndex) = ActionType
		if ActionType = "2" then
			KSActions.RepeatCnt(nIndex) = ActionTypeRepeat
		end if
		KSActions.ActionSchedule(nIndex) = ActionSchedule

		'action params
		szActparams = actparamArray(actidx)
		bOverridesEnabled = CBool(overridesEnabledArray(actidx))
		bHasOverrides = CBool(hasOverridesArray(actidx))
	'	actparamcnt = UBound(actvalArray) + 1

		if szActparams <> " " then
			actvalArray = Split(szActparams, DELIMITER2)
			Set KSActionParameters = KSActions.Parameters(nIndex)
			actparamcnt = KSActionParameters.Count
			if actparamcnt = 1 then 'special cond
				if actvalArray(0) = DELIMITER3 then
					actvalArray(0) = ""
				end if
			end if
	
			for valueCount = 0 to actparamcnt - 1
				valueRequest = "value"&valueCount
				value = actvalArray(valueCount)
				QDebug(valueRequest & ": "&value)
				KSActionParameters.Value(valueCount) = value
				'DISABLE OVERRIDES
				if bHasOverrides then
					if not bOverridesEnabled then
						KSActionParameters.SetOverrideValue valueCount, "", ""
'Response.write "overtest1"						
					end if
				end if
			next

		end if
	end if
	next
end if	
' END ACTIONS




'DO MATCHING
if Session("jobprop_matchingIsLoaded_" & nVersID1) then
	set KSMatching = KSProperties.Matching
	' this needs to be readjusted for multi machines and ks bags

	'machineArray = GetMachineArray
	' look from matching-<machine>-<ks_name>-0, 1, 2, etc
	machineCount = KSMatching.GetMachineCount()
	for i = 0 to machineCount - 1
		machname = KSMatching.GetMachineName(i)
	'response.write machname
		selArray = Split(Session("jobprop_objselect_" & machname), DELIMITER)
		nMatchingCount = KSMatching.CountMultiMachs(i)
		for j = 0 to nMatchingCount - 1
			'szRequest = "matching-" & machineArray(i) & "-" & szKSName & "-" & j
			szRequestValue = selArray(j)
			if szRequestValue = "0" Then
				KSMatching.SelectionStateMultiMachs(j, i) = False
			'	QDebug "<BR>" & szRequest = szRequestValue
			End if
		next
	next
end if
'END MATCHING

'DO ADVCONF
if Session("jobprop_advconfIsLoaded_" & nVersID1) then
KsProperties.CollapsingInterval = Session("jobprop_CollapsingInterval_" & nVersID1)
KsProperties.UseLastEvent = Session("jobprop_UseLastEvent_" & nVersID1)
KsProperties.EventOccurrences = Session("jobprop_EventOccurrences_" & nVersID1)

KsProperties.EventInterval = Session("jobprop_EventInterval_" & nVersID1)

' don't know what to do here
' yep, looks right
KSProperties.StateChange = Session("jobprop_StateChange_" & nVersID1)
'KsProperties.StateChangeSeverity = Session("jobprop_StateChangeSeverity_" & nVersID1)
KsProperties.StateChangeSeverity = Session("jobprop_StateChangeSeverity_" & nVersID1)
KsProperties.AutoAck = Session("jobprop_AutoAck_" & nVersID1)
KsProperties.DataCollectCfg = Session("jobprop_DataCollectCfg_" & nVersID1)
KsProperties.DataCollectIter = Session("jobprop_DataCollectIter_" & nVersID1)
KsProperties.DataCollectAverage = Session("jobprop_DataCollectAverage_" & nVersID1)
KsProperties.DataCollectOnEvent = Session("jobprop_DataCollectOnEvent_" & nVersID1)
KsProperties.DataCollectOnEventStop = Session("jobprop_DataCollectOnEventStop_" & nVersID1)
KsProperties.DataUploadRDB = Session("jobprop_DataUploadRDB_" & nVersID1)
end if
'END ADVCONF



'SET THE VERSION ID, IF MULTIPLE VERSIONS IS NEEDED, USE THE LATEST VERSION FIRST 
if nMCVersionCnt > 1 then 'MULTIPLE VERSIONS REQUIRED
KSProperties.VersionID = nVersID2

	'DO SCHEDULING
	if Session("jobprop_schedIsLoaded_" & nVersID2) then
		scheduleMode = Session("jobprop_ScheduleMode_" & nVersID2) 
		iteration = Session("jobprop_Iteration_" & nVersID2) 
		monthlyUnit = Session("jobprop_MonthlyUnit_" & nVersID2) 
		intervalUnit = Session("jobprop_IntervalUnit_" & nVersID2) 
		everyNTimes = Session("jobprop_EveryNTimes_" & nVersID2) 
		everyNDays = Session("jobprop_EveryNDays_" & nVersID2) 
		everyNWeeks = Session("jobprop_EveryNWeeks_" & nVersID2) 
		startDate = Session("jobprop_StartDate_" & nVersID2) 
		startTime = Session("jobprop_StartTime_" & nVersID2) 
		endDate = Session("jobprop_EndDate_" & nVersID2) 
		endTime = Session("jobprop_EndTime_" & nVersID2) 
		relativeInterval = Session("jobprop_RelativeInterval_" & nVersID2) 
	'response.write "endDate="&endDate

		nScheduleMode = CInt(scheduleMode)
			if nScheduleMode <= SCHEDULE_XTIMES Then
				if ((startDate = "0") and (startTime = "0")) Then
					bStartNow = true
				else
					bStartNow = false
				End if
			Else
				if ((startDate = "0") and (startTime = "999999")) Then
					bStartNow = true
				else
					bStartNow = false
				End if
				if startTime = "999999" Then
				   startTime = 0
				End if
				if endTime = "999999" Then
				   endTime = 0
				End if
			End if


		if endDate = CStr(STOP_NEVER_DATE) Then
			nStopType = STOP_TIME_NEVER
			QDebug("STOP_TIME_NEVER")
		elseif CStr(iteration) <> CStr(NEVER_ITERATIONS) Then
			nStopType = STOP_TIME_ITERATION
			QDebug("STOP_TIME_ITERATION")
		else
			nStopType = STOP_TIME_ON
			QDebug("STOP_TIME_ON")
		End if

		nEveryNTimes = CInt(everyNTimes)
		if (nEveryNTimes = 0) Then
			nDailyFreq = DAILY_FREQ_ONCE
		else
			nDailyFreq = DAILY_FREQ_EVERY
		End if


		Select Case (nScheduleMode)
			case SCHEDULE_RUNONCE
				KSProperties.SetRunOnceScheduling bStartNow, startDate, startTime
				QDebug("KSProperties.SetRunOnceScheduling " & bStartNow & ", " & startDate & ", " & startTime)
			case SCHEDULE_INTERVAL
				'KSProperties.SetIntervalScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
				KSProperties.SetIntervalScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
				QDebug("KSProperties.SetIntervalScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
			case SCHEDULE_XTIMES
				KSProperties.SetXTimesScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
				QDebug("KSProperties.SetXTimesScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
			case SCHEDULE_DAILY
				KSProperties.SetDailyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNTimes, Startdate, Enddate, startTime, endTime
				QDebug("KSProperties.SetDailyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNTimes & ", " & Startdate & ", " & Enddate & ", " & startTime & ", " & endTime)
			case SCHEDULE_WEEKLY
				KSProperties.SetWeeklyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
				QDebug("KSProperties.SetWeeklyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
			case SCHEDULE_MONTHLY
				KSProperties.SetMonthlyScheduling bStartNow, nStopType, monthlyUnit, nDailyFreq, intervalUnit, everyNDays, relativeInterval, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
				QDebug("KSProperties.SetMonthlyScheduling " & bStartNow & ", " & nStopType & ", " & monthlyUnit & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & relativeInterval & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
		End Select

	end if 'END SCHEDULING


	'DO PARAMETERS
	if Session("jobprop_valueIsLoaded_" & nVersID2) then
		set KSParameters2 = KSProperties.Parameters
		parmCount = KSParameters2.Count
		valArray = Split(Session("jobprop_KPPValues_" & nVersID2), DELIMITER)
		if parmCount = 1 then 'special cond
			if valArray(0) = DELIMITER3 then
				valArray(0) = ""
			end if
		end if

		for valueCount = 0 to parmCount - 1
			valueRequest = "value"&valueCount
			value = valArray(valueCount)
			QDebug(valueRequest & ": "&value)
			KSParameters2.Value(valueCount) = value
			'DISABLE OVERRIDES
			if Session("jobprop_HasOverrides_" & nVersID2) then
				if not Session("jobprop_OverridesEnabled_" & nVersID2) then
					KSParameters.SetOverrideValue valueCount, "", ""
'Response.write "overtest3"						
				end if
			end if
		next
	end if'END PARAMETERS




	' DO ACTIONS
	if Session("jobprop_actionIsLoaded_" & nVersID2) then
		set KSActions2 = KSProperties.Actions
		
		'DELETE ALL DEFAULT ACTIONS FIRST
		oldactCount = KSActions2.Count
		for actidx = 0 to oldactCount-1
			KSActions2.Value(actidx) = "AKP_NULL"
		next

		nameArray = Split(Session("jobprop_ActionName_" & nVersID2), DELIMITER)
		locArray = Split(Session("jobprop_ActionLoc_" & nVersID2), DELIMITER)
		proxyArray = Split(Session("jobprop_ActionProxy_" & nVersID2), DELIMITER)
		typeArray = Split(Session("jobprop_ActionType_" & nVersID2), DELIMITER)
		repeatArray = Split(Session("jobprop_ActionRepeat_" & nVersID2), DELIMITER)
		schedArray = Split(Session("jobprop_ActionSched_" & nVersID2), DELIMITER)
		actparamArray = Split(Session("jobprop_ActionParam_" & nVersID2), DELIMITER)
		overridesEnabledArray = Split(Session("jobprop_ActionOverridesEnabled_" & nVersID2), DELIMITER)
		hasOverridesArray = Split(Session("jobprop_ActionHasOverrides_" & nVersID2), DELIMITER)
	
		newactCount = UBound(nameArray)+1

		for actidx = 0 to newactCount-1	
		Action = nameArray(actidx)
		ActionLocation = locArray(actidx)
		ActionLocationProxy = proxyArray(actidx)
		ActionType = typeArray(actidx)
		ActionTypeRepeat = repeatArray(actidx)
		ActionSchedule = schedArray(actidx)
		ActionParameterCount = 0'Request("ActionParameterCount" & i)
		nIndex = KSActions2.AddAction(Action)

		If nIndex >= 0 Then
			KSActions2.ActionLocation(nIndex) = ActionLocation
			KSActions2.ActionHost(nIndex) = ActionLocationProxy
			KSActions2.ActionType(nIndex) = ActionType
			if ActionType = "2" then
				KSActions2.RepeatCnt(nIndex) = ActionTypeRepeat
			end if
			KSActions2.ActionSchedule(nIndex) = ActionSchedule

			'action params
			szActparams = actparamArray(actidx)
			bOverridesEnabled = CBool(overridesEnabledArray(actidx))
			bHasOverrides = CBool(hasOverridesArray(actidx))
		'	actparamcnt = UBound(actvalArray) + 1

			if szActparams <> " " then
				actvalArray = Split(szActparams, DELIMITER2)
				Set KSActionParameters = KSActions2.Parameters(nIndex)
				actparamcnt = KSActionParameters.Count
				if actparamcnt = 1 then 'special cond
					if actvalArray(0) = DELIMITER3 then
						actvalArray(0) = ""
					end if
				end if
		
				for valueCount = 0 to actparamcnt - 1
					valueRequest = "value"&valueCount
					value = actvalArray(valueCount)
					QDebug(valueRequest & ": "&value)
					KSActionParameters.Value(valueCount) = value
					'DISABLE OVERRIDES
					if bHasOverrides then
						if not bOverridesEnabled then
							KSActionParameters.SetOverrideValue valueCount, "", ""
'	Response.write "overtest2"						
						end if
					end if
				next

			end if
		end if
		next
	end if	
	' END ACTIONS




	'DO MATCHING
	if Session("jobprop_matchingIsLoaded_" & nVersID2) then
		set KSMatching2 = KSProperties.Matching
		' this needs to be readjusted for multi machines and ks bags

		'machineArray = GetMachineArray
		' look from matching-<machine>-<ks_name>-0, 1, 2, etc
		machineCount = KSMatching2.GetMachineCount()
		for i = 0 to machineCount - 1
			machname = KSMatching2.GetMachineName(i)
		'response.write machname
			selArray = Split(Session("jobprop_objselect_" & machname), DELIMITER)
			nMatchingCount = KSMatching2.CountMultiMachs(i)
			for j = 0 to nMatchingCount - 1
				'szRequest = "matching-" & machineArray(i) & "-" & szKSName & "-" & j
				szRequestValue = selArray(j)
				if szRequestValue = "0" Then
					KSMatching2.SelectionStateMultiMachs(j, i) = False
				'	QDebug "<BR>" & szRequest = szRequestValue
				End if
			next
		next
	end if
	'END MATCHING

	'DO ADVCONF
	if Session("jobprop_advconfIsLoaded_" & nVersID2) then
	KsProperties.CollapsingInterval = Session("jobprop_CollapsingInterval_" & nVersID2)
	KsProperties.UseLastEvent = Session("jobprop_UseLastEvent_" & nVersID2)
	KsProperties.EventOccurrences = Session("jobprop_EventOccurrences_" & nVersID2)

	KsProperties.EventInterval = Session("jobprop_EventInterval_" & nVersID2)

	' don't know what to do here
	' yep, looks right
	KSProperties.StateChange = Session("jobprop_StateChange_" & nVersID2)
	'KsProperties.StateChangeSeverity = Session("jobprop_StateChangeSeverity_" & nVersID2)
	KsProperties.StateChangeSeverity = Session("jobprop_StateChangeSeverity_" & nVersID2)
	KsProperties.AutoAck = Session("jobprop_AutoAck_" & nVersID2)
	KsProperties.DataCollectCfg = Session("jobprop_DataCollectCfg_" & nVersID2)
	KsProperties.DataCollectIter = Session("jobprop_DataCollectIter_" & nVersID2)
	KsProperties.DataCollectAverage = Session("jobprop_DataCollectAverage_" & nVersID2)
	KsProperties.DataCollectOnEvent = Session("jobprop_DataCollectOnEvent_" & nVersID2)
	KsProperties.DataCollectOnEventStop = Session("jobprop_DataCollectOnEventStop_" & nVersID2)
	KsProperties.DataUploadRDB = Session("jobprop_DataUploadRDB_" & nVersID2)
	end if
	'END ADVCONF
end if 'multi-versions

	parentJobId = KSObject.CreateNewJob()
'parentJobId = 1
	if (KSObject.Error) Then
		Response.write SC_CREATEJOB_FAILED
	else
        	szParentJobIDs = szParentJobIDs & "Parent JobID" & " " & parentJobId & " - " & szKSName & chr(10)
		Response.write SC_JOB_SUCCESSFULLY_CREATED & ": " & chr(10) & szParentJobIDs
	end if
	FreeKSResourceStrings
	
end function

Function HasMatchingObjectSelected(szMachine)
	retVal = false
	if Len(szMachine) > 0 then
		if Len(Session("jobprop_objselect_" & szMachine)) > 0 then
			selArray = Split(Session("jobprop_objselect_" & szMachine), DELIMITER)
			for iObject = LBound(selArray) to UBound(selArray)
				if selArray(iObject) <> "0" then
					retVal = true
					exit for
				end if
			next
		end if
	end if
	HasMatchingObjectSelected = retVal
End Function

Function FindObjName(theArray, ByVal szMachine, ByVal szObj)
	For i = LBound(theArray) to UBound(theArray)
		theValue = Trim(szMachine) & "\\" & Trim(szObj)
		if theValue = Trim(theArray(i)) Then
			FindObjName = True
			Exit Function
		End if
	Next
	FindObjName = False
End Function

Function SaveObjectSelectionState(szKSGMemberIdx, szSelectedObjs, versid)
	'machArray = Split(Session("jobprop_szMachines_" & versid), DELIMITER)
	machArray = Split(Session("jobprop_KSGMatchingMachines_"  & szKSGMemberIdx & "_" & versid), DELIMITER)
	nMachineCount = UBound(machArray) + 1	
	updatedArray = Split(szSelectedObjs, ",")
		
	for iMach = 0 to UBound(machArray)'nMachineCount
		machname = machArray(iMach)		
		objArray = Split(Session("jobprop_KSGMatchingName_" & szKSGMemberIdx & "_" & machname), DELIMITER)	
		objIDArray = Split(Session("jobprop_KSGMatchingObjID_" & szKSGMemberIdx & "_" & machname), DELIMITER)	
'Response.Write "objarraysize="&Ubound(objArray)			
		szSelectList = ""
		for iObj = 0 to UBound(objArray)
			if FindObjName(updatedArray, machname, objIDArray(iObj)) then
			'	selArray(iObj) = 1
				szSelectList = szSelectList & "1" & DELIMITER
			else
			'	selArray(iObj) = 0
				szSelectList = szSelectList & "0" & DELIMITER
			end if						
		next
		'save back to session variable
		szSelectList = RemoveLastDelimiter(szSelectList)
		Session("jobprop_KSGMatchingSelected_" & szKSGMemberIdx & "_" & machname) = szSelectList	
'Response.Write "Saving Session('jobprop_KSGMatchingSelected_" & szKSGMemberIdx & "_" & iMach & "')=" & szSelectList
	next
End Function

Function FreeKSList()

	'FetchKSs
	Session("jobprop_szKSNames") = ""
	Session("jobprop_szCategories") = ""
	Session("jobprop_szKSIDs") = ""
	Session("jobprop_szComments") = ""
	Session("jobprop_szKSVersIDs") = ""
	Session("jobprop_szStatus") = ""
End Function

Function FreeKSBAGResourceStrings()

	Session("jobprop_szKSBagMemberNames") = RemoveLastDelimiter(szKSNames)
	Session("jobprop_KSBagMemberIsLoaded") = RemoveLastDelimiter(szIsLoaded)
	
	'FetchMemberKSMatching
	if Session("jobprop_AllMachinesIsLoaded") = true then
		Session("jobprop_szAllMachines") = ""
		Session("jobprop_AllMachinesIsLoaded") = false
	end if
End Function

Function FreeProxyMachineList()

	'FetchAllMachines
	if Session("jobprop_AllMachinesIsLoaded") = true then
		Session("jobprop_szAllMachines") = ""
		Session("jobprop_AllMachinesIsLoaded") = false
	end if
End Function

Function FreeActionNamesList()

	'FetchKSActionNames
	if Session("jobprop_actionKSNamesIsLoaded") = true then
		Session("jobprop_ActionKSNames") = ""
		Session("jobprop_ActionKSStatus") = ""
		Session("jobprop_actionKSNamesIsLoaded") = false
	end if
End Function

Function FreeKSValuesList()

	'FetchKSValues
	if Session("jobprop_valueIsLoaded_" & UXMC_VERSION1) = true then
		Session("jobprop_KPPNames_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPMsgs_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPValues_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPUnits_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPTypes_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPMinVals_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPMaxVals_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPLegalChars_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPMaxSizes_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPIsPwds_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPIsRequireds_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPControlTypes_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPItemLists_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPParents_" & UXMC_VERSION1) = ""
		Session("jobprop_KPPFolderTypes_" & UXMC_VERSION1) = ""
		Session("jobprop_valueIsLoaded_" & UXMC_VERSION1) = false
	end if
	if Session("jobprop_valueIsLoaded_" & UXMC_VERSION2) = true then
		Session("jobprop_KPPNames_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPMsgs_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPValues_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPUnits_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPTypes_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPMinVals_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPMaxVals_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPLegalChars_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPMaxSizes_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPIsPwds_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPIsRequireds_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPControlTypes_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPItemLists_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPParents_" & UXMC_VERSION2) = ""
		Session("jobprop_KPPFolderTypes_" & UXMC_VERSION2) = ""
		Session("jobprop_valueIsLoaded_" & UXMC_VERSION2) = false
	end if
	if Session("jobprop_valueIsLoaded_" & NTMC_VERSION1) = true then
		Session("jobprop_KPPNames_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPMsgs_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPValues_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPUnits_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPTypes_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPMinVals_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPMaxVals_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPLegalChars_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPMaxSizes_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPIsPwds_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPIsRequireds_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPControlTypes_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPItemLists_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPParents_" & NTMC_VERSION1) = ""
		Session("jobprop_KPPFolderTypes_" & NTMC_VERSION1) = ""
		Session("jobprop_valueIsLoaded_" & NTMC_VERSION1) = false
	end if
	if Session("jobprop_valueIsLoaded_" & NTMC_VERSION2) = true then
		Session("jobprop_KPPNames_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPMsgs_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPValues_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPUnits_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPTypes_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPMinVals_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPMaxVals_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPLegalChars_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPMaxSizes_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPIsPwds_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPIsRequireds_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPControlTypes_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPItemLists_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPParents_" & NTMC_VERSION2) = ""
		Session("jobprop_KPPFolderTypes_" & NTMC_VERSION2) = ""
		Session("jobprop_valueIsLoaded_" & NTMC_VERSION2) = false
	end if
End Function

Function FreeActionKSValues()

	'FetchKSActionValues
	Session("jobprop_tmpKPPNames") = ""
	Session("jobprop_tmpKPPMsgs") = ""
	Session("jobprop_tmpKPPValues") = ""
	Session("jobprop_tmpKPPUnits") = ""
	Session("jobprop_tmpKPPTypes") = ""
	Session("jobprop_tmpKPPMinVals") = ""
	Session("jobprop_tmpKPPMaxVals") = ""
	Session("jobprop_tmpKPPLegalChars") = ""
	Session("jobprop_tmpKPPMaxSizes") = ""
	Session("jobprop_tmpKPPIsPwds") = ""
	Session("jobprop_tmpKPPIsRequireds") = ""
	Session("jobprop_tmpKPPControlTypes") = ""
	Session("jobprop_tmpKPPItemLists") = ""
	Session("jobprop_tmpKPPParents") = ""
	Session("jobprop_tmpKPPFolderTypes") = ""
	Session("jobprop_tmpvalueIsLoaded") = false
	Session("jobprop_tmpActionName") = ""
End Function

Function FreeKSSchedule()

	'FetchKSSchedule
	'none of the Session vars are freed because they are not string arrays
	if Session("jobprop_schedIsLoaded_" & UXMC_VERSION1) = true then
		Session("jobprop_schedIsLoaded_" & UXMC_VERSION1) = false
	end if
	if Session("jobprop_schedIsLoaded_" & UXMC_VERSION2) = true then
		Session("jobprop_schedIsLoaded_" & UXMC_VERSION2) = false
	end if
	if Session("jobprop_schedIsLoaded_" & NTMC_VERSION1) = true then
		Session("jobprop_schedIsLoaded_" & NTMC_VERSION1) = false
	end if
	if Session("jobprop_schedIsLoaded_" & NTMC_VERSION2) = true then
		Session("jobprop_schedIsLoaded_" & NTMC_VERSION2) = false
	end if
End Function

Function FreeKSActionsList()

	'FetchKSActions
	if Session("jobprop_actionIsLoaded_" & UXMC_VERSION1) = true then
		Session("jobprop_ActionName_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionLoc_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionProxy_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionType_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionRepeat_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionSched_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionParam_" & UXMC_VERSION1) = ""
		Session("jobprop_ActionCustomSched_" & UXMC_VERSION1) = ""
		Session("jobprop_actionIsLoaded_" & UXMC_VERSION1) = false
	end if
	if Session("jobprop_actionIsLoaded_" & UXMC_VERSION2) = true then
		Session("jobprop_ActionName_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionLoc_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionProxy_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionType_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionRepeat_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionSched_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionParam_" & UXMC_VERSION2) = ""
		Session("jobprop_ActionCustomSched_" & UXMC_VERSION2) = ""
		Session("jobprop_actionIsLoaded_" & UXMC_VERSION2) = false
	end if
	if Session("jobprop_actionIsLoaded_" & NTMC_VERSION1) = true then
		Session("jobprop_ActionName_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionLoc_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionProxy_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionType_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionRepeat_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionSched_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionParam_" & NTMC_VERSION1) = ""
		Session("jobprop_ActionCustomSched_" & NTMC_VERSION1) = ""
		Session("jobprop_actionIsLoaded_" & NTMC_VERSION1) = false
	end if
	if Session("jobprop_actionIsLoaded_" & NTMC_VERSION2) = true then
		Session("jobprop_ActionName_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionLoc_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionProxy_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionType_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionRepeat_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionSched_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionParam_" & NTMC_VERSION2) = ""
		Session("jobprop_ActionCustomSched_" & NTMC_VERSION2) = ""
		Session("jobprop_actionIsLoaded_" & NTMC_VERSION2) = false
	end if
End Function

Function FreeKSAdvConf()

	'FetchKSAdvConf
	'none of the Session vars are freed because they are not string arrays
	if Session("jobprop_advconfIsLoaded_" & UXMC_VERSION1) = true then
		Session("jobprop_advconfIsLoaded_" & UXMC_VERSION1) = false
	end if
	if Session("jobprop_advconfIsLoaded_" & UXMC_VERSION2) = true then
		Session("jobprop_advconfIsLoaded_" & UXMC_VERSION2) = false
	end if
	if Session("jobprop_advconfIsLoaded_" & NTMC_VERSION1) = true then
		Session("jobprop_advconfIsLoaded_" & NTMC_VERSION1) = false
	end if
	if Session("jobprop_advconfIsLoaded_" & NTMC_VERSION2) = true then
		Session("jobprop_advconfIsLoaded_" & NTMC_VERSION2) = false
	end if
End Function

Function FreeMatchingList()

	'FetchMatching
	if Session("jobprop_matchingIsLoaded_" & UXMC_VERSION1) = true then
		if Len(Session("jobprop_MatchingMachines_" & UXMC_VERSION1)) > 0 then
			machArray = Split(Session("jobprop_MatchingMachines_" & UXMC_VERSION1), DELIMITER)
			for iMach = 0 to UBound(machArray)
				tmpMachine = machArray(iMach)
				Session("jobprop_objname_" & tmpMachine) = ""
				Session("jobprop_objselect_" & tmpMachine) = ""
				Session("jobprop_objid_" & tmpMachine) = ""
			next
			Session("jobprop_MatchingMachines_" & UXMC_VERSION1) = ""
		end if
		Session("jobprop_matchingIsLoaded_" & UXMC_VERSION1) = false
	end if
	if Session("jobprop_matchingIsLoaded_" & UXMC_VERSION2) = true then
		if Len(Session("jobprop_MatchingMachines_" & UXMC_VERSION2)) > 0 then
			machArray = Split(Session("jobprop_MatchingMachines_" & UXMC_VERSION2), DELIMITER)
			for iMach = 0 to UBound(machArray)
				tmpMachine = machArray(iMach)
				Session("jobprop_objname_" & tmpMachine) = ""
				Session("jobprop_objselect_" & tmpMachine) = ""
				Session("jobprop_objid_" & tmpMachine) = ""
			next
			Session("jobprop_MatchingMachines_" & UXMC_VERSION2) = ""
		end if
		Session("jobprop_matchingIsLoaded_" & UXMC_VERSION2) = false
	end if
	if Session("jobprop_matchingIsLoaded_" & NTMC_VERSION1) = true then
		if Len(Session("jobprop_MatchingMachines_" & NTMC_VERSION1)) > 0 then
			machArray = Split(Session("jobprop_MatchingMachines_" & NTMC_VERSION1), DELIMITER)
			for iMach = 0 to UBound(machArray)
				tmpMachine = machArray(iMach)
				Session("jobprop_objname_" & tmpMachine) = ""
				Session("jobprop_objselect_" & tmpMachine) = ""
				Session("jobprop_objid_" & tmpMachine) = ""
			next
			Session("jobprop_MatchingMachines_" & NTMC_VERSION1) = ""
		end if
		Session("jobprop_matchingIsLoaded_" & NTMC_VERSION1) = false
	end if
	if Session("jobprop_matchingIsLoaded_" & NTMC_VERSION2) = true then
		if Len(Session("jobprop_MatchingMachines_" & NTMC_VERSION2)) > 0 then
			machArray = Split(Session("jobprop_MatchingMachines_" & NTMC_VERSION2), DELIMITER)
			for iMach = 0 to UBound(machArray)
				tmpMachine = machArray(iMach)
				Session("jobprop_objname_" & tmpMachine) = ""
				Session("jobprop_objselect_" & tmpMachine) = ""
				Session("jobprop_objid_" & tmpMachine) = ""
			next
			Session("jobprop_MatchingMachines_" & NTMC_VERSION2) = ""
		end if
		Session("jobprop_matchingIsLoaded_" & NTMC_VERSION2) = false
	end if
End Function

Function FreeMatchingMachines()
	'FetchMachinesForKS
	Session("jobprop_szMatchingMachines") = ""
	Session("jobprop_szMatchingMachVersIDs") = ""
	Session("jobprop_szMatchingMachObjIDs") = ""
End Function

Function FreeSelectedMachines()
	'FetchMachinesForKS
	Session("jobprop_szMachines") = ""
	Session("jobprop_szMachVersIDs") = ""
	Session("jobprop_szMachObjIDs") = ""
End Function

Function FreeKSResourceStrings()
	FreeKSList
	FreeProxyMachineList
	FreeActionNamesList
	FreeKSValuesList
	FreeKSSchedule
	FreeKSActionsList
	FreeKSAdvConf
	FreeMatchingList
	FreeMatchingMachines
	FreeSelectedMachines
		
	Session("jobprop_ksid") = ""
	Session("jobprop_ksname") = ""
	Session("jobprop_ksstatus") = ""
	
End Function

Function FreeKSProperties()
	FreeProxyMachineList
	FreeActionNamesList
	FreeKSValuesList
	FreeKSSchedule
	FreeKSActionsList
	FreeKSAdvConf
	FreeMatchingList
	
End Function	
	
Function InitKSPropData()
	if Len(Session("jobprop_ksname")) > 0 then
		FreeKSResourceStrings
	end if
	
	'wizard state info; needed to support Previous button
	Session("jobpropstate_kscategory") = ""
	Session("jobpropstate_ksname") = ""
	Session("jobpropstate_selectedmachines") = ""
	Session("jobpropstate_nMCVersionBits") = 0
	
	'new_job_wizard
	Session("jobprop_ksid") = ""
	Session("jobprop_ksname") = ""
	Session("jobprop_ksstatus") = ""
	
	Session("jobprop_valueIsLoaded_" & UXMC_VERSION1) = false
	Session("jobprop_schedIsLoaded_" & UXMC_VERSION1) = false
	Session("jobprop_actionIsLoaded_" & UXMC_VERSION1) = false
	Session("jobprop_matchingIsLoaded_" & UXMC_VERSION1) = false
	Session("jobprop_advconfIsLoaded_" & UXMC_VERSION1) = false
	
	Session("jobprop_valueIsLoaded_" & UXMC_VERSION2) = false
	Session("jobprop_schedIsLoaded_" & UXMC_VERSION2) = false
	Session("jobprop_actionIsLoaded_" & UXMC_VERSION2) = false
	Session("jobprop_matchingIsLoaded_" & UXMC_VERSION2) = false
	Session("jobprop_advconfIsLoaded_" & UXMC_VERSION2) = false
	
	Session("jobprop_valueIsLoaded_" & NTMC_VERSION1) = false
	Session("jobprop_schedIsLoaded_" & NTMC_VERSION1) = false
	Session("jobprop_actionIsLoaded_" & NTMC_VERSION1) = false
	Session("jobprop_matchingIsLoaded_" & NTMC_VERSION1) = false
	Session("jobprop_advconfIsLoaded_" & NTMC_VERSION1) = false
	
	Session("jobprop_valueIsLoaded_" & NTMC_VERSION2) = false
	Session("jobprop_schedIsLoaded_" & NTMC_VERSION2) = false
	Session("jobprop_actionIsLoaded_" & NTMC_VERSION2) = false
	Session("jobprop_matchingIsLoaded_" & NTMC_VERSION2) = false
	Session("jobprop_advconfIsLoaded_" & NTMC_VERSION2) = false
	
	Session("jobprop_actionKSNamesIsLoaded") = false
	Session("jobprop_AllMachinesIsLoaded") = false
	
	'new_job_wizard2
	Session("jobprop_nCurrentVersID") = 0
	Session("jobprop_nMCVersionCount") = 0
	Session("jobprop_nMCVersionBits") = 0
	Session("jobprop_szMachines") = ""
	Session("jobprop_szMachVersIDs") = ""
	Session("jobprop_szMachObjIDs") = ""
	Session("jobprop_szMatchingMachines") = ""
	Session("jobprop_szMatchingMachVersIDs") = ""
	Session("jobprop_szMatchingMachObjIDs") = ""
	
	'KSBag Data
	'Session("jobprop_KSBagMemberVersIDs_" & i) = ""
	Session("jobprop_szKSBagMemberNames") = ""
	Session("jobprop_KSBagMemberIsLoaded") = ""
	Session("jobprop_KSBagMemberIsUnix") = ""
End Function
%>