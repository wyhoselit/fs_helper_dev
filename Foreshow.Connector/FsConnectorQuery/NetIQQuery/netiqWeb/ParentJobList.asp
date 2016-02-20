<!--#include File="Resources.inc" -->
<!--#include File="adofunctions.inc" -->
<!--#include File="netiqole.inc" -->
<!--#include File="sqlquery.inc" -->
<!--#include File="cachedrecordset.inc" -->
<!--#include File="navigationbar.inc" -->
<!--#include File="GenericFunctions.inc" -->
<!--#include File="xml.inc" -->
<!--#include File="HelpContext.inc" -->

<%
Function ProcessRequests()
	Dim nMode, szSrc, szAction, szSortBy, nJobID, szSubmitAction
	nMode = Request("Mode")
	if Len(nMode) > 0 Then
		Session("JobList_Mode") = CInt(nMode)
	End if
	szSrc = Request("SRC")
	if Len(szSrc) > 0 Then
	' coming from the top menu, redirect to children frame if necessary
		if Session("JobList_Mode") = MODE_CHILDREN Then
			Response.redirect("ChildrenJobFrame.asp")
		End if
	End if
	szAction = Request("Action")
	if Len(szAction) > 0 Then
		nJobID = Request("JobID")
		select case szAction
			case "Start"
				StartJob(nJobID)
			case "Stop"
				StopJob(nJobID)
		End Select
	End if
	szSubmitAction = Request("submitAction")
	if szSubmitAction = "Start" or szSubmitAction = "Stop" or szSubmitAction = "Delete" Then
		jobIDArray = split(Request("ActionCheckbox"), ",")
		if UBound(jobIDArray) >= 0 Then
			select case szSubmitAction
				case "Start"
					StartJobBatch(jobIDArray)
				case "Stop"
					StopJobBatch(jobIDArray)
				case "Delete"
					DeleteJobBatch(jobIDArray)
			End Select
		End if
	End if
	if szSubmitAction = "FilterChange" Then
		szSelectedFilter = Request("FilterSelect")
		Session("CurrentJobFilter") = szSelectedFilter
		LoadXMLJobSettings
	End if
	szSortBy = Request("sortby")
	if Len(szSortBy) > 0 Then
		Session("resort") = true
		if Session("JobList_Mode") = MODE_PARENT Then
			Session("JobListParent_SortBy") = szSortBy
		else
			Session("JobListChildren_SortBy") = szSortBy
		End if
	End if
End Function

Function QuotedString(varTemp)
	If IsNull(varTemp) Then
		QuotedString = Chr(34) & Chr(34)
	Else
		QuotedString = Chr(34) & CStr(varTemp) & Chr(34)
	End If
End Function

Function ParentJobCount()
	Dim recordset, nCount
	Set recordset = ParentJobCountRecordset(Session("currentViewID"))
	nCount = recordset(0)
	recordset.Close
	ParentJobCount = nCount
End Function

Function ChildJobCount()
	Dim recordset, nCount
	Set recordset = ChildJobCountRecordset(Session("currentViewID"))
	nCount = recordset(0)
	recordset.Close
	ChildJobCount = nCount
End Function

Function StartJob(ByVal nJobID)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.StartJobEx(nJobID)
End Function

Function StopJob(ByVal nJobID)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.StopJobEx(nJobID)
End Function

Function DeleteJob(ByVal nJobID)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.DeleteJobEx(nJobID)
End Function

Function StartJobBatch(ByRef jobIDArray)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.ResetJobBuffer()
	for i = LBound(jobIDArray) to UBound(jobIDArray)
		jobObject.AddToJobBuffer(Trim(jobIDArray(i)))
	next
	jobObject.StartMultiJobs()
	
End Function

Function StopJobBatch(ByRef jobIDArray)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.ResetJobBuffer()
	for i = LBound(jobIDArray) to UBound(jobIDArray)
		jobObject.AddToJobBuffer(Trim(jobIDArray(i)))
	next
	jobObject.StopMultiJobs()
	
End Function

Function DeleteJobBatch(ByRef jobIDArray)
	Set appObject = GetAppObject()
	Set jobObject = AppObject.Jobs
	jobObject.ResetJobBuffer()
	for i = LBound(jobIDArray) to UBound(jobIDArray)
		jobObject.AddToJobBuffer(Trim(jobIDArray(i)))
	next
	jobObject.DeleteMultiJobs()
	
End Function

Function GetAbsolutePageName()
	Dim szAbsolutePageName
	if Session("JobList_Mode") = MODE_PARENT Then
		szAbsolutePageName = "ParentJobList_AbsolutePage"
	else
		szAbsolutePageName = "ChildrenJobList_AbsolutePage"
	End if
	GetAbsolutePageName = szAbsolutePageName
End Function

Function GetShowAllName()
	Dim szShowAllName
	if Session("JobList_Mode") = MODE_PARENT Then
		szShowAllName = "ParentJobList_ShowAll"
	else
		szShowAllName = "ChildrenJobList_ShowAll"
	End if
	GetShowAllName = szShowAllName
End Function

Function CreateRowStrings()
	Dim recordset, nCount, nRecordsProcessed, nEventID
	nRecordsProcessed = 0
	Set recordset = g_jobRecordset
	if recordset.EOF Then
		Exit Function
	End if
	if not g_bNew Then
		recordset.AbsolutePage = Session(GetAbsolutePageName())
	End if
	if Session(GetShowAllName()) Then
		recordset.PageSize = recordset.RecordCount
		recordset.AbsolutePage = 1
	End if
	Do while not recordset.EOF
		nRecordsProcessed = nRecordsProcessed + 1
		if nRecordsProcessed > recordset.PageSize Then
			Exit Do
		End if
		if Session("JobList_Mode") = MODE_PARENT Then
			nCount = recordset("ChildCount")
		End if
		nStatus = recordset("Status")
		nJobID = recordset("JobID")
		szKnowledgeScript = recordset("KSName")
		szKnowledgeScript = StripKSBag(szKnowledgeScript)
		nSubmitted = recordset("SubmitTime")
		nStopped = recordset("PauseTime")
		szUser = recordset("UserName")
		if Session("JobList_mode") = MODE_CHILDREN Then
			szComputer = recordset("Name")
			nEventID = recordset("EventID")
		End if
		
		'Check for the the exception rights
		szSExRight = ""
				
		if IsArray(Session("ExceptComputerArray")) and (Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1 or Session("SECRIGHT_JOBSEXISTING_DELETE") = 1) then
		
			Set QDB = Server.CreateObject("ADODB.Connection")
			QDB.ConnectionTimeout = Session("QDB_ConnectionTimeout")
			QDB.CommandTimeout = Session("QDB_CommandTimeout")
			QDB.Open Session("QDB_ConnectionString"), Session("QDB_RuntimeUserName"), Session("QDB_RuntimePassword")
			
			ExceptComputerArray = Session("ExceptComputerArray")
			For i = LBound(ExceptComputerArray) to UBound(ExceptComputerArray)
				Dim szSql

				szSql = "select count(*) from dbo.SExRight, dbo.Job where Job.MachineObjID = SExRight.MachineObjID and "
				
				if Session("JobList_Mode") = MODE_CHILDREN then
					szSql = szSql & "Job.JobID = "
				else
					szSql = szSql & "Job.ParentJobID = "
				end if
				
				szSql = szSql & nJobID & " and SExRight.RoleID = " & Session("RoleID") & " and SExRight.RightID = " & ExceptComputerArray(i)
				Set rs = QDB.Execute(szSql)				
				
				if not rs.EOF then
				
					if cint(rs(0)) > 0 then						
						if len(szSExRight) > 0 then
							szSExRight = szSExRight & "|" & ExceptComputerArray(i)
						else
							szSExRight = szSExRight & ExceptComputerArray(i)
						end if
					end if
				End if
				
				Set rs = nothing
			Next
			
			Set QDB = nothing
		end if

		CreateRowString nCount, nStatus, nJobID, szKnowledgeScript, nSubmitted, nStopped, szUser, nEventID, szComputer, szSExRight
		recordset.MoveNext
	Loop
End Function

Function IsPolicyJob(ByVal nStatus)
	if (nStatus and &H40000000) <> 0 Then
		IsPolicyJob = true
	else
		IsPolicyJob = false
	End if
End Function

Function CreateRowString(nCount, nStatus, nJobID, szKnowledgeScript, nSubmitted, nStopped, szUser, nEventID, szComputer, szSExRight)
	Dim szStatus, szStatusGraphic, szActionGraphic, szClass, szScriptAction, szJobIDLink, bSelected, szJobActionString, szAlt, bPolicy, szDisabled, szRunningStatusGraphic
	bSelected = false
	szActionGraphic = ""
	szStatus = GetJobStatusString(nStatus)
	szJobActionString = GetJobActionString(nStatus)
	szStatusGraphic = GetJobStatusGraphic(nStatus)
	
	if 1 = (nStatus and 255) then
		szRunningStatusGraphic = GetRunningJobStatusGraphic(nStatus)
	end if
	
	if IsJobRunnable(nStatus) Then
		szActionGraphic = "images/ic_start.gif"
		szScriptAction = "StartJob"
	End if
	If IsJobStoppable(nStatus) then
		szActionGraphic = "images/ic_stop.gif"
		szScriptAction = "StopJob"
	End if
	if Len(szScriptAction) > 0 Then
		szScriptAction = "JavaScript:" & szScriptAction & "(" & nJobID & ");"
	End if
	szDisabled = ""
	If IsPolicyJob(nStatus) or IsCustomView() and Session("JobList_Mode") = MODE_PARENT Then
		szScriptAction = ""
		szDisabled = " DISABLED "
	End if
	if Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 0 Then
		szScriptAction = ""
	End if
	if (g_nTableRow mod 2) = 0 Then
		szClass = "normrow"
	Else
		szClass = "altrow1"
	End If
	szActionClass = "altrow1"
	szFirstClass = szClass
	szLastClass = szActionClass

	g_nTableRow = g_nTableRow + 1

	if Session("JobList_Mode") = MODE_CHILDREN and nJobID = CLng(Session("JobID")) Then
		bSelected = True
		szClass = "button2"
		szActionClass = szClass
		szFirstClass = "btn2left"
		szLastClass = "btn2right"
	End If

	if Session("JobList_Mode") = MODE_PARENT Then
		szJobHREF = "ChildrenJobFrame.asp?ParentJobID=" & nJobID
		szJobIDLink = "<a href=ChildrenJobFrame.asp?ParentJobID=" & nJobID & ">" & nJobID & "</a>"
	Else
		szJobIDLink = "<a href=ChildrenJobFrame.asp?JobID=" & nJobID & " TARGET=""_parent"">" & nJobID & "</a>"
	End if
If bSelected Then
%>
	<TR>
		<TD VALIGN="top" CLASS="btn2top"><IMG SRC="images/btn2_tl.jpg" WIDTH="8" HEIGHT="6"></TD>
		<TD CLASS="btn2top" COLSPAN="15"><IMG SRC="images/clear_dot.gif" HEIGHT="1" WIDTH="1"></TD>
		<TD VALIGN="top" CLASS="btn2top" ALIGN="right"><IMG SRC="images/btn2_tr.jpg" WIDTH="8" HEIGHT="6"></TD>
	</TR>

<%
End if
%>
	<TR>
		<TD class="<%=szFirstClass%>"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="22" WIDTH="1"></TD>
<%
szScope = " scope=""row"" "
if Session("JobList_Mode") = MODE_PARENT Then
	szScope = ""
%>
		<TD <%=szScope%> class="<%=szClass%>" VALIGN="middle" ALIGN="left"><A HREF="<%=szJobHREF%>"><IMG SRC="images/ic_plus.gif" BORDER="0" HEIGHT="17" WIDTH="17" ALT="<%=SC_JOB & " " & nJobID & " " & SC_DETAILS%>" TITLE="<%=SC_JOB & " " & nJobID & " " & SC_DETAILS%>"></A></TD>
		<TD class="<%=szClass%>" ALIGN="right">
			<A HREF="<%=szJobHREF%>"><B><%=nCount%></B></A>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
	if len(szRunningStatusGraphic) = 0 then
%>
		<TD <%=szScope%> class="<%=szClass%>" ALIGN="left" WIDTH="24">
<%
	else
%>
		<TD <%=szScope%> class="<%=szClass%>" ALIGN="left" WIDTH="48">
<%
	End if
	if Len(szActionGraphic) > 0 and Len(szScriptAction) > 0 Then
%>
			<A href="<%=szScriptAction%>">
<%
		szAlt = szJobActionString
	End if
%>
			<IMG SRC="<%=szStatusGraphic%>" HEIGHT="17" WIDTH="17" HSPACE="2" BORDER="0" ALT="<%=szAlt%>" TITLE="<%=szAlt%>">
<%
	if Len(szActionGraphic) > 0 and Len(szScriptAction) > 0 Then
%>
			</a>
<%
	End if
	
	if len(szRunningStatusGraphic) > 0 then
%>		<!--2nd Status Image -->
		<img src="<%=szRunningStatusGraphic%>" HEIGHT="17" WIDTH="17" HSPACE="2" BORDER="0" ALT="<%=szStatus%>" TITLE="<%=szStatus%>">
<%	End if %>		
		</TD>
		<TD class="<%=szClass%>" ALIGN="left">
			<B><%=szStatus%></B>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>" ALIGN="right">
		<B>
<%= szJobIDLink%>
		</B>
		</TD>
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
if Session("JobList_Mode") = MODE_PARENT Then
%>
		<TD class="<%=szClass%>">					
			<B><%=szKnowledgeScript%></B>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
<%
if Session("JobList_Mode") = MODE_CHILDREN Then
%>
		<TD class="<%=szClass%>" ALIGN="right">			
			<B><a href="JavaScript:TryEvents('<%=nEventID%>');"><%=CheckVar(nEventID)%></a></B>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>

		<TD class="<%=szClass%>">
			<a href="JavaScript:Computers('<%=szComputer%>');"><B><%=szComputer%></B></a>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>

<%
End if
%>
		<TD class="<%=szClass%>">					
			<B><%=UTCToDate(nSubmitted)%></B>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>
		<TD class="<%=szClass%>">
			<B><%=UTCToDate(nStopped)%></B>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
if Session("JobList_Mode") = MODE_PARENT Then
%>
		<TD class="<%=szClass%>">
			<B><%=szUser%></B>
		</TD>	
		<TD class="<%=szClass%>">&nbsp;</TD>
<%
End if
%>
		<TD class="<%=szClass%>" WIDTH="28">
<%
	if Len(szActionGraphic) > 0 and Len(szScriptAction) > 0 Then
%>
			<A class="hotlink" href="<%=szScriptAction%>"><IMG SRC="<%=szActionGraphic%>" HEIGHT="17" WIDTH="17" HSPACE="1" BORDER="0" ALT="<%=szAlt%>" TITLE="<%=szAlt%>"></A>
<%
	Else
%>
		&nbsp;
<%		
	End if
%>
		</TD>
		<TD class="<%=szActionClass%>" WIDTH="15" ALIGN="right" VALIGN="middle">
<%
if len(szSExRight) > 0 then
	nNewStatus = nStatus & "|" & szSExRight
else
	nNewStatus = nStatus
end if
if Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1 or Session("SECRIGHT_JOBSEXISTING_DELETE") = 1 Then
%>
		<INPUT id="<%=nNewStatus%>" name="ActionCheckbox" TYPE="checkbox" ALIGN="right" value="<%=nJobID%>" <%=szDisabled%>>
<%
End if
%>
		</TD>
		<TD class="<%=szLastClass%>">&nbsp;</TD>
	</TR>
<%
If bSelected Then
%>
	<TR>
		<TD VALIGN="bottom" CLASS="btn2bottom"><IMG SRC="images/btn2_bl.jpg" WIDTH="8" HEIGHT="6"></TD>
		<TD CLASS="btn2bottom" COLSPAN="15"><IMG SRC="images/clear_dot.gif" HEIGHT="1" WIDTH="1"></TD>
		<TD VALIGN="bottom" CLASS=""><IMG SRC="images/btn2_br.jpg" WIDTH="8" HEIGHT="6"></TD>
	</TR>
<%
End if
End Function

Function IsCustomView()
	Dim oRecordset
	if Len(g_bIsCustomView) > 0 Then
		IsCustomView = g_bIsCustomView
		Exit Function
	End if
	Set oRecordset = MapIDRecordset(Session("currentViewID"))
	nMapID = oRecordset("MapID")
	oRecordset.Close
	if Len(nMapID) > 0 Then
		g_bIsCustomView = True
	Else
		g_bIsCustomView = False
	End if
	IsCustomView = g_bIsCustomView
End Function

Dim g_jobRecordset, g_nTableRow, g_szSortBy, g_nAbsolutePage, g_nPageCount, g_bRedirectToParent, g_bNew, g_nRecordCount, g_bIsCustomView
g_bNew = true
g_bRedirectToParent = false
CheckLoginStatus

g_nTableRow = 0

if Session("JobList_Mode") = MODE_PARENT Then
	Session("MainPage") = "ParentJobList.asp"
	Session("HelpContext") = HELP_JOB_LIST
else
	Session("MainPage") = "ChildrenJobFrame.asp"
	Session("HelpContext") = HELP_JOB_DETAILS
End if

'Defaults
if Len(Session("JobList_Mode")) = 0 Then
	Session("JobList_Mode") = MODE_PARENT
End if
if Len(Session("JobListParent_SortBy")) = 0 Then
	Session("JobListParent_SortBy") = "JobID"
End if
if Len(Session("JobListChildren_SortBy")) = 0 Then
	Session("JobListChildren_SortBy") = "JobID"
End if
if Len(Session("JobList_PageSize")) = 0 Then
	Session("JobList_PageSize") = 10
End if

'Requests
ProcessRequests()

if g_bNew Then
		nPageSize = Session("JobList_PageSize")
		nAbsolutePage = Session(GetAbsolutePageName())
		nViewID = Session("currentViewID")
		g_nAbsolutePage = NavigationBarFastInit(GetAbsolutePageName())
		nAbsolutePage = g_nAbsolutePage
		if Session(GetShowAllName()) Then
			nPageSize = INT_MAX
			nAbsolutePage = 1
		End if
End if

if Session("JobList_Mode") = MODE_PARENT Then
	g_szSortBy = "JobListParent_SortBy"
	if g_bNew Then
		Set g_jobRecordset = WebFetchParentJobRecordset(nViewID, nPageSize, nAbsolutePage, Session(g_szSortBy))
	else
		Set g_jobRecordset = ParentJobRecordset(Session("currentViewID"), Session("JobListParent_SortBy"))
	End if
else
	g_szSortBy = "JobListChildren_SortBy"
	if g_bNew Then
		nParentJobID = Session("ParentJobID")
		Set g_jobRecordset = WebFetchChildrenJobRecordset(nViewID, nParentJobID, nPageSize, nAbsolutePage, Session(g_szSortBy))
'Response.end
	else
		Set g_jobRecordset = ChildrenJobRecordset(Session("currentViewID"), Session("JobListChildren_SortBy"), Session("ParentJobID"))
	End if
	if g_jobRecordset.EOF Then
	    g_bRedirectToParent = True
%>
<SCRIPT LANGUAGE="JavaScript">
window.parent.location.replace(new String("ParentJobList.asp?Mode=0"));
</SCRIPT>
<%
		Response.end
	Else
	szKnowledgeScript = g_jobRecordset("KSName")
	szKnowledgeScript = StripKSBag(szKnowledgeScript)
	szUserName = g_jobRecordset("UserName")
	End if
End if

If TypeName(g_jobRecordset) <> "Recordset" Then
    CheckLoginStatus
End if
g_jobRecordset.PageSize = Session("JobList_PageSize")

if g_bNew Then
'Response.write TypeName(g_jobRecordset)
'Response.flush
	if g_jobRecordset.EOF Then
		g_nPageCount = 0
		g_nAbsolutePage = 0
		g_nRecordCount = 0
		Session(GetAbsolutePageName()) = 0
	else
		if Session("JobList_Mode") = MODE_PARENT Then
			g_nRecordCount = g_jobRecordset("RecordCount")
		End if
		g_nPageCount = g_jobRecordset("TotalPages")
		if g_nAbsolutePage > g_nPageCount Then
			g_nAbsolutePage = g_nPageCount
			Session(GetAbsolutePageName()) = g_nAbsolutePage
		End if
	End if
else
	g_nPageCount = g_jobRecordset.PageCount
End if

%>
<%
if (Session("joblist_pollrate") > 0) Then
	Response.Write("<META HTTP-EQUIV=" & QuotedString("Refresh") & " Content=" & QuotedString(Session("joblist_pollrate")&";URL=ParentJoblist.asp") & ">")
End if
%>
<HTML>
<HEAD>
<TITLE></TITLE>
<link rel="STYLESHEET" type="text/css" href="appman_style.css">
<link rel="STYLESHEET" type="text/css" href="stylesheets/AMOC.css">

<SCRIPT LANGUAGE="JavaScript" src="js/general.js"></SCRIPT>
<SCRIPT LANGUAGE="JavaScript">
var g_szLocation = "ParentJobList.asp"
var g_nSelectedFilterIndex;

function StartJob(nJobID)
{
	var szLocation;
	szLocation = g_szLocation
	szLocation = szLocation + "?Action=Start&JobID=" + nJobID;
	window.location.replace(new String(szLocation));
}

function StopJob(nJobID)
{
	var szLocation;
	szLocation = g_szLocation;
	szLocation = szLocation + "?Action=Stop&JobID=" + nJobID;
	window.location.replace(new String(szLocation));
}

function SomethingIsChecked()
{
	var bSomethingIsChecked, nLength;
	bSomethingIsChecked = false;
	try
	{
		nLength = document.form1.ActionCheckbox.length;
	}
	catch(e) 
	{
		return false;
	}
	if (isNaN(nLength))
	{
		if (document.form1.ActionCheckbox.checked)
		{
			bSomethingIsChecked = true;
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.ActionCheckbox[i].checked) 
			{
				bSomethingIsChecked = true;
				break;
			}	
		}
	}
	return bSomethingIsChecked;
}

// returns:
//		0 ok to delete
//		1 if a job is running
//		2 if a job is pending
//		3 if user doesn't have 
function CheckForDeletion()
{
	var nRc, nStatus, nLength, sID;
	nRc = 0
	nLength = document.form1.ActionCheckbox.length
	
	if (isNaN(nLength))
	{
		if (document.form1.ActionCheckbox.checked)
		{
			nStatus = document.form1.ActionCheckbox.id;			
			if (nStatus & 1)
			{
				nRc = 1;
			}
			if (nStatus & 2 || nStatus & 8 || nStatus & 32)
			{
				nRc = 2;
			}
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.ActionCheckbox[i].checked)
			{
				var sID = document.form1.ActionCheckbox[i].id;
				var col_array = sID.split("|");
				nStatus = col_array[0]
				if (nStatus & 1)
				{
					nRc = 1;
					break;
				}
				if (nStatus & 2 || nStatus & 8 || nStatus & 32)
				{
					nRc = 2;
				}
			}
		}
	}
	
	if (nRc  == 0)
	{
		if (IsAllSelectedAllowed(1003, 0) == 1)
		{
			nRc = 3;
		}
			
	}
	return nRc;
}

//Returns:
//0: Operation allowed to all the selected jobs
//1: Operation fails for some of the selected jobs
function IsAllSelectedAllowed(nRight, bStart)
{
	//Find the list of jobs for whcih user doesn't have permission
	var nLength, sJobs, nRc;
	sJobs = "";
	nRc = 0;
	nLength = document.form1.ActionCheckbox.length;
	if (isNaN(nLength))
	{
		if (document.form1.ActionCheckbox.checked)
		{
			nStatus = document.form1.ActionCheckbox.id;			
			if (nStatus.match(nRight) == nRight)
			{
				nRc = 1;
				sJobs = document.form1.ActionCheckbox.value;
			}
		}
	}
	else
	{
		for (i = 0; i < nLength; i++)
		{
			if (document.form1.ActionCheckbox[i].checked)
			{
				var sID = document.form1.ActionCheckbox[i].id;
				if (sID.match(nRight) == nRight)
				{
					nRc = 1;
					if (sJobs.length > 0)
					{
						sJobs = sJobs + ", " + document.form1.ActionCheckbox[i].value;
					}
					else
					{
						sJobs = document.form1.ActionCheckbox[i].value;
					}
				}
			}
		}
	}	

	if (nRc == 1)
	{
		switch(nRight)
		{
			case 1003:
				alert("<%=SC_DELETE_PERM_DENAIED%>" + sJobs);
				break;
			case 1001:
				if (bStart)
					alert("<%=SC_START_PERM_DENAIED%>" + sJobs);
				else
					alert("<%=SC_STOP_PERM_DENAIED%>" + sJobs);
				break
			default:
				break;
		}
	}
	
	return nRc;
}

function StartSelectedJobs()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_JOB_TO_START%>");
		return;
	}
	
	if (IsAllSelectedAllowed(1001, 1) == 0)
	{
		document.form1.submitAction.value = "Start";
		document.form1.submit();
	}
}

function StopSelectedJobs()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_JOB_TO_STOP%>");
		return;
	}
	
	if (IsAllSelectedAllowed(1001, 0) == 0)
	{
		document.form1.submitAction.value = "Stop";
		document.form1.submit();
	}
}

function DeleteSelectedJobs()
{
	var bSomethingIsChecked;
	bSomethingIsChecked = SomethingIsChecked();
	if (!bSomethingIsChecked)
	{
		alert("<%=SC_PLEASE_SELECT_AT_LEAST_ONE_JOB_TO_DELETE%>");
		return;
	}
	nRc = CheckForDeletion();
	if (nRc == 1)
	{
		alert("<%=SC_RUNNING_JOBS_CANNOT_BE_DELETED%>");
		return;
	}
	if (nRc == 2)
	{
		szMessage = "<%=SC_DELETING_JOBS_WITH_STATUS_PENDING%>";
		bRc = window.confirm(szMessage);
		if (bRc == false)
		{
			return;
		}
	}
	if (nRc == 3)
	{
		return;
	}
	document.form1.submitAction.value = "Delete"
	document.form1.submit();
}

function Refresh()
{
//	window.location = g_szLocation
	window.location.replace(new String(g_szLocation));
}

function ShowEditFilterWindow()
{
	var szUrl;
	szUrl = 'wizards/wizard_frame.asp';
	szUrl += "?wizard_title="+escape("<%=SC_EDIT_JOB_FILTERS%>")+"&wizard_frame1=Job_Filter.asp";
	openPopupWindow(szUrl, 'filter_wizard', 'scrollbars=yes, resizable=yes, width=500, height=350');
}

function Filter(oSelect)
{
	//nn6 compliance
	//oSelect = event.srcElement;
	nSelectedIndex = oSelect.selectedIndex;
	if (nSelectedIndex <= 1)
	{
		ShowEditFilterWindow();
		oSelect.selectedIndex = g_nSelectedFilterIndex;
		return true;
	}
	document.form1.submitAction.value = "FilterChange";
	window.document.form1.submit();
}

function body_onload()
{
	Init();
}

function Init()
{
	try
	{
	window.top.topwindow.SwitchColors("jobs");
	}
	catch (e)
	{
	}
<%
if g_bRedirectToParent Then
%>
window.parent.location = new String("ParentJobList.asp?Mode=0")
<%
End if
%>
	//nn6 compatability
	oSelect = document.form1.FilterSelect;
	if (oSelect != null)
	{
		g_nSelectedFilterIndex = oSelect.selectedIndex;
	}
}

function ShowJobAppletWindow()
{
	szURL = 'wizards/wizard_frame.asp';
	szURL += "?wizard_title="+escape("<%=SC_CREATE_NEW_JOB%>")+"&wizard_frame1=../jobprop/new_job_wizard.asp?mode=init";
	openPopupWindow(szURL, 'wizard', 'scrollbars=yes, resizable=yes, width=655, height=602');
}

<%CreateLocalizedJS%>
</SCRIPT>
<%
if not g_bNew Then
	g_nAbsolutePage = NavigationBarInit(GetAbsolutePageName(), g_nPageCount)
End if
%>
</HEAD>
<%
if g_bRedirectToParent Then
Response.end
End if
%>
<BODY onload="javascript:body_onload();">
<FORM NAME="form1" action="ParentJobList.asp">
<INPUT TYPE="Hidden" NAME="submitAction" value=""></INPUT>
	<!-- the header area:-->

	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
<%
if Session("JobList_Mode") = MODE_PARENT Then
    if not g_bNew Then
		nParentJobCount = ParentJobCount()
	End if
	nChildJobCount = ChildJobCount()
%>
	<TD VALIGN="middle" WIDTH="100%">
		<B>&nbsp;</B><BR>
		<B CLASS="reallyBig"><%=SC_PARENT_JOBS%></B>
<%
if true Then
%>
			&nbsp; <%=SC_FILTERED_BY%>: 			
				<SELECT NAME="FilterSelect" ONCHANGE="Filter(this);" VSPACE="4" HSPACE> 
					<OPTION><%=SC_EDIT_FILTERS%>
					<OPTION>-----------------
<%
Response.write GenerateJobFilterSelectOptions()
%>
<!--
					<OPTION SELECTED>Show All Events
					<OPTION>Severity &lt; 20 
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
					<OPTION>Filter Name
-->
				</SELECT>
				<BR>
<%
End if
%>
		<%=SC_TOTAL_PARENT_JOBS%>: <B>
<%
if g_bNew Then
Response.write g_nRecordCount
Else
Response.write nParentJobCount
End if
%>
</B>
<!--
<BR>
		<%=SC_TOTAL_CHILD_JOBS%>: <B><%'=nChildJobCount%></B>
-->
	</TD>
	<TD VALIGN="bottom">
	<!--this table defines the text-based green buttons:-->
		<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
<%
if Session("SECRIGHT_JOBSNEW_START") = 1 Then
	CreateButtonTableRow "JavaScript:ShowJobAppletWindow();", SC_CREATE_NEW_JOB
End if
%>
<!--
		<TR><TD HEIGHT="4"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="4" WIDTH="1"></TD>
		<TR>
		<TD CLASS="button" VALIGN="top" ALIGN="left"><IMG SRC="images/button_left.jpg" BORDER="0"></TD>
			<TD CLASS="button" VALIGN="middle" ALIGN="center"><NOBR><A HREF="#">Start New Job</A></NOBR></TD>
			<TD CLASS="button" VALIGN="top" ALIGN="right"><IMG SRC="images/button_right.jpg" BORDER="0"></TD>
			<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>

		</TR>
-->
		</TABLE>

	</TD>
	<TD VALIGN="top" ALIGN="right" width="7"><IMG SRC="images/clear_dot.gif" WIDTH="7" HEIGHT="1" BORDER="0"></TD>
<%
else
%>
<TD VALIGN="bottom" WIDTH="100%">
		<B><A HREF="ParentJobList.asp?Mode=0" TARGET="_parent"><IMG SRC="images/backarrow.gif" WIDTH="10" HEIGHT="7" VALIGN="middle" BORDER="0"><%=SC_BACK_TO_PARENT_JOBS%></A></B><BR>
		<FONT CLASS="reallyBig"><%=SC_CHILDREN_OF_PARENT_JOB%>: <B><A HREF="ChildrenJobFrame.asp?JobID=<%=Session("ParentJobID")%>" TARGET="_parent"><%=Session("ParentJobID")%></A></B></FONT> 
<%
szCurrentFilter = Session("CurrentJobFilter")
if Len(szCurrentFilter) > 0 Then
%>
			&nbsp;<%=SC_FILTERED_BY%>: <B><%=szCurrentFilter%></B>
<%
End if
%>


<!--
			&nbsp; Filtered by: Show All Jobs
-->
			<BR>
		<%=SC_RUNNING_KNOWLEDGE_SCRIPT%>: <B><%=szKnowledgeScript%><A HREF="childjobs.html" TARGET="content"></A></B><BR>
<%
	if Len(szUserName) > 0 Then
%>
		<%=SC_CREATED_BY_USER%>: <B><%=szUserName%></B>
<%
	End if
%>
	
		
	</TD>
<%
End if
%>

	<TD VALIGN="bottom">
		<A class="hotlink" href="JavaScript:Refresh();"><IMG SRC="images/refresh.gif" BORDER="0" ALT="<%=SC_REFRESH%>" TITLE="<%=SC_REFRESH%>"></A>
	</TD></TR>
	</TABLE><IMG SRC="images/clear_dot.gif" WIDTH="1" HEIGHT="4">

<!--the is the main table:-->
	
	<TABLE WIDTH="100%" CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD WIDTH="10" ALIGN="left" VALIGN="top" CLASS="tablehead1" HEIGHT="28"><IMG SRC="images/c_bl_tl.gif" BORDER="0" HEIGHT="8" WIDTH="6"><BR><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="20" WIDTH="6"></TD>
<%
if Session("JobList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
<%
CreateColumnHeaderLink g_szSortBy, "ChildCount", SC_COUNT
%>
<!--
			<B><A HREF="#" CLASS="white">df	</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" COLSPAN="2" VALIGN="middle" WIDTH="25">
<%
CreateColumnHeaderLink g_szSortBy, Server.URLEncode("CASE (j.Status&0xff) WHEN 0 THEN 0 WHEN 1 THEN 8 WHEN 2 THEN 5 WHEN 4 THEN 1 WHEN 8 THEN 6 WHEN 16 THEN 2 WHEN 32 THEN 7 WHEN 64 THEN 3 WHEN 128 THEN 4 ELSE 10 END"), SC_STATUS
%>
		</TD>	
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" WIDTH="50"><NOBR>
<%
CreateColumnHeaderLink g_szSortBy, "JobID", SC_JOB_ID
%>
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>

<%
if Session("JobList_Mode") = MODE_CHILDREN Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
'CreateColumnHeaderLink g_szSortBy, "EventID", SC_EVENT_ID
%>
			<B CLASS="white"><%=SC_EVENT_ID%></B>
		</TD>
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>

<%
End if
%>
<%
if Session("JobList_Mode") = MODE_CHILDREN Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
'CreateColumnHeaderLink g_szSortBy, "MachineName", SC_COMPUTER
%>
			<B CLASS="white"><%=SC_COMPUTER%></B>
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>

<%
if Session("JobList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "KSName", SC_KNOWLEDGE_SCRIPT
%>
<!--
			<B><A HREF="#" CLASS="white">Knowledge Script</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "SubmitTime", SC_SUBMIT_TIME
%>
<!--
			<B><A HREF="#" CLASS="white">Submitted</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "PauseTime", SC_STOPPED
%>
<!--
			<B><A HREF="#" CLASS="white">Stopped</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
if Session("JobList_Mode") = MODE_PARENT Then
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle">
<%
CreateColumnHeaderLink g_szSortBy, "SUSER_SNAME(SubmitUserID)", SC_USER
%>
<!--
			<B><A HREF="#" CLASS="white">User</A></B>
-->
		</TD>		
		<TD CLASS="head1break" WIDTH="11"><IMG SRC="images/clear_dot.gif" BORDER="0" HEIGHT="1" WIDTH="11"></TD>
<%
End if
%>
		<TD scope="col" CLASS="tablehead1" VALIGN="middle" COLSPAN="2">
<%
'CreateColumnHeaderLink g_szSortBy, "Occurrence", SC_COUNT
%>
<!--
			<B><A HREF="#" CLASS="white">Actions</A></B>
-->
			<B CLASS="white"><%=SC_ACTIONS%></B>
		</TD>
<!--
		<TD WIDTH="6" CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
-->
		<TD CLASS="tablehead1" VALIGN="top" ALIGN="right"><IMG SRC="images/c_bl_tr.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>

<%
CreateRowStrings
%>
<TR>
<TD COLSPAN="100%">
<%
CreateNavigationBar g_nAbsolutePage, g_nPageCount
%>
</TD>
</TR>
<%
if Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1 or Session("SECRIGHT_JOBSEXISTING_DELETE") = 1 Then
%>
<TR>
<TD COLSPAN="100%" align="right">
<TABLE CELLPADDING="0" CELLSPACING="0" BORDER="0">
	<TR>
		<TD CLASS="normrow" VALIGN="middle" COLSPAN="10">
			<B CLASS="white">Page 1 of 8
		</TD>		
		<TD CLASS="altrow1" VALIGN="bottom" ALIGN="left"><IMG SRC="images/c_gy_bl.gif" BORDEr="0"></TD>
		<TD CLASS="altrow1" VALIGN="top" ALIGN="center" COLSPAN="8">
			<TABLE>
			<TR>
<%
if Session("SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE") = 1 Then
%>
			<TD WIDTH="28">
			<A HREF="JavaScript:StartSelectedJobs();" TITLE="<%=SC_START_SELECTED_JOBS%>">
			<IMG SRC="images/ic_g_start.gif" BORDER="0" VALIGN="middle" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:StartSelectedJobs();" TITLE="<%=SC_START_SELECTED_JOBS%>">
			<B><%=SC_START_SELECTED%></B>
			</A>
			 &nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
			<TD WIDTH="28">
			<A HREF="JavaScript:StopSelectedJobs();" TITLE="<%=SC_STOP_SELECTED_JOBS%>">
			<IMG SRC="images/ic_g_stop.gif" BORDER="0" VALIGN="middle" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:StopSelectedJobs();" TITLE="<%=SC_STOP_SELECTED_JOBS%>">
			<B><%=SC_STOP_SELECTED%></B></A>
				&nbsp; &nbsp; &nbsp; &nbsp;
			</TD>
<%
End if
if Session("SECRIGHT_JOBSEXISTING_DELETE") = 1 Then
%>
			<TD WIDTH="28">
			<A HREF="JavaScript:DeleteSelectedJobs();" TITLE="<%=SC_DELETE_SELECTED_JOBS%>">
			<IMG SRC="images/ic_g_delete.gif" BORDER="0" VALIGN="middle" VSPACE="4" HSPACE="2">
			</A>
			</TD>
			<TD>
			<A HREF="JavaScript:DeleteSelectedJobs();" TITLE="<%=SC_DELETE_SELECTED_JOBS%>">
			<B><%=SC_DELETE_SELECTED%></B>
			</A>	
			</TD>
<%
End if
%>
			</TR>
			</TABLE>							
		</TD>
		<TD WIDTH="6"  CLASS="altrow1" VALIGN="bottom" ALIGN="right"><IMG SRC="images/c_gy_br.gif" BORDER="0" HEIGHT="8" WIDTH="6"></TD>
	</TR>
	</TABLE>
	</TD>
<%
End if
%>
	</TR>
</TABLE>
<XML ID="oXMLDOMDocument"></XML>
</FORM>
</BODY>
</HTML>

