@echo off
setlocal
chcp 65001 >nul
echo Instalar pacote incremental de pelagens
echo Informe a pasta raiz do projeto Unity (a pasta que contem Assets).
set /p "PROJ=Projeto: "
set "PROJ=%PROJ:"=%"
if not exist "%PROJ%\Assets\" (
 echo Pasta de projeto invalida. Nada foi copiado.
 pause
 exit /b 1
)
if not exist "%~dp0Unity\Assets\Horse\Pelagens\Cavalo_Pelagens.fbx" (
 echo Extraia todo o ZIP antes de instalar.
 pause
 exit /b 1
)
if exist "%PROJ%\Assets\Horse\Pelagens" (
 echo A pasta Pelagens ja existe. Nada foi substituido.
 pause
 exit /b 1
)
if not exist "%PROJ%\Assets\Horse" mkdir "%PROJ%\Assets\Horse"
robocopy "%~dp0Unity\Assets\Horse\Pelagens" "%PROJ%\Assets\Horse\Pelagens" /E /XC /XN /XO /R:0 /W:0
if errorlevel 8 (
 echo Houve erro de copia. Confira os arquivos novos antes de tentar de novo.
 pause
 exit /b 1
)
echo Instalacao concluida. Abra Unity e siga LEIA-ME.txt.
pause
