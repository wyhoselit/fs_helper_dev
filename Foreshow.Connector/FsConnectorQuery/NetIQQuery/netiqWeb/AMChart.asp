<!--#include File="Resources.inc" -->
<%Response.buffer = true%>
<!--#include File="adofunctions.inc"-->
<!--#include File="sqlquery.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="HelpContext.inc" -->

<%
CheckLoginStatus
Session("MainPage") = "AMChart.asp"
Session("HelpContext") = HELP_GRAPHS

Function FullParseRepositoryKey(ByVal szKeyName,ByVal szLoginServer, ByVal szLoginQDB, ByRef szServer, ByRef szRepository, ByRef nIntegrated)
	Dim nPos, nRightPos
	nPos = InStr(szKeyName, ";") 
	szServer = Left(szKeyName, nPos - 1)
	nRightPos = InStr(nPos + 1, szKeyName, ";")
	szRepository = Mid(szKeyName, nPos + 1, nRightPos - (nPos + 1))
	nIntegrated = Right(szKeyName, Len(szKeyName) - nRightPos)
	If (nIntegrated = "0") Then
	    If(szLoginServer <> szServer) OR (szLoginQDB <> szRepository) Then
		   nIntegrated = "1"
		End If  
	End If
End Function

' returns 0 if the total <= 32 characters, -1 otherwise
Function CheckInitializationString(ByVal s1, ByVal s2, ByVal s3, ByVal s4, ByVal s5)
	Dim nLimit, nSep, nTotal, nRetVal
	nRetVal = 0
	nLimit = 32
	nSep = 4
	nTotal = nSep + Len(s1) + Len(s2) + Len(s3) + Len(s4) + Len(s5)
	if nTotal > nLimit Then
		nRetVal = -1
	End if
'	Response.write "nVal: "& nTotal
'	Response.flush
	CheckInitializationString = nRetVal
End Function

Function ProcessRequests()
	if Len(Request("abort")) > 0 Then
		Response.write SC_INITIALIZATION_STRING_TOO_LONG
		Response.end
	End if
	If Len(Request("CheckInstallation")) > 0 Then
' determine whether we need to dowload the chart
%>
<SCRIPT LANGUAGE="javascript">
try {
	window.top.topwindow.graphs();
}
catch (e)
{
	window.location = window.location;
}
</SCRIPT>
<%
		Response.end
	End if
End Function

ProcessRequests

%>

<!--
 FOR=document EVENT=onbeforeupdate
 -->

<HTML>
<HEAD>
<%
if GetLocale = 1041 Then
%>
<meta http-equiv="Content-Type" content="text/html; charset=shift_jis">
<%
End if
%>
<TITLE></TITLE>
<SCRIPT ID=clientEventHandlersJS LANGUAGE=javascript>

function window_onunload() 
{
	try 
	{
	    DAMChartHost1.WebUninitialize();
	}
	 catch (e)
	  {
	  }
}

</SCRIPT>
<SCRIPT LANGUAGE=javascript>
<!--
// document_onbeforeupdate()
//-->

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

function SubmitXMLQuery(szQuery, szServer, szRepository, oDocument)
{
	var szRequest;
	szQuery = xor_str(szQuery);	//ENG193508 [Diwakar]: Encrypt query string
	szQuery = escape(szQuery);
	
	//encode plus sign to hexadecimal to avoid conversion to space in URL query string 
	szQuery = szQuery.replace(/\+/g, "%2b");

	szRequest = "xmlRecordset.asp";
	szRequest += "?query=" + szQuery;
	szRequest += "&Server=" + szServer
	szRequest += "&Repository=" + szRepository
	oDocument.src = szRequest;
}

function SubmitEncryptionKeyQuery(szServer, szRepository, xmldoc)
{
	var szRequest;
	var szQuery;
	szRequest = "EncryptionKeyRecordSet.asp";
	szRequest += "?Server=" + szServer
	szRequest += "&Repository=" + szRepository

	var rc, bVal;
	var xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");
	bVal = false;
	rc = xmlhttp.Open("POST", szRequest, bVal);
	if( rc != 0 )
	{
		//alert( "Open sucessful!" );
	}
	else
	{
		//alert( "Open failed." );
	}
	xmlhttp.send(xmldoc);
	try
	{
		return xmlhttp.responseText;

	} catch (e)
	{
	}
	return "";
}

// used by amcharthost
function AMChartFetchData(szQuery, szServer, szRepository )
{
	var szXML;
	szXML = ""
	try
	{
		SubmitXMLQuery(szQuery, szServer, szRepository, oXMLDOMDocument)
		szXML = oXMLDOMDocument.xml;
	} catch (e)
	{
	}
	return szXML
}

// used by amchart
function AMChartFetchData2(szQuery, szServer, szRepository )
{
	var szXML;
	szXML = ""
	try
	{
		SubmitXMLQuery(szQuery, szServer, szRepository, oXMLDOMDocument2)
		szXML = oXMLDOMDocument2.xml;
	} catch (e)
	{
	}
	return szXML
}

// used by amchartlite
function AMChartFetchData3(szQuery, szServer, szRepository )
{
	var szXML;
	szXML = ""
	try
	{
		SubmitXMLQuery(szQuery, szServer, szRepository, oXMLDOMDocument3)
		szXML = oXMLDOMDocument3.xml;
	} catch (e)
	{
	}
	return szXML
}

// used by amchartwiz
function AMChartFetchData4(szQuery, szServer, szRepository )
{
	var szXML;
	szXML = ""
	try
	{
		SubmitXMLQuery(szQuery, szServer, szRepository, oXMLDOMDocument4)
		szXML = oXMLDOMDocument4.xml;
	} catch (e)
	{
	}
	return szXML
}

function AMChartFetchEncryptionKey(szServer, szRepository)
{
	var szKey;
	szKey = ""
	try
	{
		szKey = SubmitEncryptionKeyQuery(szServer, szRepository, oEncryptionKeyDOMDocument)
		return szKey
	} catch (e)
	{
	}
	return szKey
}

function AMChartSubmitBlob(szXML, lBlobLen, nMode)
{
	var rc, bVal;
	var xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");

	//var xmldoc = new ActiveXObject("Microsoft.XMLDOM");
	var xmldoc = new ActiveXObject("MSXML.DOMDocument");

	rc = xmldoc.loadXML( szXML );
	
	//alert(xmldoc.xml);
	
	if(rc != 0)
	{
		//alert("xmldoc.load succeeded!");
	}
	else
	{
		//alert("xmldoc.load failed.");
	}
	bVal = false;
	if (nMode == 1)
	{
		bVal = true;
	}
	rc = xmlhttp.Open("POST", "ProcessCharts-Remote.asp?Mode=" + nMode + "&BlobLen=" + lBlobLen, bVal);
	if( rc != 0 )
	{
		//alert( "Open sucessful!" );
	}
	else
	{
		//alert( "Open failed." );
	}
	xmlhttp.send(xmldoc);
	try
	{
		if (nMode == 2)
		{
			//alert("loading...");
			//return xmlhttp.responseXML.xml;
			return xmlhttp.responseText
		}
		return xmlhttp.responseText;

	} catch (e)
	{
	}
	return "";
}

function AMChartFetchBlob(szInit)
{
	var sFetchXML;
	sFetchXML = "<Init><" + "![CDATA[" + szInit + "]]></Init>";

	return AMChartSubmitBlob(sFetchXML, 0, 2);
}

function AMChartSaveBlob(szInit, szBlob, lBlobLen)
{
	var sSaveXML;
	//sSaveXML = "<Data><Init><" + "![CDATA[" + szInit + "]]></Init>\r\n<Blob>" + szBlob + "</Blob>\r\n</Data>";
	var remove = "<?xml version=\"1.0\" encoding=\"UTF-16\"?>"
	
	if(szBlob.indexOf(remove)>=0)
	{
		szBlob = (szBlob.split(remove)).join("");
	}

	sSaveXML = "<Data><Init><" + "![CDATA[" + szInit + "]]></Init>\r\n" + szBlob + "\r\n</Data>";

	return AMChartSubmitBlob(sSaveXML, lBlobLen, 1);
}

function AMChartSubmitBlobPublic(szXML, lBlobLen, nMode)
{
	var rc, bVal;
	var xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");

	//var xmldoc = new ActiveXObject("Microsoft.XMLDOM");
	var xmldoc = new ActiveXObject("MSXML.DOMDocument");

	rc = xmldoc.loadXML( szXML );
	
	//alert(xmldoc.xml);
	
	if(rc != 0)
	{
		//alert("xmldoc.load succeeded!");
	}
	else
	{
		//alert("xmldoc.load failed.");
	}
	bVal = false;
	if (nMode == 1)
	{
		bVal = true;
	}
	
	rc = xmlhttp.Open("POST", "ProcessCharts-RemotePublic.asp?Mode=" + nMode + "&BlobLen=" + lBlobLen, bVal);
	if( rc != 0 )
	{
		//alert( "Open sucessful!" );
	}
	else
	{
		//alert( "Open failed." );
	}
	xmlhttp.send(xmldoc);
	try
	{
		if (nMode == 2)
		{
			//alert("loading...");
			//return xmlhttp.responseXML.xml;
			return xmlhttp.responseText
		}
		return xmlhttp.responseText;

	} catch (e)
	{
	}
	return "";
}

function AMChartFetchBlobPublic(szInit)
{
	var sFetchXML;
	sFetchXML = "<Init><" + "![CDATA[" + szInit + "]]></Init>";

	return AMChartSubmitBlobPublic(sFetchXML, 0, 2);
}

function AMChartSaveBlobPublic(szInit, szBlob, lBlobLen)
{
	var sSaveXML;
	//sSaveXML = "<Data><Init><" + "![CDATA[" + szInit + "]]></Init>\r\n<Blob>" + szBlob + "</Blob>\r\n</Data>";
	var remove = "<?xml version=\"1.0\" encoding=\"UTF-16\"?>"
	
	if(szBlob.indexOf(remove)>=0)
	{
		szBlob = (szBlob.split(remove)).join("");
	}

	sSaveXML = "<Data><Init><" + "![CDATA[" + szInit + "]]></Init>\r\n" + szBlob + "\r\n</Data>";

	return AMChartSubmitBlobPublic(sSaveXML, lBlobLen, 1);
}

function OnLoad()
{
	try
	{
	<%	
	' ***************************************************
	' *** Use this script section for IE 5.0 Support *** 
	' *** For IE 5.5 support, don't use this section, use below section instead. *** 
	szSep=Chr(11)
			
	szServer = Session("HostQDB_RuntimeMachineName")
	nPos = InStr(1, szServer, "\", 1)
	If Not IsNull(nPos) Then
		If( nPos > 0 ) Then
		szNewServer = Left( szServer, nPos )
		szNewServer = szNewServer + Mid( szServer, nPos)
		szServer = szNewServer
		End If
	End If	
			
			
	' Write the first repository
	Response.write( "DAMChartHost1.AddRepository(""" )
	'Response.write( "\\\\" & Session("HostQDB_RuntimeMachineName") & "\\" & Session("HostQDB_RuntimeDatabase") )
	'Response.write( szSep & szSep & Session("HostQDB_RuntimeMachineName") & szSep & Session("HostQDB_RuntimeDatabase") & szSep & Session("QDB_RuntimeUserName"))
	Response.write( szServer & szSep & Session("HostQDB_RuntimeDatabase") & szSep & Session("QDB_RuntimeUserName") & szSep & Session("QDB_RuntimePassword") & szSep & Session("NTAuthentication"))
	'Response.write( """,""" )
		
	' Write the Init
	Dim AppObject
	Set AppObject = GetHostAppObject()
		
	Dim szInit, nCheck, szInitPub
'	nCheck = CheckInitializationString(UCase(Session("HostQDB_RuntimeMachineName")),_
'						Session("HostQDB_RuntimeDatabase"),_
'						Session("QDB_RuntimeUserName"),_
'						Session("QDB_RuntimePassword"),_
'						Session("NTAuthentication") )
'	if nCheck < 0 Then
'		Response.Redirect("AMCHart.asp?abort=1")
'	End if
'	szInit = AppObject.ProcessExInit(UCase(Session("HostQDB_RuntimeMachineName")),_
'						Session("HostQDB_RuntimeDatabase"),_
'						Session("QDB_RuntimeUserName"),_
'						Session("QDB_RuntimePassword"),_
'						Session("NTAuthentication") )
'	Response.write( szInit )
	Response.write( """);" & chr(10) )

		
	' Write the remaining repositories and inits
	szLoginServer = Session("HostQDB_RuntimeMachineName")
	szLoginQDB = Session("HostQDB_RuntimeDatabase")
	
	Set recordset = GetRegisteredQDBRecordset()
	while not recordset.EOF
		szKeyName = recordset("KeyName")
		
		FullParseRepositoryKey szKeyName, szLoginServer, szLoginQDB, szServer, szQDB, nIntegrated
'		nCheck = CheckInitializationString( UCase(szServer),_
'								szQDB,_
'								"",_
'								"",_
'								nIntegrated )
'		if nCheck >= 0 Then

		' Write the Server and Database
		Response.write( "DAMChartHost1.AddRepository(""" )
			
		nPos = InStr(1, szServer, "\", 1)
		' This code doubles the "\" in the string.  See identical code earlier in this routine
		' that does the same thing to the initial logon server value.
		If Not IsNull(nPos) Then
			If( nPos > 0 ) Then
			szNewServer = Left( szServer, nPos )
			szNewServer = szNewServer + Mid( szServer, nPos)
			szServer = szNewServer
			End If
		End If	
				
		Response.write( szServer & szSep & szQDB & szSep & szSep & nIntegrated )
		'Response.write( """,""" )
			
			
		'Response.write( szInit )
		Response.write( """);" & chr(10) )
'		End if
		recordset.MoveNext
	Wend
	%>

	DAMChartHost1.HTTPServer = "<%= Request.ServerVariables("LOCAL_ADDR") %>"		
    // ENG304552 - SetIntegratedUName() must be called after setting HTTPServer, or
    // szUser will still be empty.  The HTTPServer processing establishes the
    // connection in TestDirectConnection() (AMChartHostCtl.cpp(484)), and this is
    // when szUser gets set.  
    DAMChartHost1.SetIntegratedUName("<%=Session("szUser")%>")
	DAMChartHost1.SetSZInitPub("<%=Session("szInitPub") %>")
	DAMChartHost1.SetPublic (<%=Session("SECRIGHT_CHARTCONSOLE_PUBLIC") %> )
	
	oXMLDOMDocument.async = false;
	oXMLDOMDocument2.async = false;
	oXMLDOMDocument3.async = false;
	oXMLDOMDocument4.async = false;

	oEncryptionKeyDOMDocument.async = false;
	} catch (e) {}
}


</SCRIPT>
</HEAD>

<BODY topmargin="0" leftmargin="0">

<P>
<OBJECT classid=clsid:44B0ABD8-673F-4394-A27C-F7E255C3DD5E id=DAMChartHost1 
style="HEIGHT: 100%; WIDTH: 100%" NAME="_Version" VALUE="65536" <PARAM width="600" height="400"><PARAM NAME="_ExtentX" VALUE="16563"><PARAM NAME="_ExtentY" VALUE="10663"><PARAM NAME="_StockProps" VALUE="0"><PARAM NAME="HTTPServer" VALUE="">
<%=SC_THIS_CONTROL_DISPLAYS_CHART_DATA%>
</OBJECT>
</P>

<BODY LANGUAGE=javascript onunload="return window_onunload()">
<%	
'	' **************************************************
'	' *** Use this script section for IE 5.5 Support *** 
'	' *** For IE 5.0 support, don't use this section, use above section instead. *** 
	'szInitSep=Chr(11)
'	'szInitSep="\"
'		
'	' ****************************************
'	' Build an XML Data Island of Repositories
'	Dim recordset
'	Response.write( "<XML ID='xmlRepositories'>" & chr(10) )
'	Response.write( "<Repositories>" & chr(10) )
'	
'	' Write the first repository
'	Response.write( "<Repository>" )
'	Response.write( "\\" & Session("HostQDB_RuntimeMachineName") & "\" & Session("HostQDB_RuntimeDatabase") )
'	Response.write( "</Repository>" & chr(10) )
'	
'	' Write the Init
'	Dim AppObject
'	Set AppObject = GetHostAppObject()
'	Response.write( "<Init>" )
'	
'	Response.Write("<![CDATA[")
'	szInit = AppObject.ProcessExInit(Session("HostQDB_RuntimeMachineName"),_
'						Session("HostQDB_RuntimeDatabase"),_
'						Session("QDB_RuntimeUserName"),_
'						Session("QDB_RuntimePassword"),_
'						Session("NTAuthentication") )
'	
'	Response.write( szInit )
'	Response.write( "]]>" )
'	Response.write( "</Init>" & chr(10) )
'		
'	Set recordset = GetRegisteredQDBRecordset()
'	while not recordset.EOF
'		szKeyName = recordset("KeyName")
'		ParseRepositoryKey szKeyName, szServer, szQDB
'		
'		' Write the Server and Database into the Repository Record
'		Response.write( "<Repository>" )
'		Response.write( "\\" & szServer & "\" & szQDB )
'		Response.write( "</Repository>" & chr(10) )
'		
'		Response.write( "<Init>" )
'		Response.Write("<![CDATA[")
'		szInit = AppObject.ProcessExInit( szServer,_
'										szQDB,_
'										"",_
'										"",_
'										"" )
'		Response.write( szInit )
'		Response.write( "]]>" )
'		Response.write( "</Init>" & chr(10) )
'		
'		recordset.MoveNext
'	Wend
'		
'	Response.write( "</Repositories>" & chr(10) )
'	Response.write( "</XML>" & chr(10) )
'	recordset.Close
'	'***************************************************************/
%>


<XML ID="oXMLDOMDocument"></XML>
<XML ID="oXMLDOMDocument2"></XML>
<XML ID="oXMLDOMDocument3"></XML>
<XML ID="oXMLDOMDocument4"></XML>

<XML ID="oEncryptionKeyDOMDocument"></XML>

<SCRIPT LANGUAGE="JavaScript">
OnLoad();
//alert("<%=Session("SECRIGHT_CHARTCONSOLE_PUBLIC") %>");
//alert("<%=Session("szUser") %>");
</SCRIPT>

</BODY>
</HTML>