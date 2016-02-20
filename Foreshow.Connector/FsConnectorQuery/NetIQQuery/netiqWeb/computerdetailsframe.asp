<!-- #include File="Resources.inc" -->
<!-- #include File="Netiqole.inc" -->
<!-- #include File="SqlQuery.inc" -->
<!-- #include File="AdoFunctions.inc" -->
<!-- #include File="CachedRecordset.inc" -->
<!-- #include File="GenericFunctions.inc" -->
<!-- #include File="HelpContext.inc" -->

<%
' In all cases, the rootSrvObjID = the objID?
dim nObjID, nRootSrvObjID, szTreeURL, szName, recordset, szShowAllURL

Session("HelpContext") = HELP_COMPUTER_DETAILS

nObjID = request("ObjID")
nRootSrvObjID = request("RootSrvObjID")
if Len(nRootSrvObjID) = 0 Then
	nRootSrvObjID = nObjID
End if
szName = request("ComputerName")
g_bNeedRefresh = False
if Len(szName) > 0 Then
	Set recordset = SrvObjIDFromNameRecordset(szName, Session("currentViewID"))
	if recordset.EOF Then
		SwitchView ""
		Set recordset = SrvObjIDFromNameRecordset(szName, Session("currentViewID"))
		g_bNeedRefresh = True
	End if
	nObjID = recordset("ObjID")
	nRootSrvObjID = nObjID
End if

szTreeURL = "computerdetailstree.asp?"
szTreeURL = szTreeURL & "ObjID=" & nObjID
szTreeURL = szTreeURL & "&RootSrvObjID=" & nRootSrvObjID
CloseAppObject

szShowAllURL = "ComputerDetailsTable.asp"
szShowAllURL = szShowAllURL & "?ObjID=" & nObjID
szShowAllURL = szShowAllURL & "&RootSrvObjID=" & nRootSrvObjID
szShowAllURL = szShowAllURL & "&ShowAll=1"
if g_bNeedRefresh Then
%>
<SCRIPT LANGUAGE="JavaScript">
try {
//nn6 changes
window.parent.topwindow.document.getElementsByTagName("SELECT")[1].selectedIndex = 0;

} catch (e) {}
</SCRIPT>
<%
End if
%>

<FRAMESET cols="250,*">
<FRAME TITLE="<%=SC_SERVER_DETAILS_TREE_FRAME%>" SRC="<%=szTreeURL%>" NAME="DetailsTree" MARGINWIDTH="12" MARGINHEIGHT="2">
<FRAME TITLE="<%=SC_SERVER_DETAILS_CONTENTS_FRAME%>" SRC="<%=szShowAllURL%>" NAME="main" MARGINWIDTH="12" MARGINHEIGHT="6">
</FRAMESET>
