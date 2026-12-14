@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -Command "$rooms=Get-Content -LiteralPath './rooms.txt'; for($i=0;$i -lt $rooms.Count;$i+=2){'{0,2:00}  {1,-27} {2:00}  {3}' -f ($i+1),$rooms[$i],($i+2),$rooms[$i+1]}; do{$s=Read-Host 'Room 01-32 (0 to exit)'; if($s -eq '0'){exit 0}}until($s -match '^(0?[1-9]|[12][0-9]|3[012])$'); & ./Windward.exe -ww-room ([int]$s) -force-d3d11 -screen-fullscreen 0 -screen-width 1920 -screen-height 1080; exit $LASTEXITCODE"
if errorlevel 1 pause
