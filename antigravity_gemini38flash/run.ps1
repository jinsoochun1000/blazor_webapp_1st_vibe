# KMS 지식관리 시스템 PowerShell 원클릭 실행 스크립트
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

Write-Host "========================================================" -ForegroundColor Cyan
Write-Host " KMS 지식관리 시스템 실행 스크립트 (.NET 10 + MudBlazor)" -ForegroundColor Cyan
Write-Host " Oracle 21c XE DB: 192.168.45.2:1521/XEPDB1 (USER22)" -ForegroundColor DarkCyan
Write-Host "========================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "[1/2] 백엔드 Web API 서버(http://127.0.0.1:5000) 구동 중..." -ForegroundColor Yellow
$serverProcess = Start-Process dotnet -ArgumentList "run --project Kms.Server\Kms.Server.csproj --urls http://127.0.0.1:5000" -PassThru
Start-Sleep -Seconds 4

Write-Host "[2/2] 프론트엔드 Blazor WASM(http://127.0.0.1:5100) 구동 중..." -ForegroundColor Yellow
$clientProcess = Start-Process dotnet -ArgumentList "run --project Kms.Client\Kms.Client.csproj --urls http://127.0.0.1:5100" -PassThru
Start-Sleep -Seconds 3

Write-Host ""
Write-Host "========================================================" -ForegroundColor Green
Write-Host " 모든 서비스가 시작되었습니다!" -ForegroundColor Green
Write-Host " 브라우저 주소: http://127.0.0.1:5100" -ForegroundColor White
Write-Host "========================================================" -ForegroundColor Green

Start-Process "http://127.0.0.1:5100"
Write-Host "서버를 종료하려면 각 콘솔 창을 닫으세요." -ForegroundColor Gray
