using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;

namespace WebView2Host
{
    public partial class MainForm : Form
    {
        private WebView2 webView;
        private string reactAppPath;

        public MainForm()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private void InitializeComponent()
        {
            this.Text = "磁盘信息查看器";
            this.Size = new System.Drawing.Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            webView = new WebView2();
            webView.Dock = DockStyle.Fill;
            this.Controls.Add(webView);
        }

        private async void InitializeWebView()
        {
            // 等待WebView2初始化
            await webView.EnsureCoreWebView2Async(null);

            // 设置JS桥接 - 监听来自前端的消息
            webView.CoreWebView2.WebMessageReceived += WebView_WebMessageReceived;
            
            // 注入桥接脚本（在导航之前注入，确保每个页面都能使用）
            await InjectBridgeScript();
            
            // 检查是否使用开发模式（通过环境变量或配置文件）
            bool useDevMode = Environment.GetEnvironmentVariable("REACT_DEV_MODE") == "true" ||
                             File.Exists(Path.Combine(Application.StartupPath, "..", "..", "..", ".devmode"));
            
            // 开发模式：优先使用 React 开发服务器
            if (useDevMode)
            {
                string devServerUrl = "http://localhost:3000";
                webView.CoreWebView2.Navigate(devServerUrl);
                return;
            }
            
            // 生产模式：使用构建后的文件
            string buildPath = Path.Combine(Application.StartupPath, "..", "..", "..", "ReactApp", "build", "index.html");
            string fullBuildPath = Path.GetFullPath(buildPath);
            
            if (File.Exists(fullBuildPath))
            {
                // 使用 file:// 协议加载本地文件
                string fileUri = new Uri(fullBuildPath).ToString();
                webView.CoreWebView2.Navigate(fileUri);
            }
            else
            {
                // 如果构建文件不存在，尝试使用开发服务器
                string devServerUrl = "http://localhost:3000";
                webView.CoreWebView2.Navigate(devServerUrl);
            }
        }

        private async System.Threading.Tasks.Task InjectBridgeScript()
        {
            string bridgeScript = @"
                (function() {
                    // 消息监听器存储
                    const messageHandlers = new Map();
                    
                    // 设置全局消息监听（WebView2会自动触发）
                    if (window.chrome && window.chrome.webview) {
                        // 使用WebView2的消息监听API
                        window.chrome.webview.addEventListener('message', function(event) {
                            try {
                                const data = typeof event.data === 'string' ? JSON.parse(event.data) : event.data;
                                if (data.messageId && messageHandlers.has(data.messageId)) {
                                    const handler = messageHandlers.get(data.messageId);
                                    messageHandlers.delete(data.messageId);
                                    if (data.success) {
                                        handler.resolve(data.data);
                                    } else {
                                        handler.reject(new Error(data.error || 'Unknown error'));
                                    }
                                }
                            } catch (e) {
                                console.error('Message handler error:', e);
                            }
                        });
                    }
                    
                    // 添加获取磁盘信息的函数
                    window.getDiskInfo = function() {
                        return new Promise((resolve, reject) => {
                            const messageId = Date.now().toString() + '_' + Math.random().toString(36).substr(2, 9);
                            
                            // 存储resolve和reject
                            messageHandlers.set(messageId, { resolve, reject });
                            
                            // 设置超时
                            const timeoutId = setTimeout(() => {
                                if (messageHandlers.has(messageId)) {
                                    messageHandlers.delete(messageId);
                                    reject(new Error('Request timeout'));
                                }
                            }, 10000);
                            
                            // 更新handler以包含超时清理
                            const handler = messageHandlers.get(messageId);
                            const originalResolve = handler.resolve;
                            const originalReject = handler.reject;
                            handler.resolve = (data) => {
                                clearTimeout(timeoutId);
                                originalResolve(data);
                            };
                            handler.reject = (error) => {
                                clearTimeout(timeoutId);
                                originalReject(error);
                            };
                            
                            // 发送消息到C#端
                            try {
                                if (window.chrome && window.chrome.webview && window.chrome.webview.postMessage) {
                                    window.chrome.webview.postMessage(JSON.stringify({
                                        action: 'getDiskInfo',
                                        messageId: messageId
                                    }));
                                } else {
                                    messageHandlers.delete(messageId);
                                    reject(new Error('WebView2 bridge not available'));
                                }
                            } catch (e) {
                                messageHandlers.delete(messageId);
                                reject(new Error('Failed to send message: ' + e.message));
                            }
                        });
                    };
                })();
            ";

            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(bridgeScript);
        }

        private void WebView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string message = e.TryGetWebMessageAsString();
                var request = JsonConvert.DeserializeObject<BridgeRequest>(message);

                if (request != null && request.Action == "getDiskInfo")
                {
                    var diskInfo = GetDiskInfo();
                    var response = new BridgeResponse
                    {
                        MessageId = request.MessageId,
                        Success = true,
                        Data = diskInfo
                    };

                    string jsonResponse = JsonConvert.SerializeObject(response);
                    webView.CoreWebView2.PostWebMessageAsJson(jsonResponse);
                }
            }
            catch (Exception ex)
            {
                var errorResponse = new BridgeResponse
                {
                    Success = false,
                    Error = ex.Message
                };
                webView.CoreWebView2.PostWebMessageAsJson(JsonConvert.SerializeObject(errorResponse));
            }
        }

        private object GetDiskInfo()
        {
            var drives = DriveInfo.GetDrives();
            var diskList = new System.Collections.Generic.List<object>();

            foreach (var drive in drives)
            {
                try
                {
                    if (drive.IsReady)
                    {
                        diskList.Add(new
                        {
                            name = drive.Name,
                            label = drive.VolumeLabel,
                            type = drive.DriveType.ToString(),
                            totalSize = drive.TotalSize,
                            availableSpace = drive.AvailableFreeSpace,
                            usedSpace = drive.TotalSize - drive.AvailableFreeSpace,
                            format = drive.DriveFormat
                        });
                    }
                }
                catch
                {
                    // 忽略无法访问的驱动器
                }
            }

            return diskList;
        }

        private void CreateTestHtml()
        {
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>磁盘信息查看器</title>
    <style>
        body { 
            font-family: Arial, sans-serif; 
            padding: 40px; 
            text-align: center; 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            min-height: 100vh;
            margin: 0;
        }
        .container {
            background: rgba(255, 255, 255, 0.1);
            padding: 40px;
            border-radius: 15px;
            max-width: 600px;
            margin: 0 auto;
        }
        h1 { margin-bottom: 20px; }
        code { 
            background: rgba(0, 0, 0, 0.3); 
            padding: 10px 15px; 
            border-radius: 5px; 
            display: block;
            margin: 10px 0;
            font-size: 14px;
        }
        .steps {
            text-align: left;
            margin-top: 30px;
        }
        .steps li {
            margin: 10px 0;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>📦 请先构建 React 应用</h1>
        <p>按照以下步骤操作：</p>
        <ol class=""steps"">
            <li>打开命令行，进入项目目录</li>
            <li>运行: <code>cd ReactApp</code></li>
            <li>运行: <code>npm install</code>（如果还没安装依赖）</li>
            <li>运行: <code>npm run build</code></li>
            <li>重新启动此应用程序</li>
        </ol>
        <p>或者使用提供的启动脚本：</p>
        <code>build-and-run.bat</code>
    </div>
</body>
</html>
            ";

            string testHtmlPath = Path.Combine(Application.StartupPath, "test.html");
            File.WriteAllText(testHtmlPath, htmlContent);
            webView.CoreWebView2.Navigate(new Uri(Path.GetFullPath(testHtmlPath)).ToString());
        }
    }

    public class BridgeRequest
    {
        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }
    }

    public class BridgeResponse
    {
        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }
}

