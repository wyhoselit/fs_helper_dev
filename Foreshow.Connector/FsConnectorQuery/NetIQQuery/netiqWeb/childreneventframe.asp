<!-- #include File="SqlQuery.inc" -->
<!-- #include File="AdoFunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="CachedRecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->

<%
Function ProcessRequests()
	Dim nEventID, nParentEventID, nSearch
	nParentEventID = Request("ParentEventID")
	nEventID = Request("EventID")
	nSearch = Request("Search")
	if Len(nParentEventID) > 0 Then
		Session("ParentEventID") = nParentEventID
		Session("EventID") = nParentEventID
	else
' we are searching, so we need to determine whether
' Request("EventID") is a parent or a child
		if Len(nSearch) > 0 Then
			Set recordset = ParentEventIDRecordset(nEventID)
			nParentEventID = recordset("ParentEventID")
			recordset.Close
			Set recordset = nothing
			if IsNull(nParentEventID) Then
				Session("ParentEventID") = nEventID
			else
				Session("ParentEventID") = nParentEventID
			End if
		End if
	End if
	if Len(nEventID) > 0 Then
		Session("EventID") = nEventID
	End if
End Function
'Response.write "EventID: "&Session("EventID")
CheckLoginStatus
ProcessRequests
CloseAppObject
%>

<FRAMESET COLS="64%,36%">
<FRAME SRC="ParentEventList.asp?mode=1" name="EventListFrame" MARGINWIDTH=12>
<FRAME SRC="EventDetails.asp" name="EventDetailsFrame" MARGINWIDTH="12" MARGINHEIGHT="2">
</FRAMESET>