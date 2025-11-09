# 磁盘信息查看器 - 开发模式
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "磁盘信息查看器 - 开发模式" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# 创建开发模式标记文件
Write-Host "[1/2] 创建开发模式标记文件..." -ForegroundColor Yellow
if (-not (Test-Path ".devmode")) {
    New-Item -ItemType File -Path ".devmode" -Force | Out-Null
    Write-Host "已创建 .devmode 文件" -ForegroundColor Green
} else {
    Write-Host ".devmode 文件已存在" -ForegroundColor Green
}

Write-Host ""
Write-Host "[2/2] 启动 React 开发服务器..." -ForegroundColor Yellow
Write-Host "提示: 开发服务器将在 http://localhost:3000 运行" -ForegroundColor Cyan
Write-Host "按 Ctrl+C 停止开发服务器" -ForegroundColor Cyan
Write-Host ""

Set-Location ReactApp
if (-not (Test-Path "node_modules")) {
    Write-Host "正在安装依赖..." -ForegroundColor Yellow
    npm install
}

Write-Host ""
Write-Host "启动开发服务器..." -ForegroundColor Yellow
npm start

