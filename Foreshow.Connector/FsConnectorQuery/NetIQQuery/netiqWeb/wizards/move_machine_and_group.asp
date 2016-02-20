<!-- #include File="../Resources.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->


<%
CheckLoginStatusFromWizard()

if (Request.Form("submitAction") = "done") Then
	Session("SelectedSourceObjectIDs") = Request.Form("selectedObjects")
'	Response.write "selected: "&Request.Form("selectedObjects")
' Here we query the database and also disable and destinations that contain
' a group with the same name

sourceObjectArray = Split(Session("SelectedSourceObjectIDs"), ",")
for i = LBound(sourceObjectArray) to UBound(sourceObjectArray)
	sourceObjectArray(i) = Trim(sourceObjectArray(i))
next

szObjIDCondition = " and (1=0"
for i = LBound(sourceObjectArray) to UBound(sourceObjectArray)
	szObjIDCondition = szObjIDCondition & " or o.ObjID=" & sourceObjectArray(i)
next
szObjIDCondition = szObjIDCondition & ")"
'Response.write "szObjIDCondition: "&szObjIDCondition

' Determine which of the sources are groups
szSql = "select distinct o.Name from Object o, ViewHierarchy v where o.ObjID = v.ObjID and v.ViewID = 0 and o.TypeID = 1 and v.ParentObjID IS NOT NULL" & szObjIDCondition
'Set recordset = GetForwardOnlyRecordset(szSql)
Set recordset = GetUncachedRecordset(szSql)
szNameCondition = " and (1=0"
while not recordset.EOF
	szNameCondition = szNameCondition & " or o.Name='" & recordset("Name") & "'"
	recordset.MoveNext
Wend
recordset.Close
szNameCondition = szNameCondition & ")"

' #####
' This is totally wrong.  We need to select all the descendents, not the parents

szSql = "select distinct v.ParentObjID from Object o, ViewHierarchy v where o.ObjID = v.ObjID and v.ViewID = 0 and o.TypeID = 1 and v.ParentObjID IS NOT NULL" & szNameCondition
'Set recordset = GetForwardOnlyRecordset(szSql)
Set recordset = GetUncachedRecordset(szSql)

szDisabledObjectIDs = Session("SelectedSourceObjectIDs")
while not recordset.EOF
' Check that this id isn't already in the list
	bNeedToAdd = True
	parentObjID = recordset("ParentObjID")
'	Response.write("<BR>parentObjID: " & parentObjID)
	for i = LBound(sourceObjectArray) to UBound(sourceObjectArray)
		if parentObjID = sourceObjectArray(i) Then
			bNeedToAdd = False
			Exit For
		End if
	next
	if (bNeedToAdd) Then
		szDisabledObjectIDs = szDisabledObjectIDs & "," & parentObjID
	End if
	recordset.MoveNext
Wend
recordset.Close
CloseConnection
'Session("Tree_disabledObjectIDs") = szDisabledObjectIDs
'Response.write "<BR>" & "szDisabledObjIDs: "&szDisabledObjectIDs

'Response.write szSql
' commented out for debugging
	Response.redirect("move_machine_and_group2.asp")
'	Response.write("selected: " & Session("SelectedSourceObjectIDs"))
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

szSelectedObjects = ""
if not bPersistTree then
	Session("SelectedSourceObjectIDs") = ""
end if
if Len (Session("SelectedSourceObjectIDs")) > 0 then
	szSelectedObjects = Session("SelectedSourceObjectIDs")
end if
szTreeSource = szTreeSource + szSetCheckOption

parentObjID = Session("rootID")
	while not IsNull(parentObjID)
		rootObjID = parentObjID
		Set recordset = ParentObjIDAndNameRecordset(Session("currentViewID"), parentObjID)
		szName = recordset("Name")
		if Len(szCurrentObjectPath) = 0 Then
			szCurrentObjectPath = szName
		else
			szCurrentObjectPath = szName & ":" & szCurrentObjectPath
		End if
		parentObjID = recordset("ParentObjID")
		recordset.Close
	Wend
Session("CurrentObjectPath") = szCurrentObjectPath
szTreeSource = szTreeSource + "&DisabledIDs=" + CStr(rootObjID)
'hmm this isn't even used
CloseConnection
%>

<html>
<head>
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">

<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">

<title><%=szTitle%></title>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">
function OnSubmit()
{
// Verify that at least one object was selected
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
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_GROUP_OR_MACHINE%>");
		return false;
	}
	parent.frame2.document.form1.DoneButton.disabled = true;
	document.form1.submit();
	return true;
}

function EnableAndDisableButtons()
{
       try
	{
		//nn6 compatability
		//parent.frame2.document.previous_button_span.style.display = "none";
		parent.frame2.document.getElementById("misc2_button_span").style.display = "none";
		parent.frame2.document.getElementById("previous_button_span").style.display = "none";
		parent.frame2.document.form1.DoneButton.value = "<%=SC_NEXT%>";
	}
	catch (e)
	{
	}
	return true;
}

function OnCancel()
{
	self.close();
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function SetCheck()
{
	var g_szObjectArray = Array();
	var szObjectList = "<%=szSelectedObjects%>";
	g_szObjectArray = szObjectList.split(",");
//alert(g_szObjectArray.length);
	try
	{
		for (i = 0; i < g_szObjectArray.length; i++)
		{
			szObjectID = g_szObjectArray[i];
//alert("objid="+szObjectID);
			window.frames[0].SetCheckByObjID(szObjectID);
		}		
	}
	catch(e) {}
}

</SCRIPT>
</head>
<body class="wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><%=szTitle%></td>
      </tr>
    </table>
<p>&nbsp; <%=SC_SELECT_SERVERS_AND_GROUPS_TO_MOVE%>:
<br>
<br>
<CENTER>
<IFRAME src="<%=szTreeSource%>" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
</IFRAME>
</CENTER>
<!--
  <div align="left">&nbsp

    <table border="0" width="100%" height="20" cellspacing="0" cellpadding="3" bgcolor="#66FF33">
      <tr>

        <td width="100%" height="20" align="right">
        
<table width=100%>
<TR>
<TD align=right width=100% colspan="2">
 &nbsp; <input type="button" value="Cancel" name="CancelButton" onclick="Javascript:OnCancel();">&nbsp; 
 <input type="button" value="Next" name="NextButton" onclick="Javascript:document.form1.submitAction.value='next';OnSubmit();">
</TD>
</TR>
</table>
 </td>
      </tr>
    </table>
  </div>
-->  
</form>
</body>
</html>
