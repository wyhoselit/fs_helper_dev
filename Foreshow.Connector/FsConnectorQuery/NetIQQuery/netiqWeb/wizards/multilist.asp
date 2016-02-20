<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../genericfunctions.inc" -->
<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<%
CheckLoginStatusFromDialog()
if (Request.Form("submitAction") = "done") Then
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

</SCRIPT>
<SCRIPT LANGUAGE="Javascript">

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
//   vArgs = window.dialogArguments;
//   document.title = vArgs[0];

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
			vArgs[2][0] = parent.opener.document.form1.vArg3.value.split(",");
			opts = parent.opener.document.form1.vArg4.value;
			//vArg = vArgs[2][1];
			//vArgs[2][1] = parent.opener.document.form1.vArg4.value.split(",");
			vArgs[2][1] = RecreateOptionsArray(opts);
			
		}
		catch(e)
		{
			//alert("in catch");
		}
		
	}	
   vSelected = vArgs[2][0];
   vOptions = vArgs[2][1];

   vSpan = document.getElementById("headingSpan")
   vSpan.innerHTML = vArgs[0];
   vSpan = document.getElementById("subheadingSpan");
   vSpan.innerHTML = vArgs[1];
//   alert(vSpan.nodeName);
   
//   alert (vArgs);
//   alert(vOptions.length);
   var html = "";
   for (i = 0; i < vOptions.length; i++)
   {
      vOpt = vOptions[i];
      html = html + "<OPTION VALUE=" + vOpt[0];
      if (IsSelected(vOpt[0], vSelected))
      {
        html = html + " SELECTED";
      }
      html = html + ">" + vOpt[1] + "<BR>";
   }
   if (vOptions.length > 4)
		listLength = vOptions.length;	
   else
		listLength = 4;
   document.getElementById("List").innerHTML = "<SELECT class=\"formText\" style=\"width:160\" ID=ListCtrl MULTIPLE SIZE=" + listLength + ">" + html + "</SELECT>";

}

function RecreateOptionsArray(szOptions)
{
	opts = szOptions.split(",");
	vArg = new Array(opts.length / 2);
			
	for (i=0;i<vArg.length;i++)
	{
		vArg[i] = new Array(2);
		vArg[i][0] = opts[2*i];
		vArg[i][1] = opts[2*i+1];
	}
	return vArg;
}

function OnSubmit()
{
//        alert("submitting");
//	document.form1.submit();
//	return true;
    var vRetValue = new Array();
    j = 0;
    ListCtrl = document.getElementById("ListCtrl");
    vOptions = ListCtrl.options;
    for (i = 0; i < vOptions.length; i++)
    {
	if (vOptions[i].selected)
	{
//	    alert(vOptions[i].text);
	    vRetValue[j] = new Array(2);
	    vRetValue[j][0] = vOptions[i].value;
	    vRetValue[j][1] = vOptions[i].text;
	    j++;
	}
    }
//    alert(j);
    if (j != 0)
    {
//	window.returnValue = vRetValue;
//	window.event.returnValue = false;

	//code fork
	//netscape does not support returnValue
	if (IsIE()) //IE
		parent.returnValue = vRetValue;
	else //Netscape
{	
		parent.opener.document.form1.returnValue.value = vRetValue.toString();
parent.opener.window.UpdateOptionFilter(vRetValue.toString());				
}		
	parent.close();
//	self.close();
    }
    else
    {
	alert("Please select at least one item");
//	window.event.returnValue = false;
    }
//    self.close();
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
<body class=wizard topmargin="0" leftmargin="0" onLoad="Javascript:OnLoad();">

<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
     <table class="heading" border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="NetIQ"></td>
        <td align="left" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><B><SPAN ID="headingSpan"></SPAN></td>
      </tr>
      <TR>
      <TD colspan="6">&nbsp;<LABEL FOR="ListCtrl"><SPAN ID="subheadingSpan"></SPAN></LABEL></td>
      </TR>
    </table>




<p>&nbsp;
<SPAN ID="List"><SELECT ID=ListCtrl></SELECT></SPAN>
<br>&nbsp;
</form>
<SCRIPT LANGUAGE=javascript for="window" event="onload">
   OnInitDialog(); 
</SCRIPT>
</body>
</html>
