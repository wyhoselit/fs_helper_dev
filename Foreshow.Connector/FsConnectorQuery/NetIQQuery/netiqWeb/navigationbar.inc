<%

Dim g_szShowAllString
g_szShowAllString = ""

Function GetShowAllString(ByVal szAbsolutePageName)
	Dim nPos
	if Len(g_szShowAllString) > 0 Then
		GetShowAllString = g_szShowAllString
		Exit Function
	End if
	nPos = InStr(szAbsolutePageName, "_")
	g_szShowAllString = Left(szAbsolutePageName, nPos - 1)
	g_szShowAllString = g_szShowAllString & "_ShowAll"
	GetShowAllString = g_szShowAllString
End Function

' nFlatList: 
' 0: don't show option
' 1: don't show in flat list
' 2: show in flat list (hide groups)
Function CreateFlatListLinks(ByVal nFlatList)
	if nFlatList = 1 Then
%>
			<A HREF="JavaScript:ProcessFormCommand('FlatList')" CLASS="white" TITLE="<%=SC_SHOW_FLAT_LIST%>"><IMG SRC="images/arrow_all.gif" WIDTH="15" HEIGHT="14" BORDER="0" VALIGN="MIDDLE"><%=SC_SHOW_FLAT_LIST%></A>&nbsp;&nbsp;&nbsp;
<%
	Elseif nFlatList = 2 Then
%>
			<A HREF="JavaScript:ProcessFormCommand('GroupHierarchy')" CLASS="white" TITLE="<%=SC_SHOW_GROUP_HIERARCHY%>"><IMG SRC="images/arrow_all.gif" WIDTH="15" HEIGHT="14" BORDER="0" VALIGN="MIDDLE"><%=SC_SHOW_GROUP_HIERARCHY%></A>&nbsp;&nbsp;&nbsp;
<%
	End if
End Function

Function CreateNavigationBarShowAll(ByVal nFlatList)
%>
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
		<TR>
		<TD WIDTH="10"  VALIGN="bottom" CLASS="tablehead1"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="18" WIDTH="1"><BR><IMG SRC="images/c_bl_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD CLASS="tablehead1" valign="middle" nowrap>
			<B CLASS="white"><%=SC_ALL_RECORDS_SHOWN%></B>&nbsp;
		</TD>
		<TD CLASS="tablehead1" ALIGN="right">
		<a href="#" class="white" TITLE="<%=SC_RETURN_TO_TOP%>">
		<img border="0" src="images/arrow_top.gif"></img>
		<B><%=SC_RETURN_TO_TOP%></B>
		</a>
		</TD>
		<TD CLASS="tablehead1" ALIGN="right">
		<B>
<%
CreateFlatListLinks nFlatList
%>
		<a href="JavaScript:ProcessFormCommand('Collapse')" class="white" TITLE="<%=SC_SHOW_IN_PAGES%>">
		<img border="0" src="images/arrow_pages.gif"></img>
		<B><%=SC_SHOW_IN_PAGES%></B>
		</a>
		</TD>
		<TD WIDTH="10"  CLASS="tablehead1" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_bl_br_batch.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		</TR>
</TABLE>
<%
End Function

Function CreateNavigationBar(ByVal nAbsolutePage, ByVal nPageCount)
	CreateNavigationBarHelper nAbsolutePage, nPageCount, 0
End Function

' nFlatList: 
' 0: don't show option
' 1: don't show in flat list
' 2: show in flat list (hide groups)
Function CreateNavigationBarHelper(ByVal nAbsolutePage, ByVal nPageCount, ByVal nFlatList)
'	Response.write g_szShowAllString
	if Session(g_szShowAllString) = True Then
		CreateNavigationBarShowAll(nFlatList)
		Exit Function
	End if
	if Len(Session("PagesDisplayed")) = 0 Then
		Session("PagesDisplayed") = 5
	End if
	nWindowStartPage = Int(nAbsolutePage / Session("PagesDisplayed")) * Session("PagesDisplayed")
	if nAbsolutePage mod Session("PagesDisplayed") = 0 Then
		nWindowStartPage = nWindowStartPage - Session("PagesDisplayed")
	End if
	if nWindowStartPage < 0 Then
		nWindowStartPage = 0
	End if
	nWindowStartPage = nWindowStartPage + 1


	if nAbsolutePage <= 1 Then
		szPrevClass = "gray"
		szPrevImage = "images/arrow_prev_off.gif"
		szPrevHREF = ""
		szFirstHREF = ""
	Else
		szPrevClass = "white"
		szPrevImage = "images/arrow_prev.gif"
		szPrevHREF = "href=""JavaScript:ProcessFormCommand('Previous');"""
		szFirstHREF = "href=""JavaScript:ProcessFormCommand('First');"""
	End if
	if nAbsolutePage = nPageCount then
		szNextClass = "gray"
		szNextImage = "images/arrow_next_off.gif"
		szNextHREF = ""
		szLastHREF = ""
	else
		szNextClass = "white"
		szNextImage = "images/arrow_next.gif"
		szNextHREF = "href=""JavaScript:ProcessFormCommand('Next');"""
		szLastHREF = "HREF=""JavaScript:ProcessFormCommand('Last');"""
	End if

	

%>
<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
		<TR>
		<TD WIDTH="10"  VALIGN="bottom" CLASS="tablehead1"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="18" WIDTH="1"><BR><IMG SRC="images/c_bl_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD CLASS="tablehead1" valign="middle" nowrap>
			<B CLASS="white"><%=SC_PAGE%>&nbsp;<%=nAbsolutePage%>&nbsp;<%=SC_OF%>&nbsp;<%=nPageCount%></B>&nbsp;
		</TD>
		<TD CLASS="tablehead1" VALIGN="middle" ALIGN="right">

		<NOBR>
			<B>
<%
CreateFlatListLinks nFlatList
%>
			<A HREF="JavaScript:ProcessFormCommand('ShowAll')" CLASS="white" TITLE="<%=SC_SHOW_ALL%>"><IMG SRC="images/arrow_all.gif" WIDTH="15" HEIGHT="14" BORDER="0" VALIGN="MIDDLE"><%=SC_SHOW_ALL%></A></B>&nbsp; &nbsp; &nbsp;

			<A CLASS="<%=szPrevClass%>" <%=szFirstHREF%> TITLE="<%=SC_FIRST_PAGE%>"><B><%=SC_CAPITAL_FIRST%></B></a> &nbsp;   &nbsp;<B>
<%
	if nWindowStartPage > Session("PagesDisplayed") Then
		Response.write "<a class=white name=""PreviousPage"" HREF=""JavaScript:ProcessFormCommand('PreviousPage')"" TITLE=""" & SC_PREVIOUS_5_PAGES & """>...</a>"
	End if
	for i = nWindowStartPage to nWindowStartPage + Session("PagesDisplayed") - 1
		if i > nPageCount Then
			Exit For
		End if
		if i = nAbsolutePage Then
			szClass = "gray"
			szHREF = ""
		else
			szClass = "white"
			szHREF = " HREF=""JavaScript:ProcessFormCommand('" & i & "')"" "
		End if

%>
		<a <%=szHREF%> class="<%=szClass%>" TITLE="<%=SC_PAGE%>&nbsp;<%=i%>"><%=i%></a>&nbsp;
<%
	next
	if i <= nPageCount Then
		Response.write "<a class=white name=""NextPage"" HREF=""JavaScript:ProcessFormCommand('NextPage')"" TITLE=""" & SC_NEXT_5_PAGES & """>...</a>"
	End if
%>
			<A <%=szLastHREF%> CLASS="<%=szNextClass%>" TITLE="<%=SC_LAST_PAGE%>"><%=SC_CAPITAL_LAST%></A>&nbsp; &nbsp; &nbsp; &nbsp;
			<a class="<%=szPrevClass%>" <%=szPrevHREF%> TITLE="<%=SC_PREVIOUS%>">
			<IMG SRC="<%=szPrevImage%>" WIDTH="15" HEIGHT="14" BORDER="0" VALIGN="MIDDLE" > <B><%=SC_PREVIOUS%></B></a>&nbsp; &nbsp; 
			<B><A name="Next" CLASS="<%=szNextClass%>" <%=szNextHREF%> TITLE="<%=SC_NEXT%>"><%=SC_NEXT%> <IMG SRC="<%=szNextImage%>" VALIGN="MIDDLE" WIDTH="15" HEIGHT="14" BORDER="0"></A></B>
		</TD>
		<TD WIDTH="10"  CLASS="tablehead1" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_bl_br_batch.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
</TABLE>
<%
End Function

Function CreateNavigationBarOld(ByVal nAbsolutePage, ByVal nPageCount)
	if nAbsolutePage < 0 Then
		nAbsolutePage = 0
	End if
	if Len(Session("PagesDisplayed")) = 0 Then
		Session("PagesDisplayed") = 5
	End if

%>

<!-- container for navigation -->
<NOBR>
<TABLE class="DarkHeader" WIDTH=100% BORDER=0 CELLPADDING=0 CELLSPACING=0>
<TR>
<TD NOWRAP align=left>

<!-- The page count table -->
<TABLE class="DarkHeader">
<TR class="DarkHeader">
<TD NOWRAP>
Page <%=nAbsolutePage%> of <%=nPageCount%>
</TD>
</TR>
</TABLE>

</TD>
<TD NOWRAP align=right>

<!-- The navigation table -->
<TABLE BORDER=0 CELLSPACING=0 CELLPADDING=0>
<TR class="DarkHeader">
<TD NOWRAP><a name="Previous" onclick=ProcessForm(this)>< Previous</a><TD>
<TD NOWRAP><%CreateSpaces(5)%><a name="First" onclick=ProcessForm(this)><< First</a></TD>
<TD NOWRAP><%CreateSpaces(5)%>
<%

'Response.write "<BR>nAbsolutePage: "&nAbsolutePage
'Response.write "<BR>PagesDisplayed: "&Session("PagesDisplayed")

nWindowStartPage = Int(nAbsolutePage / Session("PagesDisplayed")) * Session("PagesDisplayed")
if nAbsolutePage mod Session("PagesDisplayed") = 0 Then
	nWindowStartPage = nWindowStartPage - Session("PagesDisplayed")
End if
nWindowStartPage = nWindowStartPage + 1

'Response.write "PagesDisplayed: "&Session("PagesDisplayed")
'Response.write "nWindowStartPage: "&nWindowStartPage
'Response.write "nAbsolutePage: "&nAbsolutePage

Response.write "nWindowStartPage: " & nWindowStartPage

if nWindowStartPage > 0 Then
	if nWindowStartPage > Session("PagesDisplayed") Then
		Response.write "<a name=""PreviousPage"" onclick=""ProcessForm(this)"">...</a>"
	End if
	for i = nWindowStartPage to nWindowStartPage + Session("PagesDisplayed") - 1
		if i > nPageCount Then
			Exit For
		End if
		Response.write "<a name=""" & i & """ onclick=ProcessForm(this)>" & i & "</a>&nbsp;"
	next
	if i < nPageCount Then
		Response.write "<a name=""NextPage"" onclick=""ProcessForm(this)"">...</a>"
	End if
End if

%>
</TD>
<TD NOWRAP><%CreateSpaces(5)%><a name="ShowAll" onclick=ProcessForm(this)>Show All</a></TD>
<TD NOWRAP><%CreateSpaces(5)%><a name="End" onclick=ProcessForm(this)>End >></a></TD>
<TD NOWRAP><%CreateSpaces(5)%><a name="Next" onclick=ProcessForm(this)>Next ></a></TD>
</TR>
</TABLE>

</TD>
</TR>
</TABLE>
<%
End Function

' This is a separate function because the form tag creates a break
Function CreateNavigationBarForm()
%>
<FORM name=navbar METHOD=Post ACTION="<%=Request.ServerVariables("URL")%>">
<INPUT type="Hidden" name="rsPagingMove" value=""></INPUT>
</FORM>

<script language="JavaScript">
function ProcessForm(oElement)
{
	//NN6 compatability
	//ProcessFormCommand(window.event.srcElement.name);
	ProcessFormCommand(oElement.name);
}

function ProcessFormCommand(szCommand)
{
	document.navbar.rsPagingMove.value = szCommand;
	document.navbar.submit();
}
</script>

<%
End Function

Function ProcessFastPageRequest(szAbsolutePageName)
	Dim rsPagingMove, nPos, szBase
	if Len(Session(szAbsolutePageName)) = 0 Then
		Session(szAbsolutePageName) = 1
	End if
	rsPagingMove = Request("rsPagingMove")
'Response.write "q-rsPagingMove: "&rsPagingMove
	if Len(rsPagingMove) > 0 Then
		select case rsPagingMove
			Case "First"
				Session(szAbsolutePageName) = 1
			Case "Last"
				Session(szAbsolutePageName) = INT_MAX
			Case "Previous"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) - 1
			Case "Next"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) + 1
			Case "PreviousPage"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) - Session("PagesDisplayed")
			Case "NextPage"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) + Session("PagesDisplayed")
			Case "ShowAll"
				Session(GetShowAllString(szAbsolutePageName)) = True
			Case "Collapse"
				Session(GetShowAllString(szAbsolutePageName)) = False
			Case "FlatList"
				Session("FlatList") = 2
			Case "GroupHierarchy"
				Session("FlatList") = 1
			Case Else
				Session(szAbsolutePageName) = CInt(rsPagingMove)
		End Select
	End if
	if Session(szAbsolutePageName) < 1 Then
		Session(szAbsolutePageName) = 1
	End if
	ProcessFastPageRequest = Session(szAbsolutePageName)
End Function

' old style, replaced by fast web queries
' Processes paging requests
Function ProcessPageRequest(szAbsolutePageName, nPageCount)
	Dim rsPagingMove, nPos, szBase
	if Len(Session(szAbsolutePageName)) = 0 Then
		Session(szAbsolutePageName) = 1
	End if
	rsPagingMove = Request("rsPagingMove")
'Response.write "q-rsPagingMove: "&rsPagingMove
	if Len(rsPagingMove) > 0 Then
		select case rsPagingMove
			Case "First"
				Session(szAbsolutePageName) = 1
			Case "Last"
				Session(szAbsolutePageName) = nPageCount
			Case "Previous"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) - 1
			Case "Next"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) + 1
			Case "PreviousPage"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) - Session("PagesDisplayed")
			Case "NextPage"
				Session(szAbsolutePageName) = Session(szAbsolutePageName) + Session("PagesDisplayed")
			Case "ShowAll"
				Session(GetShowAllString(szAbsolutePageName)) = True
			Case "Collapse"
				Session(GetShowAllString(szAbsolutePageName)) = False
			Case "FlatList"
				Session("FlatList") = 2
			Case "GroupHierarchy"
				Session("FlatList") = 1
			Case Else
				Session(szAbsolutePageName) = CInt(rsPagingMove)
		End Select
	End if
	if Session(szAbsolutePageName) < 1 Then
		Session(szAbsolutePageName) = 1
	End if
	if Session(szAbsolutePageName) > nPageCount Then
		Session(szAbsolutePageName) = nPageCount
	End if
	ProcessPageRequest = Session(szAbsolutePageName)
End Function

Function ProcessPageRequestFromRecordset(szAbsolutePageName, recordset)
	Dim nAbsolutePage
	nAbsolutePage = ProcessPageRequest(szAbsolutePageName, recordset.PageCount)
	if nAbsolutePage > 0 Then
		recordset.AbsolutePage = nAbsolutePage
	End if
	ProcessPageRequestFromRecordset = nAbsolutePage
End Function

Function NavigationBarInit(ByVal szAbsolutePageName, ByVal nPageCount)
	Dim nAbsolutePage
	GetShowAllString(szAbsolutePageName)
	CreateNavigationBarForm
	nAbsolutePage = ProcessPageRequest(szAbsolutePageName, nPageCount)
	NavigationBarInit = nAbsolutePage
End Function

Function NavigationBarFastInit(ByVal szAbsolutePageName)
	Dim nAbsolutePage
	GetShowAllString(szAbsolutePageName)
	CreateNavigationBarForm
	nAbsolutePage = ProcessFastPageRequest(szAbsolutePageName)
	NavigationBarFastInit = nAbsolutePage
End Function

%>

