@echo off
set "WRAPPER=G:\Mods-Models\.hardware\VJoyWrapper\moza2vjoy\bin\Debug\net9.0\VjoyWrapper.exe"
set "GAME=G:\.OfflineGames\Gran.Turismo.7\RyGT7-2026-11-10\RyGT7-ci-14349b91\RyGT7.exe"

if not exist "%WRAPPER%" echo CHANGE PATHS: wrapper not found & pause & exit
if not exist "%GAME%" echo CHANGE PATHS: game not found & pause & exit

set SDL_GAMECONTROLLER_IGNORE_DEVICES=0x346e/0x0003
start "" "%WRAPPER%"
start "" /wait "%GAME%"
