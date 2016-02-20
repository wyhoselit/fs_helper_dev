var g_newWindow = null
var g_newWindow2 = null

function changeURL(goURL) 
{
	if(goURL.indexOf("?") < 0)
		goURL = goURL + "?Stamp=" + ((new Date()).getTime());
	else
	goURL = goURL + "&Stamp=" + ((new Date()).getTime());
	return goURL;
}

function openPopupWindow (theURL, winName, features) 
{
	theURL=changeURL(theURL); 
	features+=",top=50,left=50"
	CloseGlobalWindows();
	g_newWindow = window.open(theURL,winName,features);
	try
	{
		if (g_newWindow != null)
		{
			g_newWindow.focus();
		}
	}
	catch (e)
	{
	}
}

function openPopupWindow2 (theURL, winName, features)
{
	theURL=changeURL(theURL); 
	features+=",top=50,left=50"
	CloseGlobalWindows2();
	g_newWindow2 = window.open(theURL,winName,features);
	try
	{
		if (g_newWindow2 != null)
		{
			g_newWindow2.focus();
		}
	}
	catch (e)
	{
	}
}

function CloseGlobalWindows()
{
	try
	{
	if (g_newWindow)
	{
		g_newWindow.close();
		g_newWindow = null;
	}
	CloseGlobalWindows2();
	}
	catch (e)
	{
	}
}

function CloseGlobalWindows2()
{
	if (g_newWindow2)
	{
		g_newWindow2.close();
		g_newWindow2 = null;
	}
}

function Computers(szComputer)
{
	window.top.topwindow.SwitchColors("computers");
//	window.top.bottom.location = "ComputerDetailsFrame.asp?computerName="+szComputer;
	window.top.bottom.location.replace(new String("ComputerDetailsFrame.asp?computerName="+szComputer));
}

function Events(nEventID)
{
	window.top.topwindow.SwitchColors("events");
//	window.top.bottom.location = "ChildrenEventFrame.asp?ParentEventID="+nEventID
	window.top.bottom.location.replace( new String("ChildrenEventFrame.asp?ParentEventID="+nEventID));
}

function Jobs(nJobID)
{
	window.top.topwindow.SwitchColors("jobs");
//	window.top.bottom.location = "ChildrenJobFrame.asp?ChildJobID=" + nJobID;
	window.top.bottom.location.replace(new String("ChildrenJobFrame.asp?ChildJobID=" + nJobID));
}

function ParentJobs(nJobID)
{
	window.top.topwindow.SwitchColors("jobs");
//	window.top.bottom.location = "ChildrenJobFrame.asp?ParentJobID=" + nJobID;
	window.top.bottom.location.replace(new String("ChildrenJobFrame.asp?ParentJobID=" + nJobID));
}

function JobsPage()
{
	window.top.topwindow.jobs();
}

function EventsPage()
{
	window.top.topwindow.events();
//	window.top.topwindow.SwitchColors("events");
//	window.location = "ParentEventList.asp";
//	window.navigate("ParentEventList.asp");
}

function GenASPQuery(mode, szRequest, nID)
{
	if (mode == 3)
	{
		szRequest += "&CountName=EventCount";
	}
	else // 4
	{
		szRequest += "&CountName=JobCount";	
	}
//alert(window.name);
	if (window.name == "bottom")
	{
		window.top.ProcessExistQuery(1, mode, szRequest, "", "", nID);
	}
	else if (window.name == "EventDetailsFrame" || window.name == "EventDetailsFrame")
		window.top.ProcessExistQuery(3, mode, szRequest, "", "", nID);			
	else // called from EventListFrame or JobListFrame
		window.top.ProcessExistQuery(2, mode, szRequest, "", "", nID);			
}

function GetXMLDocument(szRequest)
{
	oXMLDOMDocument.async = false;
	oXMLDOMDocument.src = szRequest;
}

function GetJobExists(nJobID)
{
	var szRequest;
	szRequest = "JobExists.asp?JobID="+nJobID;
	
	//code fork
	if (IsIE())
	{
		GetXMLDocument(szRequest);
		var objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName("z:row")
		objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
		objXMLDOMNodeMap = objXMLDOMNodeRow.attributes;
		nValue = objXMLDOMNodeMap.getNamedItem("JobCount").value;
		return nValue;
	}
	else
	{
		GenASPQuery(4, szRequest, nJobID);
		return 0;

	}
	
}

function GetEventExists(nEventID)
{
	var szRequest;
	szRequest = "EventExists.asp?EventID="+nEventID;

	//code fork
	if (IsIE())
	{
		GetXMLDocument(szRequest);
		var objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName("z:row")
		objXMLDOMNodeRow = objXMLDOMNodeList.nextNode();
		objXMLDOMNodeMap = objXMLDOMNodeRow.attributes;
		nValue = objXMLDOMNodeMap.getNamedItem("EventCount").value;
		return nValue;
	}
	else
	{
		GenASPQuery(3, szRequest, nEventID);
		return 0;
	}
}

// if the argument is null, logout
function CheckDialogReturnValue(retVal)
{
	if (typeof(retVal) != "string")
	{
		return;
	}
	if (retVal != "logout")
	{
		return;
	}
	window.top.opener.parent.location = new String("Login.asp");
	window.top.close()
}

function CreateCleanURL(szURL)
{
	szLocation = szURL.toString();
	szLocation = szLocation.replace(/#.*/, "");
//	szLocation = szLocation.replace(/\?.*/, "");
	return szLocation;
}

function IsIE()
{
	var szUserAgent = window.navigator.userAgent;
	var isIE = (szUserAgent.indexOf("MSIE") > 0);
	return isIE;
}


function trim(argvalue) {
  var tmpstr = ltrim(argvalue);

  return rtrim(tmpstr);

}
function ltrim(argvalue) {

  while (1) {
    if (argvalue.substring(0, 1) != " ")
      break;
    argvalue = argvalue.substring(1, argvalue.length);
  }

  return argvalue;
}
function rtrim(argvalue) {

  while (1) {
    if (argvalue.substring(argvalue.length - 1, argvalue.length) != " ")
      break;
    argvalue = argvalue.substring(0, argvalue.length - 1);
  }

  return argvalue;
}