<%@ LANGUAGE="VBSCRIPT" %>

<!--#include File="GenericFunctions.inc" -->

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

Sub UpdateReportGroup()

	'CheckLoginStatus()		
		
	szGroupID = Request("GroupID")
	If len(szGroupID) > 0 then
		Session("ReportBinder_Grouping") = szGroupID
	Else
		Session("ReportBinder_Grouping") = 0
	End If

	' ### Refresh the report tree
	Response.Redirect "ReportTree.asp"	

End Sub


</SCRIPT>



<%UpdateReportGroup%>
