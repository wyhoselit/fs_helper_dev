<%
'-------------------------------------------------------------------------------
' Purpose:  Retrieve a machine's parent object ID
' Inputs :  targetObjID	- the target machine's object ID
' Returns:  target machine's parent object ID
'-------------------------------------------------------------------------------

Function GetParentMachID(ByVal targetObjID)
	
	szSql = "Select ParentObjID From ViewHierarchy Where ObjID = '" & targetObjID & "' And ViewID = '" & Session("currentViewID") & "'"
	Set rsParentID = GetForwardOnlyRecordset(szSql)
	if not rsParentID.EOF and not rsParentID.BOF then
		nParentID = rsParentID("ParentObjID")
	else
		nParentID = -1
	end if
	rsParentID.close
	set rsParentID = nothing
	GetParentMachID = nParentID	
End Function

'-------------------------------------------------------------------------------
' Purpose:  Check whether given job is a parent job
' Inputs :  nJobID - target Job ID
' Returns:  TRUE if is parent, FALSE if not
'-------------------------------------------------------------------------------
Function IsParentJob(ByVal nJobID)

	bIsParent = False
	szSql = "Select ChildCount From Job Where JobID = '" & nJobID & "'"
	Set rsJobs = GetForwardOnlyRecordset(szSql)
	if not rsJobs.EOF and not rsJobs.BOF then
		if rsJobs("ChildCount") > 0 then
			bIsParent = True
		end if
	end if
	rsJobs.close
	set rsJobs = nothing
	IsParentJob = bIsParent
	
End Function

'-------------------------------------------------------------------------------
' Purpose:  Retrieve a job's parent job ID
' Inputs :  nJobID - the target job's object ID
' Returns:  target job's parent job ID
'-------------------------------------------------------------------------------
Function GetParentJobID(ByVal nJobID)

	nParentID = -1
	szSql = "Select ParentJobID From Job Where JobID = '" & nJobID & "'"
	Set rsJobs = GetForwardOnlyRecordset(szSql)
	if not rsJobs.EOF and not rsJobs.BOF then
		if not IsNull(rsJobs("ParentJobID")) then
			nParentID = rsJobs("ParentJobID")
		end if
	end if
	rsJobs.close
	set rsJobs = nothing
	GetParentJobID = nParentID
	
End Function

'-------------------------------------------------------------------------------
' Purpose:  Retrieve a machine's object ID
' Inputs :  target - target machine's name
' Returns:  target machine's object ID
'-------------------------------------------------------------------------------
Function FindMachineObjID(ByVal target)

	' ### CREATE NETIQOLE OBJECT
	Set AppObject = CreateAppObject()
	nVal = -1
	
	' ### REQUEST THE MACHINES OBJECT FROM THE CORE APPOBJECT		
	Set MachinesObject = AppObject.Machines

	' ### 2 indicates to filter by machine name - therefore
	' ### if anything at all comes back in the record count
	' ### we have a match.
	MachinesObject.SetFilter 2, target, ""
	MachinesObject.MoveFirst

	' ### Did we find our target
	rowCount = MachinesObject.Count
	if rowCount > 0 then						
		Set fldObject = MachinesObject.Fields

		' ### Lookup column index for name & machObjID fields				
		machObjIDIndex	= MachinesObject.Fields.IndexFromName("ObjID")
		nVal = MachinesObject.GetField(machObjIDIndex)
	End If

	' ### LOGOFF OF THE QDB
	AppObject.LogOff
	Set AppObject = Nothing
	FindMachineObjID = nVal	
							
End Function

'-------------------------------------------------------------------------------
' Purpose:  Determines if a machine has been discovered
' Inputs:   objID - target machine Object ID
' Returns:  TRUE if discovered, FALSE if not
'-------------------------------------------------------------------------------
Function IsMachineDiscovered(objID)	
	
	if Session("currentViewID")	= 0 then
		
'		Set cmdTemp1 = Server.CreateObject("ADODB.Command")
'		cmdTemp1.CommandTimeout = Session("QDB_CommandTimeout")
'		Set rsObject = Server.CreateObject("ADODB.Recordset")					

		viewID = Session("currentViewID")			
		szSql = "SELECT * From Object where RootMachineObjID=" & objID
'		cmdTemp1.CommandText = szSql
'		cmdTemp1.CommandType = 1

'		Set cmdTemp1.ActiveConnection = connectionObject
'		rsObject.Open cmdTemp1, , 1, 3	
		Set rsObject = GetForwardOnlyRecordset(szSql)
'Response.write szSql
		if (not rsObject.EOF) Then
			rsObject.MoveNext
		End if
		if rsObject.EOF Then
			IsMachineDiscovered = FALSE
		else
			IsMachineDiscovered = TRUE
		End if
'		if rsObject.recordcount > 1 then				
'			IsMachineDiscovered = TRUE
'		else
'			IsMachineDiscovered = FALSE
'		end if

		'=======================================
		' close the recordset
		'=======================================
		rsObject.Close
		set rsObject = Nothing

	else
		'==========================================================
		' because this is not the a master view - we can
		' safely assume the machine has been discovered if it shows
		' up in any other view.
		'==========================================================
		IsMachineDiscovered = TRUE
	end if
	
End Function

'-------------------------------------------------------------------------------
' Purpose:  Check whether a job is viewable under
'           the user's current preferences
' Inputs :  targetObjID = target job's ID
' Returns:  TRUE if viewable, FALSE if not
'-------------------------------------------------------------------------------
Function IsViewableJob(ByVal targetObjID)

        strSql = ""
        bJobFound = False

        job_sortby = Session("jobList_SortBy")                       
        job_viewID = Session("currentViewID")
	parentJobID = GetParentJobID(targetObjID)
	if parentJobID > 0 then
		Session("ExpandedJobID") = parentJobID
	else
		Session("ExpandedJobID") = -1
	end if
	
	if (Session("ExpandedJobID") = -1) then
        ' Depending on interpretation, this could be X
                tbl = "JJ"
        else
                tbl = "J"
        End if

        job_statusFilter = "AND (1 = 0 "
        if (Session("joblist_running")) Then
                job_statusFilter = job_statusFilter & "OR (" & tbl & ".Status & 0x1 > 0) "
        End if 
        if (Session("joblist_pending")) Then
                job_statusFilter = job_statusFilter & "OR (" & tbl & ".Status & 0x2 > 0 OR " & tbl & ".Status & 0x8 > 0 OR " & tbl & ".Status & 0x20 > 0 OR " & tbl & ".Status & 0x100 > 0) "
        End if
        if (Session("joblist_stopped")) Then
                job_statusFilter = job_statusFilter & "OR (" & tbl & ".Status & 0x4 > 0 OR " & tbl & ".Status & 0x40 > 0) "
        End if
        if (Session("joblist_closed")) Then
                job_statusFilter = job_statusFilter & "OR (" & tbl & ".Status & 0x10 > 0) "
        End if
        if (Session("joblist_error")) Then
                job_statusFilter = job_statusFilter & "OR (" & tbl & ".Status & 0x80 > 0) "
        End if
 
        job_statusSelect = "Status = CASE (" & tbl & ".Status&0XFF) WHEN 0 THEN 'Ready' WHEN 1 THEN 'Running' WHEN 2 THEN 'Pending (Start)' WHEN 4 THEN 'Stopped' WHEN 8 THEN 'Pending (Stop)' WHEN 16 THEN 'Closed' WHEN 32 THEN 'Pending' WHEN 64 THEN 'Stopped' WHEN 128 THEN 'Error' ELSE 'Unknown' END,"
        job_statusFilter = job_statusFilter & ")"

        if Session("ExpandedJobID") = -1 then
'                strSql = "SELECT distinct UserName=SUSER_NAME(JJ.SubmitUserID), " & job_statusSelect & " MachineName=CASE WHEN JJ.MachineObjID=0 THEN '...' ELSE (SELECT Name FROM dbo.Object (index=1) WHERE ObjID=JJ.MachineObjID) END, JJ.JobID, JJ.KSName, JJ.PauseTime, JJ.MachineObjID, JJ.SubmitTime, JJ.KPCInterval, JJ.KPCIteration, JJ.KPCID FROM dbo.Job JJ (index=1),dbo.Job J(index=1), dbo.ViewHierarchy V, dbo.JobObject O(index=1) WHERE JJ.JobID = J.ParentJobID AND JJ.Status&0x08000000=0 AND J.ParentJobID IS NOT NULL AND V.ViewID=" & job_viewID & " AND V.ObjID=O.TargetObjID AND J.Status&0x88000000=0 AND J.JobID=O.JobID " & job_statusFilter & " ORDER BY JJ." & job_sortby & "" 
		 strSql = "SELECT distinct UserName=SUSER_NAME(JJ.SubmitUserID), " & job_statusSelect & " MachineName=CASE WHEN JJ.MachineObjID IS NULL THEN '...' ELSE (SELECT Name FROM dbo.Object WHERE ObjID=JJ.MachineObjID) END, JJ.JobID, JJ.KSName, JJ.PauseTime, JJ.MachineObjID, JJ.SubmitTime FROM dbo.Job JJ,dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O WHERE JJ.JobID = J.ParentJobID AND JJ.Status&0x08000000=0 AND J.ParentJobID IS NOT NULL AND V.ViewID=" & job_viewID & " AND V.ObjID=O.TargetObjID AND J.Status&0x08000000=0 AND J.JobID=O.JobID " & job_statusFilter & " ORDER BY JJ." & job_sortby & ""


        else
        ' modified by quoc, need sam to check
'                strSql = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & job_statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime, J.KPCInterval, J.KPCIteration, J.KPCID FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B (index=1) WHERE J.JobID = O.JobID AND J.ParentJobID = " & Session("ExpandedJobID") & " AND V.ViewID=" & job_viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & job_statusFilter & " ORDER BY J." & job_sortby & "" 
                strSql = "SELECT distinct UserName=SUSER_NAME(""SubmitUserID""), " & job_statusSelect & " MachineName=B.""Name"", J.JobID, J.KSName, J.PauseTime, J.MachineObjID, J.SubmitTime FROM dbo.Job J, dbo.ViewHierarchy V, dbo.JobObject O, dbo.""Object"" B (index=1) WHERE J.JobID = O.JobID AND J.ParentJobID = " & Session("ExpandedJobID") & " AND V.ViewID=" & job_viewID & " AND V.ObjID=O.TargetObjID AND J.MachineObjID=B.ObjID AND J.Status&0x88000000=0 " & job_statusFilter & " ORDER BY J." & job_sortby & "" 
        End if

'        Session("Job_Query") = strSql

        Set rsdf1Job = GetForwardOnlyRecordset(strSql)
        
        while not rsdf1Job.EOF 
                'response.write " x = " & rsdf1Job("JobID")
                if rsdf1Job("JobID") = targetObjID then
                        bJobFound = True
                end if
                rsdf1Job.MoveNext
        wend
        rsdf1Job.close
        set rsdf1Job = nothing

	IsViewableJob = bJobFound
End Function
%>
