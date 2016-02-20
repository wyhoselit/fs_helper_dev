<%
''//
''//  rp_pref.h
''//	Define preference related API's
''//
'
'
'#pragma once
'
'#include <windows.h>
'#include <stdio.h>
'#include <TCHAR.h>
'
'#include "rpdef.h"
'
'
'
'	
''//===================================
''//   CONSTANTS
''//===================================
'
'
GPREF_EVENTSUPPRTIME=1
GPREF_DATALOGLIMIT=2
GPREF_ARCHIVEDATA=3
GPREF_DEFAULTDATALOGLIMIT=4
GPREF_C1SEVERITY_MIN=5
GPREF_C1SEVERITY_MAX=6
GPREF_C2SEVERITY_MIN=7
GPREF_C2SEVERITY_MAX=8
GPREF_C3SEVERITY_MIN=9
GPREF_C3SEVERITY_MAX=10
GPREF_C4SEVERITY_MIN=11
GPREF_C4SEVERITY_MAX=12
GPREF_CONSECUTIVEEVENT=13
GPREF_ENABLESECURITY=14
GPREF_DELACTIONJOBINTASKDAILTY=15
GPREF_REPORTMODE=16
GPREF_REPORTTIMEZONE=17
GPREF_SHOWLASTDATA=18 '// 0 - disable, 1 - enable
GPREF_DATACOLLECTIONCONFIG=19 '// refer to rp_data.h for valid values
GPREF_DATACOLLECTIONITER=20
GPREF_STATECHANGECONFIG=21 '// 0 - disable, 1 - enable
GPREF_AUTOACKEVENT_SEV=22 '// Enter non-zero for global auto-ack severity, 
'											   '// if GPREF_STATECHANGECONFIG is enabled
GPREF_ARCHIVEEEVENT=23 '// 0 - disable, 1 - enable
GPREF_ARCHIVEEVENTCONFIG=24 '// refer to rp_event.h for valid values 
GPREF_ARCHIVEEVENTCONFIGVAL=25 
GPREF_PURGEEVENTCONFIG=26 '// refer to rp_event.h for valid values
GPREF_PURGEEVENTCONFIGVAL=27
GPREF_ENABLEJOBHISTORY=28 '// 0 - disable, 1 - enable
GPREF_ENABLEACTIONHISTORY=29 '// 0 - disable, 1 - enable
GPREF_USE_LASTEVENT=30 '// 0 - disable, 1 - enable
GPREF_LOG_AVERAGE=31 '// 0 - disable, 1 - enable
GPREF_LOG_ONEVENT=32 '// 0 - disable, 1 - enable
GPREF_LOG_PAUSEONEVENTSTOP=33 '// 0 - disable, 1 - enable
GPREF_STATECHANGE_EVENT_SEV=34 '// Enter non-zero for state change auto-ack event severity, 
'
'
'
'
'	
''//===================================
''//   FUNCTION PROTOTYPES
''//===================================
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''// Machinename, sqlusername, or sectionname is nullable, representing 
''// the global value.  keyname and value are not nullable.
''//--------------------------------------------------------------------------
'
'SDWORD GetPref 	(PNQENV_STRUCT penvblk,
'		 TCHAR *machinename, 	/*in, PREF_MACHINENAME_SIZE */
'		 TCHAR *sqlusername, 	/*in, PREF_SQLUSERNAME_SIZE */
'		 TCHAR *sectionname, 	/* in, PREF_SECTIONNAME_SIZE */
'		 TCHAR *keyname, 	/*in, PREF_KEYNAME_SIZE */
'		 TCHAR *value 		/*out, preallo PREF_VALUE_SIZE */
'		);
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''//--------------------------------------------------------------------------
'
'SDWORD SetPref  (PNQENV_STRUCT penvblk,
'		 TCHAR *machinename, 	/*in, PREF_MACHINENAME_SIZE */
'		 TCHAR *sqlusername, 	/*in, PREF_SQLUSERNAME_SIZE */
'		 TCHAR *sectionname, 	/* in, PREF_SECTIONNAME_SIZE */
'		 TCHAR *keyname, 	/*in, PREF_KEYNAME_SIZE */
'		 TCHAR *value 		/*in, PREF_VALUE_SIZE */
'	        );
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''//--------------------------------------------------------------------------
'
'SDWORD DelPref  (PNQENV_STRUCT penvblk,
'		 TCHAR *machinename, 	/*in, PREF_MACHINENAME_SIZE */
'		 TCHAR *sqlusername, 	/*in, PREF_SQLUSERNAME_SIZE */
'		 TCHAR *sectionname, 	/* in, PREF_SECTIONNAME_SIZE */
'		 TCHAR *keyname 	/*in, PREF_KEYNAME_SIZE */
'	        );
'
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''// caller frees the array malloced by rp wrapper
''//--------------------------------------------------------------------------
'
'
'typedef	struct '{
'	TCHAR  keyname[PREF_KEYNAME_SIZE];
'	TCHAR  value[PREF_VALUE_SIZE];
''} RP_PREF_KEYVALUE;
'
'
''//
''//
'SDWORD GetPrefBySection (PNQENV_STRUCT penvblk,
'			 TCHAR *machinename, 	/*in, PREF_MACHINENAME_SIZE */
'			 TCHAR *sqlusername,	/*in, PREF_SQLUSERNAME_SIZE */
'			 TCHAR *sectionname, 	/* in, PREF_SECTIONNAME_SIZE */
'			 DWORD *cnt, 		/*out, # elem in keyvalues */
'			 RP_PREF_KEYVALUE **keyvalues
'						/*out*/
'			);
'
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''//--------------------------------------------------------------------------
'
'SDWORD GetGlobalPref	(PNQENV_STRUCT penvblk,
'		         DWORD gprefid,		/*in*/
'			 DWORD *val 		/*out*/
'			);
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''//--------------------------------------------------------------------------
'
'SDWORD SetGlobalPref 	(PNQENV_STRUCT penvblk,
'			 DWORD gprefid, 	/*in*/
'			 DWORD val 		/*in*/
'			);
'
'
'
''//--------------------------------------------------------------------------
''// return RP_SUCCESS or RP_ERROR
''//--------------------------------------------------------------------------
'
'SDWORD GetAutoAckConfig (PNQENV_STRUCT penvblk,
'			 DWORD *ackseverity,	/*out,global auto ack severity*/
'			 DWORD *mostsevere 	/*out,most severe event value*/
'			);
'
'
'

%>
