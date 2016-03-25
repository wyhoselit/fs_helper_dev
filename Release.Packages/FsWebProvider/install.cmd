@ECHO OFF & SETLOCAL
PUSHD "%~dp0"

tasklist | find /i "status.datamodel.datamodeldesigner.exe" >nul 2>&1
IF ERRORLEVEL 1 (
	GOTO Stop
) ELSE (
	ECHO Now Kill all datamodeldesigner.
	taskkill /F /IM status.datamodel.datamodeldesigner.exe
)
:Stop

ECHO Now stop Status Dataconnector
sc stop StatusDataConnector

:LOOP
	tasklist | find /i "Status.DataConnector.Server.exe" >nul 2>&1
	taskkill /F /IM Status.DataConnector.Server.exe
	IF ERRORLEVEL 1 (
	  GOTO CONTINUE
	) ELSE (
	  ECHO Status.DataConnector.Server is still running
	  Timeout /T 5 /Nobreak
	  ECHO try again: Status.DataConnector.Server
	  PAUSE
	  GOTO LOOP
	)
:CONTINUE

ECHO Now stop Status Enterprise Server
sc stop StatusEnterpriseServer


:COPYFiles
ECHO Now copy FsDashboard to C:\Program Files\B-Scada\StatusEnterprise

	xcopy  /E /Y /I ".\FsDashboard" "C:\Program Files\B-Scada\StatusEnterprise" 2>&1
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
ECHO DONE

POPD

PAUSE

