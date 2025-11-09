import React from 'react';
import './DiskList.css';
import DiskCard from './DiskCard';

const DiskList = ({ disks, formatBytes, getPercentage }) => {
  if (!disks || disks.length === 0) {
    return (
      <div className="disk-list empty">
        <p>未找到可用的磁盘驱动器</p>
      </div>
    );
  }

  return (
    <div className="disk-list">
      {disks.map((disk, index) => (
        <DiskCard
          key={index}
          disk={disk}
          formatBytes={formatBytes}
          getPercentage={getPercentage}
        />
      ))}
    </div>
  );
};

export default DiskList;

