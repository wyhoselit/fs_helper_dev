<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="../GenericFunctions.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%CheckLoginStatusFromWizardFrame()%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
</HEAD>
<BODY>


<%

Function CreateKSNameTable()
	Dim i, szHtml, szSubHeader, bRowAvailable, szClass, nRow, nColSpan, propCount, machCount, iprop
	iprop = 0
	propCount = 0
	nRow = 0
	szHtml = ""
	nPropertiesCount = 0

	szSubHeader = "<BR><B>" & g_Category & "</B><BR>"
	
	
	'CREATE TABLE HEADER
	szHtml = szHtml & "<TABLE CELLPADDING=0 CELLSPACING=0 BORDER=0>"
	szHtml = szHtml & "<TR>"& chr(10)
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tl.gif BORDER=0 WIDTH=6></TD>"
	szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle><B CLASS=white>" & SC_KS_NAME & "</B></TD>"
	
	nHeaderCount = 1
	for i = 1 to nHeaderCount 
		szColumnName = "Header" & i
		szColumn = "Description"'SC_CUSTOMPROP_FORMAT
		
		'szColumn = "columnname" & i 
'Response.write "szColumn: "&szColumnName
		
		szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
		szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
	next
	nColumns = nHeaderCount
	szHtml = szHtml & "<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=28 WIDTH=6></TD>"


	'HANDLE TABLE DATA
	
	'ksname = "memutill"
	if Len(Session("jobprop_szKSNames")) > 0 Then
		nameArray = Split(Session("jobprop_szKSNames"), DELIMITER)
		idArray = Split(Session("jobprop_szKSIDs"), DELIMITER)
		commentArray = Split(Session("jobprop_szComments"), DELIMITER)
		statusArray = Split(Session("jobprop_szStatus"), DELIMITER)
		versidArray = Split(Session("jobprop_szKSVersIDs"), DELIMITER)
		'Response.Write UBound(nameArray)
		'Response.Write UBound(idArray)
		'Response.Write UBound(commentArray)
		'Response.Write UBound(statusArray)
		startIndex = 0
		endIndex = 0
	
		for ix = 0 to UBound(nameArray)
			szCat = GetCategory(nameArray(ix))
			if szCat = g_Category Then
				startIndex = ix
				exit for
			End if
		next

		for ix = startindex to UBound(nameArray)
			szCat = GetCategory(nameArray(ix))
			if UCase(szCat) <> UCase(g_Category) Then
				'endIndex = ix-1
				exit for
			else
				endIndex = ix
			End if
		next
		'if endIndex = 0 Then
		'	endIndex = UBound(nameArray)
		'End if
'Response.Write "startindex="	&startindex
'Response.Write "endIndex="	&endIndex		
		nPropertiesCount = endIndex - startIndex + 1
		for iprop = startIndex to endIndex 
				ksfullname = nameArray(iprop)
				ksid = idArray(iprop)
				ksstatus = statusArray(iprop)
				ksversid = versidArray(iprop)
				ksname = StripCategory(ksfullname)
				desc = commentArray(iprop)
				if (nRow mod 2) = 0 Then
					szClass = "normrow"
					szBreakClass = ""
				else
					szClass = "altrow1"
					szBreakClass = "alt1break"
				End if
				nRow = nRow + 1
				szHtml = szHtml & "<TR>"& chr(10)
				szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=" & szClass & "><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=22 WIDTH=1></TD>"
				szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & "><A HREF=""JavaScript:CommitKS('" & ksfullname & "','" & ksid & "','" & ksstatus & "','" & ksversid & "');"">" & ksname & "</A></TD>"
				for i = 1 to nHeaderCount
					
					szValue = desc
					szHtml = szHtml & "<TD class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & "<TD scope=""row"" CLASS=" & szClass & ">" & szValue & "&nbsp;</TD>"
				next
				szHtml = szHtml & "<TD CLASS=" & szClass & ">&nbsp;</TD>"
				szHtml = szHtml & "</TR>"& chr(10)

		Next
			szHtml = szHtml & "</TR>" & chr(10)
	end if
' now the bottom row
	nColSpan = nColumns * 2 + 1
	szHtml = szHtml & "<TR>"
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=bottom CLASS=tablehead1><IMG SRC=../images/c_bl_bl.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "<TD CLASS=tablehead1 COLSPAN="& nColSpan & " VALIGN=middle>"
	szHtml = szHtml & "<FONT CLASS=reallybig><FONT CLASS=white>&nbsp;</B></FONT></FONT>"
	szHtml = szHtml & "</TD>"
	szHtml = szHtml & "<TD WIDTH=6 CLASS=tablehead1 VALIGN=bottom ALIGN=right><IMG SRC=../images/c_bl_br.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "</TR>"
	szHtml = szHtml & "</TABLE>"& chr(10)

	if nPropertiesCount > 0 Then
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
	if Len(g_Category) > 0 Then
		'nRootSrvObjID = nObjID
		CreateKSNameTable
	End if
	
End Function

CheckLoginStatus
g_Category = Request("category")

'if user seleects a KS category
if len(g_Category) <= 0 Then
	if Len(Session("jobpropstate_kscategory")) > 0 then
		g_Category = Session("jobpropstate_kscategory")
'Response.Write "loading from state - " & g_Category
	'else first time the wizard is loaded		
	end if

'otherwise try to load the category from the state variable
else
	Session("jobpropstate_kscategory") = g_Category
end if
'Response.Write g_Category
Display

%>

<SCRIPT LANGUAGE="Javascript">
function CommitKS(szName, szID, szStatus, szVersID)
{
//alert(szName);
//alert(szID);
//alert(szStatus);
	try
	{
		oDocument = window.parent.parent.document;
		oDocument.form1.ksname.value = szName;
		oDocument.form1.ksstatus.value = szStatus;
		oDocument.form1.ksversid.value = szVersID;
		oDocument.form1.ksid.value = szID;
		oDocument.form1.submitAction.value = "done";
		oDocument.form1.submit();
	} 
	catch (e)
	{
		return false;
	}
	
}

function Init()
{
	szCategory = "<%=g_Category%>";
	if (szCategory.length > 0)
	{
		try
		{
			window.parent.DetailsTree.highlightAnchor(szCategory);
		}
		catch(e)
		{
			//an error will occur if the DetailsTree page is not loaded yet
//alert("in catch - highlightAnchor(" + szCategory + ")");
		}
	}
}
Init();
</SCRIPT>
</BODY>
</HTML>

































































