import React from 'react';
import './DiskCard.css';

const DiskCard = ({ disk, formatBytes, getPercentage }) => {
  const usedPercentage = getPercentage(disk.usedSpace, disk.totalSize);
  const availablePercentage = getPercentage(disk.availableSpace, disk.totalSize);
  
  const getDriveTypeName = (type) => {
    const typeMap = {
      'Fixed': '本地磁盘',
      'Removable': '可移动磁盘',
      'Network': '网络驱动器',
      'CDRom': 'CD/DVD',
      'Ram': 'RAM磁盘'
    };
    return typeMap[type] || type;
  };

  const getProgressColor = (percentage) => {
    if (percentage >= 90) return '#e74c3c';
    if (percentage >= 70) return '#f39c12';
    return '#27ae60';
  };

  return (
    <div className="disk-card">
      <div className="disk-header">
        <div className="disk-icon">
          <span className="disk-letter">{disk.name[0]}</span>
        </div>
        <div className="disk-title">
          <h2>{disk.name}</h2>
          <p className="disk-label">{disk.label || '未命名'}</p>
        </div>
        <div className="disk-type">
          <span className="type-badge">{getDriveTypeName(disk.type)}</span>
        </div>
      </div>

      <div className="disk-info">
        <div className="info-row">
          <span className="info-label">文件系统:</span>
          <span className="info-value">{disk.format}</span>
        </div>
        <div className="info-row">
          <span className="info-label">总容量:</span>
          <span className="info-value">{formatBytes(disk.totalSize)}</span>
        </div>
        <div className="info-row">
          <span className="info-label">已使用:</span>
          <span className="info-value used">{formatBytes(disk.usedSpace)}</span>
        </div>
        <div className="info-row">
          <span className="info-label">可用空间:</span>
          <span className="info-value available">{formatBytes(disk.availableSpace)}</span>
        </div>
      </div>

      <div className="disk-progress">
        <div className="progress-header">
          <span>使用率: {usedPercentage}%</span>
          <span>可用率: {availablePercentage}%</span>
        </div>
        <div className="progress-bar">
          <div 
            className="progress-fill"
            style={{
              width: `${usedPercentage}%`,
              backgroundColor: getProgressColor(usedPercentage)
            }}
          ></div>
        </div>
      </div>
    </div>
  );
};

export default DiskCard;

