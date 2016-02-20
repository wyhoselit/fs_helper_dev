<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<%
CheckLoginStatusFromDialog()
g_IEBrowser = IsIEBrowser()
if (Request.Form("submitAction") = "done") Then
	szKSs = Request.Form("selectedObjects")
'Response.write szKSs
%>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="javascript">
//code fork
if (IsIE()) //IE
{
	parent.returnValue = "<%=szKSs%>";
	parent.close();
}
else //Netscape
{
	try 
	{
//	parent.opener.document.form1.returnValue.value = "<%=szKSs%>";
parent.opener.window.UpdateKSFilter("<%=szKSs%>");
	}
	catch(e){}
	
	parent.close();
}

</SCRIPT>
<%
	Response.end
End if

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
var g_szKSArray = Array();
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
	//vOptions = vArgs[2][1];
	vSpan = document.getElementById("headingSpan")
	vSpan.innerHTML = vArgs[0];
	vSpan = document.getElementById("subheadingSpan");
	vSpan.innerHTML = vArgs[1];
	var html = "";
	g_szKSArray = vSelected.split(",");
	
	//code fork
	if (IsIE())	
	{
		for (i = 0; i < g_szKSArray.length; i++)
		{
			szKS = g_szKSArray[i];
			szKS = szKS.replace(/^\s+/,"")
			szKS = szKS.replace(/\s+$/,"")
			if (szKS.length > 0)
			{
				window.frame1.SetCheckByKSName(szKS);
			}
		}
	}
//	alert(vSelected);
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
}

function SetCheck()
{
	//code fork
	if (!IsIE())
	{
		for (i = 0; i < g_szKSArray.length; i++)
		{
			szKS = g_szKSArray[i];
			szKS = szKS.replace(/^\s+/,"")
			szKS = szKS.replace(/\s+$/,"")
			if (szKS.length > 0)
			{
				window.frame1.SetCheckByKSName(szKS);
			}
		}
	}
}

function OnSubmit()
{
	var oDocument;
	try
	{
		//oDocument = document.frames.item(0).document;
		oDocument = window.frames[0].document;		
		if (!IsIE()) //netscape or mozilla
			window.frames[0].UpdateForm();
		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value
//alert(document.form1.selectedObjects.value);		
	}
	catch (e)
	{
		return false;
	}
	if (document.form1.selectedObjects.value.length == 0)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_KNOWLEDGE_SCRIPT%>");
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
   parent.frame2.document.form1.DoneButton.value = "OK";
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
        <td bgcolor="<%=Session("headingBgColor")%>" align="left"><font COLOR=#FFFFFF SIZE="5"><b><SPAN ID="headingSpan"><%=SC_KNOWLEDGE_SCRIPTS%></SPAN></td>
      </tr>
      <TR>
      <TD class=subheading colspan="2">&nbsp;<SPAN ID="subheadingSpan"></SPAN></td>
      </TR>
    </table>
&nbsp;
<CENTER>
<%If g_IEBrowser Then%>
	<IFRAME name="frame1" src="../tree.asp?mode=ks&Propagate=1" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
<%Else%>
	<IFRAME name="frame1" src="../tree.asp?mode=ks&Propagate=1&SetCheck=true" WIDTH="95%" style="height: 220px;" FRAMEBORDER="yes">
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
