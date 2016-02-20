<!-- #include File="adofunctions.inc"-->
<!-- #include File="netiqole.inc" -->

<SCRIPT RUNAT="SERVER" LANGUAGE="VBScript">	    	

Response.ContentType = "text/xml"

nMode = Request("Mode")
lBlobLen = Request("BlobLen")
nPublic = Request("Public")

Dim objXMLdoc 
'Set objXMLdoc = CreateObject("MSXML.DOMDocument")
'Set objXMLdoc = CreateObject("Microsoft.XMLDOM")
'Set objXMLdoc = CreateObject("MSXML2.DOMDocument")    CRS# 17850  H.O. 07/18/2001
Set objXMLdoc = CreateObject("MSXML.DOMDocument")

objXMLdoc.async = False
objXMLdoc.validateOnParse = False
objXMLdoc.preserveWhiteSpace = True
objXMLdoc.resolveExternals = False

' Get the posted data and load into the XML parser
rc = objXMLdoc.load(Request)
If (rc <> 0) Then
	'Response.write "objXMLdoc.load succeeded!"

	'Response.write "objXMLdoc.text:" & objXMLdoc.text

	Dim InitNode
	Set InitNode = objXMLdoc.documentElement.firstChild

	' Save Data
	If (nMode=1) Then
		If InitNode.hasChildNodes Then
			Set InitDataNode = InitNode.firstChild
			szInit = InitDataNode.data
		End If

		Response.Write( "szInit: " & szInit & chr(10) )
		'Response.Write( "ParentNode child count: " & ParentNode.childNodes.length & chr(10) )
		
		Set DataNode = InitNode.nextSibling
		Set DataNode = DataNode.nextSibling
		Response.Write( "DataNode Name: " & DataNode.nodeName & chr(10) )
		Response.Write( "DataNode child count: " & DataNode.childNodes.length & chr(10) )

		szBlob = DataNode.xml

		Response.Write( "Blob: " & szBlob & chr(10) )
	End If

	' Load Data
	If (nMode=2) Then
		szInit = InitNode.data
	End If

	Dim AppObject
	Set AppObject = GetHostAppObject

	If (nMode = 1) Then
        'AppObject.WebSaveCharts szInit, lBlobLen
        'ENG103433 - work around bug in XML parser
        Dim mySize
        szBlob = szBlob & chr(10) & chr(13)
        mySize = Len(szBlob)
        szAllData = szInit + szBlob
        Response.Write( "lBlobLen:" & mySize )
        Response.Write( "szAllData:" & szAllData )
        AppObject.WebSaveChartsPublic szAllData, mySize
	Else
 		szBlob = AppObject.WebFetchChartsPublic( szInit )

	    Dim myLocale
 		myLocale = GetLocale
 		
 		if (myLocale = 1041) Then
			szBlob = "<?xml version=""1.0"" encoding=""SHIFT_JIS""?>" & szBlob 
		End If
		
		Response.Write( szBlob & chr(10) )
	End If
Else
	Response.write "objXMLdoc.load failed."
End If


set objXMLdoc = Nothing
</SCRIPT>
