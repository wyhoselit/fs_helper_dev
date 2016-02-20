<%
'/*//////////////////////////////////////////////////////////////////
'
'		Module         :	SECRIGHTS_IDS.H
'		Purpose        :	Security Rights IDS
'		Created By     :	Brent Taft
'		Date Created   :	2/11/98
'
'		Copyright (c) 1995, 1996, 1997, 1998 NetIQ Corporation.  
'		All rights reserved.
'
'*////////////////////////////////////////////////////////////////////
'
''//#ifndef	_SEGRIGHTS_
''//_SECRIGHTS_=
'
SECRIGHT_ACCESS_FULL=1		'// 1 = Full Read-Write
SECRIGHT_ACCESS_CUSTOM=2		'// 2 = Read/Write Custom
'
''enum NETIQ_SECRIGHTS
''{
	SECRIGHTGROUP_ACCESS					= 100	'// Access Group
	SECRIGHT_ACCESS							= 101	'// value will be 0, 1, or 2 above (readonly, read/write, custom)

	SECRIGHTGROUP_APPMANAGER				= 500	'// AppManager Group
	SECRIGHT_APPMANAGER_RUN					= 501	'// AppManager - permission to use AppManager
	SECRIGHT_APPMANAGER_MODIFYREPOSITORYPREFERENCES	= 503	'// AppManager - permission to modify repository preferences

	SECRIGHTGROUP_JOBSEXISTING				= 1000	'// Existing Jobs Group
	SECRIGHT_JOBSEXISTING_STARTSTOPCLOSE	= 1001 '// Jobs - permission to start, stop an existing job (without changing any job property)
	SECRIGHT_JOBSEXISTING_STARTSTOPCLOSEPROPERTIES	= 1002 '// Jobs - permission to start, stop jobs with capability to modify properties
	SECRIGHT_JOBSEXISTING_DELETE			= 1003 '// Jobs - permission to delete a job

	SECRIGHTGROUP_JOBSNEW					= 2000	'// Existing Jobs Group
	SECRIGHT_JOBSNEW_START					= 2001 '// Jobs - permission to start a new job

	SECRIGHTGROUP_EVENTS					= 3000
	SECRIGHT_EVENT_ACKCLOSE					= 3001 '// Events - permission to Ack, Close Events
	SECRIGHT_EVENT_COMMENTS					= 3002 '// Events - permission to Modify Comments
	SECRIGHT_EVENT_DELETE					= 3003 '// Events - permission to delete an event

	SECRIGHTGROUP_EXTENSIONS				= 4000 '// Extensions Group
	SECRIGHT_EXTENSIONS_LAUNCH				= 4001 '// Extensions - permission to launch any extension
	SECRIGHT_EXTENSIONS_CUSTOMIZE			= 4002 '// Extensions - permission to customize extensions

	SECRIGHTGROUP_GRAPHS					= 5000
	SECRIGHT_GRAPH_CREATE					= 5001 '// Graph - permission to create a graph
	SECRIGHT_GRAPH_PROPERTIES				= 5003 '// Graph - permission to modify a graph's property
	SECRIGHT_GRAPH_DELETE					= 5004 '// Graph - permission to delete a graph
	SECRIGHT_GRAPH_DELETE_DATA				= 5005 '// Graph - permission to delete graph data
	SECRIGHT_GRAPH_IMPORT					= 5006 '// Graph - permission to Import a graph
	SECRIGHT_GRAPH_EXPORT					= 5007 '// Graph - permission to Export a graph

	SECRIGHTGROUP_KS						= 6000	'// KS Group
	SECRIGHT_KS_CHECKIN						= 6001 '// Knowledge Script - permission to Checkin KS. Also include the right to modify KS property
	SECRIGHT_KS_CHECKOUT					= 6002 '// Knowledge Script - permission to Checkout KS. Also include the right to modify KS property
	SECRIGHT_KS_DELETE						= 6003 '// Knowledge Script - permission to delete KS
	SECRIGHT_KS_COPY						= 6004 '// Knowledge Script - permission to copy KS
	SECRIGHT_KS_PROPERTIES					= 6005 '// Knowledge Script - permission to modify KS properties

	SECRIGHTGROUP_TREEVIEW					= 7000	'// TreeView Group
	SECRIGHT_TREEVIEW_ADDMACHINE			= 7001 '// Machines - permission to add machines to the tree
	SECRIGHT_TREEVIEW_DELETEMACHINE			= 7002 '// Machines - permission to delete machines from the tree
	SECRIGHT_TREEVIEW_ADDMACHINEGROUP		= 7003 '// Machines - permission to add a machine group
	SECRIGHT_TREEVIEW_MODIFYMACHINEGROUP	= 7004 '// Machines - permission to modify a machine group
	SECRIGHT_TREEVIEW_DELETEMACHINEGROUP	= 7005 '// Machines - permission to delete a machines group
	SECRIGHT_TREEVIEW_NETIQCTRLMACHINE		= 7006 '// Machines - permission to run NetIQCtrl on selected machine
	SECRIGHT_TREEVIEW_DELETEMACHINEDETAILS	= 7007 '// Machines - permission to delete a machine details
	SECRIGHT_TREEVIEW_MAINTENANCEMODE		= 7008 '// Machines - permission to set maintenance mode


	SECRIGHTGROUP_ENTERPRISECONSOLE			= 8000	'// Enterprise Console Group
	SECRIGHT_ENTERPRISECONSOLE_RUN			= 8001 '// Enterprise Console - permission to launch

	SECRIGHTGROUP_DBBROWSER					= 9000 '// Database Browser Group
	SECRIGHT_DBBROWSER_RUN					= 9001 '// Database Browser - Launch

	SECRIGHTGROUP_RPTMGR					= 10000 '// Report Manager Group
	SECRIGHT_RPTMGR_RUN						= 10001 '// Report Manager - Launch
	SECRIGHT_RPTMGR_PROPERTIES				= 10002 '// Report Manager - Modify Properties

	SECRIGHTGROUP_ICONMGR					= 11000 '// Icon Manager Group
	SECRIGHT_ICONMGR_RUN					= 11001 '// Icon Manager - Launch

	SECRIGHTGROUP_VIEWS						= 12000 '// AppManager - Views Group
	SECRIGHT_VIEWS_ADDVIEW					= 12001 '// AppManager - Add a new View
	SECRIGHT_VIEWS_DELETEVIEW				= 12002 '// AppManager - Delete a View
	SECRIGHT_VIEWS_RENAMEVIEW				= 12003 '// AppManager - Rename a View

	SECRIGHTGROUP_CHARTCONSOLE				= 13000 '// Chart Console Group
	SECRIGHT_CHARTCONSOLE_RUN				= 13001 '// Chart Console - Launch
	SECRIGHT_CHARTCONSOLE_PUBLIC            = 13002 '// Chart Console - Public

	SECRIGHTGROUP_TRANSACTIONRECORDER		= 14000 '// Transaction Recorder Group
	SECRIGHT_TRANSACTIONRECORDER_RUN		= 14001 '// Transaction Recorder - Launch
''}; 
%>
