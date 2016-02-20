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

function ExpandAll()
//joe: I think this only works when the tree is only one level deep
//		since only one last Parent node is accounted for
{
//	tempColl = document.all.tags("DIV");
	tempColl = document.getElementsByTagName("DIV");
	lastParent = -1;
	if(g_W3C)
	{
		for (i=tempColl.length-1; i >= 0; i--) 
		{
			if (tempColl[i].className == "parent")
			{
				lastParent = i;
				break;
			}
		}
		
		for (i=0; i<tempColl.length; i++) 
		{	
			if (tempColl[i].className == "parent")
			{ 
	//			tempColl[i].style.display = "block";
				id = tempColl[i].id;
				nPos = tempColl[i].id.indexOf("Parent");
				szFolderName = tempColl[i].id.substr(0, nPos);
	//alert(szFolderName);
				if (i == 0) 
				{
					//this is usually done by onload
				  //FolderExpand(szFolderName, 'top')
				}
				else if(i == lastParent)
				{
					FolderExpand(szFolderName, 'last');
				}
				else
				{								
					FolderExpand(szFolderName);
				}
			}
		}
	}
	else
	{
		for (i=tempColl.length-1; i >= 0; i--) 
		{
			if (tempColl(i).className == "parent")
			{
				lastParent = i;
				break;
			}
		}
		for (i=0; i<tempColl.length; i++) 
		{
			if (tempColl(i).className == "parent")
			{ 
	//			tempColl(i).style.display = "block";
				id = tempColl(i).id;
				nPos = tempColl(i).id.indexOf("Parent");
	//alert(nPos);
				szFolderName = tempColl(i).id.substr(0, nPos);
	//alert(szFolderName);
				if (i == 0) 
				{
				  //FolderExpand(szFolderName, 'top')
				}
				else if(i == lastParent)
				{
					FolderExpand(szFolderName, 'last');
				}
				else
				{
					FolderExpand(szFolderName);
				}
			}
		}
	}
}

function FolderExpand($1,$2) {
//alert($1);
//alert($2);		
	//if (!ver4) return;
	if(g_W3C) { ExpandW3C($1,$2) }
	else if (IE4) { ExpandW3C($1,$2) } 
	else { ExpandNS($1,$2) }
}
function ExpandW3C($1,$2) {
	 var szChildObject, szTreeObject, szFolderObject;
//	Expanda = eval($1 + "a");
//	Expanda.blur()
	szChildObject = "document.getElementById(\"" + $1 + "Child" + "\")";
	szTreeObject = "document.getElementById(\"" + $1 + "Tree" + "\")";
	szFolderObject = "document.getElementById(\"" + $1 + "Folder" + "\")";
	
	ExpandChild = eval(szChildObject)
	if ($2 == "top")
	{  
	}
	ExpandTree = eval(szTreeObject)
	ExpandFolder = eval(szFolderObject)
//alert("id: " + ExpandChild.id);
//alert("id: " + ExpandTree.id);
//alert("id: " + ExpandFolder.id);
	if (ExpandChild.style.display == "none") {
		ExpandChild.style.display = "block";
		if ($2 == "top") {
		       ExpandTree.src = "images/tree/mminus.gif"
		}
                if ($2 != "top") { 
                	if ($2 == "last") { 
			   ExpandTree.src = "images/tree/Lminus.gif"; 
			}
			else { ExpandTree.src = "images/tree/Tminus.gif"; }
			ExpandFolder.src = "images/tree/openfoldericon.gif";	
		}
//		else { mTree.src = "images/tree/topopen.gif"; }
		ExpandTree.alt = SC_COLLAPSE;
	}
	else {

		ExpandChild.style.display = "none";
		if ($2 == "top") {
		       ExpandTree.src = "images/tree/m2plus.gif"
		}
                if ($2 != "top") { 
	                if ($2 == "last") { ExpandTree.src = "images/tree/Lplus.gif"; }
			else { ExpandTree.src = "images/tree/Tplus.gif"; }
			ExpandFolder.src = "images/tree/foldericon.gif";
		}
//		else { mTree.src = "images/tree/top.gif"; }
		ExpandTree.alt = SC_EXPAND;
	}
}

function ExpandIE($1,$2) {
	 var szChildObject, szTreeObject, szFolderObject;
//	Expanda = eval($1 + "a");
//	Expanda.blur()
	szChildObject = "document.all(\"" + $1 + "Child" + "\")";
	szTreeObject = "document.all(\"" + $1 + "Tree" + "\")";
	szFolderObject = "document.all(\"" + $1 + "Folder" + "\")";
	ExpandChild = eval(szChildObject)
	if ($2 == "top")
	{  
	}
	ExpandTree = eval(szTreeObject)
	ExpandFolder = eval(szFolderObject)

	if (ExpandChild.style.display == "none") {
		ExpandChild.style.display = "block";
		if ($2 == "top") {
		       ExpandTree.src = "images/tree/mminus.gif"
		}
                if ($2 != "top") { 
                	if ($2 == "last") { 
			   ExpandTree.src = "images/tree/Lminus.gif"; 
			}
			else { ExpandTree.src = "images/tree/Tminus.gif"; }
			ExpandFolder.src = "images/tree/openfoldericon.gif";	
		}
//		else { mTree.src = "images/tree/topopen.gif"; }
		ExpandTree.alt = SC_COLLAPSE;
	}
	else {

		ExpandChild.style.display = "none";
		if ($2 == "top") {
		       ExpandTree.src = "images/tree/m2plus.gif"
		}
                if ($2 != "top") { 
	                if ($2 == "last") { ExpandTree.src = "images/tree/Lplus.gif"; }
			else { ExpandTree.src = "images/tree/Tplus.gif"; }
			ExpandFolder.src = "images/tree/foldericon.gif";
		}
//		else { mTree.src = "images/tree/top.gif"; }
		ExpandTree.alt = SC_EXPAND;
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
	        write(".item { color: black; text-decoration:none; cursor: hand }");
	        write(".highlight { color: blue; text-decoration:none }");
	        write(".icon { margin-right: 5 }")
	}
	write("</STYLE>");
}

onload = FolderInit;
