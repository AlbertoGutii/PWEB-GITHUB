@echo off
setlocal
rem Gera um backup da base MyHotelsPWeb que ja existe no SQL Server LocalDB.
rem Usar este ficheiro quando a base de dados ja foi criada e atualizada pela aplicacao.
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
echo A verificar se MyHotelsPWeb existe...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "IF DB_ID(N'MyHotelsPWeb') IS NULL THROW 50000, 'A base MyHotelsPWeb nao existe. Execute primeiro a aplicacao ou criar-base-de-dados.cmd.', 1;"
if errorlevel 1 goto erro

echo.
echo A gerar o backup da base de dados atual...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "BACKUP DATABASE [MyHotelsPWeb] TO DISK = N'%~dp0MyHotelsPWeb.bak' WITH INIT, CHECKSUM;"
if errorlevel 1 goto erro

echo.
echo A verificar a integridade do backup...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "RESTORE VERIFYONLY FROM DISK = N'%~dp0MyHotelsPWeb.bak' WITH CHECKSUM;"
if errorlevel 1 goto erro

if not exist "%~dp0MyHotelsPWeb.bak" (
    echo ERRO: o SQL Server nao criou o ficheiro .bak.
    goto erro
)

for %%F in ("%~dp0MyHotelsPWeb.bak") do if %%~zF LEQ 0 (
    echo ERRO: o ficheiro .bak foi criado vazio.
    goto erro
)

echo.
echo CONCLUIDO! Backup verificado:
echo %~dp0MyHotelsPWeb.bak
echo Inclua este ficheiro na pasta BaseDados do ZIP de entrega.
pause
exit /b 0

:erro
echo.
echo O processo falhou. Leia a mensagem de erro acima.
pause
exit /b 1
