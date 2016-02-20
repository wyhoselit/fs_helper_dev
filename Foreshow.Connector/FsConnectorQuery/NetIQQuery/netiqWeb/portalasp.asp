<LINK REL="stylesheet" TYPE="text/css" HREF="StyleSheets/AMOC.css">
<STYLE TYPE="text/css">
.VeryLarge
{
	FONT-FAMILY: Verdana, Arial;
	font-size: larger;
	font-style: italic;
}
.BoldLink
{
	FONT-FAMILY: Verdana, Arial;
	color: purple;
	font-size: larger;
	font-style: italic;
}
.Bold
{
	FONT-FAMILY: Verdana, Arial;
	font-size: smaller;
	font-style: italic;
	font-weight: bold;

}
.RegularLink
{
	font-size: smaller;
	color: purple
}
</STYLE>

<%
function CreateSpaces(n)
	dim i
	for i = 1 to n
		Response.write "&nbsp;"
	Next
End function

function GetSpaceString(n)
	dim i, szSpace
	for i = 1 to n
		szSpace = szSpace & "&nbsp;"
	Next
	GetSpaceString = szSpace
End Function

function CreateGaugeControl(szGaugeName)
%>

<!--

<OBJECT classid="clsid:88A81DB8-CCCF-48AA-A756-A14553939489" height=92 id=AMGauge1 
style="FILTER: CHROMA(COLOR=#FF00FF); HEIGHT: 92px; LEFT: 0px; TOP: 0px; WIDTH: 160px;  Z-INDEX: 104" Width=160 VIEWASTEXT>
	<PARAM NAME="_Version" VALUE="65536">
	<PARAM NAME="_ExtentX" VALUE="4233">
	<PARAM NAME="_ExtentY" VALUE="2434">
	<PARAM NAME="_StockProps" VALUE="0">
</OBJECT>

-->

<script language=vbscript>
'AMGauge1.SetMinValue 0
'AMGauge1.SetMaxValue 100
'AMGauge1.SetValue 70.0
'AMGauge1.SetDialSize 110
'AMGauge1.SetDialAngle 100
'AMGauge1.SetDialTicks 2
'AMGauge1.SetDialColor 0, 0, 0
'AMGauge1.SetDecimalPrecision 0
'AMGauge1.SetWarningColorThickness 7
'AMGauge1.AddWarningColor   0, 255,   0
'AMGauge1.AddWarningColor 255, 255,   0
'AMGauge1.AddWarningColor 255,   0,   0
'AMGauge1.SetBackgroundImageFile "d:\Reports\shared\Gauge110x74Back.png"
'AMGauge1.SetForegroundImageFile "d:\Reports\shared\Gauge110x74Fore.png", 255, 0, 255
''AMGauge1.SetBackgroundImageFile "e:\inetpub\wwwroot\scott\Gauge110x74Back.png"
''AMGauge1.SetForegroundImageFile "e:\inetpub\wwwroot\scott\Gauge110x74Fore.png", 255, 0, 255
'AMGauge1.SetNeedleColor 6, 70, 120
'AMGauge1.SetNeedleWidth 7
'AMGauge1.SetNeedleYPos 25
'AMGauge1.SetValueColor 255, 255, 255
'AMGauge1.SetValueYPos 28
'AMGauge1.SetValueFontSize 16
'AMGauge1.SetValueSuffix "%" 
'AMGauge1.Render
</script>


<%
End Function
%>

<!-- the big container -->
<TABLE>
<TR>
<TD>
<!-- portal bar container -->
<TABLE BORDER=0 CELLPADDING=1 CELLSPACING=0>
<TR>
<TD>
<IMG src="images/qlogo2.gif"></IMG>
</TD>
</TR>
<TR>
<TD>


<TABLE CELLBORDER=0 CELLPADDING=0 CELLSPACING=0 BGCOLOR=lightgrey WIDTH=100%>
<TR>
<TD class=VeryLarge colspan=2>QuickFind:
</TD>
</TR>
<TR>
<TD colspan=2>
<INPUT TYPE="text" SIZE=22></INPUT>
</TD>
<TR>
<TD>
for:
</TD>
<TD><select style="width=100%">
<option>Choose a criterion</option>
</select>
</TD>
</TR>
<TR>
<TD>
in:
</TD>
<TD> <select>
<option>Choose a repository</option>
</TD>
</TR>
<TR>
<TD class=BoldLink colspan=2 align=right>
go!
</TD>
</TR>
</TABLE>

</TD>
</TR>
<TR>
<TD>


<TABLE BGCOLOR=lightgrey width=100%>
<TR>
<TD class=VeryLarge>
Report Binders:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository A Binder
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository B Binder
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Repository C Binder
</TD>
</TR>
<TR>
<TD>
</TD>
</TR>
<TR>
<TD class=VeryLarge>
Event Shortcuts
</TD>
</TR>
<TR>
<TD class=Bold>
<%CreateSpaces(2)%>Repository A:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Agora Severe
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Any Exchange
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>All Open
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>This Week
</TD>
<TR>
<TD class=Bold>
<%CreateSpaces(2)%>Repository B:
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Last 2 Hours
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Agora Severe
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Any Exchange
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>This Week
</TD>
</TR>
<TR>
<TD>
</TD>
</TR>
<TR>
<TD class=VeryLarge>
My Shortcuts
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>NetIQ Homepage
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>MS Knowledge Base
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Product Updates
</TD>
</TR>
<TR>
<TD class=RegularLink>
<%CreateSpaces(4)%>Tech Support
</TD>
</TR>

</TABLE>


</TD>
</TR>
</TABLE>

<!-- the big container -->
</TD>
<TD VALIGN=top>
<TABLE class="Table">
<TR class="TableHeader" ALIGN=CENTER>
<%

function CreateSquareTable(color)
	dim szSquareTable
	szSquareTable = szSquareTable & "<TABLE BORDER=0 CELLSPACING=0 CELLPADDING=0 STYLE=""BACKGROUND-COLOR=" & color & ";font-size=80%;"">"
	szSquareTable = szSquareTable & "<TR>"
	szSquareTable = szSquareTable & "<TD width=10>"
	szSquareTable = szSquareTable & "&nbsp"
	szSquareTable = szSquareTable & "</TD>"
	szSquareTable = szSquareTable & "</TR>"
	szSquareTable = szSquareTable & "</TABLE>"
	CreateSquareTable = szSquareTable
End Function

szRedTable = CreateSquareTable("red")
szOrangeTable = CreateSquareTable("orange")
szGreenTable = CreateSquareTable("green")
szBlueTable = CreateSquareTable("blue")

szLegend = szLegend & "<TABLE BORDER=0 CELLSPACING=0 CELLPADDING=0>"
szLegend = szLegend & "<TR class=""TableHeader"" style=""FONT-SIZE=60%;font-weight=normal;"">"
szLegend = szLegend & "<TD NOWRAP>"
szLegend = szLegend & szRedTable
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & "- severe" & GetSpaceString(2)
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & szOrangeTable
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & "- warning" & GetSpaceString(2)
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & szGreenTable
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & "- informational" & GetSpaceString(2)
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & szBlueTable
szLegend = szLegend & "</TD>"
szLegend = szLegend & "<TD>"
szLegend = szLegend & "- diagnostic"
szLegend = szLegend & "</TD>"
szLegend = szLegend & "</TR>"
szLegend = szLegend & "</TABLE>"

'szCrossSection = "Event Cross-section"
szCrossSection = szCrossSection & "<TABLE BORDER=0 CELLSPACING=0 CELLPADDING=0>"
szCrossSection = szCrossSection & "<TR class=""TableHeader"">"
szCrossSection = szCrossSection & "<TD>"
szCrossSection = szCrossSection & "Event Cross-section"
szCrossSection = szCrossSection & "</TD>"
szCrossSection = szCrossSection & "</TR>"
szCrossSection = szCrossSection & "<TR class=""TableHeader"" style=""FONT-SIZE=60%;font-weight=normal;"">"
szCrossSection = szCrossSection & "<TD NOWRAP>"
szCrossSection = szCrossSection & "open events, by severity; click a bar to go to filtered event list"
szCrossSection = szCrossSection & "</TD>"
szCrossSection = szCrossSection & "</TR>"
szCrossSection = szCrossSection & "<TR>"
szCrossSection = szCrossSection & "<TD>"
szCrossSection = szCrossSection & szLegend
szCrossSection = szCrossSection & "</TD>"
szCrossSection = szCrossSection & "</TR>"
szCrossSection = szCrossSection & "</TABLE>"

headerArray = Array("Name/View", "Computers Discovered", "Running Jobs", "Computers w/ severe Events", "Open Severe Events", "Open Events", szCrossSection)

ROW_TOTAL = 1
ROW_REPOSITORY = 2
ROW_VIEW = 3

rowsArray = Array()

nEventTotal = 188

Function CreateCrossSection(nSevere, nWarning, nDiagnostic, nInformational)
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
	szTdAttribute = ""
	if i = UBound(headerArray) Then
		szTdAttribute = "NOWRAP"
	End if
	Response.write "  <TD " & szTdAttribute & ">" & headerArray(i) & "</TD>" & chr(10)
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

<!-- gauges go here -->
<%
CreateGaugeControl "blah"
%>
<img src=m1.png></img>

</TD>
</TR>
</TABLE>
<!-- the big container -->
