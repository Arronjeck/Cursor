@echo off
chcp 65001 >nul
echo ====================================
echo 磁盘信息查看器 - 开发模式
echo ====================================
echo.

echo [1/2] 创建开发模式标记文件...
if not exist .devmode (
    echo. > .devmode
    echo 已创建 .devmode 文件
) else (
    echo .devmode 文件已存在
)

echo.
echo [2/2] 启动 React 开发服务器...
echo 提示: 开发服务器将在 http://localhost:3000 运行
echo 按 Ctrl+C 停止开发服务器
echo.
cd ReactApp
if not exist node_modules (
    echo 正在安装依赖...
    call npm install
)
echo.
echo 启动开发服务器...
call npm start

