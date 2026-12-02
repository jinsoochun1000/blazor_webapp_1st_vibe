@echo off
chcp 65001 > nul
echo ==================================================
echo   KMS 지식관리 시스템 실행 스크립트
echo ==================================================

echo.
echo [1/2] Web API 서버를 시작합니다... (포트 5152)
start "KMS Server (Web API)" dotnet run --project KmsSystem.Server/KmsSystem.Server.csproj --urls http://localhost:5152

timeout /t 3 /nobreak > nul

echo [2/2] Blazor WASM 클라이언트를 시작합니다... (포트 5146)
start "KMS Client (Blazor WASM)" dotnet run --project KmsSystem.Client/KmsSystem.Client.csproj --urls http://localhost:5146

echo.
echo 서비스 실행이 완료되었습니다.
echo 브라우저 접속 주소: http://localhost:5146
echo.
pause
