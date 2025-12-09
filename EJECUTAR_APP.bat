@echo off
echo ========================================
echo  Iniciando Aplicacion de Escritorio
echo ========================================
echo.
cd /d "%~dp0"
echo Ejecutando desde: %CD%
echo.
"bin\Release\net9.0-windows\DiccionarioAppGUI.exe"
echo.
echo Codigo de salida: %ERRORLEVEL%
echo.
if %ERRORLEVEL% NEQ 0 (
    echo Hubo un error al ejecutar la aplicacion.
    echo Codigo de error: %ERRORLEVEL%
)
echo.
pause
