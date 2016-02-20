<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="rp.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="HelpContext.inc" -->

<%

Function ProcessRequests()
	Dim szSrc, nMode, szAction, szSubmitAction, nEventID, szSortby
	szSrc = Request("SRC")
	if Len(szSrc) > 0 Then
	' coming from the top menu, redirect to children frame if necessary
		if Session("EventList_Mode") = MODE_CHILDREN Then
			Response.redirect("ChildrenEventFrame.asp")
		End if
	End if
'	if Len(Request("sortby")) > 0 Then
'		Session("resort") = true
'		Session("EventList_SortBy") = Request("sortby")
'	End if
	nMode = Request("Mode")
	if Len(nMode) > 0 Then
		Session("EventList_Mode") = CInt(nMode)
	End if
	szAction = Request("Action")
	if Len(szAction) > 0 Then
		nEventID = Request("EventID")
		select case szAction
			case "Ack"
				AckEvent(nEventID)
			case "Close"
				CloseEvent(nEventID)
		End Select
	End if
	szSubmitAction = Request("SubmitAction")
'Response.write szSubmitAction
'	if Len(szSubmitAction) > 0 Then
	if szSubmitAction = "Ack" or szSubmitAction = "Close" or szSubmitAction = "Delete" Then
		eventIDArray = split(Request("ActionCheckbox"), ",")
		if UBound(eventIDArray) >= 0 Then
			select case szSubmitAction
				case "Ack"
					AckEventBatch(eventIDArray)
				case "Close"
					CloseEventBatch(eventIDArray)
				case "Delete"
					DeleteEventBatch(eventIDArray)
			End Select
		End if
	End if
	if szSubmitAction = "FilterChange" Then
		szSelectedFilter = Request("FilterSelect")
		Session("CurrentEventFilter") = szSelectedFilter
		LoadXMLEventSettings
	End if
	szSortby = Request("sortby")
	if Len(szSortBy) > 0 Then
		Session("resort") = true
		if Session("EventList_Mode") = MODE_PARENT Then
			Session("EventListParent_SortBy") = szSortBy
		else
			Session("EventListChildren_SortBy") = szSortBy
		End if
	End if
End Function

Function QuotedString(varTemp)
	If IsNull(varTemp) Then
		QuotedString = Chr(34) & Chr(34)
	Else
		QuotedString = Chr(34) & CStr(varTemp) & Chr(34)
	End If
End Function

Function AckEvent(ByVal nEventID)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.AckEventEx(nEventID)
End Function

Function CloseEvent(ByVal nEventID)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.CloseEventEx(nEventID)
End Function

Function DeleteEvent(ByVal nEventID)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.DeleteEventEx(nEventID)
End Function

Function AckEventBatch(ByRef eventIDArray)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.ResetEventBuffer()
	for i = LBound(eventIDArray) to UBound(eventIDArray)
		eventObject.AddToEventBuffer(Trim(eventIDArray(i)))
	next
	eventObject.AckMultiEvents()
End Function

Function CloseEventBatch(ByRef eventIDArray)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.ResetEventBuffer()
	for i = LBound(eventIDArray) to UBound(eventIDArray)
		eventObject.AddToEventBuffer(Trim(eventIDArray(i)))
	next
	eventObject.CloseMultiEvents()
End Function

Function DeleteEventBatch(ByRef eventIDArray)
	Set appObject = GetAppObject()
	Set eventObject = AppObject.Events
	eventObject.ResetEventBuffer()
	for i = LBound(eventIDArray) to UBound(eventIDArray)
		eventObject.AddToEventBuffer(Trim(eventIDArray(i)))
	next
	eventObject.DeleteMultiEvents()
End Function

Function GetCommentImage(ByVal nHasComment)
	Dim szImage, szHtml, szAlt
	if nHasComment > 0 Then
		szImage = "images/comment.gif"
		szAlt = SC_COMMENT_EXISTS
	else
		szImage = "images/no-comment.gif"
		szAlt = SC_COMMENT_DOESNT_EXIST
	End if
	szHtml = "<IMG SRC=" & szImage & " BORDER=0 ALT=""" & szAlt & """ TITLE=""" & szAlt & """></IMG>"
	GetCommentImage = szHtml
End Function

Function BoldTaste(ByVal szOrig, ByVal bBold)
	Dim sz
	sz = ""
	if bBold Then
		sz = sz & "<B>"
	End if
	sz = sz & szOrig
	if bBold Then
		sz = sz & "</B>"
	End if
	BoldTaste = sz
End Function

Function GetAbsolutePageName()
	Dim szAbsolutePageName
	if Session("EventList_Mode") = MODE_PARENT Then
		szAbsolutePageName = "ParentEventList_AbsolutePage"
	else
		szAbsolutePageName = "ChildrenEventList_AbsolutePage"
	End if
	GetAbsolutePageName = szAbsolutePageName
End Function

Function GetShowAllName()
	Dim szShowAllName
	if Session("EventList_Mode") = MODE_PARENT Then
		szShowAllName = "ParentEventList_ShowAll"
	else
		szShowAllName = "ChildrenEventList_ShowAll"
	End if
	GetShowAllName = szShowAllName
End Function

Function CreateRowStrings()
	Dim recordset, nRecordsProcessed
	Set recordset = g_eventRecordset
	nRecordsProcessed = 0
'	recordset.PageSize = Session("EventList_PageSize")
	if recordset.EOF Then
		Exit Function
	End if
	if not g_bNew Then
		recordset.AbsolutePage = Session(GetAbsolutePageName())
	End if
	if Session(GetShowAllName()) Then
		recordset.PageSize = recordset.RecordCount
		recordset.AbsolutePage = 1
	End if

	Do while not recordset.EOF
		nRecordsProcessed = nRecordsProcessed + 1
		if nRecordsProcessed > recordset.PageSize Then
			Exit Do
		End if
		nCount = recordset("Occurrence")
		nSeverity = recordset("Severity")
		nStatus = recordset("Status")
		nEventID = recordset("EventID")
		nJobID = recordset("JobID")
		szComputer = recordset("MachineName")
		szKnowledgeScript = recordset("KPName")
		szKnowledgeScript = StripKSBag(szKnowledgeScript)
		nLastOccurred = recordset("LastOccurTime")
		szMessage = CheckVar(recordset("EventMsg"))
		nChildComment = recordset("ChildComment")
		CreateRowString nCount, nSeverity, nStatus, nEventID, nJobID, szComputer, szKnowledgeScript, nLastOccurred, szMessage, nChildComment
		recordset.MoveNext
	Loop
	recordset.Close
End Function

Function CreateRowString(ByVal nCount, ByVal nSeverity, ByVal nStatus, ByVal nEventID, ByVal nJobID, ByVal szComputer, ByVal szKnowledgeScript, ByVal nLastOccurred, ByVal szMessage, ByVal nChildComment)
	Dim szSessEventID, szHtml, szClass, szActionClass, szTarget, bBold, szChildrenLink, szEventIDLink, szFirstImage, szLastTD, bSelected, szFirstClass, szLastClass
	bSelected = false
	szActionClass = "altrow1"
	if g_nTableRow mod 2 = 0 Then
		szClass = "normrow"
	else
		szClass = "altrow1"
	End if
	szFirstClass = szClass
	szLastClass = szActionClass
	szFirstImage = "images/clear_dot.gif"
	szLastTD = "&nbsp;"
	szSessEventID = 0
	if ((not IsNull(Session("EventID"))) and IsNumeric(Session("EventID"))) then
		szSessEventID = CLng(Session("EventID"))
	End if
	if Session("EventList_Mode") = MODE_CHILDREN and nEventID = szSessEventID Then
		bSelected = True
		szClass = "button2"
		szActionClass = "button2"
		szFirstImage = "images/button2_left.jpg"
		szLastTD = "<IMG SRC=""images/button2_right.jpg"" BORDER=""0"">"
		szFirstClass = "btn2left"
		szLastClass = "btn2right"
	End if
	g_nTableRow = g_nTableRow + 1
	bBold = False
        nHasComment = nStatus and &H40000000
	nHasComment = nHasComment + nChildComment
	nStatus = nStatus and 15
	if nStatus = 0 Then
		bBold = True
	End if
	szChildrenLink = "ChildrenEventFrame.asp?ParentEventID="&nEventID
	if Session("EventList_Mode") = MODE_PARENT Then
		szEventIDLink = szChildrenLink
	Else
		szEventIDLink = "ChildrenEventFrame.asp?EventID=" & nEventID & " TARGET=_parent"
	End if

if bSelected Then
%>
	<TR>
		<TD VALIGN="top" CLASS="btn2top"><IMG SRC="images/btn2_tl.jpg" WIDTH="8" HEIGHT="6"></TD>
		<TD CLASS="btn2top" COLSPAN="17"><IMG SRC="images/clear_dot.gif" HEIGHT="1" WIDTH="1"></TD>
		<TD VALIGN="top" CLASS="btn2top" ALIGN="right"><IMG SRC="images/btn2_tr.jpg" WIDTH="8" HEIGHT="6"></TD>
	</TR>
<%
End if
%>

	<TR>
<!--
		<TD class="<%=szClass%>"><IMG SRC="<%=szFirstImage%>" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
-->
		<TD class="<%=szFirstClass%>" VALIGN="top"><IMG SRC="images/clear_dot.gif" HEIGHT="1" WIDTH="1"></TD>
<%
szScope = " scope=""row"" "
if Session("EventList_Mode") = MODE_PARENT Then
	szScope = ""
%>
		<TD <%=szScope%> class="<%=szClass%>" VALIGN="middle" ALIGN="left"><A HREF="<%=szChildrenLink%>"><IMG SRC="images/ic_plus.gif" BORDER="0" HEIGHT="17" WIDTH="17" ALT="<%=SC_EVENT & " " & nEventID & " " & SC_DETAILS%>" TITLE="<%=SC_EVENT & " " & nEventID & " " & SC_DETAILS%>"></A></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szChildrenLink%>"><%=BoldTaste(nCount, bBold)%></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>

		<TD <%=szScope%> class="<%=szClass%>" ALIGN="left" WIDTH="20">
<%
szAlt = ""
if nStatus = EVENT_OPEN and Session("SECRIGHT_EVENT_ACKCLOSE") = 1 Then
	szAlt = SC_ACKNOWLEDGE_EVENT
%>
			<A HREF="JavaScript:AckEvent(<%=nEventID%>);">
<%
End if
%>
			<IMG SRC="<%=GetEventStatusGraphic(nStatus, nSeverity)%>" HEIGHT="17" WIDTH="17" HSPACE="2" BORDER="0" ALT="<%=szAlt%>" TITLE="<%=szAlt%>">
<%
if nStatus = EVENT_OPEN Then
%>
			</a>
<%
End if
%>
		</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<%=BoldTaste(nSeverity, bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF=<%=szEventIDLink%>><%=BoldTaste(nEventID, bBold)%></A>
		</TD>

<!--
insert comment icon here
-->
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF=<%=szEventIDLink%>>
<%
	=GetCommentImage(nHasComment)
%>
			</A>
		</TD>




		<TD class="<%=szClass%>">&nbsp;</TD>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD class="<%=szClass%>" ALIGN="right">

<!--
quoc testing
			<A HREF="JavaScript:Jobs('<%=nJobID%>');">
-->
			<A HREF="JavaScript:TryJobs('<%=nJobID%>');">
			<%=BoldTaste(nJobID, bBold)%>
			</A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD class="<%=szClass%>">
			<A HREF="JavaScript:Computers('<%=szComputer%>');"><%=BoldTaste(szComputer, bBold)%></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD class="<%=szClass%>">
			<%=BoldTaste(szKnowledgeScript, bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
		<TD class="<%=szClass%>">
			<%=BoldTaste(UTCToDate(nLastOccurred), bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
if Session("EventList_Mode") = MODE_CHILDREN Then
%>
		<TD class="<%=szClass%>">
			<%=BoldTaste(nCount, bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>

		<TD class="<%=szClass%>">
			<%=BoldTaste(szMessage,bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>">
			<%=BoldTaste(GetEventStatusString(nStatus), bBold)%>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD align="right" class="<%=szClass%>" NOWRAP>
<%
hasAction = False
if nStatus = 0 and Session("SECRIGHT_EVENT_ACKCLOSE") = 1 Then
	hasAction = True
%>
			<A HREF="JavaScript:AckEvent(<%=nEventID%>);" ><IMG SRC="images/ic_ack.gif" HEIGHT="17" WIDTH="17" HSPACE="1" BORDER="0" ALT="<%=SC_ACKNOWLEDGE_EVENT%>" TITLE="<%=SC_ACKNOWLEDGE_EVENT%>"></A>
<%
End if
If nStatus < 2 and Session("SECRIGHT_EVENT_ACKCLOSE") = 1 Then
	hasAction = True
%>
			<A HREF="JavaScript:CloseEvent(<%=nEventID%>);" ><IMG SRC="images/ic_close.gif" HEIGHT="17" WIDTH="17" HSPACE="3" BORDER="0" ALT="<%=SC_CLOSE_EVENT%>" TITLE="<%=SC_CLOSE_EVENT%>"></A>
<%
End if
if hasAction = False Then
%>
		&nbsp;
<%
End if
%>
		</TD>
		<TD class="<%=szActionClass%>" WIDTH="23" ALIGN="right" VALIGN="middle">
<%
if Session("SECRIGHT_EVENT_ACKCLOSE") = 1 or Session("SECRIGHT_EVENT_DELETE") = 1 Then
%>
		<INPUT id="<%=nStatus%>" name="ActionCheckbox" TYPE="checkbox" value="<%=nEventID%>">
<%
End if
%>
		</TD>
		<TD class="<%=szLastClass%>" VALIGN="top">&nbsp;</TD>
	</TR>
<%
if bSelected Then
%>
	<TR>
		<TD VALIGN="bottom" CLASS="btn2bottom"><IMG SRC="images/btn2_bl.jpg" WIDTH="8" HEIGHT="6"></TD>
		<TD CLASS="btn2bottom" COLSPAN="17"><IMG SRC="images/clear_dot.gif" HEIGHT="1" WIDTH="1"></TD>
		<TD VALIGN="bottom" CLASS="btn2bottom" ALIGN="right"><IMG SRC="images/btn2_br.jpg" WIDTH="8" HEIGHT="6"></TD>
	</TR>
<%
End if
%>

<%
End Function

Function GetParentEventCount()
	Dim recordset, nEventCount
	Set recordset = ParentEventCountRecordset(Session("currentViewID"))
	nEventCount = recordset(0)
	recordset.Close
	GetParentEventCount = nEventCount
End Function

Function GetChildrenEventCount()
	Dim recordset, nEventCount
	Set recordset = ChildrenEventCountRecordset(Session("currentViewID"))
	nEventCount = recordset(0)
	recordset.Close
	GetChildrenEventCount = nEventCount
End Function

Dim g_nTableRow, g_nPageCount, g_nAbsolutePage, g_eventRecordset, g_bRedirectToParent, g_bNew, g_szSortBy, g_nRecordCount

g_nTableRow = 0
g_nPageCount = 0
g_nAbsolutePage = 0
g_bRedirectToParent = false
g_bNew = True

' determine if we need to redirect
CheckLoginStatus
ProcessRequests


' defaults
if Len(Session("GPREF_C1SEVERITY_MIN")) = 0 Then
	Session("GPREF_C1SEVERITY_MIN") = 1
	Session("GPREF_C1SEVERITY_MAX") = 10
	Session("GPREF_C2SEVERITY_MIN") = 11
	Session("GPREF_C2SEVERITY_MAX") = 20
	Session("GPREF_C3SEVERITY_MIN") = 21
	Session("GPREF_C3SEVERITY_MAX") = 30
	Session("GPREF_C4SEVERITY_MIN") = 31
	Session("GPREF_C4SEVERITY_MAX") = 40
' todo:
' probably need to access the QDB here to load the globalprefs
End if

if Len(Session("eventlist_open")) = 0 Then
	Session("eventlist_open") = true
End if
if Len(Session("eventlist_acknowledged")) = 0 Then
	Session("eventlist_acknowledged") = true
End if
if Len(Session("eventlist_closed")) = 0 Then
	Session("eventlist_closed") = true
End if

if Len(Session("eventlist_severity_severe")) = 0 Then
	Session("eventlist_severity_severe") = True
End if
if Len(Session("eventlist_severity_warning")) = 0 Then
	Session("eventlist_severity_warning") = True
End if
if Len(Session("eventlist_severity_informational")) = 0 Then
	Session("eventlist_severity_informational") = True
End if
if Len(Session("eventlist_severity_diagnostic")) = 0 Then
	Session("eventlist_severity_diagnostic") = True
End if

g_nTableRow = 0

' Defaults
if Len(Session("EventList_Mode")) = 0 Then
	Session("EventList_Mode") = MODE_PARENT
End if
' to be removed
if Len(Session("EventList_SortBy")) = 0 Then
	Session("EventList_SortBy") = "EventID"
End if
if Len(Session("EventListParent_SortBy")) = 0 Then
	Session("EventListParent_SortBy") = "EventID"
End if
if Len(Session("EventListChildren_SortBy")) = 0 Then
	Session("EventListChildren_SortBy") = "EventID"
End if
if Len(Session("EventList_PageSize")) = 0 Then
	Session("EventList_PageSize") = 5
End if


'g_nAbsolutePage = NavigationBarInit(GetAbsolutePageName(), g_nPageCount)
'Response.write "g_nAbsolutePage: "&g_nAbsolutePage


if Session("EventList_Mode") = MODE_PARENT Then
	Session("MainPage") = "ParentEventList.asp"
	Session("HelpContext") = HELP_EVENT_LIST
else
	Session("MainPage") = "ChildrenEventFrame.asp"
	Session("HelpContext") = HELP_EVENT_DETAILS
End if

if g_bNew Then
		nPageSize = Session("EventList_PageSize")
		nAbsolutePage = Session(GetAbsolutePageName())
		nViewID = Session("currentViewID")
		g_nAbsolutePage = NavigationBarFastInit(GetAbsolutePageName())
		nAbsolutePage = g_nAbsolutePage
		if Session(GetShowAllName()) Then
			nPageSize = INT_MAX
			nAbsolutePage = 1
		End if
End if

if Session("EventList_Mode") = MODE_PARENT Then
'g_bNew = false
	g_szSortBy = "EventListParent_SortBy"
	if g_bNew Then
' here we need to run the query to find the page count
		Set g_eventRecordset = WebFetchParentEventRecordset(nViewID, nPageSize, nAbsolutePage, Session(g_szSortBy))
	else
		Set g_eventRecordset = ParentEventRecordset(Session("currentViewID"), Session("EventList_SortBy"), Session("eventlist_open"), Session("eventlist_acknowledged"), Session("eventlist_closed"), "")
	End if
else
	g_szSortBy = "EventListChildren_SortBy"
	if g_bNew Then
		nParentEventID = Session("ParentEventID")
		Set g_eventRecordset = WebFetchChildrenEventRecordset(nViewID, nParentEventID, nPageSize, nAbsolutePage, Session(g_szSortBy))
	else
		Set g_eventRecordset = ChildrenEventRecordset(Session("currentViewID"), Session("EventList_SortBy"), Session("eventlist_open"), Session("eventlist_acknowledged"), Session("eventlist_closed"), "", Session("ParentEventID"))
	End if
	if TypeName(g_eventRecordset) = "Nothing" Then
		CheckLoginStatus
	End if
	If g_eventRecordset.EOF Then
		g_bRedirectToParent = True
	End if
	if g_bRedirectToParent Then
%>
<SCRIPT LANGUAGE="JavaScript">
window.parent.location = new String("ParentEventList.asp?Mode=0")
</SCRIPT>
<%
'		Response.redirect("ParentEventList.asp?Mode=0")
Response.end
	End if
End If

'Response.write g_eventRecordset.EOF

g_eventRecordset.PageSize = Session("EventList_PageSize")
if g_bNew Then
'Response.write TypeName(g_eventRecordset)
	if g_eventRecordset.EOF Then
		g_nPageCount = 0
		g_nAbsolutePage = 0
		g_nRecordCount = 0
		Session(GetAbsolutePageName()) = 0
	else
		if Session("EventList_Mode") = MODE_PARENT Then
			g_nRecordCount = g_eventRecordset("RecordCount")
		End if
		g_nPageCount = g_eventRecordset("TotalPages")
		if g_nAbsolutePage > g_nPageCount Then
			g_nAbsolutePage = g_nPageCount
			Session(GetAbsolutePageName()) = g_nAbsolutePage
		End if
	End if
else
	g_nPageCount = g_eventRecordset.PageCount
End if
%>


<HTML>
<HEAD>
<%
if (Session("eventlist_pollrate") > 0) Then
	Response.Write("<META HTTP-EQUIV=" & QuotedString("Refresh") & " Content=" & QuotedString(Session("eventlist_pollrate")&";URL=ParentEventList.asp") & ">")
End if
%>
<TITLE></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/AMOC.css">
<SCRIPT LANGUAGE="JavaScript" src="js/general.js"></SCRIPT>
<SCRIPT LANGUAGE="JavaScript">
var g_szLocation = "ParentEventList.asp"
var g_nSelectedFilterIndex;

function Refresh()
{
//	window.location = new String("ParentEventList.asp");
	window.location.replace(new String("ParentEventList.asp"));
}

function AckEvent(nEventID)
{
	var szLocation;
	szLocation = g_szLocation
	szLocation = szLocation + "?Action=Ack&EventID=" + nEventID;
	window.location.replace(new String(szLocation));
}

function CloseEvent(nEventID)
{
	var szLocation;
	szLocation = g_szLocation
	szLocation = szLocation + "?Action=Close&EventID=" + nEventID;
	window.location.replace(new String(szLocation));
}

function SomethingIsChecked()
{
	var bSomethingIsChecked, nLength;
	bSomethingIsChecked = false;
	try
	{
		nLength = document.form1.ActionCheckbox.length;
	}
	catch(e)
	{
		return false;
	}
	if (isNaN(nLength))
	{
		if (document.form1.ActionCheckbox.checked)
		{
			bSomethingIsChecked = true;
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.ActionCheckbox[i].checked)
			{
				bSomethingIsChecked = true;
				break;
			}
		}
	}
	return bSomethingIsChecked;
}

// returns:
//		0 ok to delete
//		1 if a event is not closed
function CheckForDeletion()
{
	var nRc, nStatus, nLength;
	nRc = 0;
	nLength = document.form1.ActionCheckbox.length;
	if (isNaN(nLength))
	{
		if (document.form1.ActionCheckbox.checked)
		{
			nStatus = document.form1.ActionCheckbox.id;
			if (nStatus != 2)
			{
				nRc = 1;
			}
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.ActionCheckbox[i].checked)
			{
				nStatus = document.form1.ActionCheckbox[i].id;
				if (nStatus != 2)
				{
					nRc = 1;
					break;
				}
			}
		}
	}
	return nRc;
}

function AckSelectedEvents()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_EVENT_TO_ACKNOWLEDGE%>");
		return;
	}
	document.form1.submitAction.value = "Ack";
	document.form1.submit();
}

function CloseSelectedEvents()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_EVENT_TO_CLOSE%>");
		return;
	}
	document.form1.submitAction.value = "Close";
	document.form1.submit();
}

function DeleteSelectedEvents()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_EVENT_TO_DELETE%>");
		return;
	}
	nRc = CheckForDeletion();
	if (nRc == 1)
	{
		alert("<%=SC_YOU_MUST_CLOSE_BEFORE_DELETE%>");
		return;
	}
	document.form1.submitAction.value = "Delete";
	document.form1.submit();
}

function ShowEditFilterWindow()
{
	var szUrl;
	szUrl = 'wizards/wizard_frame.asp';
	szUrl += "?wizard_title="+escape("<%=SC_EDIT_EVENT_FILTERS%>")+"&wizard_frame1=Event_Filter.asp";
	openPopupWindow(szUrl, 'filter_wizard', 'scrollbars=yes, resizable=yes, width=500, height=350');
}

function Filter(oSelect)
{
	//nn6 compliance
	//oSelect = event.srcElement;
	nSelectedIndex = oSelect.selectedIndex;
	if (nSelectedIndex <= 1)
	{
		ShowEditFilterWindow();
		oSelect.selectedIndex = g_nSelectedFilterIndex;
		return true;
	}
//	oOptions = oSelect.options;
//	oItem = oOptions.item(nSelectedIndex);
//	szText = oItem.text;
	document.form1.submitAction.value = "FilterChange";
	window.document.form1.submit();
}

function body_onload()
{
	Init();
}

function Init()
{
	try
	{
		window.top.topwindow.SwitchColors("events");
	}
	catch(e)
	{
	}
<%
if g_bRedirectToParent Then
%>
window.parent.location = new String("ParentEventList.asp?Mode=0")
<%
End if
%>
	//nn6 compatability
	oSelect = document.form1.FilterSelect;
	if (oSelect != null)
	{
		g_nSelectedFilterIndex = oSelect.selectedIndex;
	}
}

<%
CreateLocalizedJS

%>
</SCRIPT>
<%
if not g_bNew Then
	g_nAbsolutePage = NavigationBarInit(GetAbsolutePageName(), g_nPageCount)
End if
%>
</HEAD>
<%
if g_bRedirectToParent Then
Response.end
End if
%>
<BODY onload="javascript:body_onload();">
<FORM NAME="form1" action="ParentEventList.asp" >
<INPUT TYPE="Hidden" NAME="submitAction" value=""></INPUT>
	<!-- the header area:-->
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
	<TD VALIGN="middle" WIDTH="100%">
		<B>&nbsp;</B><BR>
		<B CLASS="reallyBig"><%=SC_PARENT_EVENTS%></B>
<%
if true Then
%>

			&nbsp; <%=SC_FILTERED_BY%>:
				<SELECT NAME="FilterSelect" ONCHANGE="Filter(this);" VSPACE="4" HSPACE>
					<OPTION><%=SC_EDIT_FILTERS%>
					<OPTION>-----------------
<%
Response.write GenerateEventFilterSelectOptions()
%>
<!--
					<OPTION>Show All</OPTION>
					<OPTION>Severity &lt; 20
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
-->
				</SELECT>
<%
End if
%>

				<BR>
<%
' These counts are completely wrong for subviews
%>
		<%=SC_TOTAL_PARENT_EVENTS%>: <B>
<%
if g_bNew Then
Response.write g_nRecordCount
else
Response.write GetParentEventCount()
End if
%>
</B>
<!--
<BR>
<%=SC_TOTAL_CHILD_EVENTS%>
: <B>
<%
'Response.write GetChildrenEventCount()
%>
</B>
-->

	</TD>
<%
Else
	Dim szEventIDHREF, szComputerLink, szMachineName, szKnowledgeScript, nJobID
' for subviews, g_eventRecordset may be EOF

	szMachineName = g_eventRecordset("MachineName")
	szEventIDHREF = "ChildrenEventFrame.asp?EventID=" & Session("ParentEventID") & """ TARGET=""_parent"
	szComputerLink = "<a href=ComputerDetailsFrame.asp?computerName=" & szMachineName & " TARGET=_parent>" & szMachineName & "</a>"
	szKnowledgeScript = g_eventRecordset("KPName")
	szKnowledgeScript = StripKSBag(szKnowledgeScript)
	nJobID = g_eventRecordset("JobID")
	szEventIDLink = "<A HREF=""" & szEventIDHREF & """>" & Session("ParentEventID") & "</A>"

%>
<TD VALIGN="middle" WIDTH="100%" HEIGHT="100%">
<NOBR>
				<B><A HREF="ParentEventlist.asp?Mode=0" TARGET="_parent"><IMG SRC="images/backarrow.gif" WIDTH="10" HEIGHT="7" VALIGN="middle" BORDER="0"><%=SC_BACK_TO_PARENT_EVENTS%></A></B><BR>
		<FONT CLASS="reallyBig"><%=SC_CHILDREN_OF_PARENT_EVENT%>: <B>
<%=szEventIDLink%>
		</B></FONT>
<%
szCurrentEventFilter = Session("CurrentEventFilter")
if Len(szCurrentEventFilter) > 0 Then
%>
			<%=SC_FILTERED_BY%>: <B><%=szCurrentEventFilter%></B>
<%
End if
%>

			<BR>
<%
if Len(nJobID) > 0 Then
%>
		<%=SC_RUNNING_KNOWLEDGE_SCRIPT%>: <B><%=szKnowledgeScript%> <A HREF="JavaScript:TryJobs('<%=nJobID%>');">(<%=SC_JOB%>&nbsp;<%=nJobID%>)</A></B><BR>
<%
End if
%>
		<%=SC_ON_COMPUTER%>: <B><%=szComputerLink%></B>


	</TD>
<%
End if
%>
	<TD VALIGN="bottom" ALIGN="right">
		<A HREF="JavaScript:Refresh()"><IMG SRC="images/refresh.gif" BORDER="0" HEIGHT="31" WIDTH="33" ALT="<%=SC_REFRESH%>" TITLE="<%=SC_REFRESH%>"></A>
	</TD></TR>
	</TABLE>
	<IMG SRC="images/clear_dot.gif" WIDTH="1" HEIGHT="4">

<!--the is the main table:-->
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead1" HEIGHT="28"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="20" WIDTH="6"></TD>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
<%
CreateColumnHeaderLink g_szSortBy, "Occurrence", SC_COUNT
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" COLSPAN="2" VALIGN="middle" WIDTH="35">
<%
CreateColumnHeaderLink g_szSortBy, "Severity", SC_SEVERITY
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="35"><NOBR>
<%
CreateColumnHeaderLink g_szSortBy, "EventID", SC_EVENT_ID
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle"><NOBR>
<%
'CreateColumnHeaderLink g_szSortBy, "EventCommentExists", "<img src=images/comment.gif BORDER=0></img>"
CreateImageColumnHeaderLink g_szSortBy, "Status&0x40000000 + e.ChildComment", SC_HAS_COMMENTS, "<img src=images/comment.gif BORDER=0></img>"
%>
		</TD>

		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1"  VALIGN="middle" WIDTH="50"><NOBR>
<%
CreateColumnHeaderLink g_szSortBy, "JobID", SC_JOB_ID
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "MachineName", SC_COMPUTER
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
<%
if Session("EventList_Mode") = MODE_PARENT Then
%>

		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "KPName", SC_KNOWLEDGE_SCRIPT
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="90">
<%
CreateColumnHeaderLink g_szSortBy, "LastOccurTime", SC_LAST_OCCURRED
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
if Session("EventList_Mode") = MODE_CHILDREN Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "Occurrence", SC_COUNT
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "EventMsg", SC_LAST_MESSAGE
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="20">
<!--
		<NOBR>
-->
<%
CreateColumnHeaderLink g_szSortBy, "Status", SC_STATUS
%>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
<%
'CreateColumnHeaderLink g_szSortBy, "Status", "Action"
%>
			<B class="white"><%=SC_ACTIONS%></B>
		</TD>
<!--
		<TD WIDTH="6" CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
-->
		<TD CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>

<%
CreateRowStrings
%>
<TR>
<TD COLSPAN=100%>
<%
CreateNavigationBar g_nAbsolutePage, g_nPageCount
%>
</TD>
</TR>
<%
if Session("SECRIGHT_EVENT_ACKCLOSE") = 1 or Session("SECRIGHT_EVENT_DELETE") = 1 Then
%>
	<TR>

	<TD align="right" COLSPAN=100%>
	<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR align="right">
		<TD CLASS="altrow1" VALIGN="bottom" ALIGN="left"><IMG SRC="images/c_gy_bl.gif" BORDEr="0"></TD>
	<TD CLASS="altrow1" VALIGN="middle" NOWRAP>
		<TABLE>
<%
if Session("SECRIGHT_EVENT_ACKCLOSE") = 1 Then
%>
			<TR>
			<TD>
			<A HREF="JavaScript:AckSelectedEvents();" TITLE="<%=SC_ACKNOWLEDGE_SELECTED_EVENTS%>">
			<IMG SRC="images/ic_g_ack.gif" BORDER="0" VSPACE="4" HSPACE="2">
			</a>
			</TD>
			<TD>
			<A HREF="JavaScript:AckSelectedEvents();" TITLE="<%=SC_ACKNOWLEDGE_SELECTED_EVENTS%>">
			<B><%=SC_ACKNOWLEDGE_SELECTED%></B>
			</a>
			 &nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
			<TD>
			<A HREF="JavaScript:CloseSelectedEvents();" TITLE="<%=SC_CLOSE_SELECTED_EVENTS%>">
			<IMG SRC="images/ic_g_close.gif" BORDER="0" VSPACE="4" HSPACE="2">
			</a>
			</TD>
			<TD>
			<A HREF="JavaScript:CloseSelectedEvents();" TITLE="<%=SC_CLOSE_SELECTED_EVENTS%>">
			<B><%=SC_CLOSE_SELECTED%></B>
			</A>
				 &nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
<%
End if
if Session("SECRIGHT_EVENT_DELETE") = 1 Then
%>
			<TD>
			<A HREF="JavaScript:DeleteSelectedEvents();" TITLE="<%=SC_DELETE_SELECTED_EVENTS%>">
			<IMG SRC="images/ic_g_delete.gif" BORDER="0" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:DeleteSelectedEvents();" TITLE="<%=SC_DELETE_SELECTED_EVENTS%>">
			<B><%=SC_DELETE_SELECTED%></B>
			</A>
			</TD>
<%
End if
%>
			</TR>
		</TABLE>

	</TD>

		<TD CLASS="altrow1" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_gy_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	</TD>
	</TR>
<%
End if
%>

</TABLE>
<XML ID="oXMLDOMDocument"></XML>
</form>
</BODY>
</HTML>





