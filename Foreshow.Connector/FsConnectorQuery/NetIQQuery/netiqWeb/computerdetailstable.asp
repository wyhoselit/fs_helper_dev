<!--#include File=Resources.inc -->
<!--#include File=netiqole.inc -->
<!--#include File=adofunctions.inc-->
<!--#include File=sqlquery.inc -->
<!--#include File=cachedrecordset.inc -->
<!--#include File=genericfunctions.inc -->

<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
</HEAD>
<BODY>
<%

Function GetActualTypeRecordsetFromObjectRecordset(ByVal parentRecordset)
	Dim rsObjectTypeRecordset
	nTypeID = parentRecordset("TypeID")
	nParentObjID = parentRecordset("ObjID")
	nRootSrvObjID = parentRecordset("RootSrvObjID")
	Set rsObjectTypeRecordset = ObjectTypeRecordset(nTypeID)
	while isNull(rsObjectTypeRecordset("Header1"))
		Set parentRecordset = ObjectDetailRecordsetByObjID(0, nRootSrvObjID, nParentObjID)
		nParentObjID = parentRecordset("ParentObjID")
		nTypeID = parentRecordset("TypeID")
		Set rsObjectTypeRecordset = ObjectTypeRecordset(nTypeID)
	Wend
	Set GetActualTypeRecordsetFromObjectRecordset = rsObjectTypeRecordset
End Function


Function CreateMultiRowDetailsTable(byval rsObjectTypeRecordset, byval recordset)
'Response.write "q-multi"

	Dim i, szHtml, bRowAvailable, szClass, nRow, nColSpan
	nRow = 0
	szHtml = ""
	bRowAvailable = false
	szHtml = szHtml & "<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>"

	szHtml = szHtml & "<TR>"& chr(10)

	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tl.gif BORDER=0 WIDTH=6></TD>"
	szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead2 VALIGN=middle><B CLASS=white>" & SC_NAME & "</B></TD>"
'Response.write "header1: "&recordset("ObjID")
	for i = 1 to 8
		szColumnName = "Header" & i
		szColumn = rsObjectTypeRecordset(szColumnName)
'Response.write "szColumn: "&szColumnName
		if IsNull(szColumn) Then
			Exit For
		End if
		nHeaderCount = i
		szHtml = szHtml & "<TD class=head2break>&nbsp;</TD>"
		szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead2 VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
	next
	nColumns = nHeaderCount
	szHtml = szHtml & "<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=images/clear_dot.gif BORDER=0 HEIGHT=28 WIDTH=6></TD>"

	nTypeID = rsObjectTypeRecordset("TypeID")
	while not recordset.EOF
' make sure that the headings of this recordset are the same as the headings of the heading recordset
		if g_bNew Then
			Set rsCurObjectTypeRecordset = recordset
		else
			rsCurObjectTypeRecordset = GetActualTypeRecordsetFromObjectRecordset(recordset)
		end if
		bDisplayRow = true
		for i = 1 to 8
			szColumnName = "Header" & i
			szBaseColumn = rsObjectTypeRecordset(szColumnName)
			szCurColumn = rsCurObjectTypeRecordset(szColumnName)
			if not Strcomp(szBaseColumn, szCurColumn) = 0 Then
				bDisplayRow = false
				Exit For
			End if
		Next
' next determine whether there is any data.  If there's not then this is probably a holder
' folder, so don't display anything
		if bDisplayRow Then
			bHasData = False
			for i = 1 to nHeaderCount
				szValueName = "String" & i
				szValue = recordset(szValueName)
'Response.write "szValue: "&szValue
				if not IsNull(szValue) Then
					bHasData = True
					Exit For
				End if
			next
'Response.write bHasData
			if bHasData = false Then
				bDisplayRow = false
			End if
		End if
		if bDisplayRow Then
			bRowAvailable = true
			if (nRow mod 2) = 0 Then
				szClass = "normrow"
				szBreakClass = ""
			else
				szClass = "altrow1"
				szBreakClass = "alt1break"
			End if
			nRow = nRow + 1
			szHtml = szHtml & "<TR>"& chr(10)
			szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=" & szClass & "><IMG SRC=images/clear_dot.gif BORDER=0 HEIGHT=22 WIDTH=1></TD>"
			if g_bNew Then
				szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & recordset("ObjName") & "</TD>"
			else
				szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & recordset("Name") & "</TD>"
			end if
			for i = 1 to nHeaderCount
				szValueName = "String" & i
				szValue = recordset(szValueName)
				szHtml = szHtml & "<TD class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
				szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & szValue & "</TD>"
			next
			szHtml = szHtml & "<TD CLASS=" & szClass & ">&nbsp;</TD>"
			szHtml = szHtml & "</TR>"& chr(10)
		End if
		recordset.movenext
	Wend
	szHtml = szHtml & "</TR>" & chr(10)

' now the bottom row
	nColSpan = nColumns * 2 + 1
	szHtml = szHtml & "<TR>"
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=bottom CLASS=tablehead2><IMG SRC=images/c_or_bl.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "<TD CLASS=tablehead2 COLSPAN="& nColSpan & " VALIGN=middle>"
	szHtml = szHtml & "<FONT CLASS=reallybig><FONT CLASS=white>&nbsp;</B></FONT></FONT>"
	szHtml = szHtml & "</TD>"
	szHtml = szHtml & "<TD WIDTH=6 CLASS=tablehead2 VALIGN=bottom ALIGN=right><IMG SRC=images/c_or_br.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "</TR>"
	szHtml = szHtml & "</TABLE>"& chr(10)
	if bRowAvailable Then
		Response.write szHtml
	End if
End Function

Function CreateSingleRowDetailsTable(rsObjectTypeRecordset, recordset)
	Dim i
	Response.write "<TABLE>" & chr(10)
	Response.write "<TR>" & chr(10)
	Response.write "<TD scope=""col"">" & SC_NAME & ":</TD>" & chr(10)
	Response.write "<TD scope=""col"">" & recordset("Name") & "</TD>" & chr(10)
	Response.write "</TR>" & chr(10)
	while not recordset.EOF
		for i = 1 to 8
			szColumnName = "Header" & i
			szColumn = rsObjectTypeRecordset(szColumnName)
			if IsNull(szColumn) Then
				Exit For
			End if
			szValueName = "String" & i
			szValue = recordset(szValueName)
			Response.write "<TR>" & chr(10)
			Response.write "<TD scope=""row"">" & szColumn & ":</TD>" & chr(10)
			Response.write "<TD scope=""row"">" & szValue & "</TD>" & chr(10)
			Response.write "</TR>" & chr(10)
		Next
		recordset.MoveNext
	Wend
	Response.write "</TABLE>" & chr(10)
End Function

Function DisplayTreeNodeDetails()
	Dim recordset
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	if not g_bNew Then
		if Len(nRootSrvObjID) = 0 Then
			Set recordset = RootSrvObjIDRecordset(nObjID)
			nRootSrvObjID = recordset("RootSrvObjID")
			recordset.Close
		End if
	End if
	if g_bNew Then
		Set recordset = g_detailsRecordset
	else
	Set recordset = ObjectDetailRecordsetByObjID(0, nRootSrvObjID, nObjID)
	End if
	bNeedMultiRow = false

' I'm lazy.. always use row style
	bNeedMultiRow = true

	if IsNull(recordset("String1")) Then
' need get the children of this recordset
		bNeedMultiRow = True
		nObjID = recordset("ObjID")
		Set parentRecordset = recordset
if g_bNew Then
		Set recordset = parentRecordset.Clone
		recordset.Filter = "ParentObjID=" & nObjID
else
		Set recordset = ObjectDetailRecordsetByParentObjID(0, nRootSrvObjID, nObjID)
End if
	End if
	if recordset.EOF Then
' this happens with WMI.. just give and display nothing
		Exit Function
	End if
	nTypeID = recordset("TypeID")
'	nParentObjID = recordset("ParentObjID")
	if g_bNew Then
		Set rsObjectTypeRecordset = recordset
	else
	if g_bNew Then
		rsObjectTypeRecordset = recordset
	else
	Set rsObjectTypeRecordset = GetActualTypeRecordsetFromObjectRecordset(recordset)
	End if
	End if
	if bNeedMultiRow Then
		CreateMultiRowDetailsTable rsObjectTypeRecordset, recordset
	else
		CreateSingleRowDetailsTable rsObjectTypeRecordset, recordset
	End if
End Function

g_bNeedBR = false

Function DisplayTopLevelDivider(ByVal serverName)
	if g_bNeedBR Then
		Response.write "<BR>"
	else
		g_bNeedBR = True
	End if
%>
<FONT CLASS="reallyBig"><B><%=serverName%> </B></FONT>
<%
End Function

Function DisplayHeader(ByVal headerRecordset)
%>
<tr>
<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tl.gif BORDER=0 WIDTH=6></TD>
<TD scope="col" CLASS=tablehead2 VALIGN=middle><B CLASS=white><%=SC_NAME%></B></TD>
<%
	for i = 1 to 8
		szColumnName = "Header" & i
		szColumn = headerRecordset(szColumnName)
		if IsNull(szColumn) Then
			Exit For
		End if
%>
<TD class=head2break>&nbsp;</TD>
<TD scope="col" CLASS=tablehead2 VALIGN=middle ><B CLASS=white><%=szColumn%></B></TD>
<%
	next
%>
<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=images/clear_dot.gif BORDER=0 WIDTH=6></TD>
</tr>
<%
	DisplayHeader = i - 1
End Function

Function DisplayRootInfo(ByVal rsLevel1Object)
			'====================================================
			' determine if there is actually any data to display
			' if not then this item is probably a header
			'====================================================
			bValidDetailData = FALSE
			for i = 1 to 8	' # of header fields
				columnName = "String" & i
				Err.Clear
				On Error Resume Next
				if len(rsLevel1Object(columnName)) > 0 then	
					bValidDetailData = TRUE	
				end if
				If Err.Number <> 0 Then
' probably some obscure iis bug, just refresh the page
                    RefreshComputers()
				End if
			next 
			if bValidDetailData then
%>
<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>
<%
if g_bNew Then
				Set headerRecordset = rsLevel1Object
else
				Set headerRecordset = GetActualTypeRecordsetFromObjectRecordset(rsLevel1Object)
End if
				nColumns = DisplayHeader(headerRecordset)
' now display the 1 row of data itself
%>

<%
				DisplayDataRow rsLevel1Object, nColumns
				DisplayBottomRow nColumns
				Response.write "</table>" & Chr(10)
			End if
End Function

Function DisplayBottomRow(ByVal nColumns)
	Dim nColspan
	nColSpan = nColumns * 2 + 1
%>
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="bottom" CLASS="tablehead2"><IMG SRC="images/c_or_bl.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
		<TD CLASS="tablehead2" COLSPAN="<%=nColSpan%>" VALIGN="middle">
			 <FONT CLASS="reallybig"><FONT CLASS="white">&nbsp;</B></FONT></FONT>
		</TD>	
		<TD WIDTH="6" CLASS="tablehead2" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_or_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
<%
End Function

Dim g_nRow
g_nRow = 0

Function DisplayDataRow(ByVal recordset, ByVal nColumns)
	Dim szClass, szBreakClass, szColumnName, szColumnValue
	if (g_nRow mod 2) = 0 Then
		szClass = "normrow"
		szBreakClass = ""
	else
		szClass = "altrow1"
		szBreakClass = "alt1break"
	End if
	g_nRow = g_nRow + 1
%>
<TR>
<TD WIDTH=10 ALIGN=left VALIGN=top CLASS="<%=szClass%>"><IMG SRC=images/clear_dot.gif BORDER=0 HEIGHT=22 WIDTH=1></TD>
<TD scope="row" CLASS="<%=szClass%>">
<%
if g_bNew Then
	Response.write recordset("ObjName")
else
	Response.write recordset("Name")
End if
%>
</TD>
<%
	for i = 1 to nColumns
		szColumnName = "String" & i
		szColumnValue = recordset(szColumnName)
		szAlign = "left"
		On Error resume next
		nColumnValue = CLng(szColumnValue)
			if Err.Number = 0 Then
				szAlign = "right"
			End if
		On Error goto 0
%>
<TD class="<%=szBreakClass%>">&nbsp;&nbsp;</TD>
<TD CLASS="<%=szClass%>" align="<%=szAlign%>"><%=szColumnValue%></TD>
<%
	Next
%>
<TD CLASS="<%=szClass%>">&nbsp;</TD>

</TR>
<%
End Function

' This function displays the table data (not the headers)
Function DisplayTopicInfo(ByVal recordset)
	Dim childRecordset, nColumns, bNeedTable, bNeedBreak
	bNeedBreak = false
	nRootSrvObjID = Request("RootSrvObjID")
	nObjID = recordset("ObjID")
	if g_bNew Then
		Set childRecordset = recordset.Clone
		childRecordset.Filter = "ParentObjID=" & nObjID
	Else
		Set childRecordset = ObjectDetailRecordsetByParentObjID(0, nRootSrvObjID, nObjID)
	End if
	
	if childRecordset.EOF then
	'we need to check if this object is a Connector - Connector objects do not have a parent folder
		bValidDetailData = FALSE
		bNeedTable = True
		for i = 1 to 8
			columnName = "String" & i
			if len(recordset(columnName)) > 0 then	
				bValidDetailData = TRUE	
			end if
		next

		if bValidDetailData Then
			if bNeedBreak Then
				Response.write "<BR>"
			End if
			if bNeedTable Then
				g_nRow = 0
%>
<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>
<%
				bNeedTable = False
				if g_bNew Then
					nColumns = DisplayHeader(recordset)
				'else
				'	nColumns = DisplayHeader (rsObjectTypeRecordset)
				End if
			End if
			DisplayDataRow recordset, nColumns
		End if

	Else
	
		bNeedTable = True
		while not childRecordset.EOF
			bValidDetailData = FALSE
			for i = 1 to 8
				columnName = "String" & i
				if len(childRecordset(columnName)) > 0 then	
					bValidDetailData = TRUE	
				end if
			next
			if bValidDetailData Then
				if not g_bNew Then
					Set rsObjectTypeRecordset = GetActualTypeRecordsetFromObjectRecordset(childRecordset)
				End if
				if bNeedBreak Then
					Response.write "<BR>"
				End if
				if bNeedTable Then
					g_nRow = 0
	%>
	<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>
	<%
					bNeedTable = False
					if g_bNew Then
						nColumns = DisplayHeader(childRecordset)
					else
						nColumns = DisplayHeader (rsObjectTypeRecordset)
					End if
				End if
				DisplayDataRow childRecordset, nColumns
			else
				if not bNeedTable Then
	' break the table
					bNeedTable = true
					DisplayBottomRow nColumns
					Response.write "</TABLE>"
				End if
				if g_bNew Then
					Response.Write "<BR><font size=-1><B><I><U>" & childRecordset("ObjName") & "</U></I></B></font>"
				else
					Response.Write "<BR><font size=-1><B><I><U>" & childRecordset("Name") & "</U></I></B></font>"
				End if
				DisplayTopicInfo childRecordset
				bNeedBreak = true
			End if
			childRecordset.MoveNext
		Wend
	End if
	if not bNeedTable Then
		DisplayBottomRow nColumns
		Response.write "</TABLE>"
	else
	End if
End Function

Function DisplayAll
	Dim recordset, nViewID, szName
	nObjID = Request("ObjID")
	nViewID = Session("currentViewID")
	nRootSrvObjID = Request("RootSrvObjID")
	if g_bNew Then
		Set recordset = g_detailsRecordset
		Err.Clear
		On Error Resume Next
		szName = recordset("ObjName")
		On Error Goto 0
		If Err.Number <> 0 Then
' probably some obscure iis bug, just refresh the page
                    RefreshComputers()
		End if
		DisplayTopLevelDivider(szName)
		DisplayRootInfo(recordset)
		nParentObjID = recordset("ObjID")
		recordset.Filter = "ParentObjID=" & nParentObjID
		while not recordset.EOF
			DisplayTopLevelDivider(recordset("ObjName"))
			DisplayTopicInfo(recordset)
			recordset.MoveNext
		Wend
	else
		Set recordset = ObjectDetailRecordsetByObjID(nViewID, nRootSrvObjID, nObjID)
		DisplayTopLevelDivider(recordset("Name"))
		DisplayRootInfo(recordset)
	' Next, go through the children of this item
		Set recordset = ObjectDetailRecordsetByParentObjID(nViewID, nRootSrvObjID, nObjID)
		while not recordset.EOF
			DisplayTopLevelDivider(recordset("Name"))
			DisplayTopicInfo(recordset)
			recordset.MoveNext
		Wend
	End if
End Function

Function Display()
	nViewID = Session("currentViewID")
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	if Len(nRootSrvObjID) = 0 Then
		nRootSrvObjID = nObjID
	End if
'	if g_bNew Then
'		Set g_detailsRecordset = WebFetchObjectDetailRecordset(nObjID, nViewID)
'	End if

	nShowAll = Request("ShowAll")
	if Len(nObjID) = 0 Then
		Exit Function
	End if
	If nShowAll = 1 Then
		Set g_detailsRecordset = WebFetchObjectDetailRecordset(nObjID, nViewID, 1)
		DisplayAll
	Else
		Set g_detailsRecordset = WebFetchObjectDetailRecordset(nObjID, nViewID, 2)
		DisplayTreeNodeDetails
	End if
End Function

Dim g_detailsRecordset
Dim g_bNew
g_bNew = true

CheckLoginStatus
Display

%>
</BODY>
</HTML>
