<!-- #include file=Resources.inc -->
<!DOCTYPE HTML Public "-//IETF//DTD HTML//EN">
<html>

<head>
<!-- <meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">
-->
<meta Name="GENERATOR" content="Microsoft FrontPage 2.0">
<title>toppane</title>
</head>

<script language="javascript" src="js/general.js">
</script>

<script language="javascript">
<!--
appName = navigator.appName;
appVersion = parseInt(navigator.appVersion);

activeImage = "";

function Logoff()
{

// ### CLOSE HELP WINDOW IF IT IS OPEN
CloseGlobalWindows();

top.location.replace("login.asp?DataAction=Logoff");
}

function clean()
{
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 4)))
{
	if (activeImage != "monitor")
	{
		document['monitor'].src="images/monitor.gif";
	}
	if (activeImage != "events")
	{
		document['events'].src="images/events.gif";
	}
	if (activeImage != "jobs")
	{
		document['jobs'].src="images/jobs.gif";
	}
<%
if Session("SECRIGHT_GRAPH_CREATE") Then
%>
	if (activeImage != "graphs")
	{
		document['graphs'].src="images/graphs.gif";
	}
<%
End If
%>
	if (activeImage != "reports")
	{
		document['reports'].src="images/reports.gif";
	}	
	if (activeImage != "preferences")
	{
		document['preferences'].src="images/preferences.gif";
	}
	if (activeImage != "logoff")
	{
		document['logoff'].src="images/logoff.gif";
	}
	if (activeImage != "help")
	{
		document['help'].src="images/help.gif";
	}
	if (activeImage != "about")
	{
		document['about'].src="images/about.gif";
	}
	}
}

function getImage(imageName)
{
	clean();
	image="images/"+imageName+".gif";
	if (activeImage == "")
	{
		return image;
	}
	if (imageName.indexOf(activeImage) >= 0)
	{
		image = "images/"+imageName+"-border.gif";
	}
	return image;
}

function OpenHelpWindow()
{
	openPopupWindow('optionactionhandler.asp?DataAction=Help', 'help_browser', 'scrollbars=yes, resizable=yes, width=850, height=450');          
}
//-->
</script>

<script language="javascript">
<!--
// Switch views
function view_change(list)
{
var selectedView = new String(list.options[list.selectedIndex].text);
var d = new Date(); // this is necessary to prevent IE 5 from caching the pages
top.location.replace("netiqframe.asp?DataAction="+selectedView+"&time="+d.getTime());
}
//-->
</script>

<!--------------------------- Formatting Section ------------------------------>

<!-- <BASEFONT FACE="Arial, Helvetica, sans-serif"> -->
<!-- netiq green color is #225050 -->
<BODY TOPMARGIN="0" LEFTMARGIN="0" BOTTOMMARGIN="0" background="images/qback.gif" Text="#FFFFFF"
bgproperties="fixed">

<FORM VALIGN=BOTTOM name=foo>
       
<table Width="100%" height="100%" CELLPADDING=0 CELLSPACING=0 BORDER=0>
       <TR VALIGN=TOP>

       <TD ALIGN="CENTER" VALIGN=MIDDLE BGCOLOR="bbbbbb">
       <b><font color=#00000><%=SC_VIEW%>:</font></b></td>
       
       <td ALIGN="CENTER" VALIGN=MIDDLE BGCOLOR="bbbbbb">
       
              <select name=View onChange="view_change(this)">

<%
'		Response.write("numViews: "& UBound(Session("EnabledViews")))
		for i = 0 to UBound(Session("EnabledViews"))
			viewName = Session("EnabledViews")(i)
			if (viewName = Session("currentViewName")) Then
%>
       <option selected value=<%=viewName%>><%=viewName%></option>
<%
			else
%>
       <option value=<%=viewName%>><%=viewName%></option>
<%
			End if
		next
%>
       </select>
       </td>
		<td align="left" valign=middle BGCOLOR="bbbbbb">

<script language=javascript>
<!--
document.write("<a href=optionactionhandler.asp?DataAction=Machines target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMouseUp='domain.src=\"images/3ddomain.gif\"'");
	document.write("onMouseDown='domain.src=\"images/3ddomaindown.gif\"'");
	document.write("onMouseOver='domain.src=\"images/3ddomain.gif\"'");
	}
document.write("> ");
//-->
</script>	
	
		<img name="domain" valign=middle SRC="images/3ddomain.gif" ALT="Machines" BORDER=1>
		</a>
		</td>       


                <TD ALIGN="CENTER" VALIGN=MIDDLE>
<script language=javascript>
<!--
document.write("<A HREF=optionactionhandler.asp?DataAction=Monitor target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"monitor\";monitor.src=getImage(\"ymonitor\") '");
	document.write("onMouseover='monitor.src=getImage(\"ymonitor\")' ");
	document.write("onMouseout='monitor.src=getImage(\"monitor\")' ");
}
document.write(">");
//-->
</script> 
			
		<IMG NAME="monitor" SRC="images/monitor.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" valign=MIDDLE><IMG SRC="images/bar.gif"
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
               
<script language=javascript>
<!--
document.write("<A HREF=optionactionhandler.asp?DataAction=Events target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"events\";events.src=getImage(\"yevents\") '");
	document.write("onMouseover='events.src=getImage(\"yevents\")' ");
	document.write("onMouseout='events.src=getImage(\"events\")' ");
}
document.write(">");

//-->
</script> 

		<IMG NAME="events" SRC="images/events.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif" 
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
                

<script language=javascript>
<!--
//                	

document.write("<A HREF=optionactionhandler.asp?DataAction=Jobs target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"jobs\";jobs.src=getImage(\"yjobs\") '");
	document.write("onMouseover='jobs.src=getImage(\"yjobs\")' ");
	document.write("onMouseout='jobs.src=getImage(\"jobs\")' ");
}
document.write(">");
//-->
</script> 


		<IMG NAME="jobs" SRC="images/jobs.gif"BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif" 
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>

<%
if Session("SECRIGHT_GRAPH_CREATE") Then
%>
<script language=javascript>
<!--
//                	
document.write("<A HREF=optionactionhandler.asp?DataAction=Graphs target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"graphs\";graphs.src=getImage(\"ygraphs\") '");
	document.write("onMouseover='graphs.src=getImage(\"ygraphs\")' ");
	document.write("onMouseout='graphs.src=getImage(\"graphs\")' ");
}
document.write(">");
//-->
</script> 

		<IMG NAME="graphs" SRC="images/graphs.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif" 
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
                <A HREF="optionactionhandler.asp?DataAction=Reports" target="NetIQBody">

<%
End if
%>

<script language=javascript>
<!--
//                	
document.write("<A HREF=optionactionhandler.asp?DataAction=Reports target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"reports\";reports.src=getImage(\"yreports\") '");
	document.write("onMouseover='reports.src=getImage(\"yreports\")' ");
	document.write("onMouseout='reports.src=getImage(\"reports\")' ");
}
document.write(">");
//-->
</script> 

		<IMG NAME="reports" SRC="images/reports.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif"
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
                
<script language=javascript>
<!--
//                	
document.write("<A HREF=optionactionhandler.asp?DataAction=Preferences target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"preferences\";preferences.src=getImage(\"ypreferences\") '");
	document.write("onMouseover='preferences.src=getImage(\"ypreferences\")' ");
	document.write("onMouseout='preferences.src=getImage(\"preferences\")' ");
}
document.write(">");
//-->
</script>

		<IMG NAME="preferences" SRC="images/preferences.gif"  BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif"
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
                

<script language=javascript>
<!--
//                	
//document.write("<A HREF=login.asp?DataAction=Logoff target=_top ");
document.write("<A HREF=javascript:Logoff() ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"logoff\";logoff.src=getImage(\"ylogoff\") '");
	document.write("onMouseover='logoff.src=getImage(\"ylogoff\")' ");
	document.write("onMouseout='logoff.src=getImage(\"logoff\")' ");
}
document.write(">");
//-->
</script>

		<IMG NAME="logoff" SRC="images/logoff.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif"
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
                

<script language=javascript>
<!--
//                	
//document.write("<A HREF=optionactionhandler.asp?DataAction=Help target=NetIQBody ");
document.write("<A HREF=javascript:OpenHelpWindow() ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"help\";help.src=getImage(\"yhelp\") '");
	document.write("onMouseover='help.src=getImage(\"yhelp\")' ");
	document.write("onMouseout='help.src=getImage(\"help\")' ");
}
document.write(">");
//-->
</script>


		<IMG NAME="help" SRC="images/help.gif" BORDER=0></a></TD>

		<TD ALIGN="CENTER" VALIGN=MIDDLE><IMG SRC="images/bar.gif"
		 BORDER=0></TD>

                <TD ALIGN="CENTER" VALIGN=MIDDLE>
               
<script language=javascript>
<!--
//                	
document.write(" <A HREF=about.asp target=NetIQBody ");
if (((appName == "Microsoft Internet Explorer") && (appVersion >= 4)) || ((appName == "Netscape") && (appVersion >= 3)))
{
	document.write("onMousedown='activeImage=\"about\";about.src=getImage(\"yabout\") '");
	document.write("onMouseover='about.src=getImage(\"yabout\")' ");
	document.write("onMouseout='about.src=getImage(\"about\")' ");
}
document.write(">");
//-->
</script>

		<IMG NAME="about" SRC="images/about.gif" BORDER=0></a></TD>

        </TR>
</TABLE>
</form>
</body>
</html>
