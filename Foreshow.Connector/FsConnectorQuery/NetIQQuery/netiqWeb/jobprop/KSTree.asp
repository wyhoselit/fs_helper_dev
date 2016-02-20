<!--#include File="../Resources.inc" -->
<!--#include File="../netiqole.inc" -->
<!--#include File="../adofunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="../xml.inc" -->
<!--#include File="../GenericFunctions.inc" -->

<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
CheckLoginStatusFromWizardFrame()
'Session("MainPage") = "ComputerDetailsFrame.asp"

Function ProcessRequests()
End Function


'CheckLoginStatus
ProcessRequests

szCategory = Session("jobpropstate_kscategory")
nViewID = Session("currentViewID")
nObjID = Session("ObjID")
nRootSrvObjID = Session("RootSrvObjID")
%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<script language="JavaScript">

function Init()
{
}

function highlightAnchor(szDisplayName)
{
//alert("in highlightAnchor");
	//szHref = "KSNameTable.asp?category=" + szDisplayName;
	anchorColl = document.getElementsByTagName("a");	
	re = /category=/i;	
	for (i=0;i<anchorColl.length;i++)
	{
		szBGColor = "white";
		szHref = (anchorColl[i].href);	
		r = szHref.search(re);
		if (r >= 0) 
		{
			r = r + 9;	
			szCat = szHref.substr(r);
			//alert(szCat);
			if (szCat == szDisplayName) //category found
			{			
//alert("found");
				szBGColor = "yellow"; //hightlight this anchor
			}				
		}
		anchorColl[i].style.backgroundColor = szBGColor;
	}
}
</script>
</HEAD>
<BODY>
<SCRIPT LANGUAGE="JavaScript" src="../js/foldernavexplorer.js">
</SCRIPT>
<BR>
<%

Function BuildXMLFolder(oXMLDOMDocument, oRecordset, oXMLDOMElementParent, bEq)
	Dim recordset, oXMLDOMElement, szUrl, nObjID, bEOF
	Err.Clear
	On Error Resume Next
	bEOF = oRecordset.EOF
	On Error Goto 0
	If Err.Number <> 0 Then
' probably some obscure iis bug, just refresh the page
             RefreshPage()
	End if
	while not oRecordset.EOF
		nObjID = oRecordset("ObjID")
' probably need to redo this to get rid of arguments
if g_bNew Then
Set recordset = oRecordset.Clone
recordset.Filter = "ParentObjID=" & nObjID
else
		Set recordset = ChildrenServerDetailRecordset(Session("currentViewID"), nObjID)
End if
			szUrl = "computerdetailstable.asp"
			szUrl = szUrl & "?objid=" & oRecordset("ObjID")
if not g_bNew Then
			szUrl = szUrl & "&rootsrvobjid=" & oRecordset("RootSrvObjID")
End if
		if g_bNew Then
			szName = oRecordset("ObjName")
		else
			szName = oRecordset("Name")
		End if
		if recordset.recordCount > 0 Then
			Set oXMLDOMElement = oXMLDOMDocument.CreateElement("FOLDER")
			oXMLDOMElement.setAttribute "NAME", "<B>" & szName & "</B>"
			oXMLDOMElement.setAttribute "IMAGE", "../images/tree/foldericon.gif"
			BuildXMLFolder oXMLDOMDocument, recordset, oXMLDOMElement, bEq
		else
			Set oXMLDOMElement = oXMLDOMDocument.CreateElement("ITEM")
			oXMLDOMElement.setAttribute "NAME", "<B>" & szName & "</B>"
			oXMLDOMElement.setAttribute "IMAGE", "images/no-comment.gif"
		End if
		oXMLDOMElement.setAttribute "URL", szUrl
		oXMLDOMElementParent.appendChild(oXMLDOMElement)
		oRecordset.MoveNext
	Wend
End Function

Function BuildXMLBinder(bEq, szRoot)
	
	Set oXMLDOMDocument = CreateObject("Microsoft.XMLDOM")
	Set oXMLDOMElementBinder = oXMLDOMDocument.CreateElement("Binder")
	oXMLDOMElementBinder.SetAttribute "VERSION", 1
	oXMLDOMElementBinder.SetAttribute "ROOTNAME", SC_KSCATEGORY
	oXMLDOMElementBinder.SetAttribute "ROOTIMAGE", "images/tree/foldericon.gif"
	oXMLDOMElementBinder.SetAttribute "IMAGEPATH", "../images/tree/"
	oXMLDOMElementBinder.SetAttribute "FRAMETARGET", "main"
	oXMLDOMDocument.appendChild(oXMLDOMElementBinder)
	'BuildXMLFolder oXMLDOMDocument, oRecordset, oXMLDOMElementBinder, bEq
	
	catArray = Split(Session("jobprop_szCategories"), DELIMITER)
	'Response.Write Session("jobprop_szCategories")
	'Response.Write UBound(catArray)
	
	for ix = 0 to UBound(catArray)
	szUrl = "KSNameTable.asp?category=" & catArray(ix)
	Set oXMLDOMElement = oXMLDOMDocument.CreateElement("ITEM")
	oXMLDOMElement.setAttribute "NAME", "<B>" & catArray(ix) & "</B>"
	oXMLDOMElement.setAttribute "IMAGE", "../images/clear_dot.gif"
	oXMLDOMElement.setAttribute "URL", szUrl
	oXMLDOMElementBinder.appendChild(oXMLDOMElement)
	next
	
	TreeObject.ParseXMLBinder(oXMLDOMDocument)
	TreeObject.Attach
End function

Set layoutObj = CreateObject("AMLAYOUT.Layout")
layoutObj.GenerateHeaderTemplate = false
layoutObj.GenerateEndTags = false
layoutObj.BufferedMode = true
layoutobj.BeginReport ""
'Set TreeObject = layoutObj.Tree
Set TreeObject = layoutObj.TreeGenerator


Function EndReport()
	layoutObj.EndReport
	Response.write layoutObj.Buffer
End Function


bEq = true
if Len(Session("jobpropstate_kscategory")) <= 0 Then
	FetchKSs
end if

BuildXMLBinder bEq, "<B>" & SC_DETAILS & "</B>"

%>
<nobr>
<%
EndReport
%>

<SCRIPT LANGUAGE="JavaScript">
//function OnLoad()
//{
//	window.parent.main.location.replace("<%=szShowAllURL%>");
//}

//OnLoad();
Init();
<%if Len(szCategory) > 0 then%>
highlightAnchor("<%=szCategory%>");
<%end if%>

</SCRIPT>
</BODY>
</HTML>