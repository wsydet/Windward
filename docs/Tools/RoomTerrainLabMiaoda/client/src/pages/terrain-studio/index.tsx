import React, { useEffect } from 'react';
import { roomPhoto } from './room-photos';
import studioHtml from './studio.html?raw';
import comparisonHtml from './comparison.html?raw';
import comparisonData from './comparison-data.js?raw';
import './legacy/style.css';
import './workbench.css';

// Keep the established editor intact while the platform owns identity, transport
// and durable storage. No React remount occurs during ordinary canvas edits.
function openComparison(): void {
  const room = document.querySelector('#theme-label')?.textContent?.split('/').pop()?.trim() ?? '';
  const data = comparisonData.replace(/comparison-images\/[\w-]+\.webp/g, path => roomPhoto(path) || path);
  const panel = document.createElement('dialog');
  panel.style.cssText = 'width:96vw;height:94vh;max-width:none;max-height:none;border:none;padding:0;background:#0c1519';
  const close = document.createElement('button');
  close.textContent = '返回地形工作台 ×';
  close.style.cssText = 'height:36px;background:#172529;color:#64ebcb;cursor:pointer;border:none;padding:0 16px';
  close.onclick = () => panel.close();
  const frame = document.createElement('iframe');
  frame.title = '关卡对照';
  frame.style.cssText = 'display:block;width:100%;height:calc(100% - 36px);border:none';
  frame.srcdoc = comparisonHtml.replace('<script src="comparison-data.js"></script>',
    () => '<script>' + data + 'window.initialRoom=' + JSON.stringify(room).replace(/</g, '\\u003c') + '</script>');
  panel.append(close, frame);
  panel.onclose = () => panel.remove();
  document.body.append(panel);
  panel.showModal();
}

export default function TerrainStudio(): React.ReactElement {
  useEffect(() => {
    void import('./legacy/app.js');
    const button = document.getElementById('room-comparison');
    button?.addEventListener('click', openComparison);
    return () => button?.removeEventListener('click', openComparison);
  }, []);
  return <div className="terrain-studio" dangerouslySetInnerHTML={{ __html: studioHtml }} />;
}
