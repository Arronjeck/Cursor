@echo off
chcp 65001 >nul
echo ====================================
echo 磁盘信息查看器 - 构建和运行脚本
echo ====================================
echo.

echo [1/3] 安装 React 依赖...
cd ReactApp
if not exist node_modules (
    call npm install
    if errorlevel 1 (
        echo 错误: npm install 失败
        pause
        exit /b 1
    )
)
cd ..

echo.
echo [2/3] 构建 React 应用...
cd ReactApp
call npm run build
if errorlevel 1 (
    echo 错误: React 构建失败
    pause
    exit /b 1
)
cd ..

echo.
echo [3/3] 运行 WebView2 应用...
cd WebView2Host
dotnet run
if errorlevel 1 (
    echo 错误: 应用运行失败
    pause
    exit /b 1
)
cd ..

pause

