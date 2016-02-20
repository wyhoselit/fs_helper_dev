<!-- #include File="SqlQuery.inc" -->
<!-- #include File="AdoFunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="CachedRecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->

<%
Function ProcessRequests()
	Dim nJobID, nParentJobID, nChildJobID, recordset, nSearch
	nParentJobID = Request("ParentJobID")
	nSearch = Request("Search")
	nJobID = Request("JobID")
	nChildJobID = Request("ChildJobID")
	if Len(nParentJobID) > 0 Then
		Session("ParentJobID") = nParentJobID
		Session("JobID") = nParentJobID
	End if
	if Len(nSearch) > 0 Then
		Set recordset = ParentJobIDFromChildJobIDRecordset(nJobID)
		nParentJobID = recordset("ParentJobID")
		recordset.Close
		Set recordset = nothing
		If IsNull(nParentJobID) Then
			Session("ParentJobID") = nJobID
		Else
			Session("ParentJobID") = nParentJobID
			Session("JobID") = nJobID
		End if
	End if
	if Len(nJobID) > 0 Then
		Session("JobID") = nJobID
	End if
	if Len(nChildJobID) > 0 Then
' this happens when we link in from the events page
		Set recordset = ParentJobIDFromChildJobIDRecordset(nChildJobID)
		nParentJobID = recordset("ParentJobID")
		recordset.Close
		Set recordset = nothing
		Session("ParentJobID") = nParentJobID
		Session("JobID") = nChildJobID
	End if
End Function

CheckLoginStatus
ProcessRequests
CloseAppObject
%>

<FRAMESET COLS="64%,36%">
<FRAME SRC="ParentJobList.asp?mode=1" name="JobListFrame" MARGINWIDTH="12" MARGINHEIGHT="2">
<FRAME SRC="JobDetails.asp" name="JobDetailsFrame" MARGINWIDTH="12" MARGINHEIGHT="2">
</FRAMESET>