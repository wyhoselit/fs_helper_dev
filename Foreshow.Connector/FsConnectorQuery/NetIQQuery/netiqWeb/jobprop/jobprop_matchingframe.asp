<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../HelpContext.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
'Session("jobprop_ksid") 
'Session("jobprop_ksname")
'Session("jobprop_ksstatus")

CheckLoginStatusFromWizardFrame()
nCurrentVersID = Session("jobprop_nCurrentVersID")
Dim szUser, g_szRows, nMemberIdx

submitAction = Request("submitAction")
'Response.Write "submitAction="&submitAction
'LeavePage() was called so save matching info for selected machines
'switch properties page
if len(submitAction) > 0 then
	'set all current jobprop_objselect_MACHINE strings to contains zeros
	machArray = Split(Session("jobprop_MatchingMachines_" & nCurrentVersID), DELIMITER)
	nMachineCount = UBound(machArray) + 1
	szSelected = Request.Form("selectedObjects")
	updatedArray = Split(szSelected, ",")
				
	for iMach = 0 to UBound(machArray)'nMachineCount
		machname = machArray(iMach)		
		objArray = Split(Session("jobprop_objname_" & machname), DELIMITER)
		objIDArray = Split(Session("jobprop_objid_" & machname), DELIMITER)				
		szSelectList = ""
		'selArray = Split(Session("jobprop_objselect_" & machname), DELIMITER)
		for iObj = 0 to UBound(objIDArray)
			if FindObjName(updatedArray, machname, objIDArray(iObj)) then
			'	selArray(iObj) = 1
				szSelectList = szSelectList & "1" & DELIMITER
			else
			'	selArray(iObj) = 0
				szSelectList = szSelectList & "0" & DELIMITER
			end if						
		next
		'save back to session variable
		szSelectList = RemoveLastDelimiter(szSelectList)
		Session("jobprop_objselect_" & machname) = szSelectList
	next
	
	'Check to see if we need to switch versions
	szSwitchVersion = Request("switchVersion")
	if Len(szSwitchVersion) > 0 then
		nSwitchVersion = CInt(szSwitchVersion)
		if Session("jobprop_nCurrentVersID") <> nSwitchVersion then
			Session("jobprop_nCurrentVersID") = nSwitchVersion
		end if
	end if
'	szSelected = Replace(szSelected, ",", DELIMITER)
'	szSelected = RemoveLastDelimiter(szSelected)
''Response.Write oldmachname
''Response.Write "---" & Session("jobprop_objselect_" & oldmachname)
''Response.Write "---" & szSelected	
'	Session("jobprop_objselect_" & oldmachname) = szSelected

%>
<script language=javascript>
//alert("<%=szSelectList%>");
//alert("<%=submitAction%>");
parent.propmenu.GotoCurrentPage('<%=submitAction%>');
</script>
<%	
Response.end

end if


szUrl = "../tree.asp?mode=matching&Propagate=1&DontPropagateUp=1"
szAppendUrl = ""
bKSBag = IsKSBag(Session("jobprop_ksstatus"))

if bKSBag then
	szMemberIdx = Request("memberIndex")
	szoldMemberIdx = Request("oldMemberIndex")
	szMemberVersID = Request("memberVersID")
	szoldMemberVersID = Request("oldMemberVersID")
	
	if Len(szMemberIdx) = 0 Then
		nMemberIdx = 0 'default to first KSG member
		if Len(szMemberVersID) > 0 Then 'switching versions so retain member index
			if Len(szoldMemberIdx) > 0 Then
				nMemberIdx = CInt(szoldMemberIdx)				
			end if
		end if			
	else
		nMemberIdx = CInt(szMemberIdx) 'load the the KSG member at this index
	End if
	
	if Len(szMemberVersID) = 0 Then
		nMemberVersID = GetHighestVersID(nMemberIdx)
'Response.Write "GetHighestVersID="&nMemberVersID
	else
		nMemberVersID = CInt(szMemberVersID)
'Response.Write "LoadExisting="&nMemberVersID		
	End if
	
	if Len(szoldMemberIdx) > 0 or Len(szoldMemberVersID) > 0 Then
		'need to save old ksg's member selection string
		szSelectedObjects = Request.Form("selectedObjects")	
		SaveObjectSelectionState szoldMemberIdx, szSelectedObjects, szoldMemberVersID		
	End if
	
	memberLoadedArray = Split(Session("jobprop_KSBagMemberIsLoaded"), DELIMITER)
'Response.write Ubound(memberLoadedArray)

	if nMemberIdx <= Ubound(memberLoadedArray) Then

		if memberLoadedArray(nMemberIdx) = "FALSE" then
			FetchMemberKSMatching(nMemberIdx)			
		end if		
		versIDArray = Split(Session("jobprop_KSBagMemberVersIDs_" & nMemberIdx), DELIMITER)
		nVersionCnt = UBound(versIDArray)+1
		bUnix = FALSE
		bUnixArray = Split(Session("jobprop_KSBagMemberIsUnix"), DELIMITER)
		matchingMachArray = Split(Session("jobprop_KSGMatchingMachines_"  & nMemberIdx & "_" & nMemberVersID), DELIMITER)
		machCount = 0
		if UBound(matchingMachArray) >= 0 then		
			machCount = UBound(matchingMachArray)+1
		end if
		if nMemberIdx <= UBound(bUnixArray) then
			bUnix = bUnixArray(nMemberIdx)
'Response.Write "bUnix("&nMemberIdx&")="&bUnix
		end if
		if bUnix then
			szbUnix = "true"
		else
			szbUnix = "false"
		end if

		
		szAppendUrl = "&memberIndex=" & nMemberIdx & "&versID=" & nMemberVersID
'Response.write szAppendUrl		
'Response.end		
	end if
else
	 if not Session("jobprop_matchingIsLoaded_" & nCurrentVersID) then
		FetchMatching(nCurrentVersID)
	 end if
	 'machArray = Split(Session("jobprop_MatchingMachines_" & nCurrentVersID), DELIMITER)
	 
	' Response.write "----" &Session("jobprop_MatchingMachines_" & nCurrentVersID)
	 'if ubound(machArray) >= 0 then
	'	szUrl = "jobprop_matchingList.asp?machName=" & machArray(0)
	'else
	'	szUrl = "jobprop_matchingList.asp?machName="
	'end if
end if

szUrl = szUrl & szAppendUrl
%>
<html>
<head>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
</head>
<body topmargin="0" leftmargin="0">
<SCRIPT LANGUAGE="Javascript">

function LeavePage()
{
	if (GetSelectionStringFromTree())
	{
		<%if bKSBag then%>
			document.form1.submit();
		<%end if%>
		return true;
	}
	else	
		return false;
}

function GetSelectionStringFromTree()
{
	var oDocument;
	try
	{
		//oDocument = document.frames.item(0).document;
		oDocument = window.frames[0].document;		
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
//alert(document.form1.selectedObjects.value);		
	}
	catch (e)
	{
		return false;
	}
	<%if not bKSBag or machCount > 0 then%>
	if (document.form1.selectedObjects.value.length == 0)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_OBJECT%>");
		return false;
	}
	<%end if%>
	return true;
}

function UpdateList(szKSIndex)
{
	//alert(szKSIndex);
	//alert(document.form1.oldMemberIndex.value);
	if (parseInt(szKSIndex) != parseInt(document.form1.oldMemberIndex.value))
	{
		//alert("newidx");
		document.form1.memberIndex.value = szKSIndex;	
		return LeavePage();
	}
	return false;
}

function SwitchVersions(nVersion)
{	
//alert("SwitchVersions");
	if (parseInt(nVersion) != parseInt(document.form1.oldMemberVersID.value))
	{
		//alert("newidx");
		document.form1.memberVersID.value = nVersion;	
		LeavePage();
	}
}

function LeavePage2()
{

//alert("leave");
	//save current list first
	szSelected = "";
	oList = document.getElementById("ListCtrl");
	for (i=0; i<oList.options.length; i++)
	{
		if (oList.options[i].selected)
			szSelected = szSelected + "1,";
		else
			szSelected = szSelected + "0,";
	}
	document.form1.selectedObjects.value = szSelected;
	document.form1.machName.value = "";
//alert("leave");	
	return true;
}
</SCRIPT>
<BR>
<CENTER>
<IFRAME name="frame1" src="<%=szUrl%>" WIDTH="95%" HEIGHT="92%" FRAMEBORDER="NO">
</IFRAME>
</CENTER>

<form method="POST" name="form1">
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="memberIndex" id="memberIndex" value="">
<input type="hidden" name="oldMemberIndex" id="oldMemberIndex" value="">
<input type="hidden" name="memberVersID" id="memberVersID" value="">
<input type="hidden" name="oldMemberVersID" id="oldMemberVersID" value="">
</form>
<script language="javascript">
<%if bKSBag then%>
try {
document.form1.oldMemberIndex.value = "<%=nMemberIdx%>";
document.form1.oldMemberVersID.value = "<%=nMemberVersID%>";
parent.parent.SetVersionButtons(<%=szbUnix%>, <%=nVersionCnt%>, <%=nMemberVersID%>)
}
catch(e){}
<%end if%>
</script>
</body>
</html>