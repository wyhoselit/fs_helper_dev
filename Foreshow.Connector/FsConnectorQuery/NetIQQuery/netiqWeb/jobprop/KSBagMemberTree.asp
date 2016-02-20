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

nViewID = Session("currentViewID")
nObjID = Session("ObjID")
nRootSrvObjID = Session("RootSrvObjID")
%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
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
	oXMLDOMElementBinder.SetAttribute "ROOTNAME", SC_MEMBERS_OF_THIS_KSGROUP
	oXMLDOMElementBinder.SetAttribute "ROOTIMAGE", "images/tree/foldericon.gif"
	oXMLDOMElementBinder.SetAttribute "IMAGEPATH", "../images/tree/"
'	oXMLDOMElementBinder.SetAttribute "FRAMETARGET", "main"
	oXMLDOMDocument.appendChild(oXMLDOMElementBinder)
	'BuildXMLFolder oXMLDOMDocument, oRecordset, oXMLDOMElementBinder, bEq
	
	memberArray = Split(Session("jobprop_szKSBagMemberNames"), DELIMITER)
	'Response.Write Session("jobprop_szCategories")
	'Response.Write UBound(memberArray)
	
	for ix = 0 to UBound(memberArray)
	szUrl = "KSNameTable.asp?category=" & memberArray(ix)
	szUrl = "JavaScript:GotoMatching('" & ix & "');"
	Set oXMLDOMElement = oXMLDOMDocument.CreateElement("ITEM")
	oXMLDOMElement.setAttribute "NAME", "<B>" & memberArray(ix) & "</B>"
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
'FetchKSBagMembers
'FetchKSs

BuildXMLBinder bEq, "<B>" & SC_DETAILS & "</B>"

%>
<nobr>
<%
EndReport
%>

<SCRIPT LANGUAGE="JavaScript">
function GotoMatching(szKSIndex)
{
	try 
	{
		if (parent.main.UpdateList(szKSIndex))
			highlightAnchor(szKSIndex);
	}
	catch (e)
	{
	}
		
}

function highlightAnchor(szKSIndex)
{
	//szHref = "KSNameTable.asp?category=" + szDisplayName;
	anchorColl = document.getElementsByTagName("a");	
	nIndex = parseInt(szKSIndex)+1; //index 0 belongs to top node
	
	for (i=0;i<anchorColl.length;i++)
	{
		szBGColor = "white";
		
		if (i == nIndex) //category found
		{			
			szBGColor = "yellow"; //hightlight this anchor
		}				
		anchorColl[i].style.backgroundColor = szBGColor;
	}
}

function Init()
{
	highlightAnchor("0");
}

Init();
</SCRIPT>
</BODY>
</HTML>