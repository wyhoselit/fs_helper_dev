<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->

<%
Function ProcessRequests()
	Dim nEventID, recordset, szXml, szCountName, nCount
	nEventID = Request("EventID")
	szCountName = Trim(Request("CountName"))
	Set recordset = EventExistsRecordset(nEventID)
	szXml = RecordsetToXml(recordset)
	
	nCount = 0
	if Len(szCountName) > 0 Then
		nCount = recordset(szCountName)
	End if
	recordset.Close
	
	g_IEBrowser = IsIEBrowser()
	If g_IEBrowser Then  'its a Microsoft Browser
		Response.write szXml
	Else 'assume Netscape
	%>
	<SCRIPT LANGUAGE="javascript">
		var eventcount;
		eventcount = <%=nCount%>;
	//	alert("eventcount=" + eventcount);
		window.top.Respond(eventcount);
	</SCRIPT>
	<%
		Response.end
	End if

End Function

ProcessRequests
%>