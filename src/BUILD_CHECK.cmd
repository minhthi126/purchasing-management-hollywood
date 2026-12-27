@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
echo =============================================
echo HOLLY WOOD FURNITURE - CLEAN / REBUILD / DB CHECK
echo =============================================
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj

set "MSBUILD_EXE="
where msbuild >nul 2>nul
if not errorlevel 1 for /f "delims=" %%i in ('where msbuild') do if not defined MSBUILD_EXE set "MSBUILD_EXE=%%i"

if not defined MSBUILD_EXE (
  set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
  if exist "%VSWHERE%" for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do if not defined MSBUILD_EXE set "MSBUILD_EXE=%%i"
)

if not defined MSBUILD_EXE (
  echo [LOI] Khong tim thay MSBuild.
  echo Hay mo solution bang Visual Studio 2022 va chon Build ^> Rebuild Solution.
  pause
  exit /b 1
)

echo MSBuild: %MSBUILD_EXE%
"%MSBUILD_EXE%" QuanLyMuaHangHollyWoodFurniture.sln /t:Rebuild /p:Configuration=Debug /m
if errorlevel 1 (
  echo.
  echo [THAT BAI] Project chua build sach. Hay xem Error List trong Visual Studio.
  pause
  exit /b 1
)

echo.
echo [1/2] BUILD: PASS
set "APP_EXE=%~dp0bin\Debug\QuanLyMuaHangHollyWoodFurniture.exe"
if not exist "%APP_EXE%" (
  echo [LOI] Khong tim thay file EXE sau khi build: %APP_EXE%
  pause
  exit /b 1
)

if exist "%TEMP%\HollyWood_FIX6_SelfTest.txt" del /q "%TEMP%\HollyWood_FIX6_SelfTest.txt" >nul 2>nul
echo [2/2] READ-ONLY DATABASE HEALTH CHECK...
start "" /wait "%APP_EXE%" --selftest
set "SELFTEST_EXIT=%ERRORLEVEL%"
if exist "%TEMP%\HollyWood_FIX6_SelfTest.txt" (
  echo ---------------------------------------------
  type "%TEMP%\HollyWood_FIX6_SelfTest.txt"
  echo.
  echo ---------------------------------------------
)
if not "%SELFTEST_EXIT%"=="0" (
  echo [THAT BAI] Database self-test khong dat. Ma loi: %SELFTEST_EXIT%
  echo Kiem tra SQL Server, App.config va file log o %%TEMP%%\HollyWood_FIX6_SelfTest.txt
  pause
  exit /b %SELFTEST_EXIT%
)

echo.
echo [THANH CONG] Build sach va database contract PASS.
echo Co the mo ung dung de nghiem thu cac luong nghiep vu theo README_FIRST.md
pause
endlocal
