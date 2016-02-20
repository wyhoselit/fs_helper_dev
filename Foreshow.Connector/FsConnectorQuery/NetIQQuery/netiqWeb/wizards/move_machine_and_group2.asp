<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "previous") Then
	Session("selectedDestinationObjID") = Request.Form("selectedObjects")
	Response.redirect("move_machine_and_group.asp?persist=1")
End if

if (Request.Form("submitAction") = "done") Then
	Session("selectedDestinationObjID") = Request.Form("selectedObjects")
	Response.redirect("move_machine_and_group3.asp")
End if

szTitle = Session("wizard_title")
szTreeSource = "../tree.asp?mode=checkbox"
szSetCheckOption = ""
bPersistTree = false
'if we need to restore the selected items in the tree, 
'then we need to set the SetCheckEx option so that
'tree.asp will call this page's SetCheck function
if Len(Request("persist")) > 0 then
	bPersistTree = true
	szSetCheckOption = "&SetCheckEx=1"
end if

szDestinationObjID = ""
if not bPersistTree then
	Session("selectedDestinationObjID") = ""
end if
if Len (Session("selectedDestinationObjID")) > 0 then
	szDestinationObjID = Session("selectedDestinationObjID")
end if
szTreeSource = szTreeSource + szSetCheckOption

' translate the objid's passed in from session variables to machine names
objIDArray = Split(Session("SelectedSourceObjectIDs"), ",")
szCondition = ""
for i = LBound(objIDArray) to UBound(objIDArray)
	szCondition = szCondition & " or o.ObjID = " & objIDArray(i)
Next
szQuery = "select o.Name from Object o where 1=0 " & szCondition
Set recordset = GetUncachedRecordset(szQuery)
szSelectedObjectNames = ""
while not recordset.EOF
	szRecord = recordset("Name")
	if Len(szSelectedObjectNames) = 0 Then
		szSelectedObjectNames = szRecord
	else
		szSelectedObjectNames = szSelectedObjectNames & ", " & szRecord
	End if
	recordset.MoveNext
Wend
Session("selectedSourceObjectNames") = szSelectedObjectNames 

Function AddToUniqueArray(theArray, ByVal theValue)
	for i = LBound(theArray) to UBound(theArray)
		if CInt(theValue) = CInt(theArray(i)) Then
			Exit Function
		End if
	Next
	Redim Preserve theArray(UBound(theArray) + 1)
	theArray(UBound(theArray)) = theValue
End Function


g_szDisabledIDs = ""
g_disabledIDArray = Array()
' disable the selected groups and their descendants
szQuery = "SELECT o.ObjID from Object o WHERE o.TypeID = 1 and (1=0 " & szCondition & ")"
'Response.write szQuery
Set recordset = GetUncachedRecordset(szQuery)
while not recordset.EOF
	nObjID = recordset("ObjID")
	AddToUniqueArray g_disabledIDArray, nObjID
	Set descendantRecordset = DescendantGroupsRecordset(nObjID)
	while not descendantRecordset.EOF
		nObjID = descendantRecordset("ObjID")
		AddToUniqueArray g_disabledIDArray, nObjID
		descendantRecordset.MoveNext
	Wend
	descendantRecordset.Close
	recordset.MoveNext
Wend
recordset.Close
' disable any group that has the same name as the selected groups
' this is a bit tricky because we don't want to disable the parent of the selected groups
szQuery = "select distinct v.ParentObjID from Object b, Object o, ViewHierarchy v where o.Name=b.Name and o.ObjID<>b.ObjID and b.ObjID=v.ObjID and o.TypeID=1 and b.TypeID=1 and (1=0 " & szCondition & ")"
Set recordset = GetUncachedRecordset(szQuery)
while not recordset.EOF
	nObjID = recordset("ParentObjID")
	AddToUniqueArray g_disabledIDArray, nObjID
	recordset.MoveNext
Wend
recordset.Close

Set recordset = Nothing
for i = LBound(g_disabledIDArray) to UBound(g_disabledIDArray)
	if Len(g_szDisabledIDs) > 0 Then
		g_szDisabledIDs = g_szDisabledIDs & ","
	End if
	g_szDisabledIDs = g_szDisabledIDs & g_disabledIDArray(i)
Next
'Response.write g_szDisabledIDs

CloseConnection
'Sort objectPathArray
%>
<html>
<head>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">

<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<title><%=szTitle%></title>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">

function OnSubmit()
{
	try
	{
		oDocument = window.frames[0].document;
		window.frames[0].UpdateForm();		
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
	}
	catch (e)
	{
		return false;
	}
	if (document.form1.selectedObjects.value.length == 0)
	{
		alert("<%=SC_PLEASE_SELECT_GROPU_TO_MOVE_TO%>");
		return false;
	}
//alert(document.form1.selectedObjects.value);
	parent.frame2.document.form1.DoneButton.disabled = true;
	document.form1.submit();
	return true;
}

function OnMisc2() //previous button
{
   try {
//dont worry about current selection		
		document.form1.submitAction.value = "previous";
		document.form1.submit();
		return true;
   }
   catch (e)
   {
		return false;
   }
}


function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}


function EnableAndDisableButtons()
{
	//parent.frame2.previous_button_span.style.display = "inline";
	//parent.frame2.document.getElementById("previous_button_span").style.display = "inline";
	parent.frame2.document.getElementById("misc2_button_span").style.display = "inline";
	parent.frame2.document.form1.Misc2Button.value = "<%=SC_PREVIOUS%>";
	parent.frame2.document.form1.DoneButton.value = "<%=SC_NEXT%>";
	parent.frame2.document.form1.DoneButton.disabled = false;
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function OnPrevious()
{
	window.history.back();
}

function SetCheck()
{
	var szDestObjectID = "<%=szDestinationObjID%>";	
	try
	{
		window.frames[0].SetCheckByObjID(szDestObjectID);
	}
	catch(e) {}
}

</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
<input type="hidden" name="selectedObjects" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      </tr>
    </table>
<p>&nbsp;&nbsp;<%=SC_SELECT_DESTINATION_OF_MOVE%>:
<p>
<CENTER>
<%
Session("tree_szDisabledID") = g_szDisabledIDs
%>
<IFRAME src="../tree.asp?mode=radiobutton<%=szSetCheckOption%>" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
</IFRAME>
</CENTER>
</form>
</body>
</html>
