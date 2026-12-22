// Run with Node 16+, no dependencies. Both editors consume the same HTML.
import { readFileSync, writeFileSync } from 'node:fs'
import { mountBoard } from '../client/src/pages/terrain-studio/windpath/board.mjs'
import { validate } from '../client/src/pages/terrain-studio/windpath/shell.mjs'

const dir=new URL('../client/src/pages/terrain-studio/windpath/',import.meta.url)
const read=name=>readFileSync(new URL(name,dir),'utf8').replace(/^\uFEFF/,'').replace(/\r\n/g,'\n')
const data=JSON.parse(read('route.json'))
validate(data,data,mountBoard)
const modules=['board','room','shell']
const css=modules.map(n=>read(n+'.css')).join('\n')
const js=modules.map(n=>read(n+'.mjs').replace(/^export function /gm,'function ')).join('\n')
if (/<\/style/i.test(css) || /<\/script/i.test(js)) throw Error('Unexpected HTML delimiter')
const script='"use strict";\n'+js+'\nstart('+JSON.stringify(data).replace(/</g,'\\u003c')+',mountBoard,mountRoom)'
new Function(script) // Syntax check before replacing the offline copy.
const html=`<!doctype html>
<html lang="zh-CN"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>风径 · 新路线</title>
<style>${css}</style></head>
<body>
<header id="bar">
<strong>风径 · 新路线</strong>
<button id="board">积木拼接</button><button id="room">编辑房间</button>
<select id="rooms" aria-label="选择房间"></select>
<div id="info"><div id="links"></div><div id="state"></div></div>
<button id="undo" title="Ctrl + Z">↶ 撤销</button><button id="redo" title="Ctrl + Y">↷ 重做</button>
<button id="help">帮助</button>
<button id="import">导入 JSON</button><input type="file" id="file" accept=".json,application/json" hidden>
<button id="export">导出 JSON ↗</button>
</header>
<div id="host"></div><div id="notice" role="status"></div>
<dialog id="guide">
<b>01　积木拼接</b>
<p>滚轮缩放，拖动空白处平移。选中房间，先拆开要调整的连接，再拖动房间或连通块。检查吸附预览，确认后生效。双击房间进入编辑。</p>
<b>02　编辑房间</b>
<p>选择对象后拖动或用方向键微调，Esc 取消拖动。保护对象只读。画布用于布局参考，不模拟机关运动。</p>
<b>03　保留进度</b>
<p>Ctrl + Z 撤销，Ctrl + Y 重做，最多保留 100 步。导入可撤销。即使尚未连通，也能导出整条路线。刷新前请保存 JSON，网页不自动存档，不写入旧草稿或 Unity。</p>
<form method="dialog"><button>继续编辑</button></form>
</dialog>
<script>${script}</script>
</body></html>
`
writeFileSync(new URL('../Windpath.html',import.meta.url),html)
console.log('Windpath.html',data.rooms.length,'rooms',data.edges.length,'links')

