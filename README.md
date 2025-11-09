# 磁盘信息查看器

一个基于 WebView2 和 React 的 Windows 桌面应用程序，用于查看系统磁盘信息。

## 项目结构

```
.
├── WebView2Host/          # C# WinForms 宿主应用程序
│   ├── MainForm.cs       # 主窗体，包含 WebView2 和 JS 桥接
│   ├── Program.cs        # 程序入口
│   └── WebView2Host.csproj
├── ReactApp/             # React 前端应用
│   ├── src/
│   │   ├── App.js        # 主应用组件
│   │   ├── components/   # React 组件
│   │   │   ├── DiskList.js
│   │   │   └── DiskCard.js
│   │   └── index.js
│   └── package.json
└── README.md
```

## 功能特性

- ✅ 使用 Windows WebView2 作为宿主框架
- ✅ React 前端界面
- ✅ JS 桥接实现前后端通信
- ✅ 枚举所有可用磁盘驱动器
- ✅ 显示磁盘容量、使用情况等信息
- ✅ 美观的现代化 UI 界面

## 环境要求

- Windows 10/11
- .NET 6.0 SDK 或更高版本
- Node.js 16+ 和 npm
- WebView2 Runtime（通常 Windows 11 自带，Windows 10 需要安装）

## 安装步骤

### 1. 安装依赖

#### WebView2Host 项目
```bash
cd WebView2Host
dotnet restore
```

#### ReactApp 项目
```bash
cd ReactApp
npm install
```

### 2. 构建 React 应用

```bash
cd ReactApp
npm run build
```

这将生成 `ReactApp/build` 目录，包含构建后的静态文件。

### 3. 运行应用程序

#### 方式一：使用 Visual Studio
1. 打开 `WebView2Host/WebView2Host.csproj`
2. 按 F5 运行

#### 方式二：使用命令行
```bash
cd WebView2Host
dotnet run
```

## 开发模式

### React 开发服务器

在开发 React 应用时，可以启动开发服务器：

```bash
cd ReactApp
npm start
```

然后修改 `MainForm.cs` 中的导航地址为 `http://localhost:3000`。

### 修改 MainForm.cs 以使用开发服务器

在 `InitializeWebView` 方法中，可以添加：

```csharp
// 开发模式：使用 React 开发服务器
webView.CoreWebView2.Navigate("http://localhost:3000");
```

## 技术栈

### 后端
- **C# WinForms**: Windows 桌面应用框架
- **WebView2**: Microsoft Edge WebView2 控件
- **Newtonsoft.Json**: JSON 序列化/反序列化

### 前端
- **React 18**: UI 框架
- **CSS3**: 样式和动画

## JS 桥接机制

应用程序通过 WebView2 的消息传递机制实现前后端通信：

1. **前端调用**: React 应用调用 `window.getDiskInfo()` 函数
2. **消息发送**: 通过 `window.chrome.webview.postMessage()` 发送消息到后端
3. **后端处理**: C# 代码在 `WebView_WebMessageReceived` 事件中接收消息
4. **数据获取**: 使用 `DriveInfo.GetDrives()` 获取磁盘信息
5. **响应返回**: 通过 `PostWebMessageAsJson()` 将数据返回前端

## 项目说明

### 磁盘信息数据结构

```json
{
  "name": "C:",
  "label": "系统盘",
  "type": "Fixed",
  "totalSize": 500107862016,
  "availableSpace": 200107862016,
  "usedSpace": 300000000000,
  "format": "NTFS"
}
```

### 主要组件

- **MainForm**: WebView2 宿主窗体，处理 JS 桥接和磁盘信息获取
- **App**: React 主应用组件，管理状态和 UI
- **DiskList**: 磁盘列表组件
- **DiskCard**: 单个磁盘信息卡片组件

## 故障排除

### WebView2 未安装
如果运行时提示 WebView2 未安装，请从 [Microsoft 官网](https://developer.microsoft.com/microsoft-edge/webview2/) 下载并安装 WebView2 Runtime。

### React 应用未找到
确保已运行 `npm run build` 构建 React 应用，或者修改代码使用开发服务器。

### 磁盘信息获取失败
确保应用程序有足够的权限访问磁盘信息。某些系统驱动器可能需要管理员权限。

## 许可证

MIT License

