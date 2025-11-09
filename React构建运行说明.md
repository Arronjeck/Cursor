# React 构建后如何运行

## 运行流程说明

### 1. React 构建过程

当运行 `npm run build` 时，React 会：
- 编译所有 React 组件和 JavaScript 代码
- 优化和压缩代码
- 生成静态文件到 `ReactApp/build` 目录

构建后的文件结构：
```
ReactApp/build/
├── index.html          # 主 HTML 文件
├── static/
│   ├── css/           # 样式文件
│   ├── js/            # JavaScript 文件
│   └── media/         # 图片等资源文件
```

### 2. WebView2 如何加载构建后的文件

WebView2 宿主应用（C#）通过以下方式加载 React 构建后的文件：

#### 步骤 1: 查找构建文件
```csharp
// 在 MainForm.cs 中
string buildPath = Path.Combine(
    Application.StartupPath, 
    "..", "..", "..", 
    "ReactApp", "build", "index.html"
);
```

#### 步骤 2: 转换为文件 URI
```csharp
// 使用 Uri 类转换为 file:// 协议格式
string fileUri = new Uri(fullBuildPath).ToString();
// 例如: file:///E:/Cursor/ReactApp/build/index.html
```

#### 步骤 3: 导航到文件
```csharp
webView.CoreWebView2.Navigate(fileUri);
```

### 3. 完整运行流程

```
┌─────────────────┐
│  npm run build  │  ← 构建 React 应用
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│ ReactApp/build/ │  ← 生成静态文件
└────────┬────────┘
         │
         │
         ▼
┌─────────────────┐
│  dotnet run     │  ← 运行 WebView2 应用
└────────┬────────┘
         │
         │
         ▼
┌─────────────────┐
│  WebView2       │  ← 加载 file:// 协议的文件
│  Navigate()     │
└────────┬────────┘
         │
         │
         ▼
┌─────────────────┐
│  显示 React UI  │  ← 用户看到界面
└─────────────────┘
```

## 两种运行模式

### 模式 1: 生产模式（构建后运行）✅ 推荐

1. **构建 React 应用**
   ```bash
   cd ReactApp
   npm run build
   ```

2. **运行 WebView2 应用**
   ```bash
   cd WebView2Host
   dotnet run
   ```

3. **WebView2 自动加载**
   - 自动查找 `ReactApp/build/index.html`
   - 使用 `file://` 协议加载本地文件
   - 所有资源（JS、CSS）使用相对路径加载

### 模式 2: 开发模式（开发服务器）

1. **启动 React 开发服务器**
   ```bash
   cd ReactApp
   npm start
   ```
   开发服务器运行在 `http://localhost:3000`

2. **修改 MainForm.cs**
   ```csharp
   // 在 InitializeWebView 方法中
   webView.CoreWebView2.Navigate("http://localhost:3000");
   ```

3. **运行 WebView2 应用**
   ```bash
   cd WebView2Host
   dotnet run
   ```

## 为什么使用 file:// 协议？

1. **本地文件访问**: WebView2 可以直接访问本地文件系统
2. **无需服务器**: 不需要运行 HTTP 服务器
3. **性能更好**: 直接从磁盘读取，无网络延迟
4. **离线运行**: 完全离线可用

## 路径说明

### 相对路径解析
- React 构建后的文件使用相对路径引用资源
- 例如: `<script src="/static/js/main.abc123.js"></script>`
- WebView2 会基于 `index.html` 的位置解析这些路径

### 文件 URI 格式
```
file:///E:/Cursor/ReactApp/build/index.html
         │  │     │
         │  │     └─ 项目路径
         │  └─────── 驱动器
         └────────── file:// 协议
```

## 常见问题

### Q: 为什么构建后看不到页面？
A: 检查以下几点：
1. 确认 `ReactApp/build/index.html` 文件存在
2. 检查路径是否正确（相对路径从项目根目录计算）
3. 查看浏览器控制台是否有资源加载错误

### Q: 资源文件（JS/CSS）加载失败？
A: 确保：
1. `ReactApp/build/static` 目录存在
2. `index.html` 中的资源路径是相对路径
3. WebView2 有权限访问这些文件

### Q: 如何调试构建后的应用？
A: 
1. 使用开发模式（`npm start`）进行调试
2. 或者使用浏览器开发者工具（F12）查看控制台
3. 检查网络请求是否成功

## 快速启动

使用提供的脚本一键构建和运行：

```bash
# Windows
build-and-run.bat

# PowerShell
.\build-and-run.ps1
```

脚本会自动：
1. ✅ 安装 React 依赖（如果需要）
2. ✅ 构建 React 应用
3. ✅ 运行 WebView2 应用

