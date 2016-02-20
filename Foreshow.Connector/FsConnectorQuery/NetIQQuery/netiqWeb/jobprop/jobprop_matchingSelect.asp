<!--#include File=../Resources.inc -->
<!--#include File=../netiqole.inc -->
<!--#include File=../adofunctions.inc-->
<!--#include File=../sqlquery.inc -->
<!--#include File=../cachedrecordset.inc -->
<!--#include File=../genericfunctions.inc -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
szMachineOptions = ""
if IsKSBag(Session("jobprop_ksstatus")) then
machArray = Split(Session("jobprop_szMachines"), DELIMITER)
'szEmptySpace = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Matched objects for "
szEmptySpace = "Matched objects for "
else
machArray = Split(Session("jobprop_MatchingMachines"), DELIMITER)
szEmptySpace = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Matched objects for "
'szEmptySpace = "Matched objects for "
end if
for i = 0 to ubound(machArray)
	szMachineOptions = szMachineOptions & "<OPTION value=" & machArray(i) &">" & machArray(i)	
next
%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<TITLE></TITLE>

</HEAD>
<BODY class="Wizard">
<script language=JavaScript>
function onMachine(oselect)
{
	machine = oselect.options[oselect.selectedIndex].value;
	parent.matchingContent.UpdateList(machine, "");
//alert("onmachi");
}

function SetMachineIndex(nIndex)
{
//alert("SetMachineIndex");
	oselect = document.getElementById("MachineSelect").selectedIndex = nIndex;
}
</script>

<form id=form1 name=form1>
<br><%=szEmptySpace%>
<SELECT ID="MachineSelect" NAME="MachineSelect" ONCHANGE="javascript:onMachine(this)" VSPACE="4"> 
<%=szMachineOptions%>
</SELECT>
<br>
</form>
</BODY>
</HTML>
