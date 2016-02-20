<%
Function GenerateNavBar(absolutePage, pageCount)
	 GenerateNavigationBar absolutePage, pageCount, false
End Function

Function GenerateNavigationBar(absolutePage, pageCount, bCreateForm)
%>
<SCRIPT LANGUAGE="Javascript">

var curpage, maxpages;
maxpages = <%=pageCount%>;
curpage  = <%=absolutePage%>;

function readjustPageCount(nPageCount)
{
	maxpages = nPageCount;
	//nn6 compatability
	vSpan = document.getElementById("PageCount")
	vSpan.innerHTML = nPageCount;
	OnLoad();
}

function setPagingMove(command)
{
	document.frmNavbar.rsPagingMove.value = command;
}

function validatePageNo()
{
	var pageno;
	pageno   = document.frmNavbar.absolutePage.value;
	if (isNaN(pageno))
	{
		document.frmNavbar.absolutePage.value = curpage;	
		return false;
	}
	else if (pageno != Math.round(pageno))
 	{
		document.frmNavbar.absolutePage.value = curpage;
		return false;
	}
	else if (pageno <= 0 || pageno > maxpages)
	{
		document.frmNavbar.absolutePage.value = curpage;
		return false;
	}
	else
		return true;
}

function frmNavbarSubmit()
{
	var bValidPageNo;
	bValidPageNo = validatePageNo();

	// ### DO A REFRESH IF THERE ARE NO CURRENT RECORDS
	if (maxpages <= 0)
	{
		setPagingMove("<%=SC_REQUERY%>");
		return true;
	}

	if (bValidPageNo && document.frmNavbar.absolutePage.value != curpage)
		setPagingMove("jump_absolute");
	szPagingMove = document.frmNavbar.rsPagingMove.value;
	if (szPagingMove == "first" || szPagingMove == "previous")
	{
		oImage = frmNavbar.all.item("first");
		if (oImage.src.search(/-disabled/) > 0)
		{
			return false;
		}
	}
	if (szPagingMove == "last" || szPagingMove == "next")
	{
		oImage = frmNavbar.all.item("last");
		if (oImage.src.search(/-disabled/) > 0)
		{
			return false;
		}
	}
	return bValidPageNo;
}

function DrawUpButton()
{
	oImage = event.srcElement;
	if (oImage.src.search(/-down/) > 0)
	{
		oImage.src = oImage.src.replace(/-down/, "-up");
	}
	if (oImage.src.search(/-color/) > 0)
	{
		oImage.src = oImage.src.replace(/-color/, "-bw");
	}
}

function OnMouseUp()
{
	DrawUpButton();
}

function OnMouseOut()
{
	DrawUpButton();
}

function OnMouseDown()
{
	oImage = event.srcElement;
	if (oImage.src.search(/-up/) > 0)
	{
		oImage.src = oImage.src.replace(/-up/, "-down");
	}
}

function OnMouseOver()
{
	oImage = event.srcElement;
	if (oImage.src.search(/-bw/) > 0)
	{
		oImage.src = oImage.src.replace(/-bw/, "-color");
	}
}

function DisableImage(szImageName)
{
	oImage = frmNavbar.all.item(szImageName);
	oImage.src = oImage.src.replace(/-up/, "-disabled");
}

function EnableImage(szImageName)
{
	oImage = frmNavbar.all.item(szImageName);
	oImage.src = oImage.src.replace(/-disabled/, "-up");
}

function OnLoad()
{
	if (curpage == 1) 
	{
		DisableImage("first");
		DisableImage("previous");
	}
	else
	{
		EnableImage("first");
		EnableImage("previous");
	}
	if (curpage >= maxpages)
	{
		DisableImage("last");
		DisableImage("next");
	}
	else
	{
		EnableImage("last");
		EnableImage("next");
	}
}

</SCRIPT>
<TABLE =100% CELLSPACING="0" CELLPADDING="1" BORDER="0">
<TR>
<FORM <%= "ACTION=""" & Request.ServerVariables("PATH_INFO") & stQueryString & """" %> METHOD="GET" NAME="frmNavbar" OnSubmit="return frmNavbarSubmit()">
<TD align="left" BGCOLOR=<%=Session("H2BhColor")%>></TD>
<TD BGCOLOR=<%=Session("H2BhColor")%>><input type=image name="first" ALT="First Page" src=images/first-up.gif border=0 onclick="javascript:setPagingMove(this.name)" onmousedown="OnMouseDown()" onmouseout="OnMouseOut()" onmouseup="OnMouseUp()"></TD>
<TD BGCOLOR=<%=Session("H2BhColor")%>><input type=image name="previous" ALT="Previous Page" src=images/previous-up.gif border=0 onclick="javascript:setPagingMove(this.name)" onmousedown="OnMouseDown()" onmouseout="OnMouseOut()" onmouseup="OnMouseUp()"></TD>
		<TD width=10></TD>
				<TD align=right BGCOLOR=<%=Session("H2BhColor")%>><input type=text
				name=absolutePage value=<%=absolutePage%> size=3></TD>
				<TD align=left NOWRAP><%=SC_OF & " "%> 
<SPAN ID="PageCount">
<%=pageCount%>
</SPAN>
</TD>
				<TD width=10></TD>

<TD BGCOLOR=<%=Session("H2BhColor")%>><input type=image name="next" ALT="Next Page" src=images/next-up.gif border=0 onclick="javascript:setPagingMove(this.name)" onmousedown="OnMouseDown()" onmouseout="OnMouseOut()" onmouseup="OnMouseUp()"></TD>
<TD BGCOLOR=<%=Session("H2BhColor")%>><input type=image name="last" ALT="Last Page" src=images/last-up.gif border=0 onclick="javascript:setPagingMove(this.name)" onmousedown="OnMouseDown()" onmouseout="OnMouseOut()" onmouseup="OnMouseUp()"></TD>
<TD align=right BGCOLOR=<%=Session("H2BhColor")%> NOWRAP width=30><input type=image name=<%=SC_REQUERY%> ALT="Refresh" src=images/ie-refresh-bw-up.gif border=0 onclick="javascript:setPagingMove(this.name)" onmousedown="OnMouseDown()" onmouseout="OnMouseOut()" onmouseup="OnMouseUp()" onmouseover="OnMouseOver()"></TD>
		<input type=hidden name="rsPagingMove" value="">
</FORM>		
</TR>
</TABLE>
<SCRIPT LANGUAGE="JavaScript">
OnLoad();
</SCRIPT>

<%
End Function
%>
