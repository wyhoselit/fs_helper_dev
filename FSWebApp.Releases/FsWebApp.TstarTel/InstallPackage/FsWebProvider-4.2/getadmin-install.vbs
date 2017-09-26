Set UAC = CreateObject("Shell.Application") 
scriptdir = CreateObject("Scripting.FileSystemObject").GetParentFolderName(WScript.ScriptFullName)
UAC.ShellExecute "cmd.exe", "/c """&scriptdir&"\install.cmd"" ", "", "runas", 1 
