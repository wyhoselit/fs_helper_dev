@ECHO OFF & SETLOCAL
PUSHD "%~dp0"
@setlocal enableextensions
@cd /d "%~dp0"

@set defaultFolder="C:\Program Files\B-Scada\StatusEnterprise"
@if NOT [%1] EQU [] (
	set defaultFolder=%1
	)

set /p "installFolder= Input Install Folder or press [ENTER] for default [%defaultFolder%]:"
If not defined installFolder set installFolder= %defaultFolder%



echo Install Folder: %installFolder%
pause




:CheckDataConnector
tasklist /FO List | find /i "Status.DataConnector.Configuration.exe" >nul 2>&1
IF ERRORLEVEL 1 (
	GOTO DataConnectorStop
) ELSE (
	ECHO Now Kill all dataDataConnector.
	taskkill /F /IM Status.DataConnector.Configuration.exe
	GOTO CheckDataConnector
)
:DataConnectorStop


:CheckDataModel
tasklist /FO List | find /i "status.datamodel.datamodeldesigner.exe" >nul 2>&1
IF ERRORLEVEL 1 (
	GOTO DataModelStop
) ELSE (
	ECHO Now Kill all datamodeldesigner.
	taskkill /F /IM status.datamodel.datamodeldesigner.exe
	GOTO CheckDataModel
)
:DataModelStop

ECHO Now stop Status Dataconnector
net stop StatusDataConnector

:ConnectorLOOP
	tasklist /fo list | find /i "Status.DataConnector.Server.exe" >nul 2>&1
	
	IF ERRORLEVEL 1 (
	  GOTO ServerStop
	) ELSE (
	  ECHO Status.DataConnector.Server is still running
	  taskkill /F /IM Status.DataConnector.Server.exe
	  Timeout /T 5 /Nobreak
	  GOTO ConnectorLOOP
	)
:ServerStop

ECHO Now stop Status Enterprise Server
net stop StatusEnterpriseServer

:ServerLOOP
	tasklist /fo list | find /i "StatusEnterpriseServer.exe" >nul 2>&1
	IF ERRORLEVEL 1 (
	  GOTO CopyCONTINUE
	) ELSE (
	  ECHO StatusEnterpriseServer is still running
		taskkill /F /IM StatusEnterpriseServer.exe
	  Timeout /T 5 /Nobreak
	  GOTO ServerLOOP
	)
:CopyCONTINUE


:COPYFiles
ECHO Now copy FsDashboard to %installFolder%

	xcopy  /E /Y /I ".\FsDashboard" %installFolder% 2>&1
		IF ERRORLEVEL 0 (
			GOTO COPIED
		) ELSE (
			echo Copy Files error, try again
			pause
			
			GOTO COPYFiles
		)
		

:COPIED

echo Start Services		
PAUSE

ECHO Now start Status Dataconnector
net start StatusDataConnector

ECHO Now start Status Enterprise Server
net start StatusEnterpriseServer

ECHO =====
ECHO =====
ECHO DONE. Check all service is running

POPD

PAUSE

