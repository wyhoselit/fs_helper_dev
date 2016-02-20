<%@ LANGUAGE="VBScript" %>
<!--#include File=HelpContext.inc-->
<!--#include File=adofunctions.inc-->
<!--#include File=netiq_util.inc-->
<%

'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

'Dim strDFName
'Dim strErrorAdditionalInfo
'strDFName = "rseventEvent"

'==============================
' *** HELP CONTEXT VALUES ***
'
' 1 = List View
' 2 = Event List
' 3 = Job List
' 4 = Monitor
' 5 = Graph List
' 6 = Graph Form
' 7 = Event Form
' 8 = Details Report
' 9 = Job Form
' 10 = Preferences
' 11 = Reports
'==============================

%>


<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'---- FieldAttributeEnum Values ----
'Const adFldUpdatable = &H00000004
'Const adFldUnknownUpdatable = &H00000008
'Const adFldIsNullable = &H00000020

'---- CursorTypeEnum Values ----
'Const adOpenForwardOnly = 0
'Const adOpenKeyset = 1
'Const adOpenDynamic = 2
'Const adOpenStatic = 3

'---- DataTypeEnum Values ----
'Const adUnsignedTinyInt = 17
'Const adBoolean = 11
'Const adDate = 7
'Const adDBDate = 133
'Const adDBTimeStamp = 135
'Const adBSTR = 8
'Const adChar = 129
'Const adVarChar = 200
'Const adLongVarChar = 201
'Const adWChar = 130
'Const adVarWChar = 202
'Const adLongVarWChar = 203
'Const adBinary = 128
'Const adVarBinary = 204
'Const adLongVarBinary = 205

'---- Error Values ----
'Const errInvalidPrefix = 20001		'Invalid wildcard prefix
'Const errInvalidOperator = 20002	'Invalid filtering operator
'Const errInvalidOperatorUse = 20003	'Invalid use of LIKE operator
'Const errNotEditable = 20011		'Field not editable
'Const errValueRequired = 20012		'Value required

'-------------------------------------------------------------------------------
' Purpose:  Setup the Session variables normally done by machinelist.asp
' Inputs :  targetObjID - machine with the focus
' Returns:  index of the machine with the focus, or -1 if not found
'-------------------------------------------------------------------------------
Function MachineListSetup(ByVal targetObjID)

	fEmptyRecordset = False
'	fNeedRecordset = False
	tPageSize = Session("machinelist_pagesize")
'	tPagingMove = ""
'	tRangeType = "Table"
	intCurPos = 0
	intNewPos = 0
	fSupportsBookmarks = True
'	fMoveAbsolute = False
	viewID = 0
'	nIndex = 0
'	nRecordCount = 0
	targetObjIndex = 1
	nCurrentPage = 1

	viewID = Session("currentViewID")
	rootID = GetParentMachID(targetObjID)
	if rootID > 0 then
		Session("rootID") = rootID
	else
		rootID = Session("rootID")		
	end if
	sortby = Session("machineList_SortBy")	    
		
	szSql = "SELECT O.ObjID, O.Name, O.TypeID,O.RootMachineObjID, O.Status, O.C1EventCount, O.C2EventCount, O.C3EventCount, O.C4EventCount, O.JobCount, O.ModificationTime, O.RootMachineObjID, O.String1 FROM Object O, ViewHierarchy v where v.ViewID="&viewID&" and v.ParentObjID="&rootID&" and O.ObjID=v.ObjID ORDER BY O." & sortby & ""	
	Session("machine_query") = szSql
	Set rsmachineObject = GetForwardOnlyRecordset(szSql)
	rsmachineObject.PageSize = tPageSize
'	nPageCount = GetPageCount(rsmachineObject)

'	if (nPageCount > 0) Then
'		nRealPageCount = nPageCount
'	End if
'	if (nPageCount < 0) and not IsEmpty(Session("old_machine_list_page_count")) Then
'		nPageCount = Session("old_machine_list_page_count")
'	End if

	On Error Resume Next
	If rsmachineObject.BOF And rsmachineObject.EOF Then fEmptyRecordset = True
	On Error Goto 0
	If Err Then fEmptyRecordset = True
'	rsmachineObject.PageSize = tPageSize
	fSupportsBookmarks = rsmachineObject.Supports(8192)

	If Not IsEmpty(Session("rsmachineObject_Filter")) And Not fEmptyRecordset Then
	    rsmachineObject.Filter = Session("rsmachineObject_Filter")
	    If rsmachineObject.BOF And rsmachineObject.EOF Then fEmptyRecordset = True
	End If

	If IsEmpty(Session("rsmachineObject_PageSize")) Then Session("rsmachineObject_PageSize") = tPageSize
	'If IsEmpty(Session("rsmachineObject_AbsolutePage")) Then Session("rsmachineObject_AbsolutePage") = 1

	Session("rsmachineObject_AbsolutePage") = 1
	If not fEmptyRecordset Then
		rsMachineObject.MoveFirst
		do while not rsMachineObject.EOF
			if rsMachineObject("ObjID") = CInt(targetObjID) then
				exit do
			end if
			targetObjIndex = targetObjIndex + 1
			rsMachineObject.MoveNext		 
		loop
		if rsMachineObject.EOF then  '### targetOBjID not found
			MachineListSetup = -1
		
		else	
			nCurrentPage = targetObjIndex / Session("rsmachineObject_PageSize")
			if targetObjIndex mod Session("rsmachineObject_PageSize") <> 0 then
				nCurrentPage = nCurrentPage + 1
			end if
			if nCurrentPage = 0 then nCurrentPage = 1
			Session("rsmachineObject_AbsolutePage") = nCurrentPage
			MachineListSetup = targetObjIndex
		end if	
	else
		MachineListSetup = -1
     	End If
	rsmachineobject.close
	set rsmachineobject = nothing
End Function

'-------------------------------------------------------------------------------
' Purpose:  Setup Session variables normally done by joblist.asp
' Inputs :  targetObjID - job with the focus
' Returns:  the index of the job with the focus
'-------------------------------------------------------------------------------
Function JobListSetup(ByVal targetObjID)

'        fHideNavBar = False
'        FHideNumber = False
'        fHideRequery = False
'        fHideRule = False
        stQueryString = ""
        fEmptyRecordset = False
'        fFirstPass = True
        fNeedRecordset = False
        fNoRecordset = False
'        tBarAlignment = "Left"
'        tHeaderName = "rsdf1Job"
        tPageSize = Session("joblist_pagesize")
'        tRangeType = "Table"
        tRecordsProcessed = 0
        tPrevAbsolutePage = 0
        tJumpAbsolute     = 0
	targetObjIndex = 1
        intCurPos = 0
        intNewPos = 0
        fSupportsBookmarks = True
        fMoveAbsolute = False
        
        
'        If IsEmpty(Session("rsdf1Job_Recordset")) Then
'            fNeedRecordset = True
'        Else
'            If Session("rsdf1Job_Recordset") Is Nothing Then
'                fNeedRecordset = True
'            Else
'                Set rsdf1Job = Session("rsdf1Job_Recordset")
'            End If
'        End If
        
        '    Set QDB = Server.CreateObject("ADODB.Connection")
        '    QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
        '    QDB.CommandTimeout = Session("QDB_CommandTimeout")
        '    QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
        '    Set cmdTemp = Server.CreateObject("ADODB.Command")
        '    Set rsdf1Job = Server.CreateObject("ADODB.Recordset")
                sortby = Session("jobList_SortBy")                       
                viewID = Session("currentViewID")
        '0x20000000<>0 - MC is down?     
        


	parentJobID = GetParentJobID(targetObjID)
	if parentJobID > 0 and not Session("joblist_hideparents") then
		Session("ExpandedJobID") = parentJobID
	else
		Session("ExpandedJobID") = -1
	end if
	'Session("ExpandedJobID") = -1
                if (Session("ExpandedJobID") = -1) and not Session("joblist_hideparents") then
        ' Depending on interpretation, this could be X
                        tbl = "JJ"
                else
                        tbl = "J"
                End if
                statusFilter = "AND (1 = 0 "
                if (Session("joblist_running")) Then
                        statusFilter = statusFilter & "OR (" & tbl & ".Status & 0x1 > 0) "
                End if 
                if (Session("joblist_pending")) Then
                        statusFilter = statusFilter & "OR (" & tbl & ".Status & 0x2 > 0 OR " & tbl & ".Status & 0x8 > 0 OR " & tbl & ".Status & 0x20 > 0 OR " & tbl & ".Status & 0x100 > 0) "
                End if
                if (Session("joblist_stopped")) Then
                        statusFilter = statusFilter & "OR (" & tbl & ".Status & 0x4 > 0 OR " & tbl & ".Status & 0x40 > 0 OR " & tbl & ".Status & 0x80 > 0) "
                End if
                if (Session("joblist_closed")) Then
                        statusFilter = statusFilter & "OR (" & tbl & ".Status & 0x10 > 0) "
                End if
         
                statusSelect = "Status = CASE (" & tbl & ".Status&0XFF) WHEN 0 THEN 'Ready' WHEN 1 THEN 'Running' WHEN 2 THEN 'Pending (Start)' WHEN 4 THEN 'Stopped' WHEN 8 THEN 'Pending (Stop)' WHEN 16 THEN 'Closed' WHEN 32 THEN 'Pending' WHEN 64 THEN 'Stopped' WHEN 128 THEN 'Error' ELSE 'Unknown' END,"
                statusFilter = statusFilter & ")"

		if Session("joblist_hideparents") then
                	szSql = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B WHERE J.JobID = O.JobID AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & statusFilter & " ORDER BY J." & sortby & ""         
                elseif Session("ExpandedJobID") = -1 then
        '               cmdTemp.CommandText = "SELECT distinct UserName=SUSER_NAME(JJ.SubmitUserID), " & statusSelect & " MachineName=CASE WHEN JJ.MachineObjID=0 THEN '...' ELSE (SELECT Name FROM dbo.Object WHERE ObjID=JJ.MachineObjID) END, JJ.JobID, JJ.KSName, JJ.PauseTime, JJ.MachineObjID, JJ.SubmitTime FROM dbo.Job JJ, dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O WHERE JJ.JobID = J.ParentJobID AND JJ.Status&0x08000000=0 AND J.ParentJobID IS NOT NULL AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.Status&0x88000000=0 AND J.JobID=O.JobID " & statusFilter & " ORDER BY JJ." & sortby & ""
                        szSql = "SELECT distinct UserName=SUSER_NAME(JJ.SubmitUserID), " & statusSelect & " MachineName=CASE WHEN JJ.MachineObjID=0 THEN '...' ELSE (SELECT Name FROM dbo.Object WHERE ObjID=JJ.MachineObjID) END, JJ.JobID, JJ.KSName, JJ.PauseTime, JJ.MachineObjID, JJ.SubmitTime FROM dbo.Job JJ,dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O WHERE JJ.JobID = J.ParentJobID AND JJ.Status&0x08000000=0 AND J.ParentJobID IS NOT NULL AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.Status&0x88000000=0 AND J.JobID=O.JobID " & statusFilter & " ORDER BY JJ." & sortby & "" 
                        
                else
        '               cmdTemp.CommandText = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B WHERE J.ParentJobID = " & Session("ExpandedJobID") & " AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & statusFilter & " ORDER BY J." & sortby & "" 
        '               szSql = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B WHERE J.ParentJobID = " & Session("ExpandedJobID") & " AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & statusFilter & " ORDER BY J." & sortby & "" 
        ' modified by quoc, need sam to check
                szSql = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B WHERE J.JobID = O.JobID AND J.ParentJobID = " & Session("ExpandedJobID") & " AND V.ViewID=" & viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & statusFilter & " ORDER BY J." & sortby & "" 
                        
                End if
        '       cmdTemp.CommandText = szSql
        '       Set cmdTemp.ActiveConnection = QDB
                Session("Job_Query") = szSql
        '	response.write szSql
	'    rsdf1Job.Open cmdTemp, , 1, 3
        '       rsdf1Job.Open cmdTemp, , 3
                
		
		Set rsdf1Job = GetForwardOnlyRecordset(szSql)
                rsdf1Job.PageSize = tPageSize
                
	'### FOR DEBUB ONLY
	'	if rsdf1Job.EOF then
	'		response.write vbnewline & "empty recordset" & vbnewline
	'	else
	'		while not rsdf1Job.EOF 
	'			response.write " x = " & rsdf1Job("JobID")
	'			rsdf1Job.MoveNext
	'		wend
	'	end if

	'	nPageCount = GetPageCount(rsdf1Job)
        '        if (nPageCount > 0) Then
        '                nRealPageCount = nPageCount
        '        End if
        '        if (nPageCount < 0) and not IsEmpty(Session("old_job_list_page_count")) Then
        '                nPageCount = Session("old_job_list_page_count")
        '        End if
        '       set session("rsdf1Job_connection") = QDB
        
        On Error Resume Next
        If rsdf1Job.BOF And rsdf1Job.EOF Then fEmptyRecordset = True
        On Error Goto 0
        If Err Then fEmptyRecordset = True
        'If fNeedRecordset Then
        '    Set Session("rsdf1Job_Recordset") = rsdf1Job
        'End If
        fSupportsBookmarks = rsdf1Job.Supports(8192)
        
        If Not IsEmpty(Session("rsdf1Job_Filter")) And Not fEmptyRecordset Then
            rsdf1Job.Filter = Session("rsdf1Job_Filter")
            If rsdf1Job.BOF And rsdf1Job.EOF Then fEmptyRecordset = True
        End If
        
        If IsEmpty(Session("rsdf1Job_PageSize")) Then  
                Session("rsdf1Job_PageSize") = tPageSize 
        end if
        
        If IsEmpty(Session("rsdf1Job_AbsolutePage")) Then Session("rsdf1Job_AbsolutePage") = 1
        
        If Session("rsdf1Job_PageSize") <> tPageSize Then 
        '    tCurRec = ((Session("rsdf1Job_AbsolutePage") - 1) * Session("rsdf1Job_PageSize")) + 1
        '    tNewPage = Int(tCurRec / tPageSize)
        '    If tCurRec Mod tPageSize <> 0 Then
        '        tNewPage = tNewPage + 1
        '    End If
        '    If tNewPage = 0 Then tNewPage = 1
            Session("rsdf1Job_PageSize") = tPageSize
        '    Session("rsdf1Job_AbsolutePage") = tNewPage
        End If
        
        If fEmptyRecordset Then
        '    fHideNavBar = True
        '    fHideRule = True
		JobListSetup = -1
        Else

       	  	tPrevAbsolutePage = Session("rsdf1Job_AbsolutePage")
		rsdf1Job.MoveFirst
		do while not rsdf1Job.EOF
			if rsdf1Job("JobID") = CInt(targetObjID) then
				exit do
			end if
			'response.write vbnewline & "jobid = " & rsdf1JOb("JobID")
			targetObjIndex = targetObjIndex + 1
			rsdf1Job.MoveNext		 
		loop
		if rsdf1Job.EOF then  '### targetOBjID not found
			JobListSetup = -1
	
		else	
			nCurrentPage = targetObjIndex / Session("rsdf1Job_PageSize")
			if targetObjIndex mod Session("rsdf1Job_PageSize") <> 0 then
				nCurrentPage = nCurrentPage + 1
			end if
			if nCurrentPage = 0 then nCurrentPage = 1
			Session("rsdf1Job_AbsolutePage") = nCurrentPage
			JobListSetup = targetObjIndex
		end if	

	        '    Select Case tPagingMove
        '       Case ""
        '            fMoveAbsolute = True
        '       Case SC_REQUERY
        '            rsdf1Job.Requery
        '            fMoveAbsolute = True
        '       Case "first"
        '            Session("rsdf1Job_AbsolutePage") = 1
        '       Case "prev"
        '' ok to delete
        '            If Session("rsdf1Job_AbsolutePage") > 1 Then
        '                Session("rsdf1Job_AbsolutePage") = Session("rsdf1Job_AbsolutePage") - 1
        '            End If
        '       Case "previous"
        '            If Session("rsdf1Job_AbsolutePage") > 1 Then
        '                Session("rsdf1Job_AbsolutePage") = Session("rsdf1Job_AbsolutePage") - 1
        '            End If
        '       Case "next"
        '            If Not rsdf1Job.EOF Then
        '                Session("rsdf1Job_AbsolutePage") = Session("rsdf1Job_AbsolutePage") + 1
        '            End If
        '       Case "last"
        '                        if nPageCount < 0 Then
        '                                nPageCount = GetPageCountFromQuery(Session("event_query"), tPageSize)
        '                                nRealPageCount = nPageCount
        '                        End if
        '                        Session("rsdf1Job_AbsolutePage") = nPageCount
        
        ''            If fSupportsBookmarks Then
        ''                Session("rsdf1Job_AbsolutePage") = rsdf1Job.PageCount
        ''            End If
        '       Case "jump_absolute"
        '                        Session("rsdf1Job_AbsolutePage") = tjumpAbsolute
        '           If fSupportsBookmarks then
        ''               If  tJumpAbsolute > 0 and tJumpAbsolute <= rsdf1Job.PageCount Then
        ''                       Session("rsdf1Job_AbsolutePage") = tjumpAbsolute
        ''               End If
        ''           Else
        ''               fMoveAbsolute = True
        ''           End If
        '        End Select
        '        nMove = (Session("rsdf1Job_AbsolutePage") - 1) * tPageSize
        '        rsdf1Job.Move nMove
        '    Do
        '        If fSupportsBookmarks Then
        '            rsdf1Job.AbsolutePage = Session("rsdf1Job_AbsolutePage")
        '        Else
        '            If fNeedRecordset Or fMoveAbsolute Or rsdf1Job.EOF Then
        '                rsdf1Job.MoveFirst
        '                rsdf1Job.Move (Session("rsdf1Job_AbsolutePage") - 1) * tPageSize
        '            Else
        '                intCurPos = ((tPrevAbsolutePage - 1) * tPageSize) + tPageSize
        '                intNewPos = ((Session("rsdf1Job_AbsolutePage") - 1) * tPageSize) + 1
        '                rsdf1Job.Move intNewPos - intCurPos
        '            End If
        '            If rsdf1Job.BOF Then rsdf1Job.MoveNext
        '        End If
        '        If Not rsdf1Job.EOF Then Exit Do
        '        Session("rsdf1Job_AbsolutePage") = Session("rsdf1Job_AbsolutePage") - 1
        '    Loop
        	rsdf1Job.close
		set rsdf1Job = nothing
	End If
        
End Function

</SCRIPT>

<%
strWarpAction = ""
if not isEmpty("WarpAction") then
	strWarpAction = Trim(Request("WarpAction"))


	' kill any active SQL connections
	If not IsEmpty(Session("rsdf1Job_connection")) Then
	    If not Session("rsdf1Job_connection") Is Nothing Then
		Session("rsdf1Job_connection").Close
		Set Session("rsdf1Job_connection") = Nothing
	    End If
	End If
	If not IsEmpty(Session("rsmachineObject_Connection")) Then
	    If not Session("rsmachineObject_Connection") Is Nothing Then
		Session("rsmachineObject_Connection").Close
		Set Session("rsmachineObject_Connection") = Nothing
	    End If
	End If
	If not IsEmpty(Session("rsevent_connection")) Then
	    If not Session("rsevent_connection") Is Nothing Then
		Session("rsevent_connection").Close
		Set Session("rsevent_connection") = Nothing
	    End If
	End If

	if CInt(Session("loginStatus")) = 1 then
		if not isEmpty("ObjID") then
			nObjID = Trim(Request("ObjID"))
		else
			nObjID = -1
		end if
			
		Select case strWarpAction
			Case "ComputerDetails"
				if nObjID <> -1 then
					bookmark = MachineListSetup(nObjID)
					
					if bookmark > 0 then
						Response.Redirect "machineaction.asp?Bookmark=" & bookmark & "&DataAction=Find&ObjID=" & nObjID
						'Response.write "success " & bookmark
					else
						Response.write "failed " & bookmark
						'Response.Redirect("optionactionhandler.asp?DataAction=Machines")							
					end if
				else
					'Response.Redirect("optionactionhandler.asp?DataAction=Machines")	
					Response.write "failed -99"
				end if
			Case "JobDetails"
				if nObjID <> -1 then
					'Response.Write "Job Details"				
					bookmark = JobListSetup(nObjID)
					'bookmark = 1
					if bookmark > 0 then
						Response.Redirect "jobaction.asp?Bookmark=" & bookmark & "&DataAction=Find"
						Response.Write "Job Details SUCCESS: " & bookmark
					else
						Response.Write "Job Details FAILED: " & bookmark
						'Response.Redirect 
					end if
				else
					'Response.Redirect("optionactionhandler.asp?DataAction=Jobs")	
					Response.Write "Job Details FAILED: invalid job id"
				end if		
		end Select
	else
		Response.Redirect("autologoff.htm")
	end if
end if
%>
