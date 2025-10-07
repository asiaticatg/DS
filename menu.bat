@color 02
@REM EXERCICIO DE ARQUIVO DE LOTE
@ECHO OFF
:MENU
ECHO ============================================
ECHO                    MENU                    
ECHO ============================================
ECHO [1] Exibir o IP do computador               
ECHO [2] Listar o conteudo de um arquivo         
ECHO [3] Trocar a data do computador
ECHO [4] Trocar a hora do computador 
ECHO [5] Exibir o nome do computador
ECHO [6] Exibir os arquivos da area de trabalho
ECHO [7] Desligar o computador
ECHO [8] Cancelar o desligamento do computador
ECHO [9] Sair
ECHO ============================================

SET /P OPCAO=Escolha uma opcao: 

REM ECHO A OPCAO ESCOLHIDA FOI %OPCAO%
IF %OPCAO%==1 GOTO IP
IF %OPCAO%==2 GOTO LISTAR
IF %OPCAO%==3 GOTO DATA
IF %OPCAO%==4 GOTO HORA
IF %OPCAO%==5 GOTO NOME
IF %OPCAO%==6 GOTO ARQUIVOS
IF %OPCAO%==7 GOTO DESLIGAR
IF %OPCAO%==8 GOTO CANCELAR
IF %OPCAO%==9 GOTO SAIR

:ERRO
ECHO OPCAO INVALIDA!!
PAUSE
CLS
GOTO MENU

:IP
IPCONFIG
PAUSE
CLS
GOTO MENU

:LISTAR
SET /P ARQUIVO=Informe o caminho do arquivo: 
TYPE %ARQUIVO%
PAUSE 
CLS
GOTO MENU

:DATA
DATE
PAUSE
CLS
GOTO MENU

:HORA
TIME
PAUSE
CLS
GOTO MENU

:NOME
ECHO O nome do computador é: 
HOSTNAME
PAUSE
CLS
GOTO MENU

:ARQUIVOS 
DIR "%USERPROFILE%/Desktop"
PAUSE
CLS
GOTO MENU

:DESLIGAR
SHUTDOWN /S /T 30 /C "O computador sera desligado em 30 segundos!"
PAUSE
CLS
GOTO MENU

:CANCELAR
SHUTDOWN /A
ECHO Desligamento cancelado.
ECHO O computador nao sera mais desligado 
PAUSE
CLS
GOTO MENU

:SAIR 
ECHO Obrigado por usar o utilitario! ;)
PAUSE
CLS
