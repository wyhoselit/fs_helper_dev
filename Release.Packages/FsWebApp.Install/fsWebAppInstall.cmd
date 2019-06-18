@ECHO OFF & SETLOCAL
@setlocal enableextensions
@cd /d "%~dp0"


@set installed=0
: https://stackoverflow.com/questions/445167/how-can-i-get-the-value-of-a-registry-key-from-within-a-batch-script
@FOR /F "usebackq tokens=3*" %%A IN (`REG QUERY "HKEY_LOCAL_MACHINE\Software\FsWebApp" /v CONFIGFOLDER`) DO (
    @set defaultFolder=%%A
    )
	:echo defaultFolder Folder:  %defaultFolder%
:@set installFolder=FsWebAppService

@if NOT defined defaultFolder (
	@if NOT [%1] EQU [] (
		set defaultFolder=%1
	) 

)
set /p "installFolder= Input Install Folder or press [ENTER] for default [%defaultFolder%]:"
If not defined installFolder set installFolder= %defaultFolder%

set checkFile=%installFolder%\webApp.Config
echo Check Config: %checkFile%
if exist %checkFile% (
    @set installed=1
	echo Update FsWebApp @ %installFolder%
) else (
   echo Not Found Setting @ %checkFile%
)


echo Install Folder: %installFolder%
pause



tasklist | find /i "fsWeb.WebApp.exe" >nul 2>&1
IF ERRORLEVEL 1 (
  GOTO CONTINUE
) ELSE (
  ECHO fsWeb.WebApp is still running
  echo Stop Service
  net stop FSWebHost
  echo Next: Wait to Stop Process fsWeb.WebApp.exe
)

:LOOP
	tasklist | find /i "fsWeb.WebApp.exe" >nul 2>&1
	IF ERRORLEVEL 1 (
	  GOTO CONTINUE
	) ELSE (
	  ECHO fsWeb.WebApp is still running
	  taskkill /F /IM fsWeb.WebApp.exe
	  Timeout /T 5 /Nobreak
	  GOTO LOOP
	)

:CONTINUE

GOTO DETELED 

echo Next: remove %installFolder%
pause

:DelFolder
	rmdir /s /q %installFolder% >nul 2>&1
	
	IF ERRORLEVEL 1 (
		IF exist %installFolder%(
			ECHO Remove Folder Error Try Again.
			Timeout /T 5 /Nobreak
			Pause
			GOTO DelFolder
		) ELSE (
			GOTO DETELED
		)
		
	) ELSE (
		IF exist %installFolder% (
			ECHO Remove Folder Error Try Again.
			echo Folder Exist
		) ELSE (
			GOTO DETELED
		)
		
	)

:DETELED

echo Next: xcopy Services
pause

echo delete %installFolder%\*.dll
del %installFolder%\*.dll
echo rmdir %installFolder%\Plugins
rmdir /s /q %installFolder%\Plugins >nul 2>&1

echo rmdir %installFolder%\Views
rmdir /s /q %installFolder%\Views >nul 2>&1

: echo rmdir %installFolder%\wwwroot
: rmdir /s /q %installFolder%\wwwroot >nul 2>&1

xcopy /Q /R /E /Y /I "FsWebApp\*" %installFolder%

@if %installed% EQU 0 (
	echo Next: Setting WebAppApi
	%installFolder%\fsWeb.WebApp.exe
	pause
)



echo Next: Start Service
pause
net start FSWebHost

:WAITService
echo Waiting service to Running!
Timeout /T 2 /Nobreak
for /f "tokens=4" %%s in ('sc query FSWebHost ^| find "STATE"') do if NOT "%%s"=="RUNNING" goto WAITService

echo Service is now running!
echo Open web http://localhost:55555 and check, Thanks.. bye....
pause



:start http://localhost:55555
