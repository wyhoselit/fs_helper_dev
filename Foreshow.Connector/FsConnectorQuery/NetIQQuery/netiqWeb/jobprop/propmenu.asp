<!-- #include File="../Resources.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../CachedRecordset.inc" -->
<!-- #include File="../GenericFunctions.inc" -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
CheckLoginStatusFromWizardFrame()
bUnix = isUnixKS(Session("jobprop_ksstatus"))
nMCVersionCnt = Session("jobprop_nMCVersionCount")
nCurrentVersID = Session("jobprop_nCurrentVersID")
nMCVersionBits = Session("jobprop_nMCVersionBits")
szVersionStr1 = SC_VERSIONSTR
szVersionStr2 = SC_VERSIONSTR
if nMCVersionCnt = 1 then
	if bUnix then
		if nMCVersionBits = UXMC_VERSION1 then
			szVersionStr1 = szVersionStr1 & " 1"
		else
			szVersionStr1 = szVersionStr1 & " 6"
		end if
	else
		if nMCVersionBits = NTMC_VERSION1 then
			szVersionStr1 = szVersionStr1 & " 3"
		else
			szVersionStr1 = szVersionStr1 & " 6"
		end if
	end if
else
	if bUnix then
		if nCurrentVersID = UXMC_VERSION1 then
			szVersionStr1 = szVersionStr1 & " 1"
			szVersionStr2 = szVersionStr2 & " 6"
		else
			szVersionStr1 = szVersionStr1 & " 6"
			szVersionStr2 = szVersionStr2 & " 1"
		end if
	else
		if nCurrentVersID = NTMC_VERSION1 then
			szVersionStr1 = szVersionStr1 & " 3"
			szVersionStr2 = szVersionStr2 & " 6"
		else
			szVersionStr1 = szVersionStr1 & " 6"
			szVersionStr2 = szVersionStr2 & " 3"
		end if
	end if
end if
	
%>
<HTML>
<HEAD>
<META NAME="GENERATOR" Content="Microsoft Visual Studio 6.0">
<TITLE></TITLE>

</HEAD>
<BODY bgColor=orange>
<script language=JavaScript>
var bUnixKS = <%=LCase(CStr(bUnix))%>;
var g_defaultPage = "parameters";
var g_curPage = g_defaultPage;
function GotoProperties(page)
{
//alert("gotoprop - " + page);
if (page != g_curPage)
{

	if (g_curPage == "parameters")
	{
		if (parent.proppage.LeavePage())
		{
			parent.proppage.document.getElementById("submitAction").value = page;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "advconf")
	{
		if (parent.proppage.LeavePage())
		{
			parent.proppage.document.getElementById("submitAction").value = page;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "actions")
	{
		if (parent.proppage.LeavePage())
		{
			parent.proppage.document.getElementById("submitAction").value = page;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}

	if (g_curPage == "scheduleframe")
	{
		if (parent.proppage.schedContent.LeavePage())
		{
			parent.proppage.schedContent.document.getElementById("submitAction").value = page;
			parent.proppage.schedContent.document.form1.submit();
//alert("1");					
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "matchingframe")
	{
	//GotoCurrentPage(page);
		if (parent.proppage.LeavePage())
		{
			parent.proppage.document.getElementById("submitAction").value = page;
			parent.proppage.document.form1.submit();
		}
		else
			SetMenuColor();
	
	}
	
}
//alert(page);
//return true;
//return false;
}

function GotoCurrentPage(page)
{
//alert("here");	
//alert("GotoCurrentPage=" + page);	
if (page == "finished")
{
	parent.parent.document.form1.submit();
}
//alert("jobprop_" + g_curPage + ".asp");	
else if (page == "previous")
{
	parent.parent.document.form1.submit();
}
else
{
	g_curPage = page;	
	SetMenuColor();
	parent.proppage.location.replace(new String("jobprop_" + g_curPage + ".asp"));
}
//alert("jobprop_" + g_curPage + ".asp");	
}


function SwitchVersions(nVersion)
{	
	var bRetVal = false;
	var bHasAdvConf = true;
	var szVersion = nVersion.toString();
//alert("switchversions - " + nVersion);

	if (nVersion==2 && bUnixKS)
		bHasAdvConf = false;
		
	if (g_curPage == "parameters")
	{
		if (parent.proppage.LeavePage())
		{
			bRetVal = true;
			parent.proppage.document.getElementById("submitAction").value = g_curPage;
			parent.proppage.document.getElementById("switchVersion").value = szVersion;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "advconf")
	{
		if (parent.proppage.LeavePage())
		{
			bRetVal = true;
			if (bHasAdvConf)
				parent.proppage.document.getElementById("submitAction").value = g_curPage;
			else
				parent.proppage.document.getElementById("submitAction").value = g_defaultPage;
			parent.proppage.document.getElementById("switchVersion").value = szVersion;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "actions")
	{
		if (parent.proppage.LeavePage())
		{
			bRetVal = true;
			parent.proppage.document.getElementById("submitAction").value = g_curPage;
			parent.proppage.document.getElementById("switchVersion").value = szVersion;
			parent.proppage.document.form1.submit();
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}

	if (g_curPage == "scheduleframe")
	{
		if (parent.proppage.schedContent.LeavePage())
		{
			bRetVal = true;
			parent.proppage.schedContent.document.getElementById("submitAction").value = g_curPage;
			parent.proppage.schedContent.document.getElementById("switchVersion").value = szVersion;
			parent.proppage.schedContent.document.form1.submit();
//alert("1");					
			//GotoCurrentPage(page);
		}
		else
			SetMenuColor();
	}
	if (g_curPage == "matchingframe")
	{
	//GotoCurrentPage(page);
		if (parent.proppage.LeavePage())
		{
			bRetVal = true;
			parent.proppage.document.getElementById("submitAction").value = g_curPage;
			parent.proppage.document.getElementById("switchVersion").value = szVersion;
			parent.proppage.document.form1.submit();
		}
		else
			SetMenuColor();
	
	}
	if (bRetVal && !bHasAdvConf)
		document.getElementById("span_advconf").style.display = "none";
	else
		document.getElementById("span_advconf").style.display = "inline";
	return bRetVal;
}

function SetMenuColor()
{
//alert(document.getElementById("a1").id);
//return false;
document.getElementById("scheduleframe").style.color = "black";
document.getElementById("parameters").style.color = "black";
document.getElementById("actions").style.color = "black";
document.getElementById("matchingframe").style.color = "black";
<%if not (bUnix and nCurrentVersID=UXMC_VERSION1) then%>
	document.getElementById("advconf").style.color = "black";
<%end if%>
document.getElementById(g_curPage).style.color = "white";
}
</script>

<form id=form1 name=form1>

<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0" BGCOLOR="#1478EB">
<TR>
<TD BGCOLOR=orange HEIGHT="20" VALIGN="MIDDLE" ALIGN="LEFT" NOWRAP="" COLSPAN="2">
<B>
<A id="scheduleframe" STYLE="color:black;text-decoration:none;" onclick="JavaScript:GotoProperties('scheduleframe');" href="#" onmouseover="this.style.color='white';" onmouseout="javascript:SetMenuColor();"><%=SC_SCHEDULE%></A>&nbsp;

<FONT COLOR=black>|</FONT>
<A id="parameters" STYLE="color:black;text-decoration:none;" onclick="JavaScript:GotoProperties('parameters');" href="#" onmouseover="this.style.color='white';" onmouseout="javascript:SetMenuColor();"><%=SC_VALUES%></A>&nbsp;
<FONT COLOR=black>|</FONT>
<A id="actions" STYLE="color:black;text-decoration:none;" onclick="JavaScript:GotoProperties('actions');" href="#" onmouseover="this.style.color='white';" onmouseout="javascript:SetMenuColor();"><%=SC_ACTION%></A>&nbsp;
<FONT COLOR=black>|</FONT>
<A id="matchingframe" STYLE="color:black;text-decoration:none;" onclick="JavaScript:GotoProperties('matchingframe');" href="#" onmouseover="this.style.color='white';" onmouseout="javascript:SetMenuColor();"><%=SC_OBJECTS%></A>&nbsp;
<%if not (bUnix and nCurrentVersID=UXMC_VERSION1) then%>
<span id=span_advconf>
<FONT COLOR=black>|</FONT>
<A id="advconf" STYLE="color:black;text-decoration:none;" onclick="JavaScript:GotoProperties('advconf');" href="#" onmouseover="this.style.color='white';" onmouseout="javascript:SetMenuColor();"><%=SC_ADVANCED%></A>&nbsp;
</span>
<%end if%>
</B>
</TD>
</TR>
</TABLE>
<P>&nbsp;</P>
</form>
</BODY>
<script language=JavaScript>
//GotoCurrentPage("parameters");
SetMenuColor();
</script>
</HTML>
