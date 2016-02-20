<!-- #include File="Resources.inc" -->

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML dir=ltr><HEAD>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">


<SCRIPT language=JavaScript>

	function GroupChange(viewSelect)
	{	
		//nn6 compliance
		//viewSelect = window.event.srcElement;		
		nIndex = document.getElementById("GroupSelect").selectedIndex;
		szGroupingID = document.getElementById("GroupSelect").options[nIndex].value;						
		//document.location.replace("topmenu.asp?View=" + szView);
		newURL = new String("UpdateReportGroup.asp?GroupID=") + new String(szGroupingID);
		window.parent.contents.location.replace(newURL);
	}


	</SCRIPT>
<LINK href="panebar_files/ie4.css" rel=stylesheet type=text/css>
<STYLE type=text/css>PRE.clsCode {
	FONT-SIZE: 110%
}
PRE.clsSyntax {
	FONT-SIZE: 100%
}
</STYLE>


<META content=text/html;charset=windows-1252 http-equiv=Content-Type>
<META 
content='(PICS-1.1 "http://www.rsac.org/ratingsv01.html" l comment "RSACi North America Server" by "inet@microsoft.com" r (n 0 s 0 v 0 l 0))' 
http-equiv=PICS-Label>
<META content=noindex name=Robots>
<META content="MSHTML 5.00.2314.1000" name=GENERATOR></HEAD>
<BODY bgColor=#000000>
<SCRIPT language=javascript><!--

    // -----------------------------------------------------------
    // window_load()
    // Container function for load.
    // -----------------------------------------------------------

    function window_load()
    {        
    }
    window.onload = window_load;

//--></SCRIPT>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">	

			Function QuotedString(varTemp)
				If IsNull(varTemp) Then
					QuotedString = Chr(34) & Chr(34)
				Else
					QuotedString = Chr(34) & CStr(varTemp) & Chr(34)
				End If
			End Function

			Sub FillGroupCombo()

				defaultGrouping = Session("ReportBinder_Grouping") 

				if defaultGrouping = 0 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("0") & ">" & SC_NONE & "</option>"
				' crs 18258
				if defaultGrouping = 12 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("12") & ">" & "Author" & "</option>"

				if defaultGrouping = 2 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("2") & ">" & SC_YEAR & "</option>"

				if defaultGrouping = 3 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("3") & ">" & SC_YEAR_MONTH & "</option>"

				
				
				if defaultGrouping = 9 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("9") & ">" & SC_YEAR_MONTH_DAY & "</option>"



				if defaultGrouping = 4 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("4") & ">" & SC_DATASOURCE & "</option>"

				if defaultGrouping = 5 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("5") & ">" & SC_COMPONENT & "</option>"

				if defaultGrouping = 8 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("8") & ">" & SC_COMPANY & "</option>"

				if defaultGrouping = 6 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("6") & ">" & SC_CUSTOM_FIELD_1 & "</option>"

				if defaultGrouping = 7 then
					strSelected = "selected"
				else
					strSelected = ""
				end if

				Response.Write "<option " & strSelected & " value=" & QuotedString("7") & ">" & SC_CUSTOM_FIELD_2 & "</option>"
			End Sub
</SCRIPT>

<TABLE bgColor=#000000 border=0 cellPadding=2 cellSpacing=0 class=clsNavTo width="100%">
  <TBODY>
  <TR>
    <TD vAlign=top>
      <TABLE border=0 cellPadding=1 cellSpacing=0 class=clsNavLinks id=tblNavLinks>
        <TBODY>
        <TR>         
		  <TD class="quickFind" noWrap title="Grouping:">&nbsp;<B><LABEL FOR="GroupSelect"><%=SC_GROUPING%>: </LABEL></B>&nbsp;
		  </TD>
		  <TD>
			<select id="GroupSelect" size="1" onChange="GroupChange(this);" name="groupSelect">
				<%
					FillGroupCombo				
				%>
			</select>
		  </TD>          
		 </TR></TBODY>
		</TABLE>
	</TD>
</TR>
</TBODY>
</TABLE>
</BODY>
</HTML>
