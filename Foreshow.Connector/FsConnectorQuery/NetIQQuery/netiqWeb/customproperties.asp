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

Function CreateCustomPropertiesTable()
	Dim i, szHtml, szSubHeader, bRowAvailable, szClass, nRow, nColSpan, propCount, machCount
	propCount = 0
	nRow = 0
	szHtml = ""
	

	nViewID = Session("currentViewID")
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	szComputerName = Request("ComputerName")
	if Len(nRootSrvObjID) = 0 Then
		nRootSrvObjID = nObjID
	End if


				
	Set appObject = GetAppObject()
	if not AppObject.Error then
      Set MachinesObject = AppObject.Machines
		
		if not AppObject.Error then		
			' ### FIND MACHINE IN DATABASE
			MachinesObject.SetFilter 2, szComputerName, "" 'filter by machine
			machCount = MachinesObject.Count
			if machCount > 0 then 'machine found
			'response.write "machcount " & machcount
				Set CustomPropObject = MachinesObject.CustomProperties				
				
				if not MachinesObject.Error then				
					propCount = CustomPropObject.Count
				end if
			end if
		end if
	end if



	szSubHeader = "<BR>" & SC_TOTAL_CUSTOM_PROPERTIES & ": <B>" & propCount & "</B><BR><BR>"

	
	'CREATE TABLE HEADER
	szHtml = szHtml & "<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>"
	szHtml = szHtml & "<TR>"& chr(10)
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tl.gif BORDER=0 WIDTH=6></TD>"
	szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead2 VALIGN=middle><B CLASS=white>" & SC_NAME & "</B></TD>"
	
	nHeaderCount = 2
	for i = 1 to nHeaderCount 
		szColumnName = "Header" & i
		if i = 1 then
			szColumn = SC_CUSTOMPROP_FORMAT
		end if
		if i = 2 then
			szColumn = SC_CUSTOMPROP_VALUE 		
		end if
		'szColumn = "columnname" & i 
'Response.write "szColumn: "&szColumnName
		
		szHtml = szHtml & "<TD class=head2break>&nbsp;</TD>"
		szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead2 VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
	next
	nColumns = nHeaderCount
	szHtml = szHtml & "<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead2><IMG SRC=images/c_or_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=images/clear_dot.gif BORDER=0 HEIGHT=28 WIDTH=6></TD>"


	'HANDLE TABLE DATA
	nPropertiesCount = propCount

	for iprop = 1 to nPropertiesCount 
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
			szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & CustomPropObject.Name(iprop-1) & "</TD>"
			for i = 1 to nHeaderCount
				szValueName = "String" & i
				if i = 1 then
					szValue = ConvertFormat(CustomPropObject.Format(iprop-1))
				else
					szValue = CustomPropObject.Value(iprop-1)
				end if
				szHtml = szHtml & "<TD class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
				szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & szValue & "</TD>"
			next
			szHtml = szHtml & "<TD CLASS=" & szClass & ">&nbsp;</TD>"
			szHtml = szHtml & "</TR>"& chr(10)

	Next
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

	if propCount > 0 Then
		Response.write szSubHeader & szHtml
		'Set CustomPropObject = Nothing
		'Set MachinesObject = Nothing
	else
		Response.write szSubHeader
	End if

End Function

Function ConvertFormat(byval formatid)

	Dim szFormat
	szFormat = ""
	
	if formatid = 0 then
	 	szFormat = SC_CUSTOMPROP_STRING 
	elseif formatid = 1 then
		szFormat = SC_CUSTOMPROP_INTEGER 
	elseif formatid = 2 then	
		szFormat = SC_CUSTOMPROP_DOUBLE 
	elseif formatid = 3 then
		szFormat = SC_CUSTOMPROP_DATETIME
	end if
	ConvertFormat = szFormat
End Function

g_bNeedBR = false

Function Display()
	nViewID = Session("currentViewID")
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	if Len(nRootSrvObjID) = 0 Then
		nRootSrvObjID = nObjID
	End if
	
	'response.write "<br>viewid = " & nViewID
	'response.write "<br>nObjID = " & nObjID
	'response.write "<br>nRootSrvObjID = " & nRootSrvObjID
	'response.write "<br>szComputerName = " & szComputerName 

	response.write "<FONT CLASS='reallyBig'><B>" & SC_CUSTOM_PROPERTIES & "</B></FONT>"
	if Len(nObjID) = 0 Then
		Exit Function
	End if
	CreateCustomPropertiesTable 
End Function

CheckLoginStatus
Display

%>
</BODY>
</HTML>

































































