# KMS 지식관리 시스템 원클릭 동시 실행 스크립트

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "   KMS 지식관리 시스템 (Blazor WASM + Web API)   " -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan

# 1. 백엔드 Web API 시작 (포트: 5152)
Write-Host "`n[1/2] 백엔드 Web API 서버 시작 중... (http://localhost:5152)" -ForegroundColor Yellow
$serverProcess = Start-Process dotnet -ArgumentList "run --project KmsSystem.Server/KmsSystem.Server.csproj --urls http://localhost:5152" -PassThru

# 2. 잠시 대기 후 프론트엔드 Blazor WASM 시작 (포트: 5146)
Start-Sleep -Seconds 3
Write-Host "[2/2] 프론트엔드 Blazor WebAssembly 클라이언트 시작 중... (http://localhost:5146)" -ForegroundColor Green
$clientProcess = Start-Process dotnet -ArgumentList "run --project KmsSystem.Client/KmsSystem.Client.csproj --urls http://localhost:5146" -PassThru

Write-Host "`n서비스가 성공적으로 실행되었습니다." -ForegroundColor Cyan
Write-Host "웹 브라우저 접속: http://localhost:5146" -ForegroundColor White
Write-Host "`n종료하려면 창을 닫거나 Stop-Process -Id $($serverProcess.Id), $($clientProcess.Id) 명령을 실행하세요." -ForegroundColor Gray
