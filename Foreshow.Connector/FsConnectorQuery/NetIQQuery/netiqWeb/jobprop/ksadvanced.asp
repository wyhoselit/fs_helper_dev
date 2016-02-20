<!--#include File="Delimiter.inc"-->
<!--#include File="../adofunctions.inc"-->
<!--#include File="../netiqole.inc" -->
<!--#include File="../sqlquery.inc" -->
<!--#include File="../cachedrecordset.inc" -->

<%
'### Copyright (c) 1995, 1996, 1997, 1998 NetIQ Corporation.  
'### All rights reserved.
'###
'### ksadva.asp
'###

virtualKSID = Request("KPID")
' testing

Set appObject = CreateAppObject()
Set KSProperties = CreateProperties(appObject)
Set Preferences = appObject.Preferences
Response.write KSProperties.CollapsingInterval & " "
Response.write KSProperties.UseLastEvent & " "
Response.write KSProperties.EventOccurrences & " "

'' this has been added recently, need to change java parsing that the right place
Response.write KSProperties.EventInterval & " "
''

Response.write KSProperties.StateChange & " "

Response.write KSProperties.StateChangeSeverity & " "

Response.write KSProperties.AutoAck & " "


Response.write KSProperties.DataCollectCfg & " "
Response.write KSProperties.DataCollectIter & " "
Response.write KSProperties.DataCollectAverage & " "
Response.write KSProperties.DataCollectOnEvent & " "
Response.write KSProperties.DataCollectOnEventStop & " "
Response.write KSProperties.DataUploadRDB & " "

' DefaultMCActionLocation is really a ks property, do parsing here'
nDefaultToMCAction = 0
if (Preferences.DefaultToMCAction) Then
	nDefaultToMCAction = 1
End if
Response.write nDefaultToMCAction
'GPREF_ACTION_LOCATION_DEFAULT_MC = 144
'szQuery = "select val from GlobalPref where id=" & GPREF_ACTION_LOCATION_DEFAULT_MC
'Set recordset = GetUncachedRecordset(szQuery)
'nGPREF_ACTION_LOCATION_DEFAULT_MC = 0
'if not recordset.EOF Then
'	nGPREF_ACTION_LOCATION_DEFAULT_MC = recordset("val")
'End if
'Response.write nGPREF_ACTION_LOCATION_DEFAULT_MC

%>
