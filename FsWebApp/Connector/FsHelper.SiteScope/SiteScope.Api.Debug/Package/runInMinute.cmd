@echo off
@set t=5
@set u=0

@if NOT [%1] EQU [] set /a u=0+%1
@if NOT %u% EQU 0 (set /a t=%u%)

echo Will Run %t% times
@FOR /L %%G IN (1,1,%t%) DO (
	echo  Calling Api, Please wait...
	SiteScope.Api.Debug.exe 
	echo %%G/%t% times
	if NOT %t% EQU %%G (
		 timeout /t 60
	)
	)

echo Completed