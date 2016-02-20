<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->
<!--#include File="KPCSchedule.inc"-->

<%
'Session("debug") = true

Dim appObject
Dim ksObject
Dim KSProperties

function QDebug(string)
	newLine = chr(10)
	If (Session("debug")) then
        Response.write(string & newLine)
	End if
End function

function createLocalKsObject(AppObject)
	kpid = Request("kpid")
	set KSObject = AppObject.KS
	KSObject.SetFilter KSFILTER_KPID, kpid, ""
	if (KSObject.Error) then
		QDebug "Could not locate specified KS from kpid!"
	end if
	Set createLocalKsObject = KSObject
End Function

function createKSBag()
	Dim KSMatching()
	Dim ix, iy, iz
	numMemberKSs = KSObject.ParseKSBag()
	machineArray = GetMachineArray
	machineCount = GetMachineCount
	redim KSMatching(numMemberKSs)
	For ix = 0 to numMemberKSs-1
		szKSName = KSObject.MemberName(ix)
		Set KSMatching(ix) = KSObject.MemberMatching(ix)
		For iy = 0 to machineCount-1
			szMachine = machineArray(iy)
			blah = iy
			numMatchedObject = KSMatching(ix).CountMultiMachs(iy)
			for iz = 0 to numMatchedObject-1
				szRequest = "matching-" & szMachine & "-" & szKSName & "-" & iz
				szRequestValue = Request(szRequest)
				if Len(szRequestValue) > 0 Then
					QDebug szRequest & "=" & szRequestValue
					KSMatching(ix).SelectionStateMultiMachs(iz, iy) = szRequestValue
				End if
			Next
		Next
	Next

	lastJobId = KSObject.CreateNewJob()
	if (KSObject.Error) Then
		Response.write("Create Job failed")
	else
		szParentJobIDs = ""
		for i = 0 to numMemberKSs - 1
			if len(szParentJobIDs) > 0 Then
				szParentJobIDs = szParentJobIDs
			End if
			szParentJobIDs = szParentJobIDs & "Parent JobID" & " " & KSObject.MemberJobID(i) & " - " & KSObject.MemberName(i) & chr(10)
		Next
		Response.write "Jobs successfully created: " & chr(10) & szParentJobIDs
	End if
End Function


kpid = Request("kpid")
machine = Request("machine")

scheduleMode = Request("scheduleMode")
iteration = Request("iteration")
monthlyUnit = Request("monthlyUnit")
intervalUnit = Request("intervalUnit")
everyNTimes = Request("everyNTimes")
everyNDays = Request("everyNDays")
everyNWeeks = Request("everyNWeeks")
startDate = Request("startDate")
startTime = Request("startTime")
endDate = Request("endDate")
endTime = Request("endTime")
relativeInterval = Request("relativeInterval")


Set appObject = createAppObject
Set KSObject = createKSObject(appObject)
If KSObject.IsKSBag Then
createKSBag
Response.end
' do the ks bag thing
End if
QDebug("scheduleMode: "&scheduleMode)
QDebug("iteration: "&iteration)
QDebug("monthlyUnit: "&monthlyUnit)
QDebug("intervalUnit: "&intervalUnit)
QDebug("everyNTimes: "&everyNTimes)
QDebug("everyNDays: "&everyNDays)
QDebug("everyNWeeks: "&everyNWeeks)
QDebug("startDate: "&startDate)
QDebug("startTime: "&startTime)
QDebug("endDate: "&endDate)
QDebug("endTime: "&endTime)
QDebug("relativeInterval: "&relativeInterval)

nColumn = KSObject.Fields.IndexFromName("Name")
szKSName = KSObject.GetField(nColumn)
Set KSProperties = createProperties(appObject)
set KSParameters = KSProperties.Parameters
set KSActions = KSProperties.Actions
set KSMatching = KSProperties.Matching


if CInt(scheduleMode) <= SCHEDULE_XTIMES Then
	if ((startDate = "0") and (startTime = "0")) Then
		bStartNow = true
	else
		bStartNow = false
	End if
Else
	if ((startDate = "0") and (startTime = "999999")) Then
		bStartNow = true
	else
		bStartNow = false
	End if
	if startTime = "999999" Then
	   startTime = 0
	End if
	if endTime = "999999" Then
	   endTime = 0
	End if
End if

if (endDate = STOP_NEVER_DATE) Then
	nStopType = STOP_TIME_NEVER
	QDebug("STOP_TIME_NEVER")
elseif (iteration <> CStr(NEVER_ITERATIONS)) Then
	nStopType = STOP_TIME_ITERATION
	QDebug("STOP_TIME_ITERATION")
else
	nStopType = STOP_TIME_ON
	QDebug("STOP_TIME_ON")
End if

nEveryNTimes = CInt(everyNTimes)
if (nEveryNTimes = 0) Then
	nDailyFreq = DAILY_FREQ_ONCE
else
	nDailyFreq = DAILY_FREQ_EVERY
End if

nScheduleMode = CInt(scheduleMode)

Select Case (nScheduleMode)
	case SCHEDULE_RUNONCE
		KSProperties.SetRunOnceScheduling bStartNow, startDate, startTime
		QDebug("KSProperties.SetRunOnceScheduling " & bStartNow & ", " & startDate & ", " & startTime)
	case SCHEDULE_INTERVAL
		KSProperties.SetIntervalScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
		QDebug("KSProperties.SetIntervalScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
	case SCHEDULE_XTIMES
		KSProperties.SetXTimesScheduling bStartNow, nStopType, intervalUnit, everyNTimes, startDate, startTime, endDate, endTime, iteration
		QDebug("KSProperties.SetXTimesScheduling " & bStartNow & ", " & nStopType & ", " & intervalUnit & ", " & everyNTimes & ", " & startDate & ", " & startTime & ", " & endDate & ", " & endTime & ", " & iteration)
	case SCHEDULE_DAILY
		KSProperties.SetDailyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNTimes, Startdate, Enddate, startTime, endTime
		QDebug("KSProperties.SetDailyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNTimes & ", " & Startdate & ", " & Enddate & ", " & startTime & ", " & endTime)
	case SCHEDULE_WEEKLY
		KSProperties.SetWeeklyScheduling bStartNow, nStopType, nDailyFreq, intervalUnit, everyNDays, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
		QDebug("KSProperties.SetWeeklyScheduling " & bStartNow & ", " & nStopType & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
	case SCHEDULE_MONTHLY
		KSProperties.SetMonthlyScheduling bStartNow, nStopType, monthlyUnit, nDailyFreq, intervalUnit, everyNDays, relativeInterval, everyNWeeks, everyNTimes, startDate, endDate, startTime, endTime
		QDebug("KSProperties.SetMonthlyScheduling " & bStartNow & ", " & nStopType & ", " & monthlyUnit & ", " & nDailyFreq & ", " & intervalUnit & ", " & everyNDays & ", " & relativeInterval & ", " & everyNWeeks & ", " & everyNTimes & ", " & startDate & ", " & endDate & ", " & startTime & ", " & endTime)
End Select



if (KSProperties.Error) Then
	QDebug("Error setting scheduling")
End if

parmCount = KSParameters.Count

for valueCount = 0 to parmCount - 1
	valueRequest = "value"&valueCount
	value = Request(valueRequest)
	QDebug(valueRequest & ": "&value)
	KSParameters.Value(valueCount) = value
next

' actions
i = 0
Do
	Action = Request("Action" & i)
	if Len(Action) = 0 Then
		Exit Do
	End if
	ActionLocation = Request("ActionLocation" & i)
	ActionLocationProxy = Request("ActionLocationProxy" & i)
	ActionType = Request("ActionType" & i)
	ActionTypeRepeat = Request("ActionTypeRepeat" & i)
	ActionControl = Request("ActionControl" & i)
	ActionSchedule = Request("ActionSchedule" & i)
	ActionParameterCount = Request("ActionParameterCount" & i)
	nIndex = KSActions.AddAction(Action)
	ksActions.ActionLocation(nIndex) = ActionLocation
	ksActions.ActionHost(nIndex) = ActionLocationProxy
	ksActions.ActionType(nIndex) = ActionType
	ksActions.RepeatCnt(nIndex) = ActionTypeRepeat
'	ksActions.ActionCtrl(nIndex) = ActionControl
	ksActions.ActionSchedule(nIndex) = ActionSchedule
	if ActionParameterCount > 0 Then
		j = 0
		Set KSActionParameters = ksActions.Parameters(nIndex)
		parmCount = KSActionParameters.Count
		for valueCount = 0 to parmCount - 1
			valueRequest = "Action" & i & "Value" & valueCount
			value = Request(valueRequest)
			QDebug(valueRequest & ": "&value)
			KSActionParameters.Value(valueCount) = value
		next
	End if
	i = i + 1
Loop

' this needs to be readjusted for multi machines and ks bags

machineArray = GetMachineArray
' look from matching-<machine>-<ks_name>-0, 1, 2, etc
machineCount = GetMachineCount
for i = 0 to machineCount - 1
	nMatchingCount = KSMatching.CountMultiMachs(i)
	for j = 0 to nMatchingCount - 1
		szRequest = "matching-" & machineArray(i) & "-" & szKSName & "-" & j
		szRequestValue = Request(szRequest)
		if Len(szRequestValue) > 0 Then
			KSMatching.SelectionStateMultiMachs(j, i) = szRequestValue
			QDebug "<BR>" & szRequest = szRequestValue
		End if
	next
next

GPREF_EVENTSUPPRTIME = Request("GPREF_EVENTSUPPRTIME")
GPREF_USE_LASTEVENT = Request("GPREF_USE_LASTEVENT")
GPREF_CONSECUTIVEEVENT = Request("GPREF_CONSECUTIVEEVENT")
EventInterval = Request("EventInterval")
GPREF_STATECHANGECONFIG = Request("GPREF_STATECHANGECONFIG")
GPREF_AUTOACKEVENT_SEV = Request("GPREF_AUTOACKEVENT_SEV")
AutoAck = Request("AutoAck")
GPREF_DATACOLLECTIONCONFIG = Request("GPREF_DATACOLLECTIONCONFIG")
GPREF_DATACOLLECTIONITER = Request("GPREF_DATACOLLECTIONITER")
GPREF_LOG_AVERAGE = Request("GPREF_LOG_AVERAGE")
GPREF_LOG_ONEVENT = Request("GPREF_LOG_ONEVENT")
GPREF_LOG_PAUSEONEVENTSTOP = Request("GPREF_LOG_PAUSEONEVENTSTOP")
GPREF_ARCHIVEDATA = Request("GPREF_ARCHIVEDATA")

QDebug("GPREF_EVENTSUPPRTIME: " & GPREF_EVENTSUPPRTIME)
QDebug("GPREF_USE_LASTEVENT: " & GPREF_USE_LASTEVENT)
QDebug("GPREF_CONSECUTIVEEVENT: " & GPREF_CONSECUTIVEEVENT)
QDebug("GPREF_STATECHANGECONFIG: " & GPREF_STATECHANGECONFIG)
QDebug("GPREF_AUTOACKEVENT_SEV: " & GPREF_AUTOACKEVENT_SEV)
QDebug("GPREF_DATACOLLECTIONCONFIG: " & GPREF_DATACOLLECTIONCONFIG)
QDebug("GPREF_DATACOLLECTIONITER: " & GPREF_DATACOLLECTIONITER)
QDebug("GPREF_LOG_AVERAGE: " & GPREF_LOG_AVERAGE)
QDebug("GPREF_LOG_ONEVENT: " & GPREF_LOG_ONEVENT)
QDebug("GPREF_LOG_PAUSEONEVENTSTOP: " & GPREF_LOG_PAUSEONEVENTSTOP)

KsProperties.CollapsingInterval = GPREF_EVENTSUPPRTIME
KsProperties.UseLastEvent = GPREF_USE_LASTEVENT
KsProperties.EventOccurrences = GPREF_CONSECUTIVEEVENT

KsProperties.EventInterval = EventInterval

' don't know what to do here
' yep, looks right
KSProperties.StateChange = GPREF_STATECHANGECONFIG
'KsProperties.StateChangeSeverity = GPREF_AUTOACKEVENT_SEV
KsProperties.StateChangeSeverity = GPREF_STATECHANGECONFIG
KsProperties.AutoAck = AutoAck
KsProperties.DataCollectCfg = GPREF_DATACOLLECTIONCONFIG
KsProperties.DataCollectIter = GPREF_DATACOLLECTIONITER
KsProperties.DataCollectAverage = GPREF_LOG_AVERAGE
KsProperties.DataCollectOnEvent = GPREF_LOG_ONEVENT
KsProperties.DataCollectOnEventStop = GPREF_LOG_PAUSEONEVENTSTOP
KsProperties.DataUploadRDB = GPREF_ARCHIVEDATA

parentJobId = KSObject.CreateNewJob()

if (KSProperties.Error) Then
	Response.write("Create Job failed")
else
        szParentJobIDs = szParentJobIDs & "Parent JobID" & " " & parentJobId & " - " & szKSName & chr(10)
		Response.write "Jobs successfully created: " & chr(10) & szParentJobIDs


End if

appObject.Logoff
%>