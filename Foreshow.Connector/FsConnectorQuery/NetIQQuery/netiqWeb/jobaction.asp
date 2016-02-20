<!-- #include File=Resources.inc -->
<!-- #include File=netiqole.inc -->

<%
'-------------------------------------------------------------------------------
' NetIQ AppManager Web Console
' Copyright (c) 1995, 1996, 1997 NetIQ Corporation. 
' All rights reserved
'-------------------------------------------------------------------------------

Dim strDFName
Dim strErrorAdditionalInfo
strDFName = "rsdf1Job"
%>

<SCRIPT RUNAT=Server LANGUAGE="VBScript">

'---- FieldAttributeEnum Values ----
Const adFldUpdatable = &H00000004
Const adFldUnknownUpdatable = &H00000008
Const adFldIsNullable = &H00000020

'---- CursorTypeEnum Values ----
Const adOpenForwardOnly = 0
Const adOpenKeyset = 1
Const adOpenDynamic = 2
Const adOpenStatic = 3

'---- DataTypeEnum Values ----
Const adUnsignedTinyInt = 17
Const adBoolean = 11
Const adDate = 7
Const adDBDate = 133
Const adDBTimeStamp = 135
Const adBSTR = 8
Const adChar = 129
Const adVarChar = 200
Const adLongVarChar = 201
Const adWChar = 130
Const adVarWChar = 202
Const adLongVarWChar = 203
Const adBinary = 128
Const adVarBinary = 204
Const adLongVarBinary = 205

'---- Error Values ----
Const errInvalidPrefix = 20001		'Invalid wildcard prefix
Const errInvalidOperator = 20002	'Invalid filtering operator
Const errInvalidOperatorUse = 20003	'Invalid use of LIKE operator
Const errNotEditable = 20011		'Field not editable
Const errValueRequired = 20012		'Value required

'-------------------------------------------------------------------------------
' Purpose:  Substitutes Null for Empty
' Inputs:   varTemp	- the target value
' Returns:	The processed value
'-------------------------------------------------------------------------------

Function RestoreNull(varTemp)
	If Trim(varTemp) = "" Then
		RestoreNull = Null
	Else
		RestoreNull = varTemp
	End If
End Function



Sub RaiseError(intErrorValue, strFieldName)
	Dim strMsg	
	Select Case intErrorValue
		Case errInvalidPrefix
			strMsg = "Wildcard characters * and % can only be used at the end of the criteria"
		Case errInvalidOperator
			strMsg = "Invalid filtering operators - use <= or >= instead."
		Case errInvalidOperatorUse
			strMsg = "The 'Like' operator can only be used with strings."
		Case errNotEditable
			strMsg = strFieldName & " field is not editable."
		Case errValueRequired
			strMsg = "A value is required for " & strFieldName & "."
	End Select
	Err.Raise intErrorValue, "DataForm", strMsg
End Sub



'-------------------------------------------------------------------------------
' Purpose:  Converts to subtype of string - handles Null cases
' Inputs:   varTemp	- the target value
' Returns:	The processed value
'-------------------------------------------------------------------------------
Function ConvertToString(varTemp)
	If IsNull(varTemp) Then
		ConvertToString = Null
	Else
		ConvertToString = CStr(varTemp)
	End If
End Function



'-------------------------------------------------------------------------------
' Purpose:  Tests to equality while dealing with Null values
' Inputs:   varTemp1	- the first value
'			varTemp2	- the second value
' Returns:	True if equal, False if not
'-------------------------------------------------------------------------------
Function IsEqual(ByVal varTemp1, ByVal varTemp2)
	IsEqual = False
	If IsNull(varTemp1) And IsNull(varTemp2) Then
		IsEqual = True
	Else
		If IsNull(varTemp1) Then Exit Function
		If IsNull(varTemp2) Then Exit Function
	End If
	If varTemp1 = varTemp2 Then IsEqual = True
End Function



'-------------------------------------------------------------------------------
' Purpose:  Tests whether the field in the recordset is required
' Assumes: 	That the recordset containing the field is open
' Inputs:   strFieldName	- the name of the field in the recordset
' Returns:	True if updatable, False if not
'-------------------------------------------------------------------------------
Function IsRequiredField(strFieldName)
	IsRequiredField = False
	If (rsdf1Job(strFieldName).Attributes And adFldIsNullable) = 0 Then 
		IsRequiredField = True
	End If
End Function

'-------------------------------------------------------------------------------
' Purpose:  Tests whether the field in the recordset is updatable
' Assumes: 	That the recordset containing the field is open
' Effects:	Sets Err object if field is not updatable
' Inputs:   strFieldName	- the name of the field in the recordset
' Returns:	True if updatable, False if not
'-------------------------------------------------------------------------------

Function CanUpdateField(strFieldName)
	Dim intUpdatable
	intUpdatable = (adFldUpdatable Or adFldUnknownUpdatable)
	CanUpdateField = True
	If (rsdf1Job(strFieldName).Attributes And intUpdatable) = False Then
		CanUpdateField = False
	End If
End Function



'-------------------------------------------------------------------------------
' Purpose:  Insert operation - updates a recordset field with a new value 
'			during an insert operation.
' Assumes: 	That the recordset containing the field is open
' Effects:	Sets Err object if field is not set but is required
' Inputs:   strFieldName	- the name of the field in the recordset
' Returns:	True if successful, False if not
'-------------------------------------------------------------------------------
Function InsertField(strFieldName)
	InsertField = True
	If IsEmpty(Request(strFieldName)) Then Exit Function
	Select Case rsdf1Job(strFieldName).Type
 		Case adBinary, adVarBinary, adLongVarBinary		'Binary
		Case Else
			If CanUpdateField(strFieldName) Then
				If IsRequiredField(strFieldName) And IsNull(RestoreNull(Request(strFieldName))) Then
					RaiseError errValueRequired, strFieldName
					InsertField = False
					Exit Function
				End If				
				rsdf1Job(strFieldName) = RestoreNull(Request(strFieldName))
			End If
	End Select
End Function



'-------------------------------------------------------------------------------
' Purpose:  Update operation - updates a recordset field with a new value 
' Assumes: 	That the recordset containing the field is open
' Effects:	Sets Err object if field is not set but is required
' Inputs:   strFieldName	- the name of the field in the recordset
' Returns:	True if successful, False if not
'-------------------------------------------------------------------------------
Function UpdateField(strFieldName)
	UpdateField = True
	If IsEmpty(Request(strFieldName)) Then Exit Function
	Select Case rsdf1Job(strFieldName).Type
 		Case adBinary, adVarBinary, adLongVarBinary		'Binary
		Case Else
			' Only update if the value has changed
			If Not IsEqual(ConvertToString(rsdf1Job(strFieldName)), RestoreNull(Request(strFieldName))) Then
				If CanUpdateField(strFieldName) Then						
					If IsRequiredField(strFieldName) And IsNull(RestoreNull(Request(strFieldName))) Then
						RaiseError errValueRequired, strFieldName
						UpdateField = False
						Exit Function
					End If				
					rsdf1Job(strFieldName) = RestoreNull(Request(strFieldName))
				Else
					RaiseError errNotEditable, strFieldName
					UpdateField = False
				End If
			End If
	End Select
End Function



'-------------------------------------------------------------------------------
' Purpose:  Criteria handler for a field in the recordset. Determines
'			correct delimiter based on data type
' Effects:	Appends to strWhere and strWhereDisplay variables
' Inputs:   strFieldName	- the name of the field in the recordset
'			avarLookup		- lookup array - null if none
'-------------------------------------------------------------------------------
Sub FilterField(ByVal strFieldName, avarLookup)
	Dim strFieldDelimiter
	Dim strDisplayValue
	Dim strValue
	Dim intRow
	strValue = Request(strFieldName)
	strDisplayValue = Request(strFieldName)
	
	' If empty then exit right away
	If Request(strFieldName) = "" Then Exit Sub
	
	' Concatenate the And boolean operator
	If strWhere <> "" Then strWhere = strWhere & " And"
	If strWhereDisplay <> "" Then strWhereDisplay = strWhereDisplay & " And"
	
	' If lookup field, then use lookup value for display
	If Not IsNull(avarLookup) Then
		For intRow = 0 to UBound(avarLookup, 2)
			If CStr(avarLookup(0, intRow)) = Request(strFieldName) Then
				strDisplayValue = avarLookup(1, intRow)
				Exit For
			End If
		Next
	End If
	
	' Set delimiter based on data type
	Select Case rsdf1Job(strFieldName).Type
		Case adBSTR, adChar, adWChar, adVarChar, adVarWChar	'string types
			strFieldDelimiter = "'"
		Case adLongVarChar, adLongVarWChar					'long string types
			strFieldDelimiter = "'"				
		Case adDate, adDBDate, adDBTimeStamp				'date types
			strFieldDelimiter = "#"
		Case Else
			strFieldDelimiter = ""
	End Select
	
	' Modifies script level variables
	strWhere = strWhere & " " & PrepFilterItem(strFieldName, strValue, strFieldDelimiter)
	strWhereDisplay = strWhereDisplay & " " & PrepFilterItem(strFieldName, strDisplayValue, strFieldDelimiter)

End Sub



'-------------------------------------------------------------------------------
' Purpose:  Constructs a name/value pair for a where clause
' Effects:	Sets Err object if the criteria is invalid
' Inputs:   strFieldName	- the name of the field in the recordset
'			strCriteria		- the criteria to use
'			strDelimiter	- the proper delimiter to use
' Returns:	The name/value pair as a string
'-------------------------------------------------------------------------------
Function PrepFilterItem(ByVal strFieldName, ByVal strCriteria, ByVal strDelimiter)
	Dim strOperator
	Dim intEndOfWord
	Dim strWord

	' Char, VarChar, and LongVarChar must be single quote delimited.
	' Dates are pound sign delimited.
	' Numerics should not be delimited.
	' String to Date conversion rules are same as VBA.
	' Only support for ANDing.
	' Support the LIKE operator but only with * or % as suffix.
	
	strCriteria = Trim(strCriteria)	'remove leading/trailing spaces
	strOperator = "="				'sets default
	strValue = strCriteria			'sets default

	' Get first word and look for operator
	intEndOfWord = InStr(strCriteria, " ")
	If intEndOfWord Then
		strWord = UCase(Left(strCriteria, intEndOfWord - 1))
		' See if the word is an operator
		Select Case strWord
			Case "=", "<", ">", "<=", ">=",  "<>", "LIKE"
				strOperator = strWord
				strValue = Trim(Mid(strCriteria, intEndOfWord + 1))
			Case "=<", "=>"
				RaiseError errInvalidOperator, strFieldName
		End Select
	Else
		strWord = UCase(Left(strCriteria, 2))
		Select Case strWord
			Case "<=", ">=", "<>"
				strOperator = strWord
				strValue = Trim(Mid(strCriteria, 3))
			Case "=<", "=>"
				RaiseError errInvalidOperator, strFieldName
			Case Else
				strWord = UCase(Left(strCriteria, 1))
				Select Case strWord
					Case "=", "<", ">"
						strOperator = strWord
						strValue = Trim(Mid(strCriteria, 2))
				End Select
		End Select
	End If

	' Make sure LIKE is only used with strings
	If strOperator = "LIKE" and strDelimiter <> "'" Then
		RaiseError errInvalidOperatorUse, strFieldName
	End If		

	' Strip any extraneous delimiters because we add them anyway
	' Single Quote
	If Left(strValue, 1) = Chr(39) Then strValue = Mid(strValue, 2)
	If Right(strValue, 1) = Chr(39) Then strValue = Left(strValue, Len(strValue) - 1)

	' Double Quote - just in case
	If Left(strValue, 1) = Chr(34) Then strValue = Mid(strValue, 2)
	If Right(strValue, 1) = Chr(34) Then strValue = Left(strValue, Len(strValue) - 1)

	' Pound sign - dates
	If Left(strValue, 1) = Chr(35) Then strValue = Mid(strValue, 2)
	If Right(strValue, 1) = Chr(35) Then strValue = Left(strValue, Len(strValue) - 1)
    
	' Check for leading wildcards
	If Left(strValue, 1) = "*" Or Left(strValue, 1) = "%" Then
		RaiseError errInvalidPrefix, strFieldName
	End If
	
	PrepFilterItem = "[" & strFieldName & "]" & " " & strOperator & " " & strDelimiter & strValue & strDelimiter
End Function



'-------------------------------------------------------------------------------
' Purpose:  Display field involved in a database operation for feedback.
' Assumes: 	That the recordset containing the field is open
' Inputs:   strFieldLabel	- the label to be used for the field
'			strFieldName	- the name of the field in the recordset
'-------------------------------------------------------------------------------
Sub FeedbackField(strFieldLabel, strFieldName, avarLookup)
	Dim strBool
	Dim intRow
	Response.Write "<TR VALIGN=TOP>"
    Response.Write "<TD ALIGN=Left><FONT SIZE=-1><B>&nbsp;&nbsp;" & strFieldLabel & "</B></FONT></TD>"
	Response.Write "<TD BGCOLOR=White WIDTH=100% ALIGN=Left><FONT SIZE=-1>"
	
	' Test for lookup
	If Not IsNull(avarLookup) Then
		For intRow = 0 to UBound(avarLookup, 2)
			If CStr(avarLookup(0, intRow)) = Request(strFieldName) Then
				Response.Write Server.HTMLEncode(avarLookup(1, intRow))
				Exit For
			End If
		Next
		Response.Write "</FONT></TD></TR>"
		Exit Sub
	End If
	
	' Test for empty
	If Request(strFieldName) = "" Then
		Response.Write "&nbsp;"
		Response.Write "</FONT></TD></TR>"
		Exit Sub
	End If
	
	' Test the data types and display appropriately	
	Select Case rsdf1Job(strFieldName).Type
		Case adBoolean, adUnsignedTinyInt				'Boolean
			strBool = ""
			If Request(strFieldName) <> 0 Then
				strBool = "True"
			Else
				strBool = "False"
			End If
			Response.Write strBool
		Case adBinary, adVarBinary, adLongVarBinary		'Binary
			Response.Write "[Binary]"
		Case adLongVarChar, adLongVarWChar				'Memo
			Response.Write Server.HTMLEncode(Request(strFieldName))
		Case Else
			If Not CanUpdateField(strFieldName) Then
				Response.Write "[AutoNumber]"
			Else
				Response.Write Server.HTMLEncode(Request(strFieldName))
			End If
	End Select
	Response.Write "</FONT></TD></TR>"
End Sub

Sub StartJob(jobID)
	Set appObject = createAppObject
	Set JobObject = AppObject.Jobs
	JobObject.StartJobEx(jobID)
	AppObject.Logoff
	Set appObject = nothing
End Sub

Sub StopJob(jobID)
	Set appObject = createAppObject
	Set JobObject = AppObject.Jobs
	JobObject.StopJobEx(jobID)
	AppObject.Logoff
	Set appObject = nothing
End Sub

</SCRIPT>


<% 
If Not IsEmpty(Request("DataAction")) Then
	strDataAction = Trim(Request("DataAction"))
Else
	Response.Redirect "jobForm.asp?FormMode=Edit"
End If


if CInt(Session("loginStatus")) = 0 then
	Response.Redirect "autologoff.htm"
end if



'------------------
' Action handler
'------------------
Select Case strDataAction

	Case SC_NEW_JOB
		Response.Redirect "jobprop/newjob.asp"

	Case SC_JOB_DETAILS
		Response.Redirect "jobForm.asp"

	Case SC_JOBS_LIST
		Response.Redirect "jobList.asp"

	Case "Start"
		StartJob(Request("JobID"))
		Response.Redirect "joblist.asp"

	Case "Stop"
		StopJob(Request("JobID"))
		Response.Redirect "joblist.asp"

	Case "Cancel"
		Response.Redirect "jobForm.asp?FormMode=Edit"

'	Case "Filter"
'		On Error Resume Next
'		Session("rsdf1Job_Filter") = ""
'		Session("rsdf1Job_FilterDisplay") = ""
'		Session("rsdf1Job_Recordset").Filter = ""
'		Response.Redirect "jobForm.asp?FormMode=" & strDataAction

	Case "Expand"
		Session("rsdf1Job_savedPage") = Session("rsdf1Job_AbsolutePage")
		Session("ExpandedJobID") = CLng(Request("JobID"))
		Session("rsdf1Job_AbsolutePage") = 1
		Response.Redirect "jobList.asp"

	Case "Collapse"		
'		Session("rsdf1Job_AbsolutePage") = 1
		Session("rsdf1Job_AbsolutePage") = Session("rsdf1Job_savedPage")
		Session("ExpandedJobID") = -1
		Response.Redirect "jobList.asp"

	Case "Find"
		Session("rsdf1Job_PageSize") = 1 'So we don't do standard page conversion
		Session("rsdf1Job_AbsolutePage") = CLng(Request("Bookmark"))
		Response.Redirect "jobForm.asp"

'	Case "All Records"
'		On Error Resume Next
'		Session("rsdf1Job_Filter") = ""
'		Session("rsdf1Job_FilterDisplay") = ""
'		Session("rsdf1Job_Recordset").Filter = ""
'		Session("rsdf1Job_AbsolutePage") = 1
'		Response.Redirect "jobForm.asp"

	case "SortBy"		
		Session("rsdf1Job_savedPage") = 1
'		set Session("rsdf1Job_Recordset") = Nothing
		Session("jobList_SortBy") = Request("Field")
		Response.Redirect "joblist.asp"

	Case "Apply"
		On Error Resume Next
		
		' Make sure we exit and re-process the form if session has timed out
'		If IsEmpty(Session("rsdf1Job_Recordset")) Then
			Response.Redirect "jobForm.asp?FormMode=Edit"
'		End If
		
'		Set rsdf1Job = Session("rsdf1Job_Recordset")

		strWhere = ""
		strWhereDisplay = ""
		FilterField "JobID", Null
		FilterField "KPName", Null
		FilterField "Status", Null
		FilterField "MachineObjID", Null
		FilterField "KPID", Null
		FilterField "SubmitTime", Null
        
		' Filter the recordset
		If strWhere <> "" Then
			Session("rsdf1Job_Filter") = strWhere
			Session("rsdf1Job_FilterDisplay") = strWhereDisplay
			Session("rsdf1Job_AbsolutePage") = 1
		Else
			Session("rsdf1Job_Filter") = ""
			Session("rsdf1Job_FilterDisplay") = ""
		End If

		' Jump back to the form
		If Err.Number = 0 Then Response.Redirect "jobForm.asp"
End Select
%>

<%
'<!----------------------------- Error Handler --------------------------------->

   If Err Then %>
	<%
	' Add additional error information to clarify specific errors
	Select Case Err.Number
		Case -2147467259
			strErrorAdditionalInfo = "  This may be caused by an attempt to update a non-primary table in a view."
		Case Else
			strErrorAdditionalInfo = ""
	End Select
	%>
	<HTML>
	<HEAD>
		<META NAME="GENERATOR" CONTENT="Microsoft Visual InterDev">
<!--		<META HTTP-EQUIV="Content-Type" CONTENT="text/html; charset=ISO-8859-1">
-->
		<META NAME="keywords" CONTENT="Microsoft Data Form, Currently Running Jobs Form">
		<TITLE>Currently Running Jobs Form</TITLE>
	</HEAD>
<!--	<BASEFONT FACE="Arial, Helvetica, sans-serif">-->
	<LINK REL=STYLESHEET HREF="./Stylesheets/Bluerose/Style2.css">
	<BODY BACKGROUND="./Images/Bluerose/Background/Back2.jpg" BGCOLOR=White>
	<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
		<TR>
			<TH COLSPAN=2 NOWRAP ALIGN=Left BGCOLOR=Silver BACKGROUND="./Images/Bluerose/Navigation/Nav1.jpg">
				<FONT SIZE=6>&nbsp;Message:&nbsp;</FONT>
			</TH>
		</TR>
		<TR>
			<TD BGCOLOR=#FFFFCC COLSPAN=2>
			<FONT SIZE=3><B>
			<% 
			Select Case strDataAction
				Case "Insert"
					Response.Write("Unable to insert the record into Job.")
				Case "Update"
					Response.Write("Unable to post the updated record to Job.")
				Case "Delete"
					Response.Write("Unable to delete the record from Job.")
			End Select
			%>
			</B></FONT>
			</TD>
		</TR>
	</TABLE>
	<TABLE WIDTH=100% CELLSPACING=1 CELLPADDING=2 BORDER=0>
		<TR>
			<TD ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>&nbsp;&nbsp;Item</B></FONT></TD>
			<TD WIDTH=100% ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>Description</B></FONT></TD>
		</TR>
		<TR>
			<TD><FONT SIZE=-1><B>&nbsp;&nbsp;Source:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Err.Source %></TD>
		</TR>
		<TR>
			<TD NOWRAP><FONT SIZE=-1><B>&nbsp;&nbsp;Error Number:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Err.Number %></FONT></TD>
		</TR>
		<TR>
			<TD><FONT SIZE=-1><B>&nbsp;&nbsp;Description:</B></FONT></TD>
			<TD BGCOLOR=White><FONT SIZE=-1><%= Server.HTMLEncode(Err.Description & strErrorAdditionalInfo) %></FONT></TD>
		</TR>
		<TR>
			<TD COLSPAN=2><HR></TD>
		</TR>
		<TR>
			<TD>
			<% Response.Write "<FORM ACTION=""jobForm.asp"" METHOD=""POST"">" %>
			<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
			<INPUT TYPE="SUBMIT" VALUE="Form View">
			</FORM>
			</TD>
			<TD>
			<FONT SIZE=-1>
			To return to the form view with the previously entered 
			information intact, use your browsers &quot;back&quot; button
			</FONT>
			</TD>
		</TR>
	</TABLE>
	</BODY>
	</HTML>

<% Else %>
<!-- Action feedback -->
	<HTML>
	<HEAD>
		<META NAME="GENERATOR" CONTENT="Microsoft Visual InterDev">
<!--		<META HTTP-EQUIV="Content-Type" CONTENT="text/html; charset=ISO-8859-1">
-->
		<META NAME="keywords" CONTENT="Microsoft DataForm, Currently Running Jobs Form">
		<TITLE>Currently Running Jobs Form</TITLE>
	</HEAD>
<!--	<BASEFONT FACE="Arial, Helvetica, sans-serif">-->
	<LINK REL=STYLESHEET HREF="./Stylesheets/Bluerose/Style2.css">
	<BODY BACKGROUND="./Images/Bluerose/Background/Back2.jpg" BGCOLOR=White>
	<TABLE WIDTH=100% CELLSPACING=0 CELLPADDING=0 BORDER=0>
		<TR>
			<TH COLSPAN=2 NOWRAP ALIGN=Left BGCOLOR=#CCCCFF BACKGROUND="./Images/Bluerose/Navigation/Nav1.jpg">
				<FONT SIZE=6>&nbsp;Feedback:&nbsp;</FONT>
			</TH>
		</TR>
		<TR>
			<TD BGCOLOR=#FFFFCC COLSPAN=2>&nbsp;&nbsp;
			<FONT SIZE=-1>
			<% 
			Select Case strDataAction
				Case "Insert"
					Response.Write("The following record has been inserted into df1Job.")
				Case "Update"
					Response.Write("The following updated record has been posted to df1Job.")
				Case "Delete"
					Response.Write("The following record has been deleted from df1Job.")
			End Select
			%>
			</FONT>
			</TD>
		</TR>
	</TABLE>
	<TABLE WIDTH=100% CELLSPACING=1 CELLPADDING=2 BORDER=0>
		<TR>
			<TD ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>&nbsp;&nbsp;Field</B></FONT></TD>
			<TD WIDTH=100% ALIGN=Left BGCOLOR=Silver><FONT SIZE=-1><B>Value</B></FONT></TD>
		</TR>
		<%
			FeedbackField "JobID", "JobID", Null
			FeedbackField "KPName", "KPName", Null
			FeedbackField "Status", "Status", Null
			FeedbackField "MachineObjID", "MachineObjID", Null
			FeedbackField "KPID", "KPID", Null
			FeedbackField "SubmitTime", "SubmitTime", Null
		%>
		<TR>
			<TD COLSPAN=2><HR></TD>
		</TR>
		<TR>
			<TD COLSPAN=2>
			<% Response.Write "<FORM ACTION=""jobForm.asp"" METHOD=""POST"">" %>
				<% If strDataAction = "Insert" Then %>
					<INPUT TYPE="SUBMIT" NAME="FormMode" VALUE="New">
					<INPUT TYPE="SUBMIT" NAME="FormMode" VALUE="Form View">
				<% Else %>
					<INPUT TYPE="Hidden" NAME="FormMode" VALUE="Edit">
					<INPUT TYPE="SUBMIT" VALUE="Form View">
				<% End If %>
			</FORM>
			</TD>
		</TR>
	</TABLE>
</BODY>
</HTML>

<% 
End If 
'Set rsdf1Job = Nothing
%>

