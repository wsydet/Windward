interface BlueprintRoom {
  id: string;
  name: string;
  frame: [number, number, number, number];
}
interface BlueprintSnapshot {
  rooms: BlueprintRoom[];
  connections: [string, string, string, string][];
}
const escapeXml = (value: string): string => value.replace(/[&<>"']/g,
  (character: string): string => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[character]!));

export function blueprintMarkup(snapshot: BlueprintSnapshot): string {
  const sections: string[] = [];
  for (const chapter of ['Forest', 'Summit']) {
    const rooms: BlueprintRoom[] = snapshot.rooms.filter((room: BlueprintRoom): boolean =>
      chapter === 'Summit' ? room.id.startsWith('wwr-summit-') :
        room.id.startsWith('wwr-forest-') || room.name === 'FallingMantisApproach');
    if (!rooms.length) continue;
    const byName: Map<string, BlueprintRoom> = new Map(rooms.map((room: BlueprintRoom) => [room.name, room]));
    const minX: number = Math.min(...rooms.map((room: BlueprintRoom): number => room.frame[0]));
    const maxY: number = Math.max(...rooms.map((room: BlueprintRoom): number => room.frame[1] + room.frame[3]));
    const width: number = Math.max(...rooms.map((room: BlueprintRoom): number => room.frame[0] + room.frame[2])) - minX;
    const height: number = maxY - Math.min(...rooms.map((room: BlueprintRoom): number => room.frame[1]));
    const connections: BlueprintSnapshot['connections'] = snapshot.connections.filter(
      (pair: BlueprintSnapshot['connections'][number]): boolean => byName.has(pair[0]) && byName.has(pair[2]));
    const lines: string = connections.map((pair: BlueprintSnapshot['connections'][number]): string => {
      const a: BlueprintRoom = byName.get(pair[0])!;
      const b: BlueprintRoom = byName.get(pair[2])!;
      return `<line x1="${a.frame[0] + a.frame[2] / 2 - minX}" y1="${maxY - a.frame[1] - a.frame[3] / 2}"
        x2="${b.frame[0] + b.frame[2] / 2 - minX}" y2="${maxY - b.frame[1] - b.frame[3] / 2}"
        stroke="#d4eaa5" stroke-width="0.6"><title>${escapeXml(pair.join(' ↔ '))}</title></line>`;
    }).join('');
    const boxes: string = rooms.map((room: BlueprintRoom): string =>
      `<g><title>${escapeXml(room.name)} · ${room.frame.join(', ')}</title>
        <rect x="${room.frame[0] - minX}" y="${maxY - room.frame[1] - room.frame[3]}"
          width="${room.frame[2]}" height="${room.frame[3]}" fill="#27443899" stroke="#78b49c" stroke-width="0.4"/>
        <text x="${room.frame[0] + 2 - minX}" y="${maxY - room.frame[1] - room.frame[3] + 4}"
          fill="#e2f0df" font-size="2.5">${escapeXml(room.name)}</text></g>`).join('');
    sections.push(`<h3>${chapter === 'Forest' ? '森林' : '山顶'} · ${rooms.length} 房 / ${connections.length} 条连接</h3>
      <svg role="img" aria-label="${chapter} 关卡连线蓝图" viewBox="-4 -4 ${width + 8} ${height + 8}"
        style="width:100%;max-height:420px;background:#13261e">${boxes}${lines}</svg>
      <details><summary>端口连接清单</summary><ul>${connections.map(
        (pair: BlueprintSnapshot['connections'][number]): string => `<li>${escapeXml(pair[0])} ${escapeXml(pair[1])}
          ↔ ${escapeXml(pair[2])} ${escapeXml(pair[3])}</li>`).join('')}</ul></details>`);
  }
  return '<h2>已保存的关卡连线蓝图</h2><p>按 Unity 完整房框显示；森林采用方案 A，保留过渡房。悬停可查看房框与端口。</p>'
    + sections.join('');
}
