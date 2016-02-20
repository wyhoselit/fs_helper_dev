<!-- #include File="../Resources.inc" -->
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>
<SCRIPT LANGUAGE="Javascript">
<!--
function OnLoad()
{
//   previous_button_span.style.display = "none";
//   misc_button_span.style.display = "none";

	var szUrl = parent.location.href;
	var re = new RegExp("new_job_wizard.asp", "");
	pos = szUrl.search(re);
	if (pos >= 0)
	{
		document.getElementById("done_button_span").style.display = "none";
	}
	//nn6 - must set the style with javascript
	document.getElementById("previous_button_span").style.display = "none";
	document.getElementById("misc_button_span").style.display = "none";
	document.getElementById("misc2_button_span").style.display = "none";
	document.getElementById("misc3_button_span").style.display = "none";
   try {
   // allow the other frame to initialize the buttons
       parent.frame1.OnButtonBarLoad();
   }
   catch (e)
   {
   }
}

function OnCancel()
{
	try 
	{
		parent.frame1.OnCancel();
	}
	catch (e)
	{
	}
	try
	{
		CloseGlobalWindows();
		parent.close();
		parent.window.opener.focus();
	}
	catch (e)
	{
	}
}

function OnDone()
{
	parent.frame1.document.form1.submitAction.value='done';
	parent.frame1.OnSubmit();
}

function OnPrevious()
{
	parent.window.history.back();
}

function OnMisc()
{
   try {
        parent.frame1.OnMisc();
   }
   catch (e)
   {
   }
}

function OnMisc2()
{
   try {
        parent.frame1.OnMisc2();
   }
   catch (e)
   {
   }
}

function OnMisc3()
{
	try {
		parent.frame1.OnMisc3();
	}
	catch (e)
	{
	}
}

//-->
</script>

<BODY bgcolor="<%=Session("headingBgColor")%>" TOPMARGIN="0" BOTTOMMARGIN="0" onLoad="OnLoad();">
<form method="POST" name="form1" onSubmit="return OnSubmit();">
      		<table width=100%>
				<TR>
					<TD align=right width=100% colspan="2">
<SPAN ID="misc3_button_span" style="display=none">
<input type="button" value="Misc3" name="Misc3Button" onclick="Javascript:OnMisc3();"> &nbsp;&nbsp;&nbsp;&nbsp
</SPAN>

<SPAN ID="misc_button_span" style="display=none">
<input type="button" value="Misc" name="MiscButton" onclick="Javascript:OnMisc();"> &nbsp;&nbsp;&nbsp;&nbsp
</SPAN>
<SPAN ID="misc2_button_span" style="display=none">
<input type="button" value="Misc2" name="Misc2Button" onclick="Javascript:OnMisc2();"> &nbsp;&nbsp;&nbsp;&nbsp
</SPAN>
<SPAN ID="previous_button_span" style="display=none" >
<input type="button" value="<%=SC_PREVIOUS%>" name="PreviousButton" onclick="Javascript:OnPrevious();"> &nbsp;&nbsp;&nbsp;&nbsp
</SPAN>

&nbsp;
<SPAN ID="done_button_span">
 <input type="button" value="<%=SC_FINISH%>" name="DoneButton" onclick="Javascript:OnDone();">
</SPAN>
&nbsp; 
<SPAN ID="cancel_button_span">
<input type="button" value="<%=SC_CANCEL%>" name="CancelButton" onclick="Javascript:OnCancel();">
</SPAN>
					</TD>
				</TR>
			</table>
</form>
