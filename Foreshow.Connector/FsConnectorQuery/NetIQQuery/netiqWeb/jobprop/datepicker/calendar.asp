<!-- #include File="../../Resources.inc" -->
<!-- #include File="../../netiqole.inc" -->
<!-- #include File="../../adofunctions.inc" -->
<!-- #include File="../../sqlquery.inc" -->
<!-- #include File="../../CachedRecordset.inc" -->
<!-- #include File="../../GenericFunctions.inc" -->
<%
dateFieldID = Request("datefield")
bIsIE = IsIEBrowser()
'Response.Write dateFieldID
%>
<html>
<head>
<title></title>
<link type="text/css" rel="StyleSheet" href="css/datepicker.css">
<script type="text/javascript" src="js/datepicker.js"></script>

</head>
<body onload="javascript:OnLoad();">

<script type="text/javascript">
var szDateInput = "";
var selectedDate;
try
{
	oDoc = window.parent.opener.document;
	

<%if bIsIE then%>
	szDateInput = oDoc.getElementById("<%=dateFieldID%>" + "hidden").value;
<%else%>
	szDateInput = oDoc.getElementById("<%=dateFieldID%>").value;
<%end if%>
}
catch (e) {}
if (szDateInput.length > 0)
{
	if (validateDate(szDateInput))
	{
		szFormattedDate = formatDate(szDateInput);
		selectedDate = new Date(Date.parse(szFormattedDate));
	}
	else
		selectedDate = new Date();	
}
else
{
	selectedDate = new Date();
}	

//alert(selectedDate);
var dp = new DatePicker(selectedDate);
dp.setShowNone(false);
dp.setShowToday(false);
document.body.appendChild(dp.create());
dp.onchange = datePickerChanged;

function validateDate(szDate)
{
	tmpDate = szDate;
	re = /-/g;
	formattedDate = tmpDate.replace(re, "/");

//alert(szDate);
	dateVal = Date.parse(formattedDate);
//alert(dateVal);
//oDate = new Date(dateVal)
	if (isNaN(dateVal))
		return false;
	else	
		return true;
		
}

function formatDate(szDate)
{
	tmpDate = szDate;
	re = /-/g;
	formattedDate = tmpDate.replace(re, "/");
	
	oDate = new Date(formattedDate);
	szFormattedDate = (oDate.getMonth() + 1) + "/";
	szFormattedDate += oDate.getDate() + "/";
	
	//need to handle 2 digit years since javascript
	//Date constructor will interpret 12/31/03
	//as 12/31/1903
	szYear = parseYearString(szDate);
	//szFormattedDate += oDate.getFullYear();
	szFormattedDate += szYear;

	return szFormattedDate;		
}

//this will always return a 4-digit year
function parseYearString(szDate)
{
	szTmpDate = szDate;
	szYear = "";
	nYear = 0;
	for (i = szDate.length - 1; i >= 0; i--)
	{
		ch = szTmpDate.charAt(i);
		val = parseInt(ch);				
		if (isNaN(val))
			break;
		szYear = val + szYear;
	}

	//handle 2-digit year input	
	nYear = parseInt(szYear);
	if (nYear < 100)
	{
		if  (nYear < 70)		
			nYear = nYear + 2000;		
		else
			nYear = nYear + 1900;		
	}	
	return nYear.toString();
}

function OnSubmit()
{
//alert("submit");
	try
	{
//		oDocument = window.frames[0].document;
//		document.form1.selectedObjects.value = oDocument.form1.selectedObjects.value;
		szDate = toMMDDYY(dp.getDate());
		szDateField = document.getElementById("dateFieldID").value;
//parent.opener.document.getElementById(szDateField).value = szDate;
parent.opener.window.updateDateField(szDateField,szDate);
	}
	catch (e)
	{
	}
	//alert(1);
	//CloseGlobalWindows();
	//alert(1);
	parent.close();
	self.close();
	return true;
}

function datePickerChanged()
{
	szDate = toMMDDYY(dp.getDate());
	
	
//alert(szDate);
	//update the date field
	try
	{
	}
	catch(e)
	{
	}

}
function toMMDDYY(d)
{
  var szDate;
  //alert(d);
  szDate = (d.getMonth() + 1) + "/";
  szDate += d.getDate() + "/";
  szDate += d.getFullYear();
  return(szDate);
}

function OnCancel()
{
	CloseGlobalWindows();
	self.close();
}

function EnableAndDisableButtons()
{
//alert("buttons");
	parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>";
	parent.frame2.document.form1.DoneButton.disabled = false;
}

function OnButtonBarLoad()
{
	EnableAndDisableButtons();
}

function OnLoad()
{
//alert("onload");
	EnableAndDisableButtons();
	//SetDefaults();
}
</script>

<form id=form1 name=form1>
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="dateFieldID" id="dateFieldID" value="<%=dateFieldID%>">

</form>
</body>
</html>
