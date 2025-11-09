@echo off
chcp 65001 >nul
echo ====================================
echo 磁盘信息查看器 - 生产模式
echo ====================================
echo.

echo [1/2] 删除开发模式标记文件...
if exist .devmode (
    del .devmode
    echo 已删除 .devmode 文件
) else (
    echo .devmode 文件不存在，已是生产模式
)

echo.
echo [2/2] 构建并运行...
call build-and-run.bat

