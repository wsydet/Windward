import React, { useEffect } from 'react';
import studioHtml from './studio.html?raw';
import './legacy/style.css';
import './workbench.css';

// Keep the established editor intact while the platform owns identity, transport
// and durable storage. No React remount occurs during ordinary canvas edits.
export default function TerrainStudio(): React.ReactElement {
  useEffect(() => { void import('./legacy/app.js'); }, []);
  return <div className="terrain-studio" dangerouslySetInnerHTML={{ __html: studioHtml }} />;
}
