$WshShell = New-Object -comObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut("$env:USERPROFILE\Desktop\DiccionarioApp.lnk")
$Shortcut.TargetPath = "C:\Users\cesar\Desktop\DiccionarioPrograma\bin\Release\net9.0-windows\DiccionarioAppGUI.exe"
$Shortcut.WorkingDirectory = "C:\Users\cesar\Desktop\DiccionarioPrograma\bin\Release\net9.0-windows"
$Shortcut.Description = "Sistema de Gestion de Notas - Diccionario"
$Shortcut.Save()
Write-Host "Acceso directo creado en el escritorio: DiccionarioApp.lnk"
