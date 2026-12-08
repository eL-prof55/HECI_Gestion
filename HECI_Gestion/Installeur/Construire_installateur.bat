@echo off
rem Construit l'installateur de HECI Gestion en deux étapes :
rem   1. publie l'application (Windows 64 bits, .NET inclus)
rem   2. compile le script Inno Setup
rem Résultat : Installeur\Sortie\Installation_HECI_Gestion_<version>.exe

setlocal
cd /d "%~dp0.."

echo [1/2] Publication de l'application...
dotnet publish HECI_Gestion.Presentation\HECI_Gestion.Presentation.csproj -p:PublishProfile=Windows64
if errorlevel 1 (
    echo La publication a echoue. Corrigez les erreurs ci-dessus puis relancez.
    exit /b 1
)

set "COMPILATEUR_INNO="
for %%C in (
    "%ProgramFiles%\Inno Setup 7\ISCC.exe"
    "%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe"
    "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
) do if exist %%C if not defined COMPILATEUR_INNO set "COMPILATEUR_INNO=%%~C"

if not defined COMPILATEUR_INNO (
    echo ISCC.exe introuvable. Installez Inno Setup ou ouvrez Installeur\HECI_Gestion.iss dans Inno Setup et cliquez sur Compiler.
    exit /b 1
)

echo [2/2] Compilation de l'installateur avec "%COMPILATEUR_INNO%"...
"%COMPILATEUR_INNO%" "Installeur\HECI_Gestion.iss"
if errorlevel 1 exit /b 1

echo.
echo Installateur cree dans Installeur\Sortie
endlocal
