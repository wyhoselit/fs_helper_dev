<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<TABLE class="Table">
<TR class="TableHeader" ALIGN=CENTER>
<%
headerArray = Array("Name/View", "Computers Discovered", "Running Jobs", "Computers w/ severe Events", "Open Severe Events", "Open Events", "Event Cross-section")

ROW_TOTAL = 1
ROW_REPOSITORY = 2
ROW_VIEW = 3

rowsArray = Array()

nEventTotal = 188

Function CreateCrossSection(nSevere, nWarning, nDiagnostic, nInformational)
'	sz = sz & "<TABLE width=100% BORDER=0 CELLSPACING=1 CELLPADDING=0 BGCOLOR=BLACK><TR><TD>"
	sz = sz & "<TABLE width=100% BORDER=0 CELLSPACING=0 CELLPADDING=0"
	sz = sz & "<TR>"
	if nSevere > 0 Then
		sz = sz & "<TD WIDTH=" & nSevere/nEventTotal*100 & "% style=""BACKGROUND-COLOR=red;color=white;font=smaller;"">" & nSevere
		sz = sz & "</TD>"
	End if
	if nWarning > 0 Then
		sz = sz & "<TD WIDTH=" & nWarning/nEventTotal*100 & "% style=""BACKGROUND-COLOR=orange;color=white;font=smaller;"">" & nWarning
		sz = sz & "</TD>"
	End if
	if nDiagnostic > 0 Then
		sz = sz & "<TD WIDTH=" & nDiagnostic/nEventTotal*100 & "% style=""BACKGROUND-COLOR=green;color=white;font=smaller;"">" & nDiagnostic
		sz = sz & "</TD>"
	End if
	if nInformational > 0 Then
		sz = sz & "<TD WIDTH=" & nInformational/nEventTotal*100 & "% style=""BACKGROUND-COLOR=blue;color=white;font=smaller;"">" & nInformational
		sz = sz & "</TD>"
	End if
	sz = sz & "<TD WIDTH=" & (nEventTotal - nSevere - nWarning - nDiagnostic - nInformational) / nEventTotal & " >&nbsp;"
	sz = sz & "</TD>"
	sz = sz & "</TR>"
	sz = sz & "</TABLE>"
'	sz = sz & "</TD></TR></TABLE>"
	CreateCrossSection = sz
End Function

Function AddRow(theArray, nStatus)
	Redim Preserve rowsArray(UBound(rowsArray) + 1)
	rowArray = Array(theArray, nStatus)
	rowsArray(UBound(rowsArray)) = rowArray
End Function

valuesArray = Array()

valueArray = Array("Total:", 690, 15, 20, 88, 223, CreateCrossSection(88, 37, 38, 25))
AddRow valueArray, ROW_TOTAL

valueArray = Array("Repository A", 690, 15, 20, 88, 223, CreateCrossSection(42, 11, 18, 21))
AddRow valueArray, ROW_REPOSITORY

valueArray = Array("WMI", 690, 15, 20, 88, 223, CreateCrossSection(9, 3, 0, 0))
AddRow valueArray, ROW_VIEW

valueArray = Array("SQL", 690, 15, 20, 88, 223, CreateCrossSection(14, 9, 4, 4))
AddRow valueArray, ROW_VIEW

valueArray = Array("NT", 690, 15, 20, 88, 223, CreateCrossSection(34, 13, 14, 16))
AddRow valueArray, ROW_VIEW

valueArray = Array("Repository B", 690, 15, 20, 88, 223, CreateCrossSection(22, 11, 12, 12))
AddRow valueArray, ROW_REPOSITORY

valueArray = Array("WMI", 690, 15, 20, 88, 223, CreateCrossSection(8, 3, 4, 5))
AddRow valueArray, ROW_VIEW

valueArray = Array("SQL", 690, 15, 20, 88, 223, CreateCrossSection(21, 4, 6, 7))
AddRow valueArray, ROW_VIEW

valueArray = Array("Repository C", 690, 15, 20, 88, 223, CreateCrossSection(24, 8, 15, 17))
AddRow valueArray, ROW_REPOSITORY

for i = LBound(headerArray) to UBound(headerArray)
	Response.write "  <TD>" & headerArray(i) & "</TD>" & chr(10)
next

for i = LBound(rowsArray) to UBound(rowsArray)
	rowArray = rowsArray(i)
	valuesArray = rowArray(0)
	nStatus = rowArray(1)
	select case nStatus
		case ROW_TOTAL
			szClass = "TableBodyTotal"
		case ROW_REPOSITORY
			szClass = "TableBodyDark"
			nCounter = 0
		case ROW_VIEW
			if nCounter mod 2 = 0 Then
				szClass = "TableBodyEven"
			else
				szClass = "TableBodyOdd"
			End if
			nCounter = nCounter + 1
	end Select
	Response.write "<TR class=" & szClass & ">" & chr(10)
	for j = LBound(valuesArray) to UBound(valuesArray)
		item = valuesArray(j)
		if IsNumeric(item) Then
			szAlign = "RIGHT"
		else
			szAlign = "LEFT"
		End if
		if nStatus = ROW_VIEW and j = 0 Then
			item = "&nbsp;&nbsp;&nbsp;&nbsp;" & item
		End if
		Response.write "<TD align=" & szAlign & " NOWRAP>"
		Response.write item
		Response.write "</TD>" & chr(10)
	next
	Response.write "</TR>" & chr(10)
next
%>
</TR>
</TABLE>