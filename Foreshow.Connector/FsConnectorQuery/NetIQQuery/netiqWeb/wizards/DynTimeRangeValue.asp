<!-- #include File="../Resources.inc" -->
<!-- #include File="../adovbs.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<HTML>
<HEAD>
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
<link rel="STYLESHEET" type="text/css" href="../stylesheets/amoc.css">
<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<%
CheckLoginStatusFromDialog()
%>
<TITLE>

</TITLE>
</HEAD>
<!--
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewstyle.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/viewprops.css">
-->
<body class=wizard leftMargin="0" rightMargin="0" topMargin="0">
     <table class="heading" border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="NetIQ"></td>
        <td bgcolor="<%=Session("headingBgColor")%>" align="left"><font COLOR=#FFFFFF SIZE="5"><b><SPAN ID="headingSpan"><%=SC_LAST_OCCURRENCE%></SPAN></td>
      </tr>
      <TR>
      <TD class=subheading colspan="2"><SPAN ID="subheadingSpan"><SPAN ID="DlgLabel"></SPAN></td>
      </TR>
    </table>
<TABLE width="100%" cellpadding="2" cellspacing="2" border="0">
	<TR>
		<TD valign=top>
			<LABEL FOR="Period"><%=SC_IN_THE_LAST%></LABEL>
			<INPUT ID="Period" TYPE=TEXT SIZE=6></INPUT>&nbsp;
			<SELECT ID="TimeUnits">
				<OPTION VALUE=0> <%=SC_DAYS%>
				<OPTION VALUE=1> <%=SC_HOURS%>
				<OPTION VALUE=2> <%=SC_MINUTES%>
				<OPTION VALUE=3> <%=SC_SECONDS%>
			</SELECT>
		</td>
	</tr>
</table>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE=javascript>
function OnInitDialog()
{
//   vArgs = window.dialogArguments;
	
	//code fork
	if (IsIE()) //IE
		vArgs = parent.window.dialogArguments;
	else //need to recreate to vArgs array from hidden fields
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
			
			vArgs[2][1] = parent.opener.document.form1.vArg4.value;
			//alert(vArgs[2][1]);
			
		}
		catch(e)
		{
			//alert("in catch");
		}
		
	}
   document.title = vArgs[0];
   document.getElementById("DlgLabel").innerHTML = vArgs[1]; //DlgLabel.innerText = vArgs[1];
   document.getElementById("Period").value = vArgs[2][0];
   document.getElementById("TimeUnits").selectedIndex = vArgs[2][1];
}

function OnSubmit()
{
	OnOK();
}

function OnOK()
{
   if (document.getElementById("Period").value == "")
   {
	  alert("<%=SC_YOU_MUST_SPECIFY_THE_PERIOD%>.");
//      window.event.returnValue = false;
//		parent.event.returnValue = false;
      return;
   }
   
   sPeriod = document.getElementById("Period").value;
	if (isNaN(parseInt(sPeriod)) || (sPeriod.search("[^0-9]") != -1))
   {
	  alert("<%=SC_THE_PERIOD_MUST_BE_A_NUMBER%>.");
	  document.getElementById("Period").focus();
//      window.event.returnValue = false;
		//code fork
		if (IsIE())
			parent.returnValue = false;
		else
			parent.opener.document.form1.returnValue.value = "";
      return;
   }
	if (parseInt(sPeriod) < 1)
	{
		alert("<%=SC_PLEASE_ENTER_A_POSITIVE_NUMBER%>.");
		document.getElementById("Period").focus();
		//code fork
		if (IsIE())
			parent.returnValue = false;
		else
			parent.opener.document.form1.returnValue.value = "";
		return;
	}
   
   var vRet = new Array(2);
   vRet[0] = document.getElementById("Period").value;
   vRet[1] = document.getElementById("TimeUnits").selectedIndex;
   //code fork
   if (IsIE())
		parent.returnValue = vRet;  
   else
		parent.opener.window.UpdateDynTimeRangeFilter(vRet.toString());
	//	parent.opener.document.form1.returnValue.value = vRet.toString();
//   parent.window.event.returnValue = false;
   parent.close();
}

function OnCancel()
{
	//code fork
	if (IsIE())
		window.event.returnValue = false;
	else
		parent.opener.document.form1.returnValue.value = "";
    window.close();
}
</SCRIPT>

<SCRIPT LANGUAGE=javascript for="window" event="onload">
OnInitDialog(); 
</SCRIPT>
<form method="POST" name="form1" onSubmit="return OnSubmit();">
<input type="hidden" name="submitAction" value="">
</form>

</BODY>
</HTML>




