@ECHO OFF & SETLOCAL
PUSHD "%~dp0"


ECHO Now Kill all datamodeldesigner.
taskkill /F /IM status.datamodel.datamodeldesigner.exe



ECHO Now stop Status Dataconnector
net stop StatusDataConnector

ECHO Now stop Status Enterprise Server
net stop StatusEnterpriseServer

ECHO Delete Files in C:\Program Files\B-Scada\StatusEnterprise\

echo del /Q /F "C:\Program Files\B-Scada\StatusEnterprise\FSHelper.Log.config"
PAUSE


ECHO Now copy FsDashboard to C:\Program Files\B-Scada\StatusEnterprise
xcopy  /E /Y /I ".\FsDashboard" "C:\Program Files\B-Scada\StatusEnterprise" 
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

