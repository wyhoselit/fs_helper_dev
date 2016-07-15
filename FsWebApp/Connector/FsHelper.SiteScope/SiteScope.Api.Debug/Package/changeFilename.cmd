@echo off
@set t=10
@set u=0
@set folder=D:\FsWeb-Release\Projects\sitescope\wwwroot
@set file=checkfile.htm

@if NOT [%1] EQU [] set /a u=0+%1
@if NOT %u% EQU 0 (set /a t=%u%)

echo Will Run %t% times
@FOR /L %%G IN (1,1,%t%) DO (

	IF exist %folder%\%file% (
		echo  rename to %file:.htm=.tmp%
		ren %folder%\%file% %file:.htm=.tmp%
	)else (
		IF exist %folder%\%file:.htm=.tmp% (
			echo  rename to %file:.tmp=.htm%
			ren  %folder%\%file:.htm=.tmp%  %file%
		)
	)
	
	echo %%G/%t% times
	if NOT %t% EQU %%G (
		 timeout /t 90
	)
	)

echo Completed
