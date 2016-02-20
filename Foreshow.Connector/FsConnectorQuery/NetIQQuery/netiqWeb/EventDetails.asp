<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="rp.inc" -->

<%
Function ProcessRequests()
	Dim nEventID, szComment, szSubmitAction
		nEventID = Request("EventID")
	if Len(nEventID) > 0 Then
		Session("EventID") = nEventID
	End if
	szSubmitAction = Request("submitAction")
	if Len(szSubmitAction) > 0 Then
		szComment = Request("Comment")
		szEventID = Request("hEventID")
		'UpdateComment Session("EventID"), szComment
		if len(szEventID) > 0 then
			UpdateComment szEventID, szComment
		else
			UpdateComment Session("EventID"), szComment
		end if
' make the child list frame refresh
		g_bRefreshList = true
	End if
End Function

Function UpdateComment(ByVal nEventID, ByVal szComment)
	Dim appObject, eventObject, eventDetailObject
	Set appObject = GetAppObject()
	Set eventObject = appObject.Events
	eventObject.SetFilter EVENTFILTER_EVENTID, nEventID, ""
	if eventObject.Error Then
		Exit Function
	End if
	Set eventDetailObject = EventObject.Detail
	eventDetailObject.UpdateComment(szComment)
End Function

Dim g_recordset, szMessage, szMachineName, szKnowledgeScript, nFirstOccurrence, nLastOccurrence, g_bRefreshList
g_bRefreshList = false
CheckLoginStatus
ProcessRequests

Set g_recordset = EventDetailRecordset(Session("EventID"))
szMessage = g_recordset("EventMsg")
nStatus = g_recordset("Status")
szMachineName = g_recordset("MachineName")
szKnowledgeScript = g_recordset("KPName")
szKnowledgeScript = StripKSBag(szKnowledgeScript)
nFirstOccurTime = g_recordset("FirstOccurTime")
nLastOccurTime = g_recordset("LastOccurTime")
szTypeObjName = g_recordset("TypeObjName")
nParentEventID = g_recordset("ParentEventID")
szDetailMsg = g_recordset("AgentMsg")
nSeverity = g_recordset("Severity")
nJobID = g_recordset("JobID")
g_szComment = g_recordset("Comment")
nDepJobID = g_recordset("DepJobID")

g_recordset.Close

nXML = Instr(szDetailMsg, "<?xml version")
if nXML > 0 Then
	Set layoutObj = CreateObject("AMLAYOUT.Layout")
	Set xmlDoc = CreateObject("Microsoft.XMLDOM")
	bStatus = xmlDoc.loadXML(szDetailMsg)
	layoutObj.BufferedMode = True
	layoutObj.BeginReport ""
	Set TableObject = layoutObj.Table(0)
	TableObject.Parse(xmlDoc)
	layoutObj.EndReport
	szDetailMsg = layoutObj.Buffer
else
	if not IsNull(szDetailMsg) Then
		szDetailMsg = Server.HTMLEncode(szDetailMsg)
		szDetailMsg = Replace(szDetailMsg, chr(13), "<BR>&nbsp;&nbsp;")
	End if
End if

Dim g_szEventCommentOptions

Function GetEventCommentHiddenTextArea(ByVal nIndex, ByVal szComment)
	Dim sz
	sz = "<textarea name=""HiddenComment" & nIndex & """ style=""HEIGHT: 0px; VISIBILITY: hidden; WIDTH: 0px"">" & szComment & "</textarea>" & Chr(10)
	GetEventCommentHiddenTextArea = sz
End Function

Function GetEventCommentScript()
	Dim recordset, szEventCommentScript, nIndex
'	if Session("EventList_Mode") = MODE_PARENT Then
'		Exit Function
'	End if
	nIndex = 0
	szEventCommentScript = szEventCommentScript & GetEventCommentHiddenTextArea(nIndex, g_szComment)
	g_szEventCommentOptions = g_szEventCommentOptions & "<OPTION>#" & Session("ParentEventID") & Server.HTMLEncode(": <" & SC_CURRENT_EVENT & ">")
	Set recordset = ChildEventCommentRecordset(Session("EventID"))
	Do while not recordset.EOF
		nIndex = nIndex + 1
		nEventID = recordset("EventID")
		szEventMsg = recordset("EventMsg")
		szComment = recordset("Comment")
		szEventCommentScript = szEventCommentScript & GetEventCommentHiddenTextArea(nIndex, szComment)
		g_szEventCommentOptions = g_szEventCommentOptions & "<OPTION>#" & nEventID & ": " & szEventMsg & "</OPTION>"
		recordset.MoveNext
	Loop
	GetEventCommentScript = szEventCommentScript
End Function

'Response.end


g_szEventCommentScript = GetEventCommentScript



%>


<HTML>
<HEAD>
<TITLE></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/amoc.css">
<SCRIPT language="JavaScript" src="js/general.js"></SCRIPT>
<SCRIPT language="JavaScript">
function UpdateComment()
{
<%
if Session("ParentEventID") = Session("EventID") Then
%>
	selInnerText = document.form1.CommentSelect.options[document.form1.CommentSelect.selectedIndex].innerText;
	if(selInnerText.length > 0)
	{
		nIndex = selInnerText.indexOf(":");
		if (nIndex > 0)
		{
			document.form1.hEventID.value = selInnerText.substring(1, nIndex)
		}
	}
	else
	{
		document.form1.Comment.value = document.form1.HiddenComment0.value;
	}		
	//if (document.form1.CommentSelect.selectedIndex > 0)
	//{
		//document.form1.Comment.value = document.form1.HiddenComment0.value;
	//}
<%
End if
%>
	document.form1.submitAction.value = "UpdateComment";
	document.form1.submit();
}

var g_bNeedToSaveComment = true;

function ChangeComment()
{
	var nSelectedIndex;
	nSelectedIndex = document.form1.CommentSelect.selectedIndex;
	oHiddenComment = eval("document.form1.HiddenComment" + nSelectedIndex);
	/*if (g_bNeedToSaveComment)
	{
		document.form1.HiddenComment0.value = document.form1.Comment.value;
	}*/
	document.form1.Comment.value = oHiddenComment.value;
	/*if (nSelectedIndex == 0)
	{
		document.form1.Comment.readOnly = false;
		document.form1.Comment.style.backgroundColor = 'ffffff';
		g_bNeedToSaveComment = true;
	}
	else
	{
		document.form1.Comment.readOnly = true;
		document.form1.Comment.style.backgroundColor = 'EEEEEE';
		g_bNeedToSaveComment = false;
	}*/
}
<%
CreateLocalizedJS

if g_bRefreshList Then
%>
window.parent.frames[0].location = window.parent.frames[0].location;
<%
End if
%>
</SCRIPT>
</HEAD>
<BODY>
<FORM NAME="form1" action="EventDetails.asp">
<INPUT TYPE="hidden" name="submitAction" value=""></INPUT>
<INPUT TYPE="hidden" name="hEventID" value=""></INPUT>
<!--the is the main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">

	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead2" HEIGHT="28"><IMG SRC="images/c_or_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="24" WIDTH="6"></TD>
		<TD CLASS="tablehead2" COLSPAN="2" VALIGN="middle">
			<FONT CLASS="reallybig"><FONT CLASS="white"><%=SC_DETAILS%>: <B><%=SC_EVENT%>&nbsp;<%=Session("EventID")%></B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" ALIGN="left"><IMG SRC="<%=GetBigEventStatusGraphic(nStatus, nSeverity)%>" BORDER="0" ALT="<%=GetEventSeverityString(nSeverity)%>"></TD>
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="top" ALIGN="right"><IMG SRC="images/c_or_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" HEIGHT="5" CLASS="altrow1"><IMG SRC="images/cleardot.gif" WIDTH="1" HEIGHT="5"></TD>
		<TD CLASS="altrow1" VALIGN="middle" WIDTH="130" ALIGN="right"><IMG SRC="images/cleardot.gif" WIDTH="130" HEIGHT="1"></TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_MESSAGE%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top" WIDTH="100%">
			&nbsp;&nbsp;<B><%=szMessage%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_STATUS%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=GetEventStatusString(nStatus)%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_SEVERITY%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=nSeverity%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_COMPUTER%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><A HREF="JavaScript:Computers('<%=szMachineName%>');"><%=szMachineName%></A></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
<%
if Len(nJobID) > 0 Then
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_JOB_ID%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><A HREF="JavaScript:TryJobs('<%=nJobID%>');"><%=nJobID%></A></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
<%
End if

if Len(nDepJobID) > 0 Then
	if CInt(nDepJobID) > 0 Then
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_PHSICAL_NODE_JOB_ID%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><A HREF="JavaScript:TryJobs('<%=nDepJobID%>');"><%=nDepJobID%></A></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
<%
	End if
End if
%>
		<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_KNOWLEDGE_SCRIPT%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=szKnowledgeScript%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_FIRST_OCCURRENCE%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=UTCToDate(nFirstOccurTime)%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_LAST_OCCURRENCE%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=UTCToDate(nLastOccurTime)%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
<%
if Len(szTypeObjName) > 0 Then
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_OBJECT%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=szTypeObjName%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
<%
End if
%>
<%
if Len(nParentEventID) > 0 Then
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_PARENT%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><A HREF="JavaScript:Events('<%=nParentEventID%>');"><%=SC_EVENT%>&nbsp;<%=nParentEventID%></A></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
<%
End if
%>
<%
if Len(szDetailMsg) > 0 Then
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_DETAILED_MESSAGE%>:&nbsp;&nbsp;
		</TD>	
		<TD CLASS="normrow" VALIGN="top">
			&nbsp;&nbsp;<B><%=szDetailMsg%></B>
		</TD>	
		<TD WIDTH="6" CLASS="normrow" VALIGN="top" ALIGN="right"></TD>
	</TR>
	<TR>
		<TD WIDTH="10" ALIGN="left" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" WIDTH="130" ALIGN="right">&nbsp;</TD>	
		<TD CLASS="normrow">&nbsp;</TD>	
		<TD WIDTH="6" CLASS="normrow">&nbsp;</TD>
	</TR>
<%
End if
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="altrow1">&nbsp;</TD>
		<TD CLASS="altrow1" VALIGN="top" WIDTH="130" ALIGN="right">
			<%=SC_COMMENTS%>:&nbsp;&nbsp;
		</TD>	
		<TD>
<%
if Session("ParentEventID") = Session("EventID") Then
%>
		<select name="CommentSelect" onchange="JavaScript:ChangeComment();">
		<%=g_szEventCommentOptions%>
		</select>
<%
End if
%>
		</TD>	
		<TD></TD>
	</TR>
</TABLE>
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="bottom" CLASS="altrow1"><IMG SRC="images/c_gy_bl.gif" WIDTH="6" HEIGHT="8"></TD>
		<TD CLASS="normrow">


		<TEXTAREA COLS="34" ROWS="6" name="Comment"><%=g_szComment%></TEXTAREA>

		</TD>
	</TR>
</TABLE>
		<P ALIGN="right">
		<TABLE WIDTH="132" HEIGHT="31" CELLPADDING="0" CELLSPACING="0" BORDER="0" ALIGN="right">
<%
if Session("SECRIGHT_EVENT_COMMENTS") = 1 Then
		CreateOrangeButtonTableRow "JavaScript:UpdateComment();", SC_UPDATE_COMMENTS
End if
%>
<!--
		<TR><TD CLASS="singlelinebutton" VALIGN="top" ALIGN="left"><IMG SRC="images/button2_left.jpg" BORDER="0"></TD>
			<TD CLASS="singlelinebutton" VALIGN="middle" ALIGN="center"><NOBR><A HREF="JavaScript:UpdateComment();">Update Comments</A></NOBR></TD>
			<TD CLASS="singlelinebutton" VALIGN="top" ALIGN="right"><IMG SRC="images/button2_right.jpg" BORDER="0"></TD>
			<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
		</TR>
-->
		</TABLE>
<%=g_szEventCommentScript%>
<XML ID="oXMLDOMDocument"></XML>
</FORM>
</BODY>
</HTML>