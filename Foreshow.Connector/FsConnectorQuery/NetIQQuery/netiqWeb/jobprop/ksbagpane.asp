
<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="../xml.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
' In all cases, the rootSrvObjID = the objID?
dim nObjID, nRootSrvObjID, szTreeURL, szName, recordset, szShowAllURL
FetchKSBagMembers
szTreeURL = "KSBagMemberTree.asp"
szShowAllURL = "jobprop_matchingframe.asp?member=0"

if g_bNeedRefresh Then
%>
<SCRIPT LANGUAGE="JavaScript">
try {
//nn6 changes

} catch (e) {}
</SCRIPT>
<%
End if
%>

<FRAMESET cols="213,*">
<FRAME TITLE="<%=SC_SERVER_DETAILS_TREE_FRAME%>" SRC="<%=szTreeURL%>" NAME="DetailsTree" MARGINWIDTH="12" MARGINHEIGHT="2">
<FRAME TITLE="<%=SC_SERVER_DETAILS_CONTENTS_FRAME%>" SRC="<%=szShowAllURL%>" NAME="main" MARGINWIDTH="12" MARGINHEIGHT="6">
</FRAMESET>
