<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<%

' This won't work because the stored procedure returns multiple recordsets, 
' and ADO client side recordset cannot handle them
Function CreateServerGroup(ByVal szGrpName, ByVal nParentObjID)
	Dim recordset, nRc, nGrpObjID, nViewID
	nViewID = Session("currentViewID")
	Set recordset = GroupExistsRecordset(nViewID, szGrpName, nParentObjID)
	if not recordset.EOF Then
' The group already exists
		Exit Function
	End if
	recordset.Close
	Set recordset = CreateServerGroupRecordset(nViewID, szGrpName, nParentObjID)
	nRc = recordset("rc")
	nGrpObjID = recordset("GrpObjID")
	recordset.Close
	CreateServerGroup = nGrpObjID
End Function

' no longer used
function CreateServerGroupOld(grpname, parentobjid)
' This needs to change
	viewid = 0
	Set command = CreateObject("ADODB.Command")
	command.CommandType = adCmdStoredProc
	command.CommandText = "dbo.CreateServerGroup"
	Set command.ActiveConnection = GetConnection()
	Set parameter = command.CreateParameter("RETURN_VALUE", adInteger, adParamReturnValue)
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@viewid", adInteger, adParamInput, 4, viewid)
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@grpobjid", adInteger, adParamOutput)
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@grpname", adVarChar, adParamInput, 128, grpname)
	command.parameters.Append parameter
	Set parameter = command.CreateParameter("@parentobjid", adInteger, adParamInput, 4, parentobjid)
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str1", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str2", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str3", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str4", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str5", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str6", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str7", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	Set parameter = command.CreateParameter("@str8", adVarChar, adParamInput, 128, "")
	command.Parameters.Append parameter
	command.Execute
	CreateServerGroup = command.Parameters("@grpobjid")
End Function

CheckLoginStatusFromWizard()

bExiting = false

szTitle = Session("wizard_title")

g_szDisabledIDs = ""

if (Request.Form("submitAction") = "done") Then
	GroupName= Request.Form("GroupNameTextField") 
	rootID = Session("rootID")
	machineGroupID = CreateServerGroup(GroupName, rootID)
	membersArray = Split(Request.Form("selectedObjects"), ",")
	membersArrayLength = UBound(membersArray)
	for i = 0 to membersArrayLength
		member = Trim(membersArray(i))
		UpdateViewHierarchyRecordset Session("currentViewID"), member, machineGroupID
	next
	bExiting = True
else
	parentObjID = Session("rootID")
	g_szDisabledIDs = parentObjID
' determine the current object path
	while not IsNull(parentObjID)
'		szSql = "SELECT o.Name, v.ParentObjID from Object o, ViewHierarchy v where o.ObjID = v.ObjID and o.ObjID = " & parentObjID
'		Set recordset = GetDisconnectedRecordset(szSql)
		Set recordset = ParentObjIDAndNameRecordset(Session("currentViewID"), parentObjID)
		szName = recordset("Name")
		if Len(szCurrentObjectPath) = 0 Then
			szCurrentObjectPath = szName
		else
			szCurrentObjectPath = szName & ":" & szCurrentObjectPath
		End if
		parentObjID = recordset("ParentObjID")
		if not IsNull(parentObjID) Then
'			Response.write "ParentObjID: "&parentObjID
			g_szDisabledIDs = g_szDisabledIDs & "," & parentObjID
		End if
		recordset.Close
	Wend	
'	if action = "create" Then
	if true Then
' if we're creating a new group, generate an array of existing groups
' so that we don't create a new one with the same name withing the same group.  Same name in different groups are ok.
'		szSql = "SELECT o.ObjID, o.Name from Object o, ViewHierarchy v where o.ObjID = v.ObjID and o.TypeID = 1 and v.ViewID = 0 and v.ParentObjID = " & Session("rootID")
'		Set existingGroupsRecordset = GetDisconnectedRecordset(szSql)
		Set rsExistingGroups = ExistingGroupsRecordset(Session("currentViewID"), Session("RootID"))
	End if
' get all the available objects	
'	szSql = "SELECT o.Name from Object o, ViewHierarchy v where o.ObjID = v.ObjID and ((v.ParentObjID = 1 and o.TypeID = 2) or (v.ParentObjID = " & Session("rootID") & "))"
'	Set recordset = GetDisconnectedRecordset(szSql)
' this selects all the groups
' create a combo of existing groups

End if
'connection.close
CloseConnection
'bExiting = False
if bExiting Then
%>
<SCRIPT LANGUAGE="javascript">
<!--
parent.window.opener.location = new String("/NETIQ/computerlist.asp");
parent.close()
//-->
</SCRIPT>
<%
	Response.end
End if

'Redim objectPathArray(existingGroupsRecordset.RecordCount)
'if not existingGroupsRecordset.EOF Then
'    existingGroupsRecordset.MoveFirst
'End if
'i = 1
'while not existingGroupsRecordset.EOF
''Response.write "hi"
'	objID = existingGroupsRecordset("ObjID")
'	szObjectPath = GetObjectPath(objID)
'	objectPathArray(i) = szObjectPath
'	i = i + 1
'	existingGroupsRecordset.MoveNext
'Wend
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
var existingGroupsArray = new Array(<%
'if action = "create" Then
if true Then
	if not rsExistingGroups.EOF Then
		rsExistingGroups.MoveFirst
	End if
	while not rsExistingGroups.EOF
		strGroupName = rsExistingGroups("Name")
		strGroupName = Replace(strGroupName, """", "\""")
		'Response.write("""" & rsExistingGroups("Name") & """")
		Response.write("""" & strGroupName & """")
		rsExistingGroups.MoveNext
		if not rsExistingGroups.EOF Then
			Response.write(", ")
		End if
	Wend
End if
%>);

function OnSubmit()
{
// verify that the group doesn't already exist
	groupName = document.form1.GroupNameTextField.value;
// verify that the trimmed group name has a length > 0
// this is equivalent to Trim()
	groupName = groupName.replace(/^\s+/, "")
	groupName = groupName.replace(/\s+$/, "")
	if (groupName.length == 0)
	{
		alert("<%=SC_INVALID_GROUP_NAME%>");
		document.form1.GroupNameTextField.focus();
		return false;
	}
	for (i = 0; i < existingGroupsArray.length; i++)
	{
		if (groupName.toLowerCase() == existingGroupsArray[i].toLowerCase())
		{
			alert("\'" + groupName + "\' " + "<%=SC_ALREADY_EXIST_PLEASE_ENTER_A_DIFFERENT_NAME%>");
			document.form1.GroupNameTextField.focus();
			return false;
		}
	}
// disable the finish button so the user can't create multiple groups with the same name
	document.form1.GroupNameTextField.value = groupName;
	parent.frame2.document.form1.DoneButton.disabled = true;
	oDocument = window.frames[0].document;
	document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
	document.form1.submit();
	return true;
}

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}


function EnableAndDisableButtons()
{
	groupNameTextField = document.form1.GroupNameTextField;
	parent.frame2.document.form1.DoneButton.disabled = groupNameTextField.value.length == 0;
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
}

</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<form method="POST" name="form1">
	<input type="hidden" name="selectedObjects" value="">
	<input type="hidden" name="submitAction" value="">
	<table border="0" width="100%" height="17" cellspacing="0">
    	<tr>
        	<td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>")><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        	<td width="540" height="17" align="center" bgcolor="<%=Session("headingBgColor")%>")><font COLOR=#FFFFFF SIZE="5"><b><%=szTitle%></td>
      	</tr>
      	<TR>
      		<TD colspan="2" bgcolor="<%=Session("H2BhColor")%>">&nbsp;<%=SC_CURRENT_OBJECT_PATH%>: <%=CheckLtGt(szCurrentObjectPath)%></td>
      	</TR>
	</table>
	<p>&nbsp;<LABEL FOR="GroupNameTextField"><%=SC_NEW_GROUP_NAME%>:</LABEL>
	<input id="GroupNameTextField" type="text" name="GroupNameTextField" size="50%" onkeyup="Javascript:EnableAndDisableButtons();">
	<p>&nbsp;<%=SC_SELECT_SEVERES_AND_GROUPS_TO_BE_MOVED_INTO_THIS_GROUP%>:<BR><BR>
<CENTER>
<%
Session("tree_szDisabledID") = g_szDisabledIDs
%>
<IFRAME src="../tree.asp?mode=checkbox" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
</IFRAME>
</CENTER>
<!--
	&nbsp;
  	<div align="left">	
  	<table border="0" width="100%" height="20" cellspacing="0" cellpadding="3" bgcolor="#66FF33">
   		<tr>
       <td width="100%" height="20" align="right">
      		<table width=100%>
				<TR>
					<TD align=right width=100% colspan="2">
 						&nbsp; <input type="button" value="Cancel" name="CancelButton" onclick="Javascript:OnCancel();">&nbsp; 
 						<input type="button" value="Done" name="DoneButton" onclick="Javascript:document.form1.submitAction.value='done';OnSubmit();">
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
