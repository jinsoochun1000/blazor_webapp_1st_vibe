@echo off
chcp 65001 > nul
title KMS 지식관리 시스템 실행기
echo ========================================================
echo  KMS 지식관리 시스템 실행 스크립트 (.NET 10 + MudBlazor)
echo  Oracle 21c XE DB: 192.168.45.2:1521/XEPDB1 (USER22)
echo ========================================================
echo.
echo [1/2] 백엔드 Web API 서버(http://127.0.0.1:5000) 구동 중...
start "Kms.Server (API 5000)" dotnet run --project Kms.Server\Kms.Server.csproj --urls "http://127.0.0.1:5000"
timeout /t 4 /nobreak > nul

echo [2/2] 프론트엔드 Blazor WASM(http://127.0.0.1:5100) 구동 중...
start "Kms.Client (WASM 5100)" dotnet run --project Kms.Client\Kms.Client.csproj --urls "http://127.0.0.1:5100"
timeout /t 3 /nobreak > nul

echo.
echo ========================================================
echo  모든 서비스가 시작되었습니다.
echo  브라우저에서 웹 화면이 자동으로 열립니다.
echo  웹 주소: http://127.0.0.1:5100
echo ========================================================
start http://127.0.0.1:5100
pause
