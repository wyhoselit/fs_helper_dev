<!--#include File="Resources.inc" -->
<!--#include File="netiqole.inc"-->
<!--#include File="adofunctions.inc" -->
<!--#include File="SqlQuery.inc" -->
<!--#include File="CachedRecordset.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="./jobprop/Delimiter.inc"-->
<!--#include File="./jobprop/ksdata.inc"-->
<%
Dim g_nTopObjID, g_nObjIDArray, g_szMachineNameArray, g_IEBrowser, g_ckboxChange
g_szdebug = ""

szMode="checkbox"
szMode="radiobutton"
szMode=Request("Mode")
g_nPropagate = Request("Propagate")
g_nDontPropagateUp = Request("DontPropagateUp")
'g_szDisabledIDs = Request("DisabledIDs")
g_szDisabledIDs = Session("tree_szDisabledID")
g_disabledIDArray = Split(g_szDisabledIDs, ",")

g_nHideAllObjects = Request("HideAllObjects")
'g_szViewableIDs = Request("ViewableIDs")
g_szViewableIDs = Replace(Session("jobprop_szMatchingMachObjIDs"), DELIMITER, ",")
g_viewableIDArray = Split(g_szViewableIDs, ",")

g_szUnchecked = Request("Unchecked")
g_szSetCheck = Request("SetCheck") 'only for non-IE browsers
g_szSetCheckEx = Request("SetCheckEx") 'for all supported browsers
if Len(g_szUnchecked) = 0 Then
	g_szUnchecked = Session("tree_unchecked")
End if
Session("tree_unchecked") = ""
g_szUncheckedArray = Split(g_szUnchecked, ",")
'Response.write "g_nPropagate: "&g_nPropagate
if Len(g_nPropagate) = 0 Then
	g_nPropagate = 0
End if
if Len(g_nDontPropagateUp) = 0 Then
	g_nDontPropagateUp = 0
End if
if Len(g_nHideAllObjects) = 0 Then
	g_nHideAllObjects = 0
	g_IgnoreDisabledCheckBox = "false"
else
	g_IgnoreDisabledCheckBox = "true"
End if
if Len(g_szSetCheck) > 0 Then
	g_szSetCheck = "true"
else	
	g_szSetCheck = "false"
End if
if Len(g_szSetCheckEx) > 0 Then
	g_szSetCheckEx = "true"
else	
	g_szSetCheckEx = "false"
End if

' Tree_disabledObjectIDs is completely wrong
' we need to kill the descendant, not the ancestors
' Therefore we'll pass in information through the querystring
' and then remove this session stuff



' Detect browser info
strUA = Request.ServerVariables("HTTP_USER_AGENT")
If InStr(strUA, "MSIE") Then  'its a Microsoft Browser
	g_IEBrowser = TRUE
	g_ckboxChange = "onpropertychange"
Else 'assume Netscape
	g_IEBrowser = FALSE
	g_ckboxChange = "onchange"
End if

if Session("QDB_ConnectionString") = "" Then
'	Session("QDB_ConnectionString") = "Provider=SQLOLEDB;User ID=sa;Initial Catalog=QDB40;Data Source=QUOC"
End if
%>
<%

szWhiteTag = "<img src=""images/tree/white.gif"" BORDER=""0"" align=""absmiddle"">"
szITag = "<img src=""images/tree/I.gif"" align=""absmiddle"" border=""0"">"

'used for debugging

Function IsInArray(theArray, theElement)
	for i = LBound(theArray) to UBound(theArray)
		' CRS 20383, case 41212 change Cint to Clng, avoid overflow
		if CLng(theElement) = CLng(theArray(i)) Then
			IsInArray = True
			Exit Function
		End if
	next
	IsInArray = false
End Function

Function PrintArray(theArray)
	sz = ""
	for i = LBound(theArray) to UBound(theArray)
	    sz = sz & theArray(i) & " "
	next
	Response.write sz
End Function

Function CreateSubTreeFromHelper(nParentObjID, nLevel, spaceArray)
	Dim szSpace, localRecordset
	szSpace = ""
	for i = 0 to nLevel
		szSpace = szSpace & "  "
	Next
	Set localRecordset = ObjectTreeRecordset(Session("currentViewID"), nParentObjID)
'g_szdebug = g_szdebug & "<br>ObjectTreeRecordset = " & Session("currentViewID") & ", " & nParentObjID

	localRecordCount = localRecordset.RecordCount
	if localRecordset.EOF Then
		Exit Function
	End if
	if Len(g_nTopObjID) = 0 Then
		g_nTopObjID = localRecordset("ObjID")
	End if
	szTreeComponent = ""
	for i = 0 to nLevel - 1
		bInSpaceArray = false
		for j = LBound(spaceArray) to UBound(spaceArray)
			if spaceArray(j) = i Then
				bInSpaceArray = True
				Exit For
			End if
		Next 
		if (bInSpaceArray) Then
			szTag = szWhiteTag
		else
			szTag = szITag
		End if
		szTreeComponent = szTreeComponent & szTag 
	Next

	childSpaceArray = spaceArray
	while not localRecordset.EOF
		nObjID = localRecordset("ObjID")
		if localRecordset.AbsolutePosition = localRecordCount Then
			szFolderExpandArgument = ""
			lastGif = "images/tree/L.gif"
			plusGif = "images/tree/Lplus.gif"
			Redim Preserve childSpaceArray(UBound(childSpaceArray) + 1)
			childSpaceArray(UBound(childSpaceArray)) = nLevel
			if nLevel = 0 Then
				szFolderExpandArgument = ", 'top'"
				plusGif = "images/tree/m2plus.gif"
			else
				szFolderExpandArgument = ", 'last'"
			End if
		else
			lastGif = "images/tree/T.gif"
			plusGif = "images/tree/Tplus.gif"
		End if
		szControl = ""
		szDisabled = ""
		nObjID = localRecordset("ObjID")
		if IsInArray(g_disabledIDArray, localRecordset("ObjID")) Then
			szDisabled = " DISABLED "
		End if
		select case szMode
			case "checkbox"
				szControl = "<input id=""c" & localRecordset("ObjID") & """ type=""checkbox"" value=""ON"" name=""c" & localRecordset("ObjID") &""" " & g_ckboxChange & "=""OnPropertyChange(this)"" " & szDisabled & ">"
' create a mapping of objid to machine name here
				szName = localRecordset("Name")
				g_nObjIDArray = CreateQuotedCommaDelimitedString(g_nObjIDArray, nObjID)
				formattedName = Replace(szName, """", "\""")
				g_szMachineNameArray = CreateQuotedCommaDelimitedString(g_szMachineNameArray, formattedName)
			case "radiobutton"
				szChecked = ""
				if nLevel = 0 THen
					szChecked = " CHECKED "
				End if
				if localRecordset("TypeID") = 1 Then
					szControl = "<input id=""c" & localRecordset("ObjID") & """ type=""radio"" name=""R1""" & szChecked & " value=""" & localRecordset("ObjID") & """ onclick=""OnPropertyChange(this)"" " & szDisabled & ">"
				End if
			case else
		End select
		if localRecordset("TypeID") = 1 Then
			if localRecordset("IconID") = 12 Then
				szIcon = "images/tree/netiqworld.gif"
			Else
				szIcon = "images/tree/foldericon.gif"
			End if
' determine if there are any children
			nObjID = localRecordset("ObjID")
			Set localCountRecordset = ChildrenCountRecordset(nObjID)
			localCount = localCountRecordset(0)
			localCountRecordset.Close
			if localCount > 0 Then
				szPlusTag = "<img name=""m" & nObjID & "Tree""" & " id=""m" & nObjID & "Tree"" src=""" & plusGif & """ align=""absmiddle"" border=""0"" ALT=""" & SC_EXPAND & """>"
				bNeedATag = True
			else
				szPlusTag = "<img src=""" & lastGif & """ align=""absmiddle"">"
				bNeedATag = False
			End if
%>
<%=szSpace%><div ID="m<%=localRecordset("ObjID")%>Parent" class="parent"><%=szTreeComponent%><%if bNeedATag Then%><a name="m<%=localRecordset("ObjID")%>a" href="JavaScript:FolderExpand('m<%=localRecordset("ObjID")%>'<%=szFolderExpandArgument%>)"><%End if%><%=szPlusTag%></a><%=szControl%><LABEL FOR="c<%=localRecordset("ObjID")%>"><img name="m<%=localRecordset("ObjID")%>Folder" id="m<%=localRecordset("ObjID")%>Folder" ALT="<%=localRecordset("Name")%>" src="<%=szIcon%>" class="icon" align="absmiddle" border="0"><font color="black" size="2" class="item"><%=CheckLtGt(localRecordset("Name"))%></font></LABEL></div>
<%=szSpace%><div ID="m<%=localRecordset("ObjID")%>Child" CLASS="child">
<%
		CreateSubTreeFromHelper localRecordset("ObjID"), nLevel + 1, childSpaceArray
%>
<%=szSpace%></div>
<%
		else
%>
<%=szSpace%><%=szTreeComponent%><img src="<%=lastGif%>" align="absmiddle"><%=szControl%><LABEL FOR="c<%=localRecordset("ObjID")%>"><img src="images/tree/netiqmachine.gif" align="absmiddle" class="icon" ALT="<%=localRecordset("Name")%>"><SPAN class="item"><font color="black" size="2" class="item"><%=CheckLtGt(localRecordset("Name"))%></font></SPAN></LABEL><br>
<%
		End if
		localRecordset.MoveNext
	Wend
End Function


Function CreateFilteredSubTreeFromHelper(nParentObjID, nLevel, spaceArray)
'this function will hide all computer nodes by default
'only computers with id's in the g_viewableIDArray will be displayed
'computer group nodes that dont have viewable machines(recursive) will be
'disabled(grey out checkbox)
	Dim szSpace, localRecordset
	szSpace = ""
	for i = 0 to nLevel
		szSpace = szSpace & "  "
	Next
	Set localRecordset = ObjectTreeRecordset(Session("currentViewID"), nParentObjID)
	localRecordCount = localRecordset.RecordCount
	if localRecordset.EOF Then
		CreateFilteredSubTreeFromHelper = ""
		Exit Function
	End if
	
	'this is the root, which is a computer group, so
	'will be viewable
	if Len(g_nTopObjID) = 0 Then
		g_nTopObjID = localRecordset("ObjID")
	End if
		
	szTreeComponent = ""
	for i = 0 to nLevel - 1
		bInSpaceArray = false
		for j = LBound(spaceArray) to UBound(spaceArray)
			if spaceArray(j) = i Then
				bInSpaceArray = True
				Exit For
			End if
		Next 
		if (bInSpaceArray) Then
			szTag = szWhiteTag
		else
			szTag = szITag
		End if
		szTreeComponent = szTreeComponent & szTag 
	Next

	childSpaceArray = spaceArray
	szSubTree = ""
	
	'find last viewable node in the recordset
	localRecordset.MoveLast
	lastViewableRecord = -1
	bFound = false
	while not localRecordset.BOF and not localRecordset.EOF and not bFound
		'if the object is a server, use the machine object id	
		if localRecordset("TypeID") = 1 Then
			tmpObjectID = localRecordset("ObjID")
		else
			tmpObjectID = localRecordset("RootMachineObjID")
		end if
	
		if localRecordset("TypeID") = 1 or IsInArray(g_viewableIDArray, tmpObjectID) Then
			lastViewableRecord = localRecordset.AbsolutePosition
			bFound = true
		end if
		localRecordset.MovePrevious
	wend
	
	if not bFound then 'no viewable nodes for this group, so exit out
		CreateFilteredSubTreeFromHelper = ""
		Exit Function
	end if
	
	localRecordset.MoveFirst	
	while not localRecordset.EOF	
		'if the object is a server, use the machine object id	
		if localRecordset("TypeID") = 1 Then
			nObjectID = localRecordset("ObjID")
		else
			nObjectID = localRecordset("RootMachineObjID")
		end if
		
		nObjID = nObjectID
		if localRecordset.AbsolutePosition = lastViewableRecord Then
			szFolderExpandArgument = ""
			lastGif = "images/tree/L.gif"
			plusGif = "images/tree/Lplus.gif"
			Redim Preserve childSpaceArray(UBound(childSpaceArray) + 1)
			childSpaceArray(UBound(childSpaceArray)) = nLevel
			if nLevel = 0 Then
				szFolderExpandArgument = ", 'top'"
				plusGif = "images/tree/m2plus.gif"
			else
				szFolderExpandArgument = ", 'last'"
			End if
		else
			lastGif = "images/tree/T.gif"
			plusGif = "images/tree/Tplus.gif"
		End if
		szControl = ""
		szDisabled = ""
		nObjID = nObjectID
		if IsInArray(g_disabledIDArray, nObjectID) Then
			szDisabled = " DISABLED "
		End if
		select case szMode
			case "checkbox"				
' create a mapping of objid to machine name here
				szName = localRecordset("Name")
				g_nObjIDArray = CreateQuotedCommaDelimitedString(g_nObjIDArray, nObjID)
				formattedName = Replace(szName, """", "\""")
				g_szMachineNameArray = CreateQuotedCommaDelimitedString(g_szMachineNameArray, formattedName)
			case "radiobutton"
				szChecked = ""
				if nLevel = 0 THen
					szChecked = " CHECKED "
				End if				
			case else
		End select
		
		if localRecordset("TypeID") = 1 Then
		'a computer group node
			if localRecordset("IconID") = 12 Then
				szIcon = "images/tree/netiqworld.gif"
			Else
				szIcon = "images/tree/foldericon.gif"
			End if
			
			' determine if there are any children
			nObjID = nObjectID
			Set localCountRecordset = ChildrenCountRecordset(nObjID)
			localCount = localCountRecordset(0)
			localCountRecordset.Close
'			if localCount > 0 Then
'				szPlusTag = "<img name=""m" & nObjID & "Tree""" & " id=""m" & nObjID & "Tree"" src=""" & plusGif & """ align=""absmiddle"" border=""0"" ALT=""" & SC_EXPAND & """>"
'				bNeedATag = True
'			else
'				szPlusTag = "<img src=""" & lastGif & """ align=""absmiddle"">"
'				bNeedATag = False
'			End if

			'the subtree of the group is returned in a string
			szSubSubTree = CreateFilteredSubTreeFromHelper(nObjectID, nLevel + 1, childSpaceArray)
			if Len(szSubSubTree) > 0 and localCount > 0 then
				'use the computer icon name "netiqmachine.gif" to determine if
				'the group has any children nodes that are machines
				nPos = InStr(szSubSubTree, "netiqmachine.gif")
				if nPos > 0 then
					'a computer exist inside this group or its subgroup
				else					
					szDisabled = " DISABLED "
				end if
				
				szPlusTag = "<img name=""m" & nObjID & "Tree""" & " id=""m" & nObjID & "Tree"" src=""" & plusGif & """ align=""absmiddle"" border=""0"" ALT=""" & SC_EXPAND & """>"
				bNeedATag = True
			else
				'the group has no viewable children, disable the ckbox
				szDisabled = " DISABLED "
				szPlusTag = "<img src=""" & lastGif & """ align=""absmiddle"">"
				bNeedATag = False
			End if

			szSubTree = szSubTree & szSpace & "<div ID=""m" & nObjectID & "Parent"" class=""parent"">"  & szTreeComponent
			if bNeedATag Then 
				szSubTree = szSubTree & "<a name=""m" & nObjectID & "a"" href=""JavaScript:FolderExpand('m" & nObjectID & "'" & szFolderExpandArgument & ")"">" 
			End if
			szControl = CreateControlString(szMode, nObjectID, localRecordset("TypeID"), g_ckboxChange, szDisabled, szChecked)
			szSubTree = szSubTree & szPlusTag & "</a>" & szControl & "<LABEL FOR=""c" & nObjectID & """><img name=""m" & nObjectID & "Folder"" id=""m" & nObjectID & "Folder"" ALT=""" & localRecordset("Name") & """ src=""" & szIcon & """ class=""icon"" align=""absmiddle"" border=""0""><font color=""black"" size=""2"" class=""item"">" & CheckLtGt(localRecordset("Name")) & "</font></LABEL></div>"
			szSubTree = szSubTree & szSpace & "<div ID=""m" & nObjectID & "Child"" CLASS=""child"">"
			szSubTree = szSubTree & szSubSubTree & szSpace & "</div>"
		else
		'a computer node
			if IsInArray(g_viewableIDArray, nObjectID) Then
				szControl = CreateControlString(szMode, nObjectID, localRecordset("TypeID"), g_ckboxChange, szDisabled, szChecked)
				szSubTree = szSubTree & szSpace & szTreeComponent & "<img src=""" & lastGif & """ align=""absmiddle"">" & szControl & "<LABEL FOR=""c" & nObjectID & """><img src=""images/tree/netiqmachine.gif"" align=""absmiddle"" class=""icon"" ALT=""" & localRecordset("Name") & """><SPAN class=""item""><font color=""black"" size=""2"" class=""item"">" & CheckLtGt(localRecordset("Name")) & "</font></SPAN></LABEL><br>"
			end if
		End if
		localRecordset.MoveNext
	Wend
	CreateFilteredSubTreeFromHelper = szSubTree
End Function

function CreateControlString(szMode, ObjID, TypeID, ckboxChange, szDisabled, szChecked)
	szControl = ""
	select case szMode
		case "checkbox"
			szControl = "<input id=""c" & ObjID & """ type=""checkbox"" value=""ON"" name=""c" & ObjID &""" " & ckboxChange & "=""OnPropertyChange(this)"" " & szDisabled & ">"			
		case "radiobutton"
			szChecked = ""
			if TypeID = 1 Then
				szControl = "<input id=""c" & ObjID & """ type=""radio"" name=""R1""" & szChecked & " value=""" & ObjID & """ onclick=""OnPropertyChange(this)"" " & szDisabled & ">"
			End if
		case else
	End select
	CreateControlString = szControl
End Function
		
function CreateObjectTree()
	spaceArray = Array()
	if g_nHideAllObjects = 0 then
		CreateSubTreeFromHelper 0, 0, spaceArray
'Response.Write "<br><br>" & g_szdebug		
	else
		'output the tree		
		Response.Write CreateFilteredSubTreeFromHelper (0, 0, spaceArray)
		
	end if
End Function

Function IsUnchecked(ByVal szKey)
	Dim j, szUnchecked
	for j = LBound(g_szUncheckedArray) to UBound(g_szUncheckedArray)
		szUnchecked = g_szUncheckedArray(j)
		szKey = Replace(szKey, "_server_separater_", "\")
		if Trim(UCase(szUnchecked)) = Trim(UCase(szKey)) Then
			IsUnchecked = True
			Exit Function
		End if
	next
	IsUnchecked = false
End Function

function CreatePortalTree()
	Dim recordset, szKeyName, szServer, szRepository, szKeyNameView, szChecked, i, j, szUnchecked, allowedViewsArray, oViewNameDictionary, viewNameArray
	Set recordset = GetRegisteredQDBRecordset()
	Dim registeredRepositoryArray
	registeredRepositoryArray = Array(Session("QDB_RuntimeMachineName") & ";" & Session("QDB_RuntimeDatabase") & ";0")
	while not recordset.EOF
		szKeyName = recordset("KeyName")
		ReDim Preserve registeredRepositoryArray(UBound(registeredRepositoryArray) + 1)
		registeredRepositoryArray(UBound(registeredRepositoryArray)) = szKeyName
		recordset.MoveNext
	Wend
	recordset.close
	
	for i = LBound(registeredRepositoryArray) to UBound(registeredRepositoryArray)
		szKeyName = registeredRepositoryArray(i)
		ParseRepositoryKey szKeyName, szServer, szRepository
		szModifiedServer = Replace(szServer, "\", "_server_separater_")
		szKeyName = szModifiedServer & "_server_repository_separater_" & szRepository ' damn xml namespaces
		szDisplayedName = szServer & ":" & szRepository
		firstGif = "images/tree/I.gif"
		plusGif = "images/tree/tplus.gif"
		if i = UBound(registeredRepositoryArray)  Then
			szFolderExpandArgument = ", 'last'"
			firstGif = "images/tree/white.gif"
			plusGif = "images/tree/Lplus.gif"
		End if
		If IsUnchecked(szKeyName) Then
			szChecked = ""
		Else
			szChecked = " CHECKED "
		End if
%>
<div ID="m1Parent" class="parent"><a name="m1a" href="JavaScript:FolderExpand('m1', 'top')"><img BORDER="0" name="m1Tree" id="m1Tree" src="images/tree/m2plus.gif" align="absmiddle"></a><input id="c1" type="checkbox" value="ON" name="c1" <%=g_ckboxChange%>="OnPropertyChange(this)" <%=szChecked%>><LABEL FOR="c1"><img name="m1Folder" id="m1Folder" src="images/tree/netiqworld.gif" align="absmiddle" class="icon" ALT="<%=SC_ALL_REPOSITORIES%>"><SPAN class="item"><font color="black" size="2" class="item"><%=SC_ALL_REPOSITORIES%></font></SPAN></LABEL></div>
<div ID="m1Child" class="child">

  <div ID="m<%=szKeyName%>Parent" class="parent"><%=szWhiteTag%><a style="border=0" name="<%=szKeyName%>a" href="JavaScript:FolderExpand('m<%=szKeyName%>'<%=szFolderExpandArgument%>)"><img border="0" name="m<%=szKeyName%>Tree" id="m<%=szKeyName%>Tree" src="<%=plusGif%>" align="absmiddle" ALT="<%=SC_EXPAND%>"></a><input id="c<%=szKeyName%>" type="checkbox" value="ON" name="c<%=szKeyName%>" <%=g_ckboxChange%>="OnPropertyChange(this)" <%=szChecked%>><LABEL FOR="c<%=szKeyName%>"><img name="m<%=szKeyName%>Folder" id="m<%=szKeyName%>Folder" src="images/tree/foldericon.gif" align="absmiddle" class="icon" ALT="<%=szDisplayedName%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szDisplayedName%></font></SPAN></LABEL></div>
  <div ID="m<%=szKeyName%>Child" CLASS="child">


<%	
		nRet = SwitchRepository (szServer, szRepository)
		if nRet >= 0 Then
			allowedViewsArray = Session("AllowedViewsArray")
			Set recordset = ViewsRecordset
			lastGif = "images/tree/T.gif"
			if not recordset.EOF Then
				recordset.MoveNext
			End if
			Set oViewNameDictionary = CreateObject("Scripting.Dictionary")
			while not recordset.EOF
				szView = recordset("Name")
				nViewID = recordset("ViewID")
				If IsArray(allowedViewsArray) Then
					if isInArray(allowedViewsArray, nViewID) Then
						oViewNameDictionary.Add szView, 0
					End if
				else
					oViewNameDictionary.Add szView, 0
				End if
				recordset.MoveNext
			Wend
			recordset.Close
			viewNameArray = oViewNameDictionary.Keys
			for j = LBound(viewNameArray) to UBound(viewNameArray)
				szView = viewNameArray(j)
				bSecurityAllowed = True
				szKeyNameView = szKeyName & "_repository_view_separater_" & szView
				if j = UBound(viewNameArray) Then
					lastGif = "images/tree/L.gif"
				End if
				If IsUnchecked(szKeyNameView) Then
					szChecked = ""
				Else
					szChecked = " CHECKED "
				End if
%>
    <%=szWhiteTag%><img src="<%=firstGif%>" align="absmiddle" border="0"><img src="<%=lastGif%>" align="absmiddle" BORDER="0"><input id="c<%=szKeyNameView%>" type="checkbox" value="ON" name="c<%=szKeyNameView%>" <%=g_ckboxChange%>="OnPropertyChange(this)" <%=szChecked%>><LABEL FOR="c<%=szKeyNameView%>"><img src="images/tree/netiqmachine.gif" align="absmiddle" class="icon" BORDER="0" ALT="<%=szView%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szView%></font></SPAN></LABEL><BR>
<%
			Next
			Set oViewNameDictionary = Nothing
		End if
%>
</div>
<%
	Next
%>
</div>
<%
End Function

function CreateKSTree()
	Dim recordset
	Set recordset = KSEventFilterTreeRecordset(Session("currentViewID"))
	szGroup = ""
	if recordset.EOF Then
		Response.write SC_NO_JOBS_CREATED_YET
		Exit Function
	End if
' creating a tree from a recordset is too hard.
' Transform the recordset into a dictionary, and then create
' the tree from the dictionary
	Set groupDictionary = CreateObject("Scripting.Dictionary")
	while not recordset.EOF
		szFullName = recordset("KSName")
		nPos = Instr(szFullName, ":")
		if nPos > 0 Then
			szFullName = Right(szFullName, Len(szFullName) - nPos)
		End if
		nPos = InStr(szFullName, "_")
		szThisGroup = Left(szFullName, nPos - 1)
		szThisGroup = UCase(szThisGroup)
		szShortName = Right(szFullName, Len(szFullname) - nPos)
		if groupDictionary.Exists(szThisGroup) Then
			Set itemDictionary = groupDictionary.Item(szThisGroup)
		Else
			Set itemDictionary = CreateObject("Scripting.Dictionary")
			groupDictionary.Add szThisGroup, itemDictionary
		End if
		if not itemDictionary.Exists(szShortName) Then
			itemDictionary.Add szShortName, szShortName
		End if
		recordset.MoveNext
	Wend
' close recordset here
%>
<div ID="m1Parent" class="parent"><a name="m1a" HREF="JavaScript:FolderExpand('m1', 'top')"><img name="m1Tree" id="m1Tree" src="images/tree/m2plus.gif" align="absmiddle" BORDER="0"></a><input id="c1" type="checkbox" value="ON" name="c1" <%=g_ckboxChange%>="OnPropertyChange(this)"><LABEL FOR="c1"><img name="m1Folder" id="m1Folder" src="images/tree/netiqworld.gif" align="absmiddle" class="icon" ALT="<%=SC_ALL_KNOWLEDGE_SCRIPTS%>"><SPAN class="item"><font color="black" size="2" class="item"><%=SC_ALL_KNOWLEDGE_SCRIPTS%></font></SPAN></LABEL></div>
<div ID="m1Child" class="child">
<%
	firstGif = "images/tree/I.gif"
	plusGif = "images/tree/tplus.gif"
	a = groupDictionary.keys
	for i = 0 to groupDictionary.Count - 1
		szGroup = a(i)
		if i = groupDictionary.Count - 1 Then
			szFolderExpandArgument = ", 'last'"
			firstGif = "images/tree/white.gif"
			plusGif = "images/tree/Lplus.gif"
		End if
%>
  <div ID="m<%=szGroup%>Parent" class="parent"><%=szWhiteTag%><a name="<%=szGroup%>a" HREF="JavaScript:FolderExpand('m<%=szGroup%>'<%=szFolderExpandArgument%>)"><img name="m<%=szGroup%>Tree" id="m<%=szGroup%>Tree" src="<%=plusGif%>" align="absmiddle" BORDER="0"></a><input id="c<%=szGroup%>" type="checkbox" value="ON" name="c<%=szGroup%>" <%=g_ckboxChange%>="OnPropertyChange(this)"><img name="m<%=szGroup%>Folder" id="m<%=szGroup%>Folder" src="images/tree/foldericon.gif" align="absmiddle" class="icon" ALT="<%=szGroup%>"><LABEL FOR="c<%=szGroup%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szGroup%></font></SPAN></LABEL></div>
  <div ID="m<%=szGroup%>Child" CLASS="child">
<%
		Set itemDictionary = groupDictionary.Item(a(i))
		b = itemDictionary.keys
		lastGif = "images/tree/T.gif"
		for j = 0 to itemDictionary.Count - 1
			szShortName = b(j)
			if j = itemDictionary.Count - 1 Then
				lastGif = "images/tree/L.gif"
			End if
%>
    <%=szWhiteTag%><img src="<%=firstGif%>" align="absmiddle" border="0"><img src="<%=lastGif%>" align="absmiddle" BORDER="0"><input id="c<%=szGroup & "_" & szShortName%>" type="checkbox" value="ON" name="c<%=szGroup & "_" & szShortName%>" <%=g_ckboxChange%>="OnPropertyChange(this)"><LABEL FOR="c<%=szGroup & "_" & szShortName%>"><img src="images/tree/netiqmachine.gif" align="absmiddle" class="icon" BORDER="0" ALT="<%=szShortName%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szShortName%></font></SPAN></LABEL><BR>
<%
		Next
%>
</div>
<%
	Next

%>
</div>
<%

End Function

function CreateItemValue(szObject,szSelected)
	CreateItemValue = szObject & DELIMITER & szSelected
End function

function GetObjectName(szItemVal)
	retVal = ""
	nPos = InStr(szItemVal, DELIMITER)
	If not IsNull(nPos) Then
		if nPos > 0 then
			retVal = Left(szItemVal, nPos-1)
		end if
	end if
	GetObjectName = retVal
end function

function GetSelectedValue(szItemVal)
	retVal = ""
	nPos = InStr(szItemVal, DELIMITER)
	nLen = Len(szItemVal)
	If not IsNull(nPos) Then
		if nPos > 0 then
			retVal = Right(szItemVal, nLen-nPos)
		end if
	end if
	GetSelectedValue = retVal
end function

function CreateMatchingTree()
	szGroup = ""
	bKSBag = IsKSBag(Session("jobprop_ksstatus"))
	nCurrentVersID = Session("jobprop_nCurrentVersID")
	
	if Len(Request("memberIndex")) > 0 Then
		ksgmemberIdx = CInt(Request("memberIndex")) 'a ksbag member
	else
		ksgmemberIdx = 0
	end if
	
	if bKSBag then
		if Len(Request("versID")) > 0 Then
			nMemberVersID = CInt(Request("versID"))
		else
			nMemberVersID = GetHighestVersID(ksgmemberIdx)
		End if
	End if
	'if recordset.EOF Then
	'	Response.write SC_NO_JOBS_CREATED_YET
	'	Exit Function
	'End if
	
' creating a tree from a recordset is too hard.
' Transform the recordset into a dictionary, and then create
' the tree from the dictionary

	if not bKSBag then
		machArray = Split(Session("jobprop_MatchingMachines_" & nCurrentVersID), DELIMITER)
	else
		machArray = Split(Session("jobprop_KSGMatchingMachines_" & ksgmemberIdx & "_" & nMemberVersID), DELIMITER)
'Response.Write "nMemberVersID="	&nMemberVersID
		'machArray = Split(Session("jobprop_szMachines"), DELIMITER)
	end if
	nMachineCount = UBound(machArray) + 1
	Set machDictionary = CreateObject("Scripting.Dictionary")
'Response.Write "nummachines=" & nMachineCount
	for iMach = 0 to UBound(machArray)'nMachineCount
		machname = machArray(iMach)
'Response.Write "machname=" & machname
		if not bKSBag then
'Response.Write "notksg"		
			objArray = Split(Session("jobprop_objname_" & machname), DELIMITER)
			objIDArray = Split(Session("jobprop_objid_" & machname), DELIMITER)
			selArray = Split(Session("jobprop_objselect_" & machname), DELIMITER)
		else
'Response.Write ksgmemberIdx
			'objArray = Split(Session("jobprop_KSGMatchingName_" & ksgmemberIdx & "_" & iMach), DELIMITER)	
			'selArray = Split(Session("jobprop_KSGMatchingSelected_" & ksgmemberIdx & "_" & iMach), DELIMITER)			
			objArray = Split(Session("jobprop_KSGMatchingName_" & ksgmemberIdx & "_" & machname), DELIMITER)
			objIDArray = Split(Session("jobprop_KSGMatchingObjID_" & ksgmemberIdx & "_" & machname), DELIMITER)
			selArray = Split(Session("jobprop_KSGMatchingSelected_" & ksgmemberIdx & "_" & machname), DELIMITER)
'Response.Write "jobprop_KSGMatchingSelected_" & ksgmemberIdx & "_" & machname & "=" & Session("jobprop_KSGMatchingSelected_" & ksgmemberIdx & "_" & machname)
'Response.Write Ubound(selArray)				
		end if
'Response.Write Ubound(objIDArray)		
		nObjCount = UBound(objArray) + 1
		if machDictionary.Exists(machname) Then
			Set itemDictionary = machDictionary.Item(machname)
		Else
			Set itemDictionary = CreateObject("Scripting.Dictionary")
			machDictionary.Add machname, itemDictionary
		End if

		for iObj = 0 to UBound(objArray)'nObjCount
			itemDictionary.Add objIDArray(iObj), CreateItemValue(objArray(iObj),selArray(iObj))
		next
	next
'End if

	'ONLY SHOW A TREE IF THERE ARE COMPUTERS THAT MATCH THE CURRENT KS
	if nMachineCount > 0 then
%>
<div ID="m1Parent" class="parent"><a name="m1a" HREF="JavaScript:FolderExpand('m1', 'top')"><img name="m1Tree" id="m1Tree" src="images/tree/m2plus.gif" align="absmiddle" BORDER="0"></a><input id="c1" type="checkbox" value="ON" name="c1" <%=g_ckboxChange%>="OnPropertyChange(this)" DISABLED><LABEL FOR="c1"><img name="m1Folder" id="m1Folder" src="images/tree/netiqworld.gif" align="absmiddle" class="icon" ALT="<%=Session("currentViewName")%>"><SPAN class="item"><font color="black" size="2" class="item">&nbsp;</font></SPAN></LABEL></div>
<div ID="m1Child" class="child">
<%
	firstGif = "images/tree/I.gif"
	plusGif = "images/tree/tplus.gif"
	a = machDictionary.keys
	for i = 0 to machDictionary.Count - 1
		szGroup = a(i)
		if i = machDictionary.Count - 1 Then
			szFolderExpandArgument = ", 'last'"
			firstGif = "images/tree/white.gif"
			plusGif = "images/tree/Lplus.gif"
		End if
		Set itemDictionary = machDictionary.Item(a(i))
		'objKeys = itemDictionary.keys
		objItems = itemDictionary.items
		for iKeys = 0 to itemDictionary.Count - 1
			szSelected = GetSelectedValue(objItems(iKeys))
'Response.Write "szselected=" &szSelected			
			if szSelected = "1" then
				szChecked = " CHECKED "
				exit for
			else
				szChecked = ""
			end if
		next
		
		
		
%>
  <div ID="m<%=szGroup%>Parent" class="parent"><%=szWhiteTag%><a name="<%=szGroup%>a" HREF="JavaScript:FolderExpand('m<%=szGroup%>'<%=szFolderExpandArgument%>)"><img name="m<%=szGroup%>Tree" id="m<%=szGroup%>Tree" src="<%=plusGif%>" align="absmiddle" BORDER="0"></a><input id="c<%=szGroup%>" type="checkbox" value="ON" name="c<%=szGroup%>" <%=g_ckboxChange%>="OnPropertyChange(this)" <%=szChecked%>><img name="m<%=szGroup%>Folder" id="m<%=szGroup%>Folder" src="images/tree/foldericon.gif" align="absmiddle" class="icon" ALT="<%=szGroup%>"><LABEL FOR="c<%=szGroup%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szGroup%></font></SPAN></LABEL></div>
  <div ID="m<%=szGroup%>Child" CLASS="child">
<%
		b = itemDictionary.keys
		objItems = itemDictionary.items
		plusGif = "images/tree/L.gif"
		lastGif = "images/tree/T.gif"			'//ENG186074.
		for j = 0 to itemDictionary.Count - 1
			szShortName = GetObjectName(objItems(j))
			szSelected = GetSelectedValue(objItems(j))
			szObjectID = b(j)
'Response.Write "szselected=" &szSelected			
			if szSelected = "1" then
				szChecked = " CHECKED "				
			else
				szChecked = ""
			end if
			if j = itemDictionary.Count - 1 Then
				lastGif = "images/tree/L.gif"
			End if
%>
    <%=szWhiteTag%><img src="<%=firstGif%>" align="absmiddle" border="0">
    <%if j>0 then%><%=szWhiteTag%><%end if%>
    <%if j=0 then%><img src="<%=plusGif%>" align="absmiddle" BORDER="0">
    <%else%><img src="<%=lastGif%>" align="absmiddle" BORDER="0">
    <%end if%>
    <input id="c<%=szGroup & "\\" & szShortName%>" type="checkbox" value="ON" name="c<%=szGroup & "\\" & szObjectID%>" <%=g_ckboxChange%>="OnPropertyChange(this)" <%=szChecked%>><LABEL FOR="c<%=szGroup & "\\" & szShortName%>"><img src="images/no-comment.gif" align="absmiddle" class="icon" BORDER="0" ALT="<%=szShortName%>"><SPAN class="item"><font color="black" size="2" class="item"><%=szShortName%></font></SPAN></LABEL><BR>
<%
		Next
%>
</div>
<%
	Next

%>
</div>
<%
	End if
End Function




%>
<HTML>
<HEAD>

<script language="javascript" src="js/foldernav.js"></script>
<SCRIPT LANGUAGE="JavaScript" src="js/general.js"></SCRIPT>
<script language="javascript">
// maybe we need to put this in the head

var changingProperties = false;  // there's something terribly wrong with the IE 5 call stack.  Local variables are getting overwritten.
var szMode = "<%=szMode%>";
var SetCheckCallback = <%=g_szSetCheck%>; //only for non-IE browsers
var SetCheckExCallback = <%=g_szSetCheckEx%>; // for all supported browsers
//var disabledObjIDArray = new Array();
var g_nTopObjID; // this will be set later in the script and used in onLoad
var g_IgnoreDisabledCheckBox = <%=g_IgnoreDisabledCheckBox%>;

<%
objIDArray = Split(Session("Tree_disabledObjectIDs"), ",")
'Debug here
'for i = LBound(objIDArray) to UBound(objIDArray)
'Response.write "disabledObjIDArray[" & i &"] = " & objIDArray(i) & chr(10)
'Next
%>

function OnLoad()
{
	FolderInit();
	try
	{
		FolderExpand('m' + g_nTopObjID, 'top');
	}
	catch (e)
	{
		return -1;
	}

    
// testing 
//	SetCheckByName("QUOC")
//	SetCheckByKSName("NT_MemUtil");
	if (szMode == "portal" || szMode == "matching")
	{	
		UpdateForm();
	}
	if (szMode == "matching")
	{
		ExpandAll();
	}
	
	// NN6 - let the parent window set the checks
	if (szMode == "checkbox" || szMode == "ks")
	{	
		//code fork
		if (!IsIE() && SetCheckCallback)		
		{
			parent.window.SetCheck();
		}
		else if (SetCheckExCallback)
		{
			try
			{
				parent.window.SetCheck();
			}
			catch (e) {}
		}
				
		
	}
	if (szMode != "radiobutton")
	{	
		return;
	}
// master is already selected
// this is wrong.  we need the top object id, not 1
///	document.form1.selectedObjects.value = "1"	
// we have to go through every input and look for the correct value

	//nn6 compatability
	inputTagsCollection = document.getElementsByTagName("INPUT")
//alert(inputTagsCollection.length);	
	for (i = 0; i < inputTagsCollection.length; i++)
	{
		if (inputTagsCollection[i].type != "radio")
		{
			continue;
		}
//		for (j = 0; j < disabledObjIDArray.length; j++)
//		{
//
//			if (inputTagsCollection[i].value == disabledObjIDArray[j])
//			{
//				inputTagsCollection[i].disabled = true;
//				inputTagsCollection[i].checked = false;
//			}
//		}
	}
	//nn6 compatability
	oMasterRadio = document.getElementsByName("R1");
	nLength = parseInt(oMasterRadio.length);
	//alert(nLength);
	if (isNaN(nLength))
	{
// There is only one group, so we can't access array members
		if (oMasterRadio.disabled == false)
		{
			document.form1.selectedObjects.value = g_nTopObjID;
		}
   	}
	else
	{
//alert("hi");
		if (oMasterRadio[0].disabled == false)
		{
			document.form1.selectedObjects.value = g_nTopObjID;
//			alert(document.form1.selectedObjects.value);
		}
	}
	if (SetCheckExCallback)
	{
		try
		{
			parent.window.SetCheck();
		}
		catch (e) {}
	}
}

//onload = OnLoad;

// Save the state of the tree in a form field
function UpdateForm()
{
	var szNode;
//alert("update form called");
	//nn6 compatability
	inputTagsCollection = document.getElementsByTagName("INPUT");
	szObjectList = "";
	if (szMode == "checkbox") 
	{
		for (i = 0; i < inputTagsCollection.length; i++)
		{
			if (inputTagsCollection[i].type != "checkbox")
			{
				continue;
			}
			//if (!inputTagsCollection[i].checked)
			if (!IsSelected(inputTagsCollection[i]))
			{
				continue;
			}
			nObjID = inputTagsCollection[i].name.substring(1);
// ignore master
			if (nObjID == 1)
			{
				continue;
			}	
			if (szObjectList.length == 0)
			{
				szObjectList = nObjID;
			}
			else
			{
				szObjectList = szObjectList + "," + nObjID;
			}
		}
		document.form1.selectedObjects.value = szObjectList;
	}
	else if (szMode == "ks") 
	{
		for (i = 0; i < inputTagsCollection.length; i++)
		{
			if (inputTagsCollection[i].type != "checkbox")
			{
				continue;
			}
			//if (!inputTagsCollection[i].checked)
			if (!IsSelected(inputTagsCollection[i]))
			{
				continue;
			}
			szKsName = inputTagsCollection[i].name.substring(1);
			if (szKsName.indexOf("_") < 0)
			{
				continue;
			}
			if (szObjectList.length == 0)
			{
				szObjectList = szKsName;
			}
			else
			{
				szObjectList = szObjectList + ", " + szKsName;
			}
		}
		document.form1.selectedObjects.value = szObjectList;
	}
	else if (szMode == "matching") 
	{
		for (i = 0; i < inputTagsCollection.length; i++)
		{
			if (inputTagsCollection[i].type != "checkbox")
			{
				continue;
			}
			//if (!inputTagsCollection[i].checked)
			if (!IsSelected(inputTagsCollection[i]))
			{
				continue;
			}
			szKsName = inputTagsCollection[i].name.substring(1);
			if (szKsName.indexOf("\\") < 0)
			{
				continue;
			}
			if (szObjectList.length == 0)
			{
				szObjectList = szKsName;
			}
			else
			{
				szObjectList = szObjectList + ", " + szKsName;
			}
		}
		document.form1.selectedObjects.value = szObjectList;
//alert(szObjectList);
	}
	else if (szMode == "portal")
	{
// return the nodes that are unmarked
		for (i = 0; i < inputTagsCollection.length; i++)
		{
			if (inputTagsCollection[i].type != "checkbox")
			{
				continue;				
			}
			if (IsSelected(inputTagsCollection[i]))
			{
				//alert("checked1");
				continue;				
			}			
				
			szNode = inputTagsCollection[i].name.substring(1);	
			//test1 = inputTagsCollection[i].name;
			//test2 = test1.substring(1);
			//alert(szNode);
			//szNode = test2;
			if (szNode.indexOf("_server_repository_separater_") < 0)
			{//alert("in cont");
				continue;				
			}
//			szNode = szNode.replace(/_server_separater_/, "\\");
//			szNode = szNode.replace(/_server_repository_separater_/, ":");
//		szModifiedServer = Replace(szServer, "\", "_server_separater_")
//		szKeyName = szModifiedServer & "_serverrepositoryseparater_" & szRepository ' damn xml namespaces
			if (szObjectList.length == 0)
			{
				szObjectList = szNode;
			}
			else
			{
				szObjectList = szObjectList + "," + szNode;
			}
//			alert(szNode);
		}
		document.form1.selectedObjects.value = szObjectList;
	}
	if (szMode == "radiobutton") 
	{
		for (i = 0; i < inputTagsCollection.length; i++)
		{
			if (inputTagsCollection[i].type != "radio")
			{
				continue;
			}
			//if (!inputTagsCollection[i].checked)
			if (!IsSelected(inputTagsCollection[i]))
			{
				continue;
			}
			nObjID = inputTagsCollection[i].id.substring(1);
//alert(nObjID);			
// ignore master
			/*
			if (nObjID == 1)
			{
				continue;
			}
			*/	
			if (szObjectList.length == 0)
			{
				szObjectList = nObjID;
			}
			else
			{
				szObjectList = szObjectList + "," + nObjID;
			}
		}
		document.form1.selectedObjects.value = szObjectList;
	}
//	document.form1.selectedObjects.value = "foo\\bar:ick";
//	alert(document.form1.selectedObjects.value);
}

function IsSelected(oCheckbox)
{
	//alert("node=" + oCheckbox.name);
	parentnode = oCheckbox.parentNode;
	//alert("parentnode=" + parentnode.id);
	//alert("parentnodetype=" + parentnode.style.display);
	//szParentDisplay = parentnode.style.display;
	if (parentnode.style.display == "none")
	{
		parentnode.style.display = "block";
		//alert("in block");
		if (oCheckbox.checked)
		{
			//alert("checked2");
			parentnode.style.display = "none";
			return true;				
		}	
		else
		{
			//alert("not checked2");
			parentnode.style.display = "none";
		}
	}
	else
	{
		if (oCheckbox.checked)
		{
			//alert("checked1");
			return true;				
		}			
		//else
		//	alert("not checked1");
	}	
	return false;
}

function OnPropertyChange(localControl)
{
	if (szMode == "checkbox")
	{
		OnCheckBoxPropertyChange(localControl)
	}
	else if (szMode == "radiobutton")
	{
		document.form1.selectedObjects.value = localControl.value;
	}
	else if (szMode == "ks")
	{
		OnCheckBoxPropertyChange(localControl)
	}
	else if (szMode == "matching")
	{
		OnCheckBoxPropertyChange(localControl)
	}
	else if (szMode == "portal")
	{
		OnCheckBoxPropertyChange(localControl)
	}
}

function OnCheckBoxPropertyChange(localcheckbox)
{
	var oParent, nPropagate, nDontPropagateUp, szMode;
	nPropagate = <%=g_nPropagate%>;
	nDontPropagateUp = <%=g_nDontPropagateUp%>;
	szMode = "<%=szMode%>";
	if (changingProperties == true)
	{
		return;
	}
	if (nPropagate == 0)
	{
		UpdateForm();
		return;
	}
	changingProperties = true;
// we need to determine whether this is a leaf node.  If so, skip to propagating upwards
// The parent of the checkbox should be a div.  The id of the div is a parent, then propagate downwards
	oParent = localcheckbox.parentNode;
	nPos = oParent.id.search(/Parent/)
	if (nPos > 0)
	{
// propagate the changes down to the children	
		szName = localcheckbox.name
		szName = szName.substring(1)
		szName = "m" + szName + "Child"
		szChildObject = "document.getElementById(\"" + szName + "\")";
		childObject = eval(szChildObject);
		//localtagsCollection = childObject.all.tags("INPUT")
		localtagsCollection = childObject.getElementsByTagName("INPUT")
		for (i=0; i < localtagsCollection.length; i++)
		{
			//localtagsCollection(i).checked = localcheckbox.checked;	
			if (g_IgnoreDisabledCheckBox)
			{
				if(localtagsCollection[i].disabled == false)
					localtagsCollection[i].checked = localcheckbox.checked;	
			}
			else
				localtagsCollection[i].checked = localcheckbox.checked;	
		}
	}
	if (localcheckbox.checked && nDontPropagateUp == 0) 
	{
// propagate the changes back up to the parent	
		oParent = localcheckbox.parentNode;
		nPos = -1
		while (nPos < 0)
		{
			id = oParent.id;
			if (id.length == 0)
			{
				break;
			}
			parentId = id.replace(/Child/i, "Parent");
			//oParentDiv = eval(parentId);
			oParentDiv = eval("document.getElementById(\"" + parentId + "\")");
			nPos = parentId.search(/m1Parent/);
			//oParentInput = oParentDiv.all.tags("INPUT")(0);
			oParentInput = oParentDiv.getElementsByTagName("INPUT")[0];
			oParentInput.checked = true;
			oParent = oParent.parentNode;
		}
	}

// 5.0 tri-state checkbox
// if all the children of a checkbox are checked or Un-checked, then the parent should be checked or un-checked recursively
	//if (oParentInput.checked && nDontPropagateUp == 0)
	if (nDontPropagateUp == 0) 
	{
		oParent = localcheckbox.parentNode;
		nPos = -1
		while (nPos < 0)
		{
			id = oParent.id;
			if (id.length == 0)
			{
				break;
			}
//alert(id);
			parentId = id.replace(/Child/i, "Parent");
			//oParentDiv = eval(parentId);
			oParentDiv = eval("document.getElementById(\"" + parentId + "\")");
			nPos = parentId.search(/m1Parent/);
			//oParentInput = oParentDiv.all.tags("INPUT")(0);
			oParentInput = oParentDiv.getElementsByTagName("INPUT")[0];
// see if all the children are checked
			//localtagsCollection = oParent.all.tags("INPUT")
			localtagsCollection = oParent.getElementsByTagName("INPUT")
//alert(localtagsCollection.length)
			bAllChecked = true;
			for (i=0; i < localtagsCollection.length; i++)
			{
				//if (!localtagsCollection(i).checked)
				//if (!localtagsCollection[i].checked)
				if ((localtagsCollection[i].checked == false && localcheckbox.checked) || (localtagsCollection[i].checked && localcheckbox.checked == false))
				{
					if (g_IgnoreDisabledCheckBox)
					{
						if(localtagsCollection[i].disabled == false)
						{
							bAllChecked = false;
							break;
						}
					}
					else
					{
						bAllChecked = false;
						break;
					}
				}
			}
			if (bAllChecked)
			{
				//oParentInput.checked = true; //Diwakar
				oParentInput.checked = localcheckbox.checked;
			}
			oParent = oParent.parentNode;
		}		
	}
	if (localcheckbox.checked && szMode == "portal")
	{
// propagate up one level up from the leaf level, but not to the top level
		oParent = localcheckbox.parentNode;
		nPos = -1
		while (nPos < 0) //Diwakar - Upward nevigation
		{
			id = oParent.id;
			parentId = id.replace(/Child/i, "Parent");
			parentId = "document.getElementById(\"" + parentId + "\")";
			oParentDiv = eval(parentId);
			nPos = parentId.search(/m1Parent/);
			//oParentInput = oParentDiv.all.tags("INPUT")(0);
			oParentInput = oParentDiv.getElementsByTagName("INPUT")[0];
			oParentInput.checked = true;
			
			oParent = oParent.parentNode;
		}
	}
	if (localcheckbox.checked && szMode == "matching")
	{
// propagate up one level up from the leaf level, but not to the top level
		oParent = localcheckbox.parentNode;
		id = oParent.id;
		parentId = id.replace(/Child/i, "Parent");
		parentId = "document.getElementById(\"" + parentId + "\")";
		oParentDiv = eval(parentId);
		//oParentInput = oParentDiv.all.tags("INPUT")(0);
		oParentInput = oParentDiv.getElementsByTagName("INPUT")[0];
		oParentInput.checked = true;
	}
	UpdateForm();
	changingProperties = false;
}

function foo()
{
	alert("foo");
}

function SetCheckByName(szName, bPropagate)
{
	var i, szMachine, nObjID, oCheckbox;
	for (i = 0; i < g_szMachineNameArray.length; i++)	
	{
		szMachine = g_szMachineNameArray[i];
//		alert(szMachine);
		nObjID = g_nObjIDArray[i];
		if (szMachine == szName)
		{
//			alert(nObjID);
			try {
				//oCheckbox = eval("c" + nObjID);
				oCheckbox = eval("document.getElementById(\"c" + nObjID + "\")");
			} catch (e) {
// most likely the user is in a different view
			}
			if (bPropagate)
				oCheckbox.click();			
			else
				oCheckbox.checked = true;
//			oCheckbox.disabled = true;
//			oCheckbox.click();
//			alert(oCheckbox.checked);
//			UpdateForm();
		}
		else if (szMachine.indexOf(":" + szName) > 0)
		{
			try {
				oCheckbox = eval("document.getElementById(\"c" + nObjID + "\")");
			} catch (e) {
// most likely the user is in a different view
			}
			if (bPropagate)
				oCheckbox.click();			
			else
				oCheckbox.checked = true;
		}
	}
}
function SetCheckByObjID(nObjID)
{
	var oCheckbox;
	try {
		oCheckbox = eval("document.getElementById(\"c" + nObjID + "\")");
		oCheckbox.checked = true;
	} catch (e) {
// most likely the user is in a different view
	}
}

function SetCheckByKSName(szName)
{
	var oCheckbox;
	oCheckbox = window.document.getElementById("c" + szName);
	oCheckbox.checked = true;
}

function SetButtonByObjID(nObjID)
{
	var oButton;
	try {
		oButton = eval("document.getElementById(\"c" + nObjID + "\")");
		oButton.checked = true;
	} catch (e) {
// most likely the user is in a different view
	}
}
</script>
</HEAD>
<BODY bgcolor="white">
<FORM name="form1">
<input type="HIDDEN" name="selectedObjects" value="">

<%
'NN6 - for a tree with radio buttons, the buttons need to be within a form to enforce single select
select case szMode
	case "portal"
		CreatePortalTree()
    case "ks"
        CreateKSTree()
    case "matching"
        CreateMatchingTree()
    case else
        CreateObjectTree()
End Select
CloseConnection
Session("Tree_disabledObjectIDs") = ""
%>
</FORM>
</BODY>
</HTML>

<SCRIPT LANGUAGE="JavaScript">
<%
if Len(g_nTopObjID) = 0 Then
	g_nTopObjID = 1
End If
%>
g_nTopObjID = <%=g_nTopObjID%>;
onload = OnLoad;

<%
' This is a mapping of object ids to machine names so that client side javascript 
' can force checkboxes to be checked
'				CreateCommaDelimitedString(g_nObjIDArray, nObjID)
'				CreateCommaDelimitedString(g_szMachineNameArray, szName)

%>
var g_nObjIDArray = Array(<%=g_nObjIDArray%>);
var g_szMachineNameArray = Array(<%=g_szMachineNameArray%>);
</SCRIPT>




