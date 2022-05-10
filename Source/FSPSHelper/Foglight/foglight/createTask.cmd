::https://stackoverflow.com/questions/2071496/run-a-powershell-script-in-the-background-once-per-minute
echo %CD%
schtasks /create /F /tn getFoglight /tr "powershell -NoLogo -WindowStyle hidden -file %CD%\UpdateDashboard.ps1" /sc minute /mo 1 /ru System

::schtasks /create /F /tn UpdateAcercsiSummary /tr "powershell -NoLogo -WindowStyle hidden -file %CD%\UpdateDashboard-Summary.ps1" /sc minute /mo 2 /ru System

::schtasks /create /F /tn UpdateAcercsiConsulate /tr "powershell -NoLogo -WindowStyle hidden -file %CD%\UpdateDashboard-Consulate.ps1" /sc minute /mo 1 /ru System

::schtasks /create /F /tn UpdateAcercsiConsulate-Demo /tr "powershell -NoLogo -WindowStyle hidden -file %CD%\UpdateDashboard-Consulate-Demo.ps1" /sc minute /mo 2 /ru System
