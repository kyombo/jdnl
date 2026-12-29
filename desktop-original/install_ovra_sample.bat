@echo off
echo Loads the OVRA sample fashion site into the webstudio database.
echo (Particle Portrait hero, Rail product display, 8 products with pictures.)
echo Run install_database.bat first, and open the app once so it upgrades the database.
echo.
set "D=%~dp0"
set "D=%D:\=/%"
powershell -NoProfile -Command "$t=[IO.File]::ReadAllText('%~dp0sample_ovra.sql'); $t=$t.Replace('__DIR__','%D:~0,-1%'); [IO.File]::WriteAllText('%TEMP%\sample_ovra_ready.sql',$t,(New-Object Text.UTF8Encoding $false))"
if not exist "%TEMP%\sample_ovra_ready.sql" (
  echo Could not prepare the sample file.
  pause
  exit /b 1
)
mysql -u root -p webstudio < "%TEMP%\sample_ovra_ready.sql"
if errorlevel 1 (
  echo.
  echo Something went wrong. Check the MySQL password and that install_database.bat was run.
) else (
  echo.
  echo Done. Open WebStudio, select OVRA in the list and click Preview.
)
pause
