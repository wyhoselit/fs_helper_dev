<!--#include File="Resources.inc" -->
<%
if Len(Session("QDB_ConnectionString")) = 0 Then
   Session("QDB_ConnectionString") = "DRIVER={SQL Server};SERVER=quoc;UID=sa;PWD=;APP=WebConsole;LANGUAGE=us_english;DATABASE=QDB"
	Session("viewSelectorColor") = "#FFFFCC"
	Session("tableBgColor") = "#FFFFCC"
	Session("headingBgColor") = "#225050"		
	Session("H2BhColor") = "SILVER"

End if
%>
	
<SCRIPT LANGUAGE="Javascript" src="js\general.js">
</SCRIPT>


<a href="Javascript:openPopupWindow('wizards/add_machine_wizard.asp', 'Wizard',
'scrollbars=yes, resizable=yes, width=450, height=300')">add machine</a>
<br>
<a href="Javascript:openPopupWindow('wizards/manipulate_groups.asp', 'Wizard',
'scrollbars=yes, resizable=yes, width=550, height=400')">create group</a>

<SCRIPT LANGUAGE="Javascript">
function ShowAddDataWindow()
{
szUrl = 'wizards/wizard_frame.asp';
szUrl += "?wizard_title="+escape("<%=SC_ADD_DATA_WIZARD%>")+"&wizard_frame1=add_graph_data_wizard.asp";
openPopupWindow(szUrl, 'add_data_wizard', 'scrollbar=yes, resizeable=yes, height=500, width=500')
}

function ShowAddDataHeadersWindow()
{
szUrl = 'wizards/wizard_frame.asp';
szUrl += "?wizard_title="+escpae("<%=SC_ADD_DATA_WIZARD%>")+"&wizard_frame1=add_graph_data_wizard_dataheaders.asp";
openPopupWindow(szUrl, 'add_data_wizard', 'scrollbar=yes, resizeable=yes, height=500, width=500')
}

</SCRIPT>
<BR>
<a href="Javascript:ShowAddDataWindow()">Add data wizard</a>
<BR>
<a href="Javascript:ShowAddDataHeadersWindow()">Add data wizard dataheaders</a>
