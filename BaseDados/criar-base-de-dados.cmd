@echo off
rem Cria a base de dados MyHotelsPWeb no LocalDB e gera a copia MyHotelsPWeb.bak nesta pasta.
cd /d "%~dp0"
sqllocaldb start MSSQLLocalDB >nul
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -I -x -f 65001 -i MyHotelsPWeb.sql
if errorlevel 1 goto erro
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "IF DB_ID(N'MyHotelsPWeb') IS NULL THROW 50000, 'Base de dados inexistente', 1; BACKUP DATABASE [MyHotelsPWeb] TO DISK = N'%~dp0MyHotelsPWeb.bak' WITH INIT"
if errorlevel 1 goto erro
echo.
echo Concluido: base de dados criada e MyHotelsPWeb.bak gerado.
pause
exit /b 0
:erro
echo.
echo Ocorreu um erro. Ver a mensagem acima.
pause
exit /b 1
