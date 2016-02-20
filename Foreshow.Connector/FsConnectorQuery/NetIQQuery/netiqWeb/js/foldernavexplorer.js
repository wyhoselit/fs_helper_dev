/*
 ______________________________________________________
/¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯\
|           Folder Navigation 2.0 by EAE               |
|                                                      |
|   Based on a cross browser outline sample found      |
|   at 'www.webreference.com/dhtml'                    |
|                                                      |
|   Feel free to copy, use and change this script as   |
|   long as this part remains unchanged.               |
|                                                      |
|   If you have any questions and or comments please   |
|   E-mail me 'eae@eae.net'. If you're looking for     |
|   more JavaScripts etc, please check out my webpage  |
|                 'www.eae.net/weebfx'                 |
|                                                      |
|              Last Updated: 17 July 1998              |
\______________________________________________________/
 ¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯¯
*/

// Localizable strings:
var SC_EXPAND = "Expand";
var SC_COLLAPSE = "Collapse"
document.onmouseover = mOver ;
document.onmouseout = mOut ;

function mOver() {

//	var eSrc = window.event.srcElement ;
//	if (eSrc.className == "item") {
//		window.event.srcElement.className = "highlight";
//	}
}

function mOut() {
//	var eSrc = window.event.srcElement ;
//	if (eSrc.className == "highlight") {
//		window.event.srcElement.className = "item";
//	}
}


var bV=parseInt(navigator.appVersion);
NS4=(document.layers) ? true : false;
IE4=((document.all)&&(bV>=4))?true:false;
//ver4 = (NS4 || IE4) ? true : false;
var g_W3C = (NS4 || IE4) ? false : true;
var g_W3C = true;
isExpanded = false;

function getIndex($1) {
	ind = null;
	for (i=0; i<document.layers.length; i++) {
		whichEl = document.layers[i];
		if (whichEl.id == $1) {
			ind = i;
			break;
		}
	}
	return ind;
}

function arrange() {
	nextY = document.layers[firstInd].pageY + document.layers[firstInd].document.height;
	for (i=firstInd+1; i<document.layers.length; i++) {
		whichEl = document.layers[i];
		if (whichEl.visibility != "hide") {
			whichEl.pageY = nextY;
			nextY += whichEl.document.height;
		}
	}
}

function FolderInit(){
	if (NS4) {
	firstEl = "mParent";
	firstInd = getIndex(firstEl);
	showAll();
		for (i=0; i<document.layers.length; i++) {
			whichEl = document.layers[i];
			if (whichEl.id.indexOf("Child") != -1) whichEl.visibility = "hide";
		}
		arrange();
	}
	else if(g_W3C)
	{
		tempColl = document.getElementsByTagName("div");
		
		for (i=0; i<tempColl.length; i++) {
			if (tempColl[i].className == "child") tempColl[i].style.display = "none";
		}
	}
	else {
	
		//tempColl = document.all.tags("DIV");
		tempColl = document.getElementsByTagName("DIV");
		for (i=0; i<tempColl.length; i++) {
			if (tempColl(i).className == "child") tempColl(i).style.display = "none";
		}
	}
//	FolderExpand('m1', 'top');
}


function FolderExpand($1,$2) {
	//if (!ver4) return;
	if(g_W3C) { ExpandW3C($1,$2) }
	else if (IE4) { ExpandW3C($1,$2) } 
	else { ExpandNS($1,$2) }
}
function ExpandW3C($1,$2) {
	var ExpandTree;
	ExpandTree = null;
	colExpanda = eval("document.getElementsByName(\"" + $1 + "a" + "\")");
	Expanda = colExpanda[0];
//alert("name=" + Expanda.name);
	Expanda.blur()
	
ExpandChild = eval("document.getElementById(\"" + $1 + "Child" + "\")");
//alert("CHILDid: " + ExpandChild.id);
        if ($2 != "top") { 
		colExpandTree = eval("document.getElementsByName(\"" + $1 + "Tree" + "\")");
		ExpandTree = colExpandTree[0];
		
		colExpandFolder = eval("document.getElementsByName(\"" + $1 + "Folder" + "\")");
		ExpandFolder = colExpandFolder[0];
//alert("TREEid: " + ExpandTree.name);
//alert("FOLDERid: " + ExpandFolder.name);
	}



	if (ExpandChild.style.display == "none") {
		ExpandChild.style.display = "block";
                if ($2 != "top") { 
                	if ($2 == "last") { 
			   ExpandTree.src = "images/tree/Lminus.gif"; 
			}
			else { ExpandTree.src = "images/tree/Tminus.gif"; }
			ExpandFolder.src = "images/tree/openfoldericon.gif";	
		}
		else 
		{ 
			try
			{
				mTree = document.getElementsByName("mTree")[0];
				mTree.src = "images/tree/topopen.gif"; 
			}
			catch (e)
			{
			}
		}
		if (ExpandTree != null)
		{
			ExpandTree.alt = SC_COLLAPSE;
		}
	}
	else {

		ExpandChild.style.display = "none";
                if ($2 != "top") { 
	                if ($2 == "last") { ExpandTree.src = "images/tree/Lplus.gif"; }
			else { ExpandTree.src = "images/tree/Tplus.gif"; }
			ExpandFolder.src = "images/tree/foldericon.gif";
		}
		else 
		{ 
			try
			{
				mTree = document.getElementsByName("mTree")[0];
				mTree.src = "images/tree/topopen.gif"; 
			}
			catch (e)
			{
			}
		}
//		alert(SC_EXPAND);
		if (ExpandTree != null)
		{
			ExpandTree.alt = SC_EXPAND;
		}
	}
}

function ExpandIE($1,$2) {
	var ExpandTree;
	ExpandTree = null;
	Expanda = eval($1 + "a");
	Expanda.blur()
	ExpandChild = eval($1 + "Child");
        if ($2 != "top") { 
		ExpandTree = eval($1 + "Tree");
		ExpandFolder = eval($1 + "Folder");

	}



	if (ExpandChild.style.display == "none") {
		ExpandChild.style.display = "block";



                if ($2 != "top") { 
                	if ($2 == "last") { ExpandTree.src = "images/tree/Lminus.gif"; }


			else { ExpandTree.src = "images/tree/Tminus.gif"; }
			ExpandFolder.src = "images/tree/openfoldericon.gif";	
		}
		else { mTree.src = "images/tree/topopen.gif"; }
		if (ExpandTree != null)
		{
			ExpandTree.alt = SC_COLLAPSE;
		}
	}
	else {

		ExpandChild.style.display = "none";



                if ($2 != "top") { 
	                if ($2 == "last") { ExpandTree.src = "images/tree/Lplus.gif"; }
			else { ExpandTree.src = "images/tree/Tplus.gif"; }
			ExpandFolder.src = "images/tree/foldericon.gif";
		}
		else { mTree.src = "images/tree/top.gif"; }
//		alert(SC_EXPAND);
		if (ExpandTree != null)
		{
			ExpandTree.alt = SC_EXPAND;
		}
	}
}
function ExpandNS($1,$2) {
	ExpandChild = eval("document." + $1 + "Child")
        if ($2 != "top") { 
		ExpandTree = eval("document." + $1 + "Parent.document." + $1 + "Tree")
		ExpandFolder = eval("document." + $1 + "Parent.document." + $1 + "Folder")
	}	
	if (ExpandChild.visibility == "hide") {
		ExpandChild.visibility = "show";
                if ($2 != "top") { 
               		if ($2 == "last") { ExpandTree.src = "images/tree/Lminus.gif"; }
			else { ExpandTree.src = "images/tree/Tminus.gif"; }
			ExpandFolder.src = "images/tree/openfoldericon.gif";	
		}
		else { mTree.src = "images/tree/topopen.gif"; }
	}
	else {
		ExpandChild.visibility = "hide";
                if ($2 != "top") { 
               		if ($2 == "last") { ExpandTree.src = "images/tree/Lplus.gif"; }
			else { ExpandTree.src = "images/tree/Tplus.gif"; }
			ExpandFolder.src = "images/tree/foldericon.gif";	
		}
		else { mTree.src = "images/tree/top.gif"; }
	}
	arrange();
}

function showAll() {
	for (i=firstInd; i<document.layers.length; i++) {
		whichEl = document.layers[i];
		whichEl.visibility = "show";
	}
}

function MakeURLUnique(szURL)
{
	var oDate, sDate;
	oDate = new Date();
	sDate = oDate.toUTCString();
	if (szURL.indexOf("date=") > 0)
	{
		return szURL;
	}
	if (szURL.indexOf("?") > 0)
	{
		szURL = szURL + "&";
	}
	else
	{
		szURL = szURL + "?";
	}
	szURL = szURL + "date=" + sDate;
	return szURL;
}

function ShowURL($1)
{
	var oXMLHTTP, oDocument, oDate;
	var szDate, szURL, szReport, szValue;

	oXMLHTTP = new ActiveXObject("Microsoft.XMLHTTP");
	oDocument = new ActiveXObject("MSXML.DOMDocument");
	oDate = new Date();
	szDate = oDate.toUTCString();
//	szURL = "<%=g_szURL%>FileExists.asp?File=" + szReport + "&date=" + szDate;
	szURL = "FileExists.asp?File=" + $1 + "&date=" + szDate;
	oXMLHTTP.Open("GET", szURL, false);
	oXMLHTTP.send();
	oDocument.loadXML(oXMLHTTP.responseText);
	szValue = oDocument.selectSingleNode("VALUE").nodeTypedValue;
	$1 = MakeURLUnique($1);
	if (szValue == "true")
	{
//		window.document.location = $1;
		window.parent.main.document.location = $1;
	}
	else
	{
//		window.document.location = "ReportNotFound.asp";
		window.parent.main.document.location = "ReportNotFound.asp";
	}
}

function ShowURL2($1)
{
	var oXMLHTTP, oDocument, oDate;
	var szDate, szURL, szFile, szFile1, szValue;
	var r;

	oXMLHTTP = new ActiveXObject("Microsoft.XMLHTTP");
	oDocument = new ActiveXObject("MSXML.DOMDocument");
	oDate = new Date();
	szDate = oDate.toUTCString();

	szFile = new String(window.location);
////	r = szFile.search(/[\w|\.]*$/);
//	r = szFile.search(/[^/]*$/);
	szFile = szFile.substr(0,r);
	szURL = "..\\..\\FileExists.asp?File=" + szFile + $1 + "&date=" + szDate;

	oXMLHTTP.Open("GET", szURL, false);
	oXMLHTTP.send();
	oDocument.loadXML(oXMLHTTP.responseText);
	szValue = oDocument.selectSingleNode("VALUE").nodeTypedValue;
	
	$1 = MakeURLUnique($1);
	if (szValue == "true")
	{
		window.document.location = $1;
	}
	else
	{
		window.document.location = "..\\..\\ReportNotFound.asp";
	}
}

with (document) {
	write("<STYLE TYPE='text/css'>");
	if (NS4) {
		write(".parent { color: black; font-size:9pt; line-height:0pt; color:black; text-decoration:none; margin-top: 0px; margin-bottom: 0px; position:absolute; visibility:hidden }");
		write(".child { text-decoration:none; font-size:9pt; line-height:15pt; position:absolute }");
	        write(".item { color: black; text-decoration:none }");
	        write(".highlight { color: blue; text-decoration:none }");
	}
	else {
		write(".parent { font: 12px/13px; Times; text-decoration: none; color: black }");
		write(".child { font:12px/13px Times; display:none }");
//	        write(".item { color: black; text-decoration:none; cursor: hand }");
	        write(".highlight { color: blue; text-decoration:none }");
	        write(".icon { margin-right: 5 }")
	}
	write("</STYLE>");
}

//onload = FolderInit;
