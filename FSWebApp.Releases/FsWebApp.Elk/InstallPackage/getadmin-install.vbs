Set UAC = CreateObject("Shell.Application") 
scriptdir = CreateObject("Scripting.FileSystemObject").GetParentFolderName(WScript.ScriptFullName)
UAC.ShellExecute "cmd.exe", "/c """&scriptdir&"\fsWebAppInstall.cmd"" ", "", "runas", 1 
