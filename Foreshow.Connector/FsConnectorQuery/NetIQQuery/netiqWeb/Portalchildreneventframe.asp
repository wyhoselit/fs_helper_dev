<!-- #include File="SqlQuery.inc" -->
<!-- #include File="AdoFunctions.inc" -->
<!-- #include File="netiqole.inc" -->
<!-- #include File="CachedRecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->

<%
dim g_bNoRecords

Function ProcessRequests()
	Dim nEventID,EventRecordset
	nEventID = Request("EventID")
	g_bNoRecords = false
	if Len(nEventID) > 0 Then
		
		Session("EventID") = nEventID	
	else
		Set EventRecordset = FetchOpenChildrenEventRecordset(Session("currentViewID"), 5, 1, "EventID",Session("Severity"))

		if TypeName(EventRecordset) <> "Nothing" Then
			if EventRecordset.EOF Then
				g_bNoRecords = true
				Exit Function
			End if
			nEventID = EventRecordset("EventID")
			Session("EventID") = nEventID
			EventRecordset.Close
		End if	
	End if
End Function
'Response.write "EventID: "&Session("EventID")
CheckLoginStatus
ProcessRequests
CloseAppObject
%>
<%
if (g_bNoRecords = false) then
%>
<FRAMESET COLS="64%,36%">
<FRAME SRC="ChildEventList.asp?" name="EventListFrame" MARGINWIDTH=12>
<FRAME SRC="EventDetails.asp" name="EventDetailsFrame" MARGINWIDTH="12" MARGINHEIGHT="2">
</FRAMESET>
<%
else
%>
<FRAMESET>
<FRAME SRC="ChildEventList.asp?" name="EventListFrame" MARGINWIDTH=12>
</FRAMESET>
<%
end if
%>
