<%
'/*
'
'	Module         :	NETIQ_CONSTANTS.H
'	Purpose        :	Standard NETIQOLE Constant definition file
'	Created By     :	Brent Taft
'	Date Created   :	12/31/97
'
'	Copyright (c) 1995, 1996, 1997 NetIQ Corporation.  
'	All rights reserved.
'
'	For automatic help generation, define constants as follows:
'	#define <foo>	<bar> // <arg1>,<arg2>|<comment>
'*/


'//===========================================
'// SQLMode Values
'//===========================================
SQL_STANDARD_MODE=0
SQL_INTEGRATED_MODE=1
SQL_MIXED_MODE=2


'//==========================================
'// Event Filter Constants
'//==========================================
EVENTFILTER_COLLAPSED=1	'// |Filter by Parent Events
EVENTFILTER_EXPANDED=2	'// |Filter by Child Events
EVENTFILTER_ALL=3	'// |No Filter
EVENTFILTER_ALLBYMACHINE=4	'// machine|Filter by Machine
EVENTFILTER_ALLBYSEVERITY=5	'// severity|Filter by Severity
EVENTFILTER_COLLAPSEDBYMACHINE=6	'// machine|Filter by Child Events and Machine
EVENTFILTER_COLLAPSEDBYSEVERITY=7	'// severity|Filter by Child Events and Severity
EVENTFILTER_ALLBYMACHINEANDSEVERITY=8	'// machine,severity|Filter by Machine and Severity
EVENTFILTER_EVENTID=9	'// username|Filter by EventID
EVENTFILTER_ALLBYSEVERITYRANGE=10  '// start severity, end severity|Filter by Severity within range

'//==========================================
'// Job Filter Constants
'//==========================================
JOBFILTER_OPEN=1			'// |Filter by Open Jobs
JOBFILTER_CLOSED=2			'// |Filter by Closed Jobs
JOBFILTER_ALL=3			'// |No Filter
JOBFILTER_OPEN_PARENTS=4			'// |Filter by Open Parent Jobs
JOBFILTER_CLOSED_PARENTS=5			'// |Filter by Closed Parent Jobs
JOBFILTER_ALL_PARENTS=6			'// |Filter by Parent Jobs
JOBFILTER_OPEN_CHILDREN=7			'// |Filter by Open Children
JOBFILTER_CLOSED_CHILDREN=8			'// |Filter by Closed Children
JOBFILTER_ALL_CHILDREN=9			'// |Filter by Children
JOBFILTER_BYMACHINE=10			'// machine|Filter by Machine
JOBFILTER_JOBID=11			'// job id|Filter by Job ID
JOBFILTER_RUNNING=12			'// |Filter by Running Jobs
JOBFILTER_STOPPED=13			'// |Filter by Stopped Jobs

'//==========================================
'// Monitor Filters
'//==========================================
MONITORFILTER_SEVERE=1		'// |Filter by Severe Events
MONITORFILTER_WARNING=2		'// |Filter by Warning Events
MONITORFILTER_INFORMATIONAL=3		'// |Filter by Informational Events
MONITORFILTER_DIAGNOSTIC=4		'// |Filter by Diagnostic Events
MONITORFILTER_ALL=5		'// |Filter by All Events

'//==========================================
'// KS Filters
'//==========================================
KSFILTER_GROUP=1				'// group name|Filter by Group Name
KSFILTER_ALL=2				'// |No Filter
KSFILTER_KPID=3				'// kp id|Filter by Knowledge Script ID
KSFILTER_NAME=4				'// kp name|Filter by Knowledge Script Name
KSFILTER_ACTION=5				'// |Filter by Action KS's

'//==========================================
'// Machine Filters
'//==========================================
MACHFILTER_NONE=0				'// |No Filter
MACHFILTER_OBJID=1				'// obj id|Filter by Object ID
MACHFILTER_BYMACHINE=2				'// machine|Filter by Machine 

'//==========================================
'// NETIQUsers Filters
'//==========================================
NETIQUSERSFILTER_ALLUSERS=0	'// |No Filter
NETIQUSERSFILTER_BYROLE=1	'// role id|Filter by Role ID
NETIQUSERSFILTER_BYSQLMODE=2	'// sql mode|Filter by SQL Mode
NETIQUSERSFILTER_DISTINCTUSERS=3	'// user|Filter by user
NETIQUSERSFILTER_DISTINCTUSERSBYROLE=4	'// role id|Filter by role ID, returns username
NETIQUSERSFILTER_DISTINCTUSER=6	'// role id|Filter by role ID, returns loginname
NETIQUSERSFILTER_CURRENTUSER=7   '// |No Filter

'//==============================================
'// GraphData Constants
'//==============================================
GDFILTER_DEFAULTGRAPH=0	'// | Data points associated with current graph header
GDFILTER_ALL=1	'// | Show all data points
GDFILTER_DATAIDANDTIME=2	'// Data ID, Time| Shows all points for a particular Data ID & Time
GDFILTER_DATAID=3	'// Data ID | Shows all points for a particular Data ID

'//==============================================
'// GraphHeader Constants
'//==============================================
GHFILTER_ALLGRAPHS=0	'// | Show all graphs
GHFILTER_DATAID=1	'// Data ID| Shows all graph headers for a particular Data ID


'//==========================================
'// Parameter Types
'//==========================================
PARMTYPE_STRING=0
PARMTYPE_HEX=1
PARMTYPE_NUMBER=2
PARMTYPE_UNDEFINED=3


'//===========================================
'// Scheduling Types
'//===========================================
TYPE_ONE_TIME=1
TYPE_ON_DEMAND=2
TYPE_RECURRING_DAILY=4
TYPE_RECURRING_WEEKLY=8
TYPE_RECURRING_MONTHLY1=16
TYPE_RECURRING_MONTHLY2=32
TYPE_AUTO_START=64
TYPE_INTERVAL_ITERATION=128


'//============================================
'// Scheduling SubType
'//============================================
SUBTYPE_ONCE=1
SUBTYPE_EVERY_SECOND=2
SUBTYPE_EVERY_MINUTE=4
SUBTYPE_EVERY_HOUR=8


'//=============================================
'// ViewHelper Filters (INTERNAL CLASS - DO NOT DOCUMENT)
'//=============================================
VIEWHLPFILTER_VIEWID=1		'//viewid|Filter by View ID

'//=============================================
'// Role Object Filters 
'//=============================================
ROLEFILTER_NONE=0
ROLEFILTER_BYROLENAME=1
ROLEFILTER_ROLEID=2

'//==============================================
'// Scheduling Constants
'//==============================================
STARTTYPE_NOW=1
STARTTYPE_DATE=2
STOPTYPE_NEVER=1
STOPTYPE_DATE=2
STOPTYPE_AFTER=3

%>
