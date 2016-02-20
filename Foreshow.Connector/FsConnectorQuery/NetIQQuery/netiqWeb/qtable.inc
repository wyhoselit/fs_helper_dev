<%
Function CreateQTable(szQuery, szPrimaryIndex)
%>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<DIV ID=divOutput></DIV>
&nbsp
<XML ID=xmlData></XML>
<SCRIPT LANGUAGE="JavaScript">

var theCols;
var theRows;
var theCheckedArray;

theCheckedArray = new Array();

kSort = new Array(0, 1);	// Sort instructions: Number of the sort column, 
							// initialized with 0 (i.e. first column) and
							// sort direction initialized with 1 (i.e. "up";
							// we then use -1 for "down")

kSort[0] = 1;

theColumn = new Array();	// Container for sorting of filtered rows: The
							// first element is reserved for the row value 
							// to be sorted, the second element contains the 
							// row index as defined originally in the array 
							// "theRows". By this, we have only to sort and
							// filter this container and can continue 
							// accessing the original values of the array
							// "theRows" in order to display them in the 
							// table.


//ENG193508 [Diwakar]: Encrypt string
function xor_str(to_enc)
{
	var xor_key=6
	var the_res="";//the result will be here
	for(i=0;i<to_enc.length;++i)
	{
		the_res+=String.fromCharCode(xor_key^to_enc.charCodeAt(i));
	}
	return the_res;
}

function onLoad() {
// this is path specific
	
	szQuery = "<%=szQuery%>";
	szQuery = xor_str(szQuery);
	szQuery = escape(szQuery);
	szQuery = szQuery.replace("+","%2B");
	szRequest = "../xmlrecordset.asp"
	//szRequest += "?query=" + "<%=Server.URLENCODE(szQuery)%>"
	szRequest += "?query=" + szQuery;
	xmlData.async = false;
	xmlData.src = szRequest
	var objXMLDOMNodeList = xmlData.getElementsByTagName("s:AttributeType")
	theCols = new Array();
	var objXMLDOMNode;
	var objXMLDOMNodeMap;
	var objXMLDOMNodeAttributeTypeAttribute;

	theCols[0] = new Array("", "checkbox");
	var nPrimaryIndexIndex;
	for (i = 0; i < objXMLDOMNodeList.length; i++)
	{
		objXMLDOMNodeAttributeType = objXMLDOMNodeList.nextNode();
		objXMLDOMNodeMap = objXMLDOMNodeAttributeType.attributes
		objXMLDOMNodeAttributeTypeAttribute = objXMLDOMNodeMap.getNamedItem("name");
		colName = objXMLDOMNodeAttributeTypeAttribute.nodeValue;
		objXMLDOMNodeDataType = objXMLDOMNodeAttributeType.selectSingleNode("s:datatype")
		objXMLDOMNodeMap = objXMLDOMNodeDataType.attributes
		objXMLDOMNodeDataTypeAttribute = objXMLDOMNodeMap.getNamedItem("dt:type")
		colType = objXMLDOMNodeDataTypeAttribute.nodeValue;
		theCols[i + 1] = new Array(colName, colType)
		if (colName == "<%=szPrimaryIndex%>")
		{
			nPrimaryIndexIndex = i;
		}
	}

//	var szTemp = "";
//	for (i = 0; i < theCols.length; i++)
//	{
//		szTemp = szTemp + theCols[i][0] + " " + theCols[i][1] + "\n";
//	}
//	alert(szTemp);

	theRows = new Array();
	var objXMLDOMNodeList = xmlData.getElementsByTagName("z:row")
	for (i = 0; i < objXMLDOMNodeList.length; i++)
	{
		objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
		objXMLDOMNodeMap = objXMLDOMNodeRow.attributes; 
		theRows[i] = new Array();
		for (j = 0; j < theCols.length; j++)
		{
			if (j == 0) 
			{
				szCheckboxName = "c"+objXMLDOMNodeMap.getNamedItem(theCols[nPrimaryIndexIndex+1][0]).nodeValue;
				theRows[i][j] = "<INPUT TYPE=checkbox id=" + i + " name=" + szCheckboxName + " onPropertyChange=\"JavaScript:OnPropertyChange(this);\">";
				j++;
			}
			objXMLDOMNodeRowAttribute = objXMLDOMNodeMap.getNamedItem(theCols[j][0]);
			if (objXMLDOMNodeRowAttribute == null) 
			{
				theRows[i][j] = "null";
			}
			else
			{
				theRows[i][j] = objXMLDOMNodeRowAttribute.nodeValue;
			}
		}
	}

	for (var i=0; i < theRows.length; i++) { // Initializing the Container
		theColumn[i] = new Array(0,i);
	}


//	var szTemp = "";
//	for (i = 0; i < theRows.length; i++)
//	{
//		for (j = 0; j < theRows[i].length; j++)
//		{
//			szTemp = szTemp + theRows[i][j] + " ";
//		}
//		szTemp = szTemp + "\n";
//	}
//	alert(szTemp);

	refreshTable();
}

function refreshTable()
{
	szTable = tabStart + refreshHeader() + refreshTabRows() + tabEnd;
	divOutput.innerHTML = szTable;
	CheckTheBoxes();
}

function refreshHeader()
{
	var str = ""
	str += "<tr>";
	for (k = 0; k < theCols.length; k++)
	{
		szSpace = "";
		if (theCols[k][0].length == 0)
		{
			szSpace = "&nbsp";
		}	
// this is path specific
		szSortGif = (kSort[0] == k) ? ((kSort[1]==-1) ? "<img src=\"../images/up.gif\" border=0>" : "<img src=\"../images/down.gif\" border=0>") : "";
		str += "<td class=\"TableHeader\"><a class=\"header\" href=\"JavaScript:mySort(" + k + ")\">" + theCols[k][0] + szSortGif + "</a>" + szSpace + "</td>";
	}
	str += "</tr>";
	return str;
}

function refreshTabRows()
{
	var currentRows = "";
	for (var k=0; k < theRows.length; k++)
	{
		szRowClass = (k % 2 == 0) ? "TableBodyEven" : "TableBodyOdd";
		theRec = theRows[theColumn[k][1]];
		currentRows += ("\n<tr class=" + szRowClass + ">");
		for (l=0; l < theCols.length; l++)
		{
			var currentValue = theRec[l] == "" ? "&nbsp;" : theRec[l];
			var theCell = "<td NOWRAP";
			if (theCols[l][1]==0) theCell += (" align=center>"+((theRec[l])?"<img src='check.gif'>":"&nbsp;"));
			else if (theCols[l][1]<=2) theCell += (" align=right>"+currentValue); 
			else if (theCols[l][1]==3) theCell += (" align=center>"+theCols[l][3].split("<option>")[currentValue]); 
			else theCell += (">"+currentValue);
			currentRows += (theCell + "</td>");
		}
		currentRows += "</tr>";
	}
	return currentRows;
}

function mySort(k) {		// This sorts the indexes of the filtered table rows
							// (stored in theColumn[j][1], j=1,2,....) by applying
							// javaScript's sort method to the row values 
							// (stored in theColumn[j][0], j=1,2,....). The above 
							// compare function ensures the right values are sorted. 
	if (kSort[0] == k) {	// Same row to be sorted so the sort direcrion toggles.
		kSort[1] = -kSort[1];
	}
	else {
		kSort[0] = k;		// New row to be sorted so kSort[0] is updated and 
		kSort[1] = 1;		// the sort direcrion is set to "up".
	}
/* Determining the sort value depending on the sort column's data type and storing it to theColumn[j][0], j=1,2,...: */
	var dataType = theCols[k][1]; 
// datatype is either "string" or "int"
	for (var j=0; j < theColumn.length; j++) { 
		var x = theRows[theColumn[j][1]][k];
// true/false
		if (dataType == 0) {
			theColumn[j][0] = (x) ? 1 : 0;
		}
// 1 = int or float
// 3 = hyperlink
//		else if (dataType == 1 || dataType == 3) {
		else if (dataType == "int") {
			theColumn[j][0] = eval(x);
		}
// 2 = date
		else if (dataType == 2) {
			if (x != "") theColumn[j][0] = x.split("/")[2]*10000 + x.split("/")[0]*100 + eval(x.split("/")[1]);
			else theColumn[j][0] = 0;
		}
// other = string
		else {
			theColumn[j][0] = innerText(x).toUpperCase();
		}
	}
	theColumn = theColumn.sort(compare); // This performes the sort
	refreshTable();
}

function compare(a, b) {	// Needed for javaScript's sort method
							// that is used by the following function 
							// "mySort" (see last statement). The sort
							// direction is defined by kSort[1] that toggles
							// between -1 and +1.  
     if (a[0] < b[0]) return -kSort[1];
     if (a[0] > b[0]) return kSort[1];
     return 0;
}

function innerText(str) {	// Eliminating HTML-tags from text to 
							// be filtered or sorted
	while (str.indexOf("<") != -1) {
		a = str.indexOf("<");
		b = str.indexOf(">");
		str = str.substring(0,a) + str.substring(b+1,str.length);
	}
	return(str);
}

function OnPropertyChange(srcElement)
{
	//NN6 compatability
	//srcElement = window.event.srcElement;
	theCheckedArray[srcElement.id] = srcElement.checked ? srcElement.name : null;
}

function CheckTheBoxes()
{	
	for(i = 0; i < theCheckedArray.length; i++)
	{
		theItem = theCheckedArray[i];
		if (typeof(theItem) == "string") 
		{
			oCheckbox = eval(theItem);	
			oCheckbox.checked = true;
		}
	}
}


var tabStart = "<table class=\"SmallTable\" > \n";
var tabEnd = "</table>"

onLoad();

</SCRIPT>

<%
End Function
%>