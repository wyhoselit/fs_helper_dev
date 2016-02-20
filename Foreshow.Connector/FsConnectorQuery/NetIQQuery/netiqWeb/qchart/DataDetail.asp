<!-- #include File="../adofunctions.inc" -->
<!-- #include File="../netiqole.inc" -->
<!-- #include File="../sqlquery.inc" -->
<!-- #include File="../cachedrecordset.inc" -->
<!-- #include File="../genericfunctions.inc" -->

<%
' Convert XML Data Details to HTML Data Details using AMLayout if necessary

Function ProcessRequests()
	Const STR_XML_KEY = "<?xml version"
    Dim szServer, szRepository, nDataID, nTime
	Dim szQuery, szKey, szDetail, szSchema, szMergedDetail
    Dim oRecordset
    szServer = Request("Server")
    szRepository = Request("Repository")
    nDataID = Request("DataID")
    nTime = Request("Time")
'	szServer = "SJCNGUYENQ03"
'	szRepository = "QDB"
'	nDataID = 262
'	nTime = 1052357751
	szQuery = DataDetailQuery(nDataID, nTime)
	Set oRecordset = GetUncachedRecordset(szQuery)
	szDetail = oRecordset("Detail")
	szSchema = oRecordset("TextField")
	szMergedDetail = MergeSchemaAndData(szDetail, szSchema)
	if Len(szMergedDetail) > 0 Then
   	    szDetail = XMLtoHTML(szMergedDetail)
	End if
	Response.write szDetail
End Function

' The details doesn't contain the schema, so we need to do schema merging by
' putting <CDEF> or <RDEF> section right after the table node before the
' <R> nodes for all <table>'s 
Function MergeSchemaAndData(ByVal szDetail, ByVal szSchema)
	Dim oDetailDoc, oSchemaDoc, oTableNodeList, oTableNode, oRDEFNode, oCDEFNode, oRowNode, oNodeList, oDEFNode
	Dim bSuccess
	Dim szSchema1, szSchema2

	If Len(szDetail) = 0 or IsNull(szDetail) Then
	    MergeSchemaAndData = ""
	    Exit Function
	End if

	If Len(szSchema) = 0 or IsNull(szSchema) Then
		MergeSchemaAndData = szDetail
		Exit Function
	End if

	lngIndex = Instr(szSchema, "<DATADETAIL>")
	lngIndex2 = Instr(szDetail, "<DATADETAIL>")

	if lngIndex = 0 or lngIndex2 > 0 then
		MergeSchemaAndData = szDetail
		Exit Function
	End if

	lngIndex = Instr(szSchema, "</CDEF>")
	if lngIndex = 0 then
		MergeSchemaAndData = szDetail
		Exit Function
	End if

	szSchema1 = Mid(szSchema, 1, lngIndex+6)
	szSchema2 = Mid(szSchema, lngIndex+7, Len(szSchema)-lngIndex-6)

	MergeSchemaAndData =  szSchema1 & szDetail & szSchema2 

' There is no schema, so no need to merge
'	Set oDetailDoc = CreateObject("MSXML.DOMDocument")
'	Set oSchemaDoc = CreateObject("MSXML.DOMDocument")
'	bSuccess = oDetailDoc.loadXML(szDetail)
'	bSuccess = oSchemaDoc.loadXML(szSchema)
'	Set oTableNodeList = oDetailDoc.getElementsByTagName("TABLE")
'	for i = 0 to oTableNodeList.length - 1
'		Set oTableNode = oTableNodeList(i)
'		Set oRDEFNode = oTableNode.selectSingleNode("RDEF")
'		Set oCDEFNode = oTableNode.selectSingleNode("CDEF")
'		if TypeName(oRDEFNode) = "Nothing" and TypeName(oCDEFNode) = "Nothing" Then
'			Set oRowNode = oTableNode.firstChild ' This is a <R> node
'			Set oNodeList = oSchemaDoc.getElementsByTagName("TABLE")
'			Set oTableSchemaNode = oNodeList.nextNode
'			Set oNodeList = oTableSchemaNode.childNodes
'			for j = 0 to oNodeList.length - 1
'				Set oDEFNode = oNodeList(j)
'				oTableNode.insertBefore oDEFNode, oRowNode
'			Next
'		End if
'	next
'	MergeSchemaAndData = oDetailDoc.xml

End Function

Function XmlToHTML(ByVal szXML)
	Dim layoutObj, oDoc, tableObj, szHTML, nIndex, bSuccess
	Set layoutObj = CreateObject("AMLAYOUT.Layout")
	layoutObj.BufferedMode = True
	layoutobj.BeginReport("bgColor=#ffffff leftMargin=5 text=#000000 topMargin=2 MARGINWIDTH=2 MARGINHEIGHT=0")
	Set oDoc = CreateObject("MSXML.DOMDocument")
	bSuccess = oDoc.LoadXML(szXML)
	if not bSuccess Then
' The data is not in XML format
		XmlToHTML = szXML
		Exit Function
	End if

	Set tableObj = layoutObj.Table(5)
	tableObj.parse(oDoc)
	szHTML = layoutObj.Buffer
' the Java html renderer doesn't handle tables or css, so we have
' to make changes int the html before we send it
	szHTML = Replace(szHTML, "<col width=48px style='width:48px'>", "")
	szHTML = Replace(szHTML, "border=0", "border=1")
	nIndex = InStrRev(szHTML, "<table")
	szHTML = Left(szHTML, nIndex - 1)
	XmlToHTML = szHTML
End Function

'Todo: move this to sqlquery.inc
Function DataDetailQuery(ByVal nDataID, ByVal nTime)
	Dim szSql
	szSql = "DECLARE @dataid INT, @time INT SELECT @dataid=" & nDataID & " SELECT @time=" & nTime & " SELECT Detail = ISNULL(d.Detaillong, d.Detailshort), t.TextField  FROM Data d(INDEX=Data_DataID_idx), DataHeader dh, TextPt t WHERE d.DataID = @dataid AND Time = @time   AND dh.DataID = @dataid   AND dh.SchemaXMLPt = t.TextPointerID"
	DataDetailQuery = szSql
End Function

ProcessRequests
%>