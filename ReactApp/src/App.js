import React, { useState, useEffect } from 'react';
import './App.css';
import DiskList from './components/DiskList';

function App() {
  const [disks, setDisks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadDiskInfo();
  }, []);

  const loadDiskInfo = async () => {
    try {
      setLoading(true);
      setError(null);
      
      // 检查是否在WebView2环境中
      if (window.chrome && window.chrome.webview && window.getDiskInfo) {
        const diskData = await window.getDiskInfo();
        setDisks(diskData);
      } else {
        // 开发模式：使用模拟数据
        setDisks([
          {
            name: 'C:',
            label: '系统盘',
            type: 'Fixed',
            totalSize: 500107862016,
            availableSpace: 200107862016,
            usedSpace: 300000000000,
            format: 'NTFS'
          },
          {
            name: 'D:',
            label: '数据盘',
            type: 'Fixed',
            totalSize: 1000204886016,
            availableSpace: 800204886016,
            usedSpace: 200000000000,
            format: 'NTFS'
          }
        ]);
      }
    } catch (err) {
      setError(err.message || '获取磁盘信息失败');
      console.error('Error loading disk info:', err);
    } finally {
      setLoading(false);
    }
  };

  const formatBytes = (bytes) => {
    if (bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB', 'TB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return Math.round((bytes / Math.pow(k, i)) * 100) / 100 + ' ' + sizes[i];
  };

  const getPercentage = (used, total) => {
    return Math.round((used / total) * 100);
  };

  return (
    <div className="App">
      <header className="App-header">
        <h1>💾 磁盘信息查看器</h1>
        <button onClick={loadDiskInfo} className="refresh-btn">
          🔄 刷新
        </button>
      </header>
      
      <main className="App-main">
        {loading && (
          <div className="loading">
            <div className="spinner"></div>
            <p>正在加载磁盘信息...</p>
          </div>
        )}
        
        {error && (
          <div className="error">
            <p>❌ {error}</p>
            <button onClick={loadDiskInfo}>重试</button>
          </div>
        )}
        
        {!loading && !error && (
          <DiskList 
            disks={disks} 
            formatBytes={formatBytes}
            getPercentage={getPercentage}
          />
        )}
      </main>
    </div>
  );
}

export default App;

