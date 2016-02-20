<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../SqlQuery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->

<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<%
CheckLoginStatusFromDialog()
g_IEBrowser = IsIEBrowser()
if (Request.Form("submitAction") = "done") Then
'	Response.write Request.Form("selectedObjects")
	szMachines = Request.Form("selectedObjects")
' Translate the objid's into machine names
	objectArray = Split(Request.Form("selectedObjects"), ",")

	szSql = "SELECT o.ObjID, o.Name FROM Object o where 1=0"
	for i = LBound(objectArray) to UBound(objectArray)
		objID = objectArray(i)
		szSql = szSql & " or o.ObjID=" & objID
	Next
	szSql = szSql & " ORDER BY o.ObjID"
	Set recordset = GetUncachedRecordset(szSql)
'	Response.write szSql
'	Response.flush
	szMachines = ""
	while not recordset.EOF
		strName = Replace(recordset("Name"), """", "\""")
		szRecord = recordset("ObjID") & ";" & strName
		szMachines = CreateCommaDelimitedString(szMachines, szRecord)
		recordset.MoveNext
	Wend

'	szSql = "SELECT o.Name FROM Object o, Object p, ViewHierarchy v WHERE o.ObjID=p.RootMachineObjID AND p.ObjID = v.ObjID AND v.ViewID=" & Session("currentViewID") & " AND (1=0"
'	for i = LBound(objectArray) to UBound(objectArray)
'		objID = objectArray(i)
'		szSql = szSql & szCondition & " or p.ObjID=" & objID
'	Next
'	szSql = szSql & ")"

'	szSql = "SELECT o.Name FROM OBJECT o, ViewHierarchy v WHERE o.ObjID = v.ObjID AND o.TypeID=2 and v.ViewID=" & Session("currentViewID") & " AND (1=0"
'	for i = LBound(objectArray) to UBound(objectArray)
'		objID = objectArray(i)
'		szSql = szSql & szCondition & " or o.ObjID=" & objID
'	Next
'	szSql = szSql & ")"
'Response.write szSql
'Response.end
'	szMachines = ""
'	Set recordset = GetUncachedRecordset(szSql)
'	while not recordset.EOF
'		szMachines = CreateCommaDelimitedString(szMachines, recordset("Name"))
'		recordset.MoveNext
'	Wend
	recordset.Close
	Set recordset = Nothing
	CloseConnection
%>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="javascript">
//code fork
if (IsIE()) //IE
{
	parent.returnValue = "<%=szMachines%>";
	parent.close();
}
else //Netscape
{
//	parent.opener.document.form1.returnValue.value = "<%=szMachines%>";
parent.opener.window.UpdateServerGroupFilter("<%=szMachines%>");	
	parent.close();
}

</SCRIPT>
<%
	Response.end
End if

' Get the object ids of machines, so we can disable them
Function GetDisabledGroupIDs
	Dim recordset, szDisabledGroupIDs, nSrvObjID
	szDisabledGroupIDs = ""
	Set recordset = NonGroupRecordset(Session("currentViewID"))
	while not recordset.EOF
		nSrvObjID = recordset("ObjID")
		szDisabledGroupIDs = CreateCommaDelimitedString(szDisabledGroupIDs, nSrvObjID)
		recordset.MoveNext
	Wend
	recordset.Close
'Response.write szDisabledGroupIDs
	GetDisabledGroupIDs = szDisabledGroupIDs
End Function

Dim g_szDisabledGroupIDs
g_szDisabledGroupIDs = GetDisabledGroupIDs()
'Response.write g_szDisabledGroupIDs

'Response.write Request("machines")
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
<SCRIPT LANGUAGE="Javascript">
var g_szComputerArray = Array();
var g_vSelected;
function IsSelected(v, vValues)
{
   if (vValues)
   {
      for (k = 0; k < vValues.length; k++)
      {
         if (vValues[k] == v)
         {
            return true;
         }
      }
   }
   return false;
}

function OnInitDialog()
{
	//code fork
	if (IsIE())
		vArgs = parent.window.dialogArguments;
	else
	{   
		try
		{
			var vArgs = new Array(3);
			vArgs[0] = parent.opener.document.form1.vArgTitle.value;
			vArgs[1] = parent.opener.document.form1.vArgLabel.value;
			vArgs[2] = new Array(2);
			vArgs[2][0] = parent.opener.document.form1.vArg3.value;
			//opts = parent.opener.document.form1.vArg4.value;
			//alert(vArgs[2][0].length);
			//alert(vArgs[2][0]);
			
			//vArgs[2][1] = parent.opener.document.form1.vArg4.value;
			//alert(vArgs[2][1]);
			//vArgs[2][1] = RecreateOptionsArray(opts);
			
		}
		catch(e)
		{
			//alert("in catch");
		}
		
	}

	vSelected = vArgs[2][0];
//	vOptions = vArgs[2][1];
	vSpan = document.getElementById("headingSpan")
	vSpan.innerHTML = vArgs[0];
	vSpan = document.getElementById("subheadingSpan");
	vSpan.innerHTML = vArgs[1];
	var html = "";
// vSelected is the good one

// split the commas, then set the default checkboxes
	g_szComputerArray = vSelected.split(",");
	//code fork
	if (IsIE())
	{
		if (vSelected.length > 0)
		{
			for (i = 0; i < g_szComputerArray.length; i++)
			{
				szComputer = g_szComputerArray[i];
				szComputer = szComputer.replace(/^\s+/,"")
				szComputer = szComputer.replace(/\s+$/,"")
		// szComputer now looks something like "253;group1"
				szItemArray = szComputer.split(";")
				nObjID = szItemArray[0];
				window.frame1.SetCheckByObjID(nObjID)
			}
		}
	}
	// else SetCheck() will be invoked by tree.asp
	
	
//   alert("hi");
//   for (i = 0; i < vOptions.length; i++)
//   {
//      vOpt = vOptions[i];
//      html = html + "<OPTION VALUE=" + vOpt[0];
//      if (IsSelected(vOpt[0], vSelected))
//      {
//        html = html + " SELECTED";
//      }
//      html = html + ">" + vOpt[1] + "<BR>";
//   }
//   List.innerHTML = "<SELECT class=\"formText\" style=\"width:140\" ID=ListCtrl MULTIPLE SIZE=4>" + html + "</SELECT>";


// testing
//window.frame1.SetCheckByName("Q");


}

function SetCheck()
{
	//code fork
	if (!IsIE())
	{
		for (i = 0; i < g_szComputerArray.length; i++)
		{
			szComputer = g_szComputerArray[i];
			szComputer = szComputer.replace(/^\s+/,"")
			szComputer = szComputer.replace(/\s+$/,"")
	// szComputer now looks something like "253;group1"
			szItemArray = szComputer.split(";")
			nObjID = szItemArray[0];
			window.frame1.SetCheckByObjID(nObjID)
		}
	}
}

function OnSubmit()
{
// Verify that at least one object was selected
// testing
//	alert(window.frame1);
//	window.frame1.foo();

//	return false;
	try
	{
		//oDocument = document.frames.item(0).document;
		oDocument = window.frames[0].document;
		if (!IsIE()) //netscape or mozilla
			window.frames[0].UpdateForm();
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value
	}
	catch (e)
	{
		return false;
	}
	if (document.form1.selectedObjects.value.length == 0)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_GROUP%>");
		return false;
	}
	document.form1.submit();
	return true;
} 

function OnCancel()
{
//    CloseGlobalWindows();

   self.close();
}


function EnableAndDisableButtons()
{
   parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>";
}

function OnLoad()
{
	EnableAndDisableButtons();
}

function OnButtonBarLoad()
{
    EnableAndDisableButtons();
}

</SCRIPT>
</head>
<body class="wizard" topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">


<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="selectedObjects" value="">
<input type="hidden" name="submitAction" value="">
     <table class="heading" border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="NetIQ"></td>
        <td align="left" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><SPAN ID="headingSpan"></SPAN></td>
      </tr>
      <TR>
      <TD colspan=2>&nbsp;<SPAN ID="subheadingSpan"></SPAN></td>
      </TR>
    </table>

&nbsp;
<CENTER>
<%
Session("tree_szDisabledID") = g_szDisabledGroupIDs

If g_IEBrowser Then%>
<IFRAME name="frame1" src="../tree.asp?mode=checkbox" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
<%else%>
<IFRAME name="frame1" src="../tree.asp?mode=checkbox&SetCheck=true" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
<%End if%>
</IFRAME>
</CENTER>
<SPAN ID="List">
<!--
<SELECT ID=ListCtrl></SELECT>
-->
</SPAN>
<br>&nbsp;
</form>
</body>
</html>
<SCRIPT LANGUAGE=javascript for="window" event="onload">
   OnInitDialog(); 
</SCRIPT>
