@echo off
setlocal
rem Cria MyHotelsPWeb no SQL Server LocalDB e gera o backup na pasta BaseDados.
cd /d "%~dp0"

where sqlcmd >nul 2>&1
if errorlevel 1 (
    echo ERRO: sqlcmd nao foi encontrado. Instale as ferramentas de linha de comandos do SQL Server.
    goto erro
)

echo A iniciar SQL Server LocalDB...
sqllocaldb start MSSQLLocalDB
if errorlevel 1 goto erro

echo.
echo A criar a base de dados e a inserir os dados de demonstracao...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -I -x -f 65001 -i "%~dp0MyHotelsPWeb.sql"
if errorlevel 1 goto erro

echo.
echo A gerar o backup MyHotelsPWeb.bak...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "IF DB_ID(N'MyHotelsPWeb') IS NULL THROW 50000, 'Base de dados inexistente', 1; BACKUP DATABASE [MyHotelsPWeb] TO DISK = N'%~dp0MyHotelsPWeb.bak' WITH INIT"
if errorlevel 1 goto erro

if not exist "%~dp0MyHotelsPWeb.bak" (
    echo ERRO: o SQL Server terminou sem criar o ficheiro .bak.
    goto erro
)

for %%F in ("%~dp0MyHotelsPWeb.bak") do if %%~zF LEQ 0 (
    echo ERRO: o ficheiro .bak foi criado vazio.
    goto erro
)

echo.
echo CONCLUIDO!
echo Base de dados: MyHotelsPWeb
echo Backup criado: %~dp0MyHotelsPWeb.bak
echo Inclua MyHotelsPWeb.bak na pasta BaseDados do ZIP de entrega.
pause
exit /b 0

:erro
echo.
echo O processo falhou. Leia a mensagem de erro acima.
pause
exit /b 1
