<%
' Routines for parsing xml data in the QDB
' and manipulating xml event and job filters

' These are constants defined in msxml.tlh
NODE_INVALID = 0
NODE_ELEMENT = 1
NODE_ATTRIBUTE = 2
NODE_TEXT = 3
NODE_CDATA_SECTION = 4
NODE_ENTITY_REFERENCE = 5
NODE_ENTITY = 6
NODE_PROCESSING_INSTRUCTION = 7
NODE_COMMENT = 8
NODE_DOCUMENT = 9
NODE_DOCUMENT_TYPE = 10
NODE_DOCUMENT_FRAGMENT = 11
NODE_NOTATION = 12

' Creates document based on szXml
' szXml is empty, creates an empty document
Function GetXMLDOMDocument(ByVal szXml)
	Set oXmlDomDocument = CreateObject("Microsoft.XMLDOM")
	if Len(szXml) > 0 Then
		bStatus = oXmlDomDocument.LoadXml(szXml)
		if bStatus = False Then	
			Response.write "bad xml document"
			exit Function
		End if
	End if
	Set GetXMLDOMDocument = oXmlDomDocument
End Function

' returns the value of the first tag found

Function GetXMLDOMNodeValue(szXml, szTag)
	Set oXmlDomDocument = GetXMLDOMDocument(szXml)
	Set objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName(szTag)
	if objXMLDOMNodeList.length = 0 Then
		Exit Function
	End if
	Set objXMLDOMNode = objXMLDOMNodeList.nextNode()
	GetXMLDOMNodeValue = objXMLDOMNode.nodeTypedValue
End Function

' returns the attribute value of the first tag found

Function GetXMLDOMNodeAttribute(szXml, szTag, szAttribute)
	Set oXmlDomDocument = GetXMLDOMDocument(szXml)
	Set objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName(szTag)
	if objXMLDOMNodeList.Length = 0 Then
	   Exit Function
	End if
	Set objXMLDOMNode = objXMLDOMNodeList.nextNode()
	Set objXMLDOMNamedNodeMap = objXMLDOMNode.attributes
	If objXMLDOMNamedNodeMap.Length = 0 Then
	   Exit Function
	End if
	Set objXMLDOMNode = objXMLDOMNamedNodeMap.getNamedItem(szAttribute)
	GetXMLDOMNodeAttribute = objXMLDOMNode.nodeValue
End Function

' returns the value index by parentTag of the child Tag

Function GetXMLDOMNodeValueAt(szXml, szParentTag, szChildTag, nIndex)
	Set oXmlDomDocument = GetXMLDOMDocument(szXml)
	Set objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName(szParentTag)
	if objXMLDOMNodeList.length < nIndex Then
		Exit Function
	End if
	for i = 1 to nIndex
		Set objXMLDOMNode = objXMLDOMNodeList.nextNode()
	Next
	Set objXMLDOMNode = objXMLDOMNode.selectSingleNode(szChildTag)
	if TypeName(objXMLDOMNode) = "Nothing" Then
		Exit Function
	End if
	GetXMLDOMNodeValueAt = objXMLDOMNode.nodeTypedValue
End Function

' Iterates through the parent tag, searches for an attribute that has a given value,
' and returns the value of a child tag 

Function GetXMLDOMNodeValueFromParentAttribute(szXml, szParentTag, szParentAttribute, szParentAttributeValue, szChildTag)
	Set oXmlDomDocument = GetXMLDOMDocument(szXml)
	Set objXMLDOMNodeList = oXMLDOMDocument.getElementsByTagName(szParentTag)
	While True
		Set objXMLDOMNode = objXMLDOMNodeList.nextNode()
		if TypeName(objXMLDOMNode) = "Nothing" Then
' didn't find it
			  exit Function
		End if
		Set objXMLDOMNamedNodeMap = objXMLDOMNode.attributes
		Set objXMLDOMNodeAttribute = objXMLDOMNamedNodeMap.getNamedItem(szParentAttribute)
		if objXMLDOMNodeAttribute.nodeValue = szParentAttributeValue Then
			Set objXMLDOMNode = objXMLDOMNode.selectSingleNode(szChildTag)
			if TypeName(objXMLDOMNode) <> "Nothing" Then
		' got it
				GetXMLDOMNodeValueFromParentAttribute = objXMLDOMNode.nodeTypedValue
			Exit Function
			End if
		End if
	Wend
End Function

Function GetXMLDOMNodeValueFromParentTag(szXml, szParentTag, szChildTag)
	GetXMLDOMNodeValueFromParentTag = GetXMLDOMNodeValueAt(szXml, szParentTag, szChildTag, 1)
End Function

' Creates a new node an appends to an existing node
Function AppendElement(ByVal oXMLDOMNode, ByVal szTag, ByVal szText)
	Dim oXMLDOMDocument
'Response.write Server.HTMLEncode(oXMLDOMNode.xml)
	if TypeName(oXMLDOMNode) = "DOMDocument" Then
		Set oXMLDOMDocument = oXMLDOMNode
	else
	    Set oXMLDOMDocument = oXMLDOMNode.ownerDocument
    End if
	If TypeName(oXMLDOMDocument) = "Nothing" Then
		Set oXMLDOMDocument = oXMLDOMNode
	End if
	Set CreateElement = oXMLDOMDocument.CreateElement(szTag)
	CreateElement.Text = szText
	oXMLDOMNode.appendChild(CreateElement)
	Set AppendElement = CreateElement
End Function

'Given a node, appends an attribute to that node
Function AppendAttribute(oXMLDOMNode, ByVal szAttributeName, ByVal szAttributeValue)
	Dim oXMLDOMDocument, oAttribute, oNamedNodeMap
	if TypeName(oXMLDOMNode) = "DOMDocument" Then
		Set oXMLDOMDocument = oXMLDOMNode
	else
		Set oXMLDOMDocument = oXMLDOMNode.ownerDocument
	End if
	Set oAttribute = oXMLDOMDocument.createAttribute(szAttributeName)
	oAttribute.nodeValue = szAttributeValue
	Set oNamedNodeMap = oXMLDOMNode.attributes
	oNamedNodeMap.setNamedItem oAttribute
	Set AppendAttribute = oAttribute
End Function

' Creates a new node an appends to an existing node
Function AppendTag(oXMLDOMNode, ByVal szTag)
	Dim oXMLDOMDocument
	if TypeName(oXMLDOMNode) = "DOMDocument" Then
		Set oXMLDOMDocument = oXMLDOMNode
	else
	    Set oXMLDOMDocument = oXMLDOMNode.ownerDocument
    End if
	Set CreateElement = oXMLDOMDocument.CreateElement(szTag)
	oXMLDOMNode.appendChild(CreateElement)
	Set AppendTag = CreateElement
End Function

' Appends a child node with a specified tag and attribute to an existing node
Function AppendNodeWithAttribute(oXMLDOMNode, ByVal szTag, ByVal szAttributeName, ByVal szAttributeValue)
'Response.write TypeName(oXMLDOMNode)
	Set oNode = AppendTag(oXMLDOMNode, szTag)
'Response.write "foo"
	AppendAttribute oNode, szAttributeName, szAttributeValue
'Response.write "bar"
	Set AppendNodeWithAttribute = oNode
End Function

Function AppendNodeWithTwoAttributes(oXMLDOMNode, ByVal szTag, ByVal szAttributeName1, ByVal szAttributeValue1, ByVal szAttributeName2, ByVal szAttributeValue2)
	Set oNode = AppendTag(oXMLDOMNode, szTag)
	AppendAttribute oNode, szAttributeName1, szAttributeValue1
	AppendAttribute oNode, szAttributeName2, szAttributeValue2
	Set AppendNodeWithTwoAttributes = oNode
End Function

' either returns an existing node
' or creates a new one
Function GetSelectedNode(oXMLNode, szTag)
	Dim oXMLSelectedNode, oXMLDOMDocument
	Set oXMLSelectedNode = oXMLNode.selectsingleNode(szTag)
	if TypeName(oXMLSelectedNode) = "Nothing" Then
		Set oXMLSelectedNode =  AppendElement (oXMLNode, szTag, "")
	End if
	Set GetSelectedNode = oXMLSelectedNode
End Function

Function GetSelectedNodeValue(oXMLNode, szTag, szValue)
	Dim oNodeList, oNode, bFound
	bFound = false
	Set oNodeList = oXMLNode.selectNodes(szTag)
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		if oNode.nodeTypedValue = szValue Then
'Response.write "ick: " & oXMLNode.xml
'Response.write "<BR>"
			bFound = true
			Exit For
		End if
	Next
	if not bFound Then
'	Response.write "appending " & szValue
		Set oNode = AppendElement(oXMLNode, szTag, szValue)
	End if
	Set GetSelectedNodeValue = oNode
End Function

Function GetSelectedNodeAttribute(oXMLNode, szTag, szAttributeName, szAttributeValue)
	Dim oNodeList, oNode, oNamedNodeMap, oAttribute, i
	Set oNodeList = oXMLNode.selectNodes(szTag)
	Set GetSelectedNodeAttribute = Nothing
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		Set oNamedNodeMap = oNode.attributes
		Set oAttribute = oNamedNodeMap.getNamedItem(szAttributeName)
		if oAttribute.NodeValue = szAttributeValue Then
			Set GetSelectedNodeAttribute = oNode
			Exit Function
		End if
	Next
	Set oNode = AppendTag(oXMLNode, szTag)
	AppendAttribute oNode, szAttributeName, szAttributeValue
	Set GetSelectedNodeAttribute = oNode
End Function

Function GetSelectedNode2Attributes(oXMLNode, szTag, szAttributeName1, szAttributeValue1, szAttributeName2, szAttributeValue2)
	Dim oNodeList, oNode, oNamedNodeMap, oAttribute, i
	Set oNodeList = oXMLNode.selectNodes(szTag)
	Set GetSelectedNode2Attributes = Nothing
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		Set oNamedNodeMap = oNode.attributes
		Set oAttribute = oNamedNodeMap.getNamedItem(szAttributeName1)
		if oAttribute.NodeValue = szAttributeValue1 Then
			Set oAttribute = oNamedNodeMap.getNamedItem(szAttributeName2)
			if oAttribute.nodeValue = szAttributeValue2 Then
				Set GetSelectedNode2Attributes = oNode
				Exit Function
			End if
		End if
	Next
	Set oNode = AppendTag(oXMLNode, szTag)
	AppendAttribute oNode, szAttributeName1, szAttributeValue1
	AppendAttribute oNode, szAttributeName2, szAttributeValue2
	Set GetSelectedNode2Attributes = oNode
End Function

' Returns true if a node exists as a subnode of a given node,
' and false otherwise
Function NodeExists(ByVal oXMLNode, ByVal szTag)
	 Dim oXMLSelectedNode, bNodeExists
	 Set oXMLSelectedNode = oXMLNode.selectSingleNode(szTag)
	 If TypeName(oXMLSelectedNode) = "Nothing" Then
	    bNodeExists = false
	 else
	    bNodeExists = true
	 End if
	 NodeExists = bNodeExists
End Function

' Returns true if a node with a value as a subnode of a given node,
' and false otherwise
Function NodeValueExists(ByVal oXMLNode, ByVal szTag, ByVal szValue)
	Dim oNodeList, bNodeExists, i, oNode
	bNodeExists = false
	Set oNodeList = oXMLNode.childNodes
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		if oNode.nodeTypedValue = szValue Then
			bNodeExists = True
			Exit For
		End if
	Next
	NodeValueExists = bNodeExists
End Function

Function NodeAttributeExists(ByVal oXMLNode, ByVal szTag, ByVal szAttributeName, ByVal szAttributeValue)
	Dim oNodeList, i, oNode, oNamedNodeMap, oAttributeNode
	NodeAttributeExists = false
	bNodeExists = false
	Set oNodeList = oXMLNode.childNodes
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		Set oNamedNodeMap = oNode.attributes
		if TypeName(oNamedNodeMap) = "Nothing" Then
			Exit Function
		End if
		Set oAttributeNode = oNamedNodeMap.getNamedItem(szAttributeName)
		If TypeName(oAttributeNode) = "Nothing" Then
			Exit Function
		End if
		if oAttributeNode.nodeValue = szAttributeValue Then
			bNodeExists = True
		End if
	Next
	NodeAttributeExists = bNodeExists
End Function

'Removes a child with the specified tag
Function RemoveTag(oXMLNode, ByVal szTag)
	Dim oNode
	Set oNode = oXMLNode.selectSingleNode(szTag)
	If TypeName(oNode) = "Nothing" Then
		Exit Function
	End if
	oXMLNode.RemoveChild oNode
End Function

' Removes a node with the specified tag and value
Function RemoveNodeValue(oXMLNode, ByVal szTag, ByVal szValue)
	Dim oNodeList, i, oNode
	Set oNodeList = oXMLNode.childNodes
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		if oNode.NodeName = szTag and oNode.nodeTypedValue = szValue Then
			oXMLNode.RemoveChild oNode
			Exit For
		End if
	Next
End Function

' Removes all the children nodes of a node
Function RemoveChildrenNodes(oXMLNode)
	Dim oNodeList, i, oNode
	Set oNodeList = oXMLNode.childNodes
	while oNodeList.length > 0
		Set oNode = oNodeList.item(0)
		oXMLNode.RemoveChild(oNode)
	Wend
'	for i = 0 to oNodeList.length - 1
'		if oNodeList.length = 0 Then
'			Exit Function
'		End if
'Response.write "<BR>i: "&i
'Response.write "<BR>nodeList.length: "&oNodeList.length
'		Set oNode = oNodeList.item(i)
'Response.write "oNode Type: "&TypeName(oNode)
'		
'		oXMLNode.RemoveChild oNode
'		i = i - 1
'	Next
End Function

' gets a named attribute from a node
Function GetNodeAttributeValue(ByVal oXMLNode, ByVal szAttributeName)
	Set oNamedNodeMap = oXMLNode.attributes
'Response.write TypeName(oNamedNodeMap)
'Response.write oXMLNode.nodeName
	If TypeName(oNamedNodeMap) = "Nothing" Then
		Exit Function
	End if
	Set oAttributeNode = oNamedNodeMap.getNamedItem(szAttributeName)
	if TypeName(oAttributeNode) = "Nothing" Then
		Exit Function
	End if
	GetNodeAttributeValue = oAttributeNode.nodeValue
End Function

'Removes a child node with a named attribute
Function RemoveNodeAttribute(oXMLNode, ByVal szTag, ByVal szAttributeName, ByVal szAttributeValue)
	Set oNodeList = oXMLNode.childNodes
	for i = 0 to oNodeList.length - 1
		Set oNode = oNodeList.item(i)
		Set oNamedNodeMap = oNode.attributes
		Set oAttributeNode = oNamedNodeMap.getNamedItem(szAttributeName)
		if oAttributeNode.nodeValue = szAttributeValue Then
			oXMLNode.RemoveChild(oNode)
			Exit Function
		End if
	Next
End Function

%>