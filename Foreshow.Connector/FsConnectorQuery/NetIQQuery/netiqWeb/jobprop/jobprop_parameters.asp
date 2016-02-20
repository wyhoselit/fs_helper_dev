<!--#include File=../Resources.inc -->
<!--#include File=../netiqole.inc -->
<!--#include File=../adofunctions.inc-->
<!--#include File=../sqlquery.inc -->
<!--#include File=../cachedrecordset.inc -->
<!--#include File=../genericfunctions.inc -->
<!--#include File="Delimiter.inc"-->
<!--#include File="ksdata.inc"-->
<%
'Response.write Session("jobprop_ksid") & chr(10)
CheckLoginStatusFromWizardFrame()
nCurrentVersID = Session("jobprop_nCurrentVersID")
Dim valueString
valueString = ""
if len(Request("source")) > 0 then
	source = "addaction"
	actName = Request("source")
elseif len(Request("sourceindex")) > 0 then
	source = "editaction"
	actIndex = CInt(Request("sourceindex"))
else
	source = "ks"
end if

Dim g_propCount, g_szIndices
g_propCount = 0
g_szIndices = ""
g_overridesAvailable = false
g_overridesEnabled = false
'Response.Write "source=" & source

'get the indexing order for the parameters
 szParamIndices = Request("valArrayIndices")

'coming in from action properties, save kpp for action ks
savetmpAction = Request("savetmpAction")
if len(savetmpAction) > 0 then
'Response.write "test2=" &savetmpAction
	valArray = Split(Session("jobprop_tmpKPPValues"), DELIMITER2)
	if Len(Request("cbEnableOverrides")) > 0 then
		Session("jobprop_tmpOverridesEnabled") = true
	else
		Session("jobprop_tmpOverridesEnabled") = false
	end if
	if Session("jobprop_tmpvalueCount") = 1 then 'special cond
		if Len(Request("value1")) <= 0 then
			valueString = DELIMITER3
		else
			szRetVal = Request("value1")
			if szRetVal = String(8, DELIMITER) then 'a password field that was never modified by the user
				valueString = Session("jobprop_tmpKPPValues")
			else
				valueString = szRetVal
			end if
		end if
	else
		paramIndicesArray = Split(szParamIndices, ",")
		for i = 1 to Session("jobprop_tmpvalueCount")
			nIndex = FindInArray(paramIndicesArray, i-1)
			if nIndex >= 0 then
				szRetVal = Request("value" & CStr(nIndex+1))
	'Response.Write szRetVal & "-"		
				if szRetVal = String(8, DELIMITER) then 'a password field that was never modified by the user
					szRetVal = valArray(nIndex)
				end if
				if (i < Session("jobprop_tmpvalueCount")) then
					valueString = valueString & szRetVal & DELIMITER2
				else
					valueString = valueString & szRetVal
				end if
			end if
		next
	end if
	Session("jobprop_tmpKPPValues") = valueString
%>
<script language=javascript>
//try
//CloseGlobalWindows();
parent.close();
</script>
<%	
	
	Response.End
end if




'coming in from ks properties, save kpp for current ks
submitAction = Request("submitAction")
valueString = ""
if len(submitAction) > 0 then
'Response.write "test1=" &submitAction
	valArray = Split(Session("jobprop_KPPValues_" & nCurrentVersID), DELIMITER)
	if Len(Request("cbEnableOverrides")) > 0 then
		Session("jobprop_OverridesEnabled_" & nCurrentVersID) = true
	else
		Session("jobprop_OverridesEnabled_" & nCurrentVersID) = false
	end if

	if Session("jobprop_valueCount") = 1 then 'special cond
		if Len(Request("value1")) <= 0 then
			valueString = DELIMITER3
		else
			szRetVal = Request("value1")
			if szRetVal = String(8, DELIMITER) then 'a password field that was never modified by the user
				valueString = Session("jobprop_KPPValues_" & nCurrentVersID)
			else
				valueString = szRetVal
			end if
		end if
	else
		paramIndicesArray = Split(szParamIndices, ",")
'Response.Write szParamIndices
		
		for i = 1 to Session("jobprop_valueCount")			
			nIndex = FindInArray(paramIndicesArray, i-1)
			if nIndex >= 0 then
'Response.Write "<br>"& "i=" & i & " nIndex="&nIndex
				szRetVal = Request("value" & CStr(nIndex+1))
				if szRetVal = String(8, DELIMITER) then 'a password field that was never modified by the user
					szRetVal = valArray(nIndex)
				end if
				if (i < Session("jobprop_valueCount")) then				
					valueString = valueString & szRetVal & DELIMITER
				else
					valueString = valueString & szRetVal
				end if
			end if
		next
	end if
	Session("jobprop_KPPValues_" & nCurrentVersID) = valueString
	
	'Check to see if we need to switch versions
	szSwitchVersion = Request("switchVersion")
	if Len(szSwitchVersion) > 0 then
		nSwitchVersion = CInt(szSwitchVersion)
		if Session("jobprop_nCurrentVersID") <> nSwitchVersion then
			Session("jobprop_nCurrentVersID") = nSwitchVersion
		end if
	end if
		%>
		<script language=javascript>
		parent.propmenu.GotoCurrentPage('<%=submitAction%>');
		</script>
		<%	
	
		Response.End
	
end if



'load ks parameters table
if source = "ks" then
	if not Session("jobprop_valueIsLoaded_" & nCurrentVersID) then
		FetchKSValues(nCurrentVersID)
	end if	
	g_overridesAvailable = Session("jobprop_HasOverrides_" & nCurrentVersID)
	g_overridesEnabled = Session("jobprop_OverridesEnabled_" & nCurrentVersID)
	nameArray = Split(Session("jobprop_KPPNames_" & nCurrentVersID), DELIMITER)
	msgArray = Split(Session("jobprop_KPPMsgs_" & nCurrentVersID), DELIMITER)
	overrideArray = Split(Session("jobprop_KPPOverrides_" & nCurrentVersID), DELIMITER)
	valArray = Split(Session("jobprop_KPPValues_" & nCurrentVersID), DELIMITER)
	unitArray = Split(Session("jobprop_KPPUnits_" & nCurrentVersID), DELIMITER)
	typeArray = Split(Session("jobprop_KPPTypes_" & nCurrentVersID), DELIMITER)
	minArray = Split(Session("jobprop_KPPMinVals_" & nCurrentVersID), DELIMITER)
	maxArray = Split(Session("jobprop_KPPMaxVals_" & nCurrentVersID), DELIMITER)
	legalArray = Split(Session("jobprop_KPPLegalChars_" & nCurrentVersID), DELIMITER)
	sizeArray = Split(Session("jobprop_KPPMaxSizes_" & nCurrentVersID), DELIMITER)
	pwdArray = Split(Session("jobprop_KPPIsPwds_" & nCurrentVersID), DELIMITER)
	requiredArray = Split(Session("jobprop_KPPIsRequireds_" & nCurrentVersID), DELIMITER)
	controlArray = Split(Session("jobprop_KPPControlTypes_" & nCurrentVersID), DELIMITER)
	itemlistArray = Split(Session("jobprop_KPPItemLists_" & nCurrentVersID), DELIMITER)
	parentArray = Split(Session("jobprop_KPPParents_" & nCurrentVersID), DELIMITER)
	folderArray = Split(Session("jobprop_KPPFolderTypes_" & nCurrentVersID), DELIMITER)
	
	descWidth = 310
'	Response.Write UBound(msgArray)
'	Response.Write UBound(valArray)
'	Response.Write UBound(unitArray)
'	Response.Write UBound(typeArray)
'	Response.Write UBound(minArray)
'	Response.Write UBound(maxArray)
'	Response.Write UBound(legalArray)
'	Response.Write UBound(sizeArray)
'	Response.Write UBound(pwdArray)
'	Response.Write UBound(requiredArray)
elseif source = "addaction" then
	if not Session("jobprop_tmpActionName") = actName then
		FreeActionKSValues
		Session("jobprop_tmpValueCount") = -1
	end if
	if not Session("jobprop_tmpvalueIsLoaded") then
		'Session("jobprop_ActionParam")				
		FetchKSActionValues actName, nCurrentVersID
	end if	
	g_overridesAvailable = Session("jobprop_tmpHasOverrides")
	g_overridesEnabled = Session("jobprop_tmpOverridesEnabled")
	nameArray = Split(Session("jobprop_tmpKPPNames"), DELIMITER2)
	msgArray = Split(Session("jobprop_tmpKPPMsgs"), DELIMITER2)
	overrideArray = Split(Session("jobprop_tmpKPPOverrides"), DELIMITER2)
	valArray = Split(Session("jobprop_tmpKPPValues"), DELIMITER2)
	unitArray = Split(Session("jobprop_tmpKPPUnits"), DELIMITER2)
	typeArray = Split(Session("jobprop_tmpKPPTypes"), DELIMITER2)
	minArray = Split(Session("jobprop_tmpKPPMinVals"), DELIMITER2)
	maxArray = Split(Session("jobprop_tmpKPPMaxVals"), DELIMITER2)
	legalArray = Split(Session("jobprop_tmpKPPLegalChars"), DELIMITER2)
	sizeArray = Split(Session("jobprop_tmpKPPMaxSizes"), DELIMITER2)
	pwdArray = Split(Session("jobprop_tmpKPPIsPwds"), DELIMITER2)
	requiredArray = Split(Session("jobprop_tmpKPPIsRequireds"), DELIMITER2)
	controlArray = Split(Session("jobprop_tmpKPPControlTypes"), DELIMITER)
	itemlistArray = Split(Session("jobprop_tmpKPPItemLists"), DELIMITER)
	parentArray = Split(Session("jobprop_tmpKPPParents"), DELIMITER)
	folderArray = Split(Session("jobprop_tmpKPPFolderTypes"), DELIMITER)
	descWidth = 240
	Session("jobprop_tmpValueCount") = UBound(msgArray) + 1
'	Response.Write "-" &actName
'	Response.Write UBound(msgArray)
'	Response.Write UBound(valArray)
'	Response.Write UBound(unitArray)
'	Response.Write UBound(typeArray)
'	Response.Write UBound(minArray)
'	Response.Write UBound(maxArray)
'	Response.Write UBound(legalArray)
'	Response.Write UBound(sizeArray)
'	Response.Write UBound(pwdArray)
'	Response.Write UBound(requiredArray)
'	Response.End

elseif source = "editaction" then
'DONT WORRY ABOUT THIS FOR NOW
	if not Session("jobprop_tmpvalueIsLoaded") then
		nameArray = Split(Session("jobprop_ActionName_" & nCurrentVersID), DELIMITER)
		paramsArray = Split(Session("jobprop_ActionParam_" & nCurrentVersID), DELIMITER)
		overrideEnabledArray = Split(Session("jobprop_ActionOverridesEnabled_" & nCurrentVersID), DELIMITER)
		hasOverridesArray = Split(Session("jobprop_ActionHasOverrides_" & nCurrentVersID), DELIMITER)
		
'		Response.Write "-" & Ubound(paramsArray)
		actName = nameArray(actIndex)
'		Response.Write "-" &actName
		paramsVal = paramsArray(actIndex)
		overrideEnabledVal = CBool(overrideEnabledArray(actIndex))
		hasOverridesVal = CBool(hasOverridesArray(actIndex))
		if paramsVal <> " " then
'			Response.Write "params is stored"
			FetchKSActionValues actName, nCurrentVersID 
			Session("jobprop_tmpKPPValues") = paramsVal
			Session("jobprop_tmpOverridesEnabled") = overrideEnabledVal
			Session("jobprop_tmpHasOverrides") = hasOverridesVal
			'valArray = Split(paramsVal, DELIMITER2)
		else
'			Response.Write "params is not stored"
			FetchKSActionValues actName, nCurrentVersID
			'valArray = Split(Session("jobprop_tmpKPPValues"), DELIMITER2)
		end if
		'Session("jobprop_ActionParam")				
		
	end if
	'if not Session("jobprop_tmpvalueIsLoaded") then
	g_overridesAvailable = Session("jobprop_tmpHasOverrides")
	g_overridesEnabled = Session("jobprop_tmpOverridesEnabled")
	nameArray = Split(Session("jobprop_tmpKPPNames"), DELIMITER2)
	msgArray = Split(Session("jobprop_tmpKPPMsgs"), DELIMITER2)
	overrideArray = Split(Session("jobprop_tmpKPPOverrides"), DELIMITER2)
	valArray = Split(Session("jobprop_tmpKPPValues"), DELIMITER2)
	unitArray = Split(Session("jobprop_tmpKPPUnits"), DELIMITER2)
	typeArray = Split(Session("jobprop_tmpKPPTypes"), DELIMITER2)
	minArray = Split(Session("jobprop_tmpKPPMinVals"), DELIMITER2)
	maxArray = Split(Session("jobprop_tmpKPPMaxVals"), DELIMITER2)
	legalArray = Split(Session("jobprop_tmpKPPLegalChars"), DELIMITER2)
	sizeArray = Split(Session("jobprop_tmpKPPMaxSizes"), DELIMITER2)
	pwdArray = Split(Session("jobprop_tmpKPPIsPwds"), DELIMITER2)
	requiredArray = Split(Session("jobprop_tmpKPPIsRequireds"), DELIMITER2)
	controlArray = Split(Session("jobprop_tmpKPPControlTypes"), DELIMITER)
	itemlistArray = Split(Session("jobprop_tmpKPPItemLists"), DELIMITER)
	parentArray = Split(Session("jobprop_tmpKPPParents"), DELIMITER)
	folderArray = Split(Session("jobprop_tmpKPPFolderTypes"), DELIMITER)
	descWidth = 240
	Session("jobprop_tmpValueCount") = UBound(valArray) + 1
		
end if

Function FindInArray(theArray, theElement)
	for ix = LBound(theArray) to UBound(theArray)
		if CInt(theElement) = CInt(theArray(ix)) Then
			FindInArray = ix
			Exit Function
		End if
	next
	FindInArray = -1
End Function

	numValues = UBound(msgArray) + 1
'Response.Write "-" &DELIMITER &"-" &DELIMITER2 &"-" &DELIMITER3
'Response.Write "numval=" &numValues
'Response.Write "-" &Session("jobprop_tmpKPPMsgs")
	'Response.Write "-" &msgArray(0)
	'Response.End
	if numValues = 1 then
		if valArray(0) = DELIMITER3 Then
			valArray(0) = ""
		end if
		if unitArray(0) = DELIMITER3 Then
			unitArray(0) = ""
		end if
		if typeArray(0) = DELIMITER3 Then
			typeArray(0) = ""
		end if
		if minArray(0) = DELIMITER3 Then
			minArray(0) = ""
		end if
		if maxArray(0) = DELIMITER3 Then
			maxArray(0) = ""
		end if
		if legalArray(0) = DELIMITER3 Then
			legalArray(0) = ""
		end if
		if sizeArray(0) = DELIMITER3 Then
			sizeArray(0) = ""
		end if
		if pwdArray(0) = DELIMITER3 Then
			pwdArray(0) = ""
		end if
		if requiredArray(0) = DELIMITER3 Then
			requiredArray(0) = ""
		end if
		if controlArray(0) = DELIMITER3 Then
			controlArray(0) = ""
		end if
		if itemlistArray(0) = DELIMITER3 Then
			itemlistArray(0) = ""
		end if
		if parentArray(0) = DELIMITER3 Then
			parentArray(0) = ""
		end if
		if folderArray(0) = DELIMITER3 Then
			folderArray(0) = ""
		end if
	end if

%>
<HTML>
<HEAD>
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/AMOC.css">
<LINK REL="stylesheet" TYPE="text/css" HREF="../StyleSheets/am+a.css">
<link rel="STYLESHEET" type="text/css" href="../appman_style.css">
</HEAD>
<BODY onLoad="Javascript:OnLoad();" leftmargin=0 topMargin=0>
<SCRIPT LANGUAGE="Javascript" src="../js/general.js">
</SCRIPT>

<%if source <> "ks" then%>
     <table border="0" width="100%" height="17" cellspacing="0">
      <tr>
        <td width="58" height="17" bgcolor="<%=Session("headingBgColor")%>"><img border="0" src="../images/appmanager.gif" ALT="<%=SC_NETIQ%>"></td>
        <td height="17" align="center" bgcolor="<%=Session("headingBgColor")%>"><font COLOR=#FFFFFF SIZE="5"><b><%=SC_EDIT_ACTION_PROPERTIES%></td>
      </tr> 
    </table>    
<%end if%>
<FORM id=form1 name=form1>
<%
function HiddenPwd(pwd)

end function

Class ParameterNode
	Public Name
	Public Description
	Public OverrideValue
	Public Value
	Public Unit
	Public DataType
	Public Min
	Public Max
	Public Legal
	Public Size
	Public Pwd
	Public Required
	Public Control
	Public Items
	Public Parent
	Public Folder
	Public TopLevelNode
	Public Child
	Public Sibling
	Public CurrentRow
	Public CurrentLevel
	Public ValArrayIdx 'zero based
	
	Function GetSpace
		For I = 1 To TopLevelNode.CurrentLevel - 1
			SpaceText = SpaceText & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
		Next
		GetSpace = SpaceText
	End Function
		
	Function GenerateHtml (nHeaderCount)
		Dim szHtml

		szHtml = ""
		' Generate the Html
		If Not(IsEmpty(Name)) Then
			nRow = TopLevelNode.CurrentRow
			if (nRow mod 2) = 0 Then
				szClass = "normrow"
				szBreakClass = ""
			else
				szClass = "altrow1"
				szBreakClass = "alt1break"
			End if
			nRow = nRow + 1

			If Folder > 0 Or Not(IsEmpty(Child)) Then
				openBold = "<b>"
				closeBold = "</b>"
			End If
			spaces = GetSpace

			' Generate the html for the description column
			szHtml = szHtml & "<TR>"& chr(10)
			szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=" & szClass & "><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=22 WIDTH=1></TD>"
			szHtml = szHtml & "<TD width=" & descWidth & " scope=""row"" CLASS=" & szClass & ">" & openBold & spaces & Description & "&nbsp;" & closeBold & "</TD>"

			' Generate the html for the values column
			for i = 1 to nHeaderCount
				szType = DataType
				if szType = "0" or szType = "1" then
					szInputSize = Size
				else
					szInputSize = "128"
				end if
				szValueName = "String" & i
				if i = 1 then
					g_szIndices = CreateCommaDelimitedString(g_szIndices, CStr(ValArrayIdx))

					szValue = Value
					szHiddenValue = szValue
					' Determine what control type it is
					If (Folder > 0 Or Not(IsEmpty(Child))) And Control <= 0 Then
						' Folder type, don't need to generate an input field
						szCtrlHtml = "<TD scope=""row"" CLASS=" & szClass & "><input type=hidden style=""width:30%"" id=a" & nrow & " size=35 maxlength=" & szInputSize & " value=" & szHiddenValue & "></input></TD>"
					elseif Control = 3 then
						' Combobox
						szInputType = "text"
						szComboboxArray = Split(Items, ",")
						szCtrlHtml = "<TD scope=""row"" CLASS=" & szClass & "><select style=""width:100%"" id=a" & nrow & ">"
						for j = 0 to UBound (szComboboxArray)
							szComboboxValue = Trim(szComboboxArray(j))
							
							'if value is enclosed in quotes, then strip them out
							if Left(szComboboxValue, 1) = Chr(34) then
								szComboboxValue = Mid(szComboboxValue, 2, Len(szComboboxValue)-2)
							end if
							szComboboxValue = Trim(szComboboxValue)
							szSelected = ""
							if szComboboxValue = szHiddenValue then
								szSelected = "selected"
							end if
							szCtrlHtml = szCtrlHtml & "<option value=""" & szComboboxValue & """ " & szSelected & ">" & szComboboxValue
						next
						szCtrlHtml = szCtrlHtml & "</select></TD>"
					elseif Control = 4 then
						' Checkbox
						szInputType = "checkbox"
						checkboxArray = Split(Items, ",")
						szCheckboxText = Trim(checkboxArray(0))
						szCheckedValue = Trim(checkboxArray(1))
						szUncheckedValue = Trim(checkboxArray(2))

						' Strip off the " from the string
						if Len(szCheckboxText) > 2 then
							szCheckboxText = Mid(szCheckboxText, 2, Len(szCheckboxText)-2)
						end if
						if Len(szCheckedValue) >  2  then
							szCheckedValue = Mid(szCheckedValue, 2, Len(szCheckedValue)-2)
						end if
						if Len(szUncheckedValue) > 2 then
							szUncheckedValue = Mid(szUncheckedValue, 2, Len(szUncheckedValue)-2)
						end if

						szChecked = ""
						if szCheckedValue = szHiddenValue then
							szChecked = "checked"
						end if
						szCtrlHtml = "<TD align=""left"" scope=""row"" CLASS=" & szClass & "><input type=" & szInputType & " style=""width:30%"" id=a" & nrow & " size=35 maxlength=" & szInputSize & " value=" & szHiddenValue & " " & szChecked & ">" & szCheckboxText & "</input></TD>"
					elseif UCase(Pwd) = "TRUE" then
						' Password
						if Len(szValue) > 0 then
							szHiddenValue = String(8, DELIMITER)
						else
							szHiddenValue = ""
						end if
						szValue = "" 'DONT PUT PLAIN TEXT PASSWORD IN HTML
						szInputType = "password"
						szCtrlHtml = "<TD scope=""row"" CLASS=" & szClass & "><input type=" & szInputType & " style=""width:100%"" id=a" & nrow & " size=35 maxlength=" & szInputSize & " value=""" & szHiddenValue & """></input></TD>"
					else
						' Regular text
						szInputType = "text"
						szCtrlHtml = "<TD scope=""row"" CLASS=" & szClass & "><input type=" & szInputType & " style=""width:100%"" id=a" & nrow & " size=35 maxlength=" & szInputSize & " value=""" & szHiddenValue & """></input></TD>"
					end if

					szHtml = szHtml & "<TD width=2 class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & szCtrlHtml
					szHtml = szHtml & "<TD ALIGN=RIGHT scope=""row"" CLASS=" & szClass & ">"
					szHtml = szHtml & "<input type=hidden value=""" & szValue & """ id=value" & nrow & " name=value" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & DataType & """ id=type" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Min & """ id=min" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Max & """ id=max" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Size & """ id=size" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Legal & """ id=legal" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Required & """ id=required" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Pwd & """ id=password" & nrow & ">"
					szHtml = szHtml & "<input type=hidden value=""" & Control & """ id=controltype" & nrow & ">"
					if Control = 4 then
						szHtml = szHtml & "<input type=hidden value=""" & szCheckedValue & """ id=checkedvalue" & nrow & ">"
						szHtml = szHtml & "<input type=hidden value=""" & szUncheckedValue & """ id=uncheckedvalue" & nrow & ">"
					end if
					szHtml = szHtml & "</TD>"
				elseif i = 2 and g_overridesAvailable then
					' Override values
					szValue = OverrideValue & "&nbsp;"
					szHtml = szHtml & "<TD width=2 class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & "<TD width=35 ALIGN=left scope=""row"" CLASS=" & szClass & ">" & szValue & "</TD>"
				else
					' Generate description for the units column
					szValue = Unit & "&nbsp;"
					szHtml = szHtml & "<TD width=2 class=" & szBreakClass & ">&nbsp;&nbsp;</TD>"
					szHtml = szHtml & "<TD width=35 ALIGN=left scope=""row"" CLASS=" & szClass & ">" & szValue & "</TD>"
				end if
			next
			szHtml = szHtml & "<TD CLASS=" & szClass & ">&nbsp;</TD>"
			szHtml = szHtml & "</TR>"& chr(10)
			
			TopLevelNode.CurrentRow = TopLevelNode.CurrentRow + 1
		End If

		' Get the children to generate the Html
		If Not(IsEmpty(TopLevelNode)) Then
			TopLevelNode.CurrentLevel = TopLevelNode.CurrentLevel + 1
		Else
			CurrentLevel = CurrentLevel + 1
		End If
		If Not(IsEmpty(Child)) Then
			szHtml = szHtml + Child.GenerateHtml (nHeaderCount)
		End If
		If Not(IsEmpty(TopLevelNode)) Then
			TopLevelNode.CurrentLevel = TopLevelNode.CurrentLevel - 1
		Else
			CurrentLevel = CurrentLevel - 1
		End If

		' Get the siblings to generate the Html
		If Not(IsEmpty(Sibling)) Then
			szHtml = szHtml + Sibling.GenerateHtml (nHeaderCount)
		End If
		
		GenerateHtml = szHtml
	End Function
	
	Function AddChild (newChild)
		If IsEmpty(Name) Then
			szName = "Top Level"
		Else
			szName = Name
		End If
		If IsEmpty(Child) Then
			Set Child = newChild
		Else
			Child.AddSibling (newChild)
		End If
	End Function
	
	Function AddSibling (newSibling)
		If IsEmpty(Sibling) Then
			Set Sibling = newSibling			
		Else
			Sibling.AddSibling (newSibling)
		End If
	End Function
	
	Function SearchAndAdd (newChild)
		SearchAndAdd = False
		If Not(IsEmpty(Child)) Then
			If Child.Name = newChild.Parent Then
				' Found the parent
				Child.AddChild (newChild)
				SearchAndAdd = True
				Exit Function
			Else
				SearchAndAdd = Child.SearchAndAdd (newChild)
				If SearchAndAdd = True Then
					Exit Function
				End If
			End If
		End If
		
		If Not(IsEmpty(Sibling)) Then
			If Sibling.Name = newChild.Parent Then
				' Found the parent
				Sibling.AddChild (newChild)
				SearchAndAdd = True
				Exit Function
			Else
				SearchAndAdd = Sibling.SearchAndAdd(newChild)
			End If
		End If
	End Function
End Class


Function CreateCustomPropertiesTable()
	Dim i, szHtml, szSubHeader, bRowAvailable, szClass, nRow, nColSpan, propCount, machCount
	propCount = 0
	nRow = 0
	szHtml = ""
	
	nViewID = Session("currentViewID")
	'nObjID = Request("ObjID")
	'nRootSrvObjID = Request("RootSrvObjID")
	'szComputerName = Request("ComputerName")
	propCount = UBound(valArray) + 1
	Session("jobprop_valueCount") = propCount
	
	szActionNameHeader = "<TABLE width=100% CELLPADDING=0 CELLSPACING=0 BORDER=0><tr><td width=10></td>&nbsp;<td><B>" & SC_ACTION & ": " & Session("jobprop_tmpActionName") & "<B></td></tr></table>" 
	
	if source = "ks" then
		szSubHeader = "" & "" & ""
	else
		szSubHeader = "" & szActionNameHeader & ""
	end if
'szSubHeader = "<BR>" & SC_TOTAL_CUSTOM_PROPERTIES & ": <B>" & propCount & "</B><BR><BR>"
	
	'CREATE TABLE HEADER
	szHtml = szHtml & "<TABLE width=100% CELLPADDING=0 CELLSPACING=0 BORDER=0><tr><td width=10></td>&nbsp;<td><TABLE ALIGN=right width=100% CELLPADDING=0 CELLSPACING=0 BORDER=0>"
	szHtml = szHtml & "<TR>"& chr(10)
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tl.gif BORDER=0 WIDTH=6></TD>"
	szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle><B CLASS=white>" & SC_DESCRIPTION & "</B></TD>"
	
	
	if g_overridesAvailable then
		nHeaderCount = 3
	else
		nHeaderCount = 2
	end if
	for i = 1 to nHeaderCount 
		szColumnName = "Header" & i
		if i = 1 then
			szColumn = SC_VALUE			
			szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
			szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 ALIGN=left VALIGN=middle COLSPAN=2><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)			
		end if
		if i = 2 then
			if g_overridesAvailable then
				szColumn = SC_OVERRIDE
				szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"			
				szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 ALIGN=left VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
			else
				szColumn = SC_UNITS 		
				szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
				szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 ALIGN=left VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
			end if
		end if					
		if i = 3 then		
			szColumn = SC_UNITS 		
				szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
				szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 ALIGN=left VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)		
		end if
		'szColumn = "columnname" & i 
'Response.write "szColumn: "&szColumnName
		'szHtml = szHtml & "<TD class=head1break>&nbsp;</TD>"
		'szHtml = szHtml & "<TD scope=""col"" CLASS=tablehead1 VALIGN=middle ><B CLASS=white>" & szColumn & "</B></TD>" & chr(10)
	next
	nColumns = nHeaderCount
	szHtml = szHtml & "<TD WIDTH=6 ALIGN=left VALIGN=top CLASS=tablehead1><IMG SRC=../images/c_bl_tr.gif BORDER=0 HEIGHT=8 WIDTH=6><BR><IMG SRC=../images/clear_dot.gif BORDER=0 HEIGHT=28 WIDTH=6></TD>"

	'HANDLE TABLE DATA
	nPropertiesCount = propCount
	g_propCount = propCount
	
	' Put the parameters into a class so it'll be easier to sort
	Dim parameterArray, bHasChildNodes
	ReDim parameterArray(nPropertiesCount)
	bHasChildNodes = false
	for iprop = 1 to nPropertiesCount 
		Set parameterArray(iprop-1) = New ParameterNode
		parameterArray(iprop-1).Name = nameArray(iprop-1)
		parameterArray(iprop-1).Description = msgArray(iprop-1)
		parameterArray(iprop-1).OverrideValue = overrideArray(iprop-1)		
		parameterArray(iprop-1).Value = valArray(iprop-1)
		parameterArray(iprop-1).Unit = unitArray(iprop-1)
		parameterArray(iprop-1).DataType = typeArray(iprop-1)
		parameterArray(iprop-1).Min = minArray(iprop-1)
		parameterArray(iprop-1).Max = maxArray(iprop-1)
		parameterArray(iprop-1).Legal = legalArray(iprop-1)
		parameterArray(iprop-1).Size = sizeArray(iprop-1)
		parameterArray(iprop-1).Pwd = pwdArray(iprop-1)
		parameterArray(iprop-1).Required = requiredArray(iprop-1)
		parameterArray(iprop-1).Control = controlArray(iprop-1)
		parameterArray(iprop-1).Items = itemlistArray(iprop-1)
		parameterArray(iprop-1).Parent = parentArray(iprop-1)
		If not IsEmpty(parameterArray(iprop-1).Parent) then
			If Len(parameterArray(iprop-1).Parent) > 0 Then
				bHasChildNodes = true
			end if
		end if
		parameterArray(iprop-1).Folder = folderArray(iprop-1)
		parameterArray(iprop-1).ValArrayIdx = iprop-1
	next

if nPropertiesCount > 80 and not bHasChildNodes then
'this is a workaround for AMInstall, which causes an out of memory crash
'problem because of the large number of parameters
'so the workaround is to split up the parameters into two separate
'trees(topNodes), but we must make sure there are no 
'dependencies(parent/child relation) between the parameters
'this is accomplished by checking bHasChildNodes

	splitMark = 50
	
	' Now sort the Parameters so that the child parameters will be under the parent parameters
	Set TopNode = New ParameterNode
	For I = 0 To splitMark-1
		Set parameterArray(I).TopLevelNode = TopNode
		TopNode.AddChild (parameterArray(I))		
	Next
	TopNode.CurrentLevel = 0
	TopNode.CurrentRow = 0

	' Now generate the html
	szHtml = szHtml + TopNode.GenerateHtml (nHeaderCount)
	
	' Now sort the Parameters so that the child parameters will be under the parent parameters		
	Set TopNode2 = New ParameterNode
	For I = splitMark To nPropertiesCount-1
		Set parameterArray(I).TopLevelNode = TopNode2
		TopNode2.AddChild (parameterArray(I))
	Next
	TopNode2.CurrentLevel = 0
	TopNode2.CurrentRow = splitMark

	' Now generate the html
	szHtml = szHtml + TopNode2.GenerateHtml (nHeaderCount)	
	
else
	' Now sort the Parameters so that the child parameters will be under the parent parameters
	Set TopNode = New ParameterNode
	For I = 0 To nPropertiesCount-1
		Set parameterArray(I).TopLevelNode = TopNode
		' If there is no parent, then place it under the top level node
		If IsEmpty(parameterArray(I).Parent) Or Len(parameterArray(I).Parent) = 0 Then
			TopNode.AddChild (parameterArray(I))
		Else
			' Otherwise look in the current array to see if the parent node is there
			For J = I+1 To nPropertiesCount-1
				If parameterArray(I).Parent = parameterArray(J).Name Then
					parameterArray(J).AddChild (parameterArray(I))
					Exit For
				End If
			Next
			If J > nPropertiesCount-1 Then
				' Couldn't find the parent node in the current array, look in the sorted list
				bAdded = TopNode.SearchAndAdd (parameterArray(I))
				' Can't find it in the sorted list so just add it under the top level node
				If Not(bAdded) Then
'Response.Write ("Adding " & parameterArray(I).Name & bAdded & " | ")
					TopNode.AddChild (parameterArray(I))
				End If
			End If
		End If
	Next
	TopNode.CurrentLevel = 0
	TopNode.CurrentRow = 0

	' Now generate the html
	szHtml = szHtml + TopNode.GenerateHtml (nHeaderCount)
end if

			
	szHtml = szHtml & "</TR>" & chr(10)

' now the bottom row
	nColSpan = nColumns * 2 + 2
	szHtml = szHtml & "<TR>"
	szHtml = szHtml & "<TD WIDTH=10 ALIGN=left VALIGN=bottom CLASS=tablehead1><IMG SRC=../images/c_bl_bl.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "<TD CLASS=tablehead1 COLSPAN="& nColSpan & " VALIGN=middle>"
	szHtml = szHtml & "<FONT CLASS=reallybig><FONT CLASS=white>&nbsp;</B></FONT></FONT>"
	szHtml = szHtml & "</TD>"
	szHtml = szHtml & "<TD WIDTH=6 CLASS=tablehead1 VALIGN=bottom ALIGN=right><IMG SRC=../images/c_bl_br.gif BORDER=0 HEIGHT=8 WIDTH=6></TD>"
	szHtml = szHtml & "</TR>"
	szHtml = szHtml & "</TABLE></td></tr></TABLE>" & chr(10)

	if propCount > 0 Then
		Response.write szSubHeader
		if g_overridesAvailable then
			if g_overridesEnabled then
				cbOverrideValue = "CHECKED"
			else
				cbOverrideValue = ""
			end if
%>
<table width="100%" ID="Table1"><tr><td align="left">	
	&nbsp;&nbsp;<INPUT type="checkbox" name="cbEnableOverrides" id="cbEnableOverrides" <%=cbOverrideValue%>><B><%=SC_ENABLE_OVERRIDES%></b>
</td></tr></table>
<%		
		end if
		Response.write szHtml
		'Set CustomPropObject = Nothing
		'Set MachinesObject = Nothing
	else
		Response.write szSubHeader
	End if

End Function

Function ConvertFormat(byval formatid)

	Dim szFormat
	szFormat = ""
	
	if formatid = 0 then
	 	szFormat = SC_CUSTOMPROP_STRING 
	elseif formatid = 1 then
		szFormat = SC_CUSTOMPROP_INTEGER 
	elseif formatid = 2 then	
		szFormat = SC_CUSTOMPROP_DOUBLE 
	elseif formatid = 3 then
		szFormat = SC_CUSTOMPROP_DATETIME
	end if
	ConvertFormat = szFormat
End Function

g_bNeedBR = false

Function Display()
	nViewID = Session("currentViewID")
	nObjID = Request("ObjID")
	nRootSrvObjID = Request("RootSrvObjID")
	if Len(nRootSrvObjID) = 0 Then
		nRootSrvObjID = nObjID
	End if
	
	'response.write "<br>viewid = " & nViewID
	'response.write "<br>nObjID = " & nObjID
	'response.write "<br>nRootSrvObjID = " & nRootSrvObjID
	'response.write "<br>szComputerName = " & szComputerName 

	'response.write "<FONT CLASS='reallyBig'><B>" & SC_CUSTOM_PROPERTIES & "</B></FONT>"
	'if Len(nObjID) = 0 Then
	'	Exit Function
	'End if
	CreateCustomPropertiesTable 
	
End Function

'CheckLoginStatus
Display
%>
<script language=javascript>
//As of Microsoft® Internet Explorer 5, elements that expose the focus 
//method must have the TABINDEX attribute set
var g_valCount = <%=g_propCount%>;
var g_curId = "";
var g_type = "";
var g_min = "";
var g_max = "";
var g_size = "";
var g_legal = "";
var g_isrequired = "";
var g_ispassword = "";
var g_controltype = "";
var g_checkedvalue = "";
var g_uncheckedvalue = "";
function ValidateValue(szVal)
{
	var nVal, minVal, maxVal;
	var bCheckRequired = false;
	if (szVal.length <= 0)
	{
//alert(g_isrequired);
		if (g_isrequired.toUpperCase() == "TRUE")
		{
			try
			{
				//if Finish has been selected, then set to true
				bCheckRequired = parent.parent.VerifyRequiredParams();
			}
			catch(e){}
			if (bCheckRequired)
			{
				alert("<%=SC_A_REQUIRED_FIELD%>");
				return false;
			}
		}
	}

	if (g_type == "0" || g_type == "1") //string
	{
		if ( (trim(szVal).length <= 0) && (g_isrequired.toUpperCase() == "TRUE") )
		{
			alert("<%=SC_A_REQUIRED_FIELD%>");
			return false;
		}

		if (!CheckLegalChars(szVal))
		{

			alert("<%=SC_ILLEGAL_CHARS%>");
			return false;
		}	
	}
	else //numeric
	{
		if (isNaN(szVal))
		{
			alert("<%=SC_NOT_A_NUMBER%>");
			return false;
		}
		else
		{
			if (g_type == "2") //int
			{
				if ( (trim(szVal).length <= 0) && (g_isrequired.toUpperCase() == "TRUE") )
				{
					alert("<%=SC_A_REQUIRED_FIELD%>");
					return false;
				}
				var re =/^-{0,1}\d+$/;
				var m = re.exec(szVal);
				if (m == null)
				{
					oEdit = document.getElementById("a" + g_curId);
    					alert('"' + oEdit.value +'" must include only characters from the list "0123456789"');
					return false;
				}
				nVal = parseInt(szVal);
				minVal = parseInt(g_min);
				maxVal = parseInt(g_max);
			}
			else if (g_type == "3") //int
			{
				nVal = parseFloat(szVal);
				minVal = parseFloat(g_min);
				maxVal = parseFloat(g_max);
			}
			else //hex
				return true;				
				
			if (!isNaN(minVal) && !isNaN(maxVal))
			{
				if (nVal < minVal || nVal > maxVal)
				{
					alert("<%=SC_MUST_BE_BETWEEN%>" + " " + minVal + " " + "<%=SC_AND%>" + " " + maxVal);
					return false;
				}
			}
			else if (!isNaN(minVal))
			{
				if (nVal < minVal)
				{
					alert("<%=SC_EQUAL_OR_GREATER%>" + " " + minVal);
					return false;
				}
			}
			else if (!isNaN(maxVal))
			{
				if (nVal > maxVal)
				{
					alert("<%=SC_EQUAL_OR_LESS%>" + " " + maxVal);
					return false;
				}
			}				
		}
	}
	return true;
}

function CheckField()
{
//alert("checkfield");
	if (g_curId != "")
	{
		var newVal;
		oEdit = document.getElementById("a" + g_curId);
		if (g_controltype == "4") // check box
		{
			if (oEdit.checked == true)
			{
				newVal = g_checkedvalue;
			}
			else
			{
				newVal = g_uncheckedvalue;
			}
		}
		else
		{
			newVal = oEdit.value;
		}
		if (ValidateValue(newVal))
		{
			document.getElementById("value" + g_curId).value = newVal;
//			if (g_ispassword.toUpperCase() == "TRUE")
//				alert("pwd="+newVal);
			g_curId = "";
			return true;
		}
		else
		{
			oEdit.select();
			oEdit.focus();
			g_curId = "";
		}
	}
	return false;
}

function LeavePage()
{
//alert("leavepage");

	var valueString = "";
	var szCurrentField = "";
	for (ix = 1; ix <= g_valCount; ix++)
	{
		szCurrentField = ix.toString();
		ValidateParameter(szCurrentField);
		if (CheckField())
		{
			
			szValue = document.getElementById("value" + szCurrentField).value;
			if (ix < g_valCount)
				valueString = valueString + szValue + ",";
			else
				valueString = valueString + szValue;
//alert(szValue);				
		}
		else
		{
			//alert("failed");
			return false;
		}
	}
//	document.getElementById("newValues").value = valueString;
//alert(document.getElementById("newValues").value);
	return true;
}

function IsValidInput(szInput)
{
	var tmpString;
//alert(szInput);	
	inputLen = szInput.length;
//alert(inputLen);	
	if (inputLen <= 0)
		return false;
	else
	{
		tmpString = StringofBlanks(inputLen);
		if (tmpString == szInput)
			return false;
	}
	
	return true;
}

function StringofBlanks(inputLen)
{
	blankString = "";
	for (i=0; i<inputLen; i++)
		blankString = blankString + " ";
	return blankString;
}

function CheckLegalChars(szVal)
{
//The character comparison is case sensitive
	if (g_legal.length <= 0) //nothing to check against
		return true;
	if ( g_legal == "yn" ||g_legal == "YN" || g_legal == "ynYN" )
	{
		var szValue = szVal.toUpperCase();
		if ( szValue.length == 1)
		{
			if ( szValue == "Y" || szValue == "N")
				return true;
			else
				return false;
		}
	}
	for (i = 0; i < szVal.length; i++)
	{
		szChar = szVal.charAt(i);
		re = new RegExp(szChar, "");
		pos = g_legal.search(re);
		if (pos == -1)
		{
			return false;
		}
	}
	return true;
}
function LoadValidationInfo()
{
	g_type = document.getElementById("type" + g_curId).value;
	g_min = document.getElementById("min" + g_curId).value;
	g_max = document.getElementById("max" + g_curId).value;
	g_size = document.getElementById("size" + g_curId).value;
	g_legal = document.getElementById("legal" + g_curId).value;
	g_isrequired = document.getElementById("required" + g_curId).value;
	g_ispassword = document.getElementById("password" + g_curId).value;
	g_controltype = document.getElementById("controltype" + g_curId).value;
	if (g_controltype == 4)
	{
		g_checkedvalue = document.getElementById("checkedvalue" + g_curId).value;
		g_uncheckedvalue = document.getElementById("uncheckedvalue" + g_curId).value;
	}
/*
alert(g_type);
alert(g_min);
alert(g_max);
alert(g_size);
alert(g_legal);
alert(g_isrequired);
alert(g_ispassword);
alert(g_controltype);*/
}

function Init()
{
//document.getElementById("editbox").disabled = true;
}


function ValidateParameter(paramIdx)
{
	g_curId = paramIdx;
	LoadValidationInfo();
}



function getDisplayedEditbox()
{
	if (document.getElementById("span1").style.display == "none")
		return document.getElementById("editbox2");
	else
		return document.getElementById("editbox1");
}
function EnableAndDisableButtons()
{
//alert("EnableAndDisableButtons");
    try
    {
     //parent.frame2.document.getElementById("done_button_span").style.display = "none";
     //parent.frame2.document.form1.CancelButton.value = "<%=SC_CLOSE%>";
     parent.frame2.document.form1.DoneButton.value = "<%=SC_OK%>"
	 parent.frame2.document.form1.DoneButton.disabled = false;
    }
    catch (e)
    {
    }
}
function OnButtonBarLoad()
{
//alert("onbbload");
	EnableAndDisableButtons();
}

function OnLoad()
{
//alert("onload");
	EnableAndDisableButtons();
}

function OnSubmit()
{
//alert("submit");
	if (LeavePage())
	{
		document.getElementById("savetmpAction").value = "done";
		document.form1.submit();
	//parent.document.form1.submit();
		return true;
	}
	else
	{
		return false;
	}
}

</script>
<input type="hidden" name="newValues" id="newValues" value="">
<input type="hidden" name="submitAction" id="submitAction" value="">
<input type="hidden" name="switchVersion" id="switchVersion" value="">
<input type="hidden" name="savetmpAction" id="savetmpAction" value="">
<input type="hidden" name="valArrayIndices" id="valArrayIndices" value="">

</FORM>
</BODY>
<script language="javascript">
document.getElementById("valArrayIndices").value = "<%=g_szIndices%>";
<%if not Session("bParamsOK") then%>
LeavePage()
<%
Session("bParamsOK") = true
end if
%>
</script>
</HTML>
