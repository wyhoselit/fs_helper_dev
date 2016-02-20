<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->

<%
Function ProcessRequests()
	Dim nJobID, recordset, szXml, szCountName
	nJobID = Request("JobID")

	szCountName = Trim(Request("CountName"))
	Set recordset = JobExistsRecordset(nJobID)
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
		var jobcount;
		jobcount = <%=nCount%>;
//alert("jobcount=" + jobcount);
		window.top.Respond(jobcount);
	</SCRIPT>
	<%
		Response.end
	End if

End Function

ProcessRequests
%>