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
nCurrentVersID = Session("jobprop_nCurrentVersID")
bKSBag = IsKSBag(Session("jobprop_ksstatus"))
if bKSBag then
	listWidth = 370
else
	listWidth = 510
end if
bChangeKS = false

'LeavePage() was called so save matching info for selected machine
submitAction = Request("submitAction")
if len(submitAction) > 0 then
	oldmachname = Request.Form("oldMachName")
	szSelected = Request.Form("selectedObjects")
	szSelected = Replace(szSelected, ",", DELIMITER)
	szSelected = RemoveLastDelimiter(szSelected)
'Response.Write oldmachname
'Response.Write "---" & Session("jobprop_objselect_" & oldmachname)
'Response.Write "---" & szSelected	
	Session("jobprop_objselect_" & oldmachname) = szSelected

%>
<script language=javascript>
parent.parent.propmenu.GotoCurrentPage('<%=submitAction%>');
</script>
<%	
Response.end
end if

Session("HelpContext") = HELP_NEW_JOB


if len(Request.Form("machName")) = 0 and len(Request.Form("memberIndex")) = 0 then
	'initial machine name provided by matchingFrame
	machname = Request("machName")
	ksgmemberIdx = Request("memberIndex")
else
	'UpdateList() called because another machine or ksg member was selected
	machname = Request.Form("machName")
	oldmachname = Request.Form("oldMachName")
	ksgmemberIdx = Request.Form("memberIndex")
	oldksgmemberIdx = Request.Form("oldMemberIndex")
	if Len(machname) <= 0 then 'another machine was selected
		machname = oldmachname
	end if
			
	if  bKSBag then
		if Len(ksgmemberIdx) <= 0 then 'another machine was selected
			ksgmemberIdx = oldksgmemberIdx
		else		
			'a new ksg member has been selected so reload ks matching objects
			bChangeKS = true
			memberLoadedArray = Split(Session("jobprop_KSBagMemberIsLoaded"), DELIMITER)
			nMemberIndex = CInt(ksgmemberIdx)
			if  nMemberIndex <= Ubound(memberLoadedArray) Then

				if memberLoadedArray(nMemberIndex) = "FALSE" then
					FetchMemberKSMatching(nMemberIndex)							
'Response.Write "fetching(" & nMemberIndex & ")"
				end if
				machArray = Split(Session("jobprop_szMachines_" & nCurrentVersID), DELIMITER)
				if UBound(machArray) >= 0 then
					machname = machArray(0)
				else
					machname = ""
				end if
				'szUrl = "jobprop_matchingList.asp?machName=" & machArray(0) & "&memberIndex=" & nMemberIdx
			end if		
		end if
	end if
	szSelected = Request.Form("selectedObjects")
	szSelected = Replace(szSelected, ",", DELIMITER)
	szSelected = RemoveLastDelimiter(szSelected)
'Response.Write oldmachname
'Response.Write "---" & Session("jobprop_objselect_" & oldmachname)
'Response.Write "---" & szSelected	

	'save the selection string
	if not bKSBag then
		Session("jobprop_objselect_" & oldmachname) = szSelected
	else
		oldmachIdx = GetMachineIdxByName(oldmachname)
'Response.Write "jobprop_KSGMatchingSelected_" & oldksgmemberIdx & "_" & oldmachIdx & "=" & szSelected
		Session("jobprop_KSGMatchingSelected_" & oldksgmemberIdx & "_" & oldmachIdx) = szSelected
	end if
end if
if not bKSBag then
	objArray = Split(Session("jobprop_objname_" & machname), DELIMITER)
	selArray = Split(Session("jobprop_objselect_" & machname), DELIMITER)
else
	machIdx = GetMachineIdxByName(machname)
'Response.Write "machname = " &machname
'Response.Write " machIdx = " &machIdx
'Response.Write " ksgmemberIdx = " &ksgmemberIdx
	'Response.Write " machIdx = " &machIdx
	'Response.Write " oldksgmemberIdx = " &oldksgmemberIdx
	
	objArray = Split(Session("jobprop_KSGMatchingName_" & ksgmemberIdx & "_" & machIdx), DELIMITER)	
	selArray = Split(Session("jobprop_KSGMatchingSelected_" & ksgmemberIdx & "_" & machIdx), DELIMITER)
end if
for i = 0 to ubound(objArray)
	if selArray(i) = "1" then
		szobjOptions = szobjOptions & "<OPTION selected value=" & objArray(i) &">" & objArray(i)
	else
		szobjOptions = szobjOptions & "<OPTION value=" & objArray(i) &">" & objArray(i)		
	end if			
next
%>
<html>
<head>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<meta http-equiv="Content-Language" content="en-us">
<meta http-equiv="Content-Type" content="text/html; charset=windows-1252">
<meta name="GENERATOR" content="Microsoft FrontPage 4.0">
<meta name="ProgId" content="FrontPage.Editor.Document">
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
</head>
<body class="Wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">
<SCRIPT LANGUAGE="Javascript">

function LeavePage()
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

function OnInitDialog()
{
//   vArgs = window.dialogArguments;
//   document.title = vArgs[0];

	//code fork
//   vSelected = vArgs[2][0];
//   vOptions = vArgs[2][1];

//   vSpan = document.getElementById("headingSpan")
  // vSpan.innerHTML = vArgs[0];
//   vSpan = document.getElementById("subheadingSpan");
//   vSpan.innerHTML = vArgs[1];
//   alert(vSpan.nodeName);
   
//   alert (vArgs);
//   alert(vOptions.length);
	var vOptions, count;
   var html = "";
   count = 6;
   vOpt = new Array(2);
   vOpt[0] = new Array(count);
   vOpt[1] = new Array(count);
   for (i = 0; i < count; i++)
   {
      vOpt[0] = (i+1).toString();//vOptions[i];
	  vOpt[1] = "computer" + (i+1).toString();      
      html = html + "<OPTION VALUE=" + vOpt[0];
//      if (IsSelected(vOpt[0], vSelected))
//      {
//        html = html + " SELECTED";
//      }
      html = html + ">" + vOpt[1] + "<BR>";
   }
   document.getElementById("List").innerHTML = "<SELECT class=\"formText\" style=\"WIDTH: 498; HEIGHT: 510px\" ID=ListCtrl MULTIPLE>" + html + "</SELECT>";

}


function OnLoad()
{
//alert("onload");    
	EnableAndDisableButtons();
}
function UpdateList(szMachine, szKSIndex)
{
//alert("updatelist " + szKSIndex);
	
	document.form1.selectedObjects.value = getSelectString();
	document.form1.machName.value = szMachine;
	document.form1.memberIndex.value = szKSIndex;
	document.form1.submit();
}
function getSelectString()
{
	szSelected = "";
	oList = document.getElementById("ListCtrl");
	for (i=0; i<oList.options.length; i++)
	{
		if (oList.options[i].selected)
			szSelected = szSelected + "1,";
		else
			szSelected = szSelected + "0,";
	}
	return szSelected;
}
</SCRIPT>

<form method="POST" name="form1">




<%
'Session("java_plugin") = True
Session("debug") = 0
%>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
<SPAN ID="List">
<SELECT class="formText" ID=ListCtrl style="WIDTH: <%=listWidth%>; HEIGHT: 420px" ID=ListCtrl MULTIPLE>
<%=szObjOptions%>
</SELECT>
</SPAN>

<input type="hidden" name="selectedObjects" id="selectedObjects" value="">
<input type="hidden" name="machName" id="machName" value="">
<input type="hidden" name="oldMachName" id="oldMachName" value="">
<input type="hidden" name="memberIndex" id="memberIndex" value="">
<input type="hidden" name="oldMemberIndex" id="oldMemberIndex" value="">
<input type="hidden" name="submitAction" id="submitAction" value="">
</form>
<script language="javascript">
document.form1.oldMachName.value = "<%=machname%>";
document.form1.oldMemberIndex.value = "<%=ksgmemberIdx%>";
<%
if bChangeKS then 'reset the current machine at matchingSelect.asp
%>
parent.matchingType.SetMachineIndex(0);
<%
end if
%>
</script>
</body>
</html>
