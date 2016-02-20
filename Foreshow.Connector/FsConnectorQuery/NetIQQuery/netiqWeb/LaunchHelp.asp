<!-- #include File="HelpContext.inc" -->

<%
Function LaunchHelp(ByVal nHelpContext)
	Dim szHelpFile, szTopic
	szTopic = ""
	szHelpFile = "help/AMWebConHelp.asp"
	Select Case nHelpContext
		case HELP_COMPUTER_LIST 	' machine list
			szTopic = "?topic=computers.html"
		case HELP_COMPUTER_DETAILS 	' details report
			szTopic = "?topic=computers.html"
'		case HELP_MONITOR 	' monitor
'			szHelpFile = "help/monitor_frameset.htm"
		case HELP_EVENT_LIST  	' event list
			szTopic = "?topic=events.html"
		case HELP_EVENT_DETAILS 	' event form
			szTopic = "?topic=events.html"
		case HELP_JOB_LIST 	' job list
			szTopic = "?topic=jobs.html"
		case HELP_JOB_DETAILS 	' job form
			szTopic = "?topic=jobs.html"
		case HELP_NEW_JOB ' new job
			szTopic = "?topic=jobs.html"
		case HELP_GRAPHS 	' graph form
			szTopic = "?topic=chart.html"
		case HELP_REPORTS  ' reports
			szTopic = "?topic=reports.html"
		case HELP_PREFERENCES 	' preferences
			szTopic = "?topic=preferences.html"
		case HELP_ABOUT		' about
			szTopic = "?topic=about.html"
		case HELP_PORTAL
			szTopic = "?topic=portal.html"
		case HELP_JAVA_CHART
			szTopic = "?topic=java_chart.html"
	End Select	
	szHelpFile = szHelpFile & szTopic
	Response.Redirect(szHelpFile)
End Function

LaunchHelp Session("HelpContext")
%>

	This is the help page
