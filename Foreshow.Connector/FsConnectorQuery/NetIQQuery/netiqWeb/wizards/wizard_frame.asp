<!-- #include File="../Resources.inc" -->
<%
szWizardTitle = Request.QueryString("wizard_title")
szWizardFrame1 = Request.QueryString("wizard_frame1")
Session("wizard_title") = szWizardTitle
'37
%>
 
<TITLE><%=szWizardTitle%></TITLE>
<frameset ROWS="*,29" FRAMEBORDER="0" BORDER="0">
<frame TITLE="<%=SC_CONTENTS_FRAME%>" name="frame1" SRC="<%=szWizardFrame1%>" SCROLLING="AUTO">
<frame TITLE="<%=SC_BUTTONS_FRAME%>" name="frame2" SRC="button_bar.asp" SCROLLING="NO">
</frameset>

<SCRIPT LANGUAGE="Javascript" for="window" event="onload">
  OnLoad();
</SCRIPT>

<SCRIPT LANGUAGE="Javascript">
function OnLoad()
{
// this event handler doesn't get executed if there is a frame
}
OnLoad();
</SCRIPT>