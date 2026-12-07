@echo off
set "WRAPPER=VjoyWrapper.exe"
set "GAME=game.exe"

if not exist "%WRAPPER%" echo CHANGE PATHS: wrapper not found & pause & exit
if not exist "%GAME%" echo CHANGE PATHS: game not found & pause & exit

set SDL_GAMECONTROLLER_IGNORE_DEVICES=0x346e/0x0003
start "" "%WRAPPER%"
start "" /wait "%GAME%"
