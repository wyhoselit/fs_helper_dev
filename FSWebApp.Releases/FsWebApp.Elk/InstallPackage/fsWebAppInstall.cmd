@ECHO OFF & SETLOCAL
@setlocal enableextensions
@cd /d "%~dp0"

@set installFolder=FsWebAppServiceElk

@set installed=0

@if NOT [%1] EQU [] (
	set installFolder=%1
	) ELSE (
		set /p installFolder= Input Install Folder:
	)

echo Install Folder: %installFolder%
pause


IF exist %installFolder% (
	@set installed=1
) 


tasklist | find /i "fsWeb.WebApp.Elk.exe" >nul 2>&1
IF ERRORLEVEL 1 (
  GOTO CONTINUE
) ELSE (
  ECHO fsWeb.WebApp.Elk is still running
  echo Stop Service
  net stop FSWebHostElk
  echo Next: Wait to Stop Process fsWeb.WebApp.Elk.exe
)

:LOOP
	tasklist | find /i "fsWeb.WebApp.Elk.exe" >nul 2>&1
	IF ERRORLEVEL 1 (
	  GOTO CONTINUE
	) ELSE (
	  ECHO fsWeb.WebAppElk is still running
	  taskkill /F /IM fsWeb.WebApp.Elk.exe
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

echo delete %installFolder%\*module*.dll
del %installFolder%\*module*.dll
echo rm %installFolder%\Plugins
rmdir /s /q %installFolder%\Plugins >nul 2>&1

echo rm %installFolder%\Views
rmdir /s /q %installFolder%\Views >nul 2>&1


xcopy /Q /R /E /Y /I "FsWebApp\*" %installFolder%

@if %installed% EQU 0 (
	echo Next: Setting WebAppApi
	%installFolder%\fsWeb.WebApp.Elk.exe
	pause
)



echo Next: Start Service
pause
net start FSWebHostElk

:WAITService
echo Waiting service to Running!
Timeout /T 2 /Nobreak
for /f "tokens=4" %%s in ('sc query FSWebHostElk ^| find "STATE"') do if NOT "%%s"=="RUNNING" goto WAITService

echo Service is now running!
pause

