# 磁盘信息查看器 - 构建和运行脚本
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "磁盘信息查看器 - 构建和运行脚本" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# 1. 安装 React 依赖
Write-Host "[1/3] 安装 React 依赖..." -ForegroundColor Yellow
Set-Location ReactApp
if (-not (Test-Path "node_modules")) {
    npm install
    if ($LASTEXITCODE -ne 0) {
        Write-Host "错误: npm install 失败" -ForegroundColor Red
        pause
        exit 1
    }
}
Set-Location ..

# 2. 构建 React 应用
Write-Host ""
Write-Host "[2/3] 构建 React 应用..." -ForegroundColor Yellow
Set-Location ReactApp
npm run build
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: React 构建失败" -ForegroundColor Red
    pause
    exit 1
}
Set-Location ..

# 3. 运行 WebView2 应用
Write-Host ""
Write-Host "[3/3] 运行 WebView2 应用..." -ForegroundColor Yellow
Set-Location WebView2Host
dotnet run
if ($LASTEXITCODE -ne 0) {
    Write-Host "错误: 应用运行失败" -ForegroundColor Red
    pause
    exit 1
}
Set-Location ..

pause

