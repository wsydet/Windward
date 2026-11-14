import {forest29Result,forest29Seed,forest29Catalog} from './forest29.mjs';
// Only registered Unity mushrooms can serve as creation templates. Runtime data is
// rebuilt from the trusted catalog, never from behavior supplied in a draft.
const templates = new Map();
export const isNewMushroom = item => item?.role === 'mechanism' &&
  item.mechanismCreation?.schema === 'windward-mushroom-create/v1';

export function installMechanismTemplates(data) {
  templates.clear();
  for (const room of data.rooms) for (const item of room.current.items) {
    if (item.mechanismBinding?.kind === 'mushroom') templates.set(item.id, item);
  }
}
export function mushroomTemplates(room) {
  return [...templates.values()].sort((a, b) =>
    Number(b.mechanismBinding.roomId === room.id) - Number(a.mechanismBinding.roomId === room.id));
}
export function createMushroom(templateId, x, groundY, uuid) {
  const t = templates.get(templateId);
  if (!t) throw Error('请选择已登记的原生蘑菇模板');
  return {
    id: 'new:' + uuid, role: 'mechanism', layer: 'mechanisms',
    x: x - t.w / 2, y: groundY - t.h, w: t.w, h: t.h,
    sprite: -1, tile: -1, visible: true, order: t.order,
    mechanismCreation: {schema: 'windward-mushroom-create/v1', templateId,
      stableId: 'web-mushroom-' + uuid},
  };
}
function checkCoverage(value) {
  if(value?.mode !== undefined && value.mode !== 'terrain-camouflage')throw Error('未知隐藏墙模式');
  if(value?.mode === 'terrain-camouflage' && forest29Catalog(value.group)?.category !== 'Terrain')throw Error('伪装图形必须来自主体图库');
  if (!value || Object.keys(value).some(k => !['offsetX', 'offsetY', 'w', 'h', 'mode', 'group'].includes(k)) ||
      ![value.offsetX, value.offsetY, value.w, value.h].every(Number.isFinite) ||
      [value.offsetX, value.offsetY].some(v => Math.abs(v) > 10000 || (value.mode !== 'terrain-camouflage' && Math.abs(v * 10 - Math.round(v * 10)) > 1e-6)) ||
      ![value.w, value.h].every(v => Number.isInteger(v) && v >= 3 && v <= 100)) {
    throw Error('隐藏墙覆盖区需为3～100格的整数宽高；偏移按原生0.1格像素对齐');
  }
}
export function setSecretCoverage(room, patch, id, rect, mode = undefined, group = undefined) {
  const source = room.current.items.find(i => i.id === id);
  if (source?.mechanismBinding?.kind !== 'secret-wall' || (!source.mechanismParts?.length && mode !== 'terrain-camouflage')) {
    throw Error('请选择具有原生图形的隐藏墙');
  }
  const c = patch.changes[id] ?? {};
  const value = {offsetX: Math.round((rect.x - source.x - (c.dx ?? 0)) * (mode ? 1000 : 10)) / (mode ? 1000 : 10),
    offsetY: Math.round((rect.y - source.y - (c.dy ?? 0)) * (mode ? 1000 : 10)) / (mode ? 1000 : 10), w: rect.w, h: rect.h, ...(mode ? {mode, group} : {})};
  checkCoverage(value);
  const next = structuredClone(patch);
  (next.secretWallEdits ??= {})[id] = value;
  return next;
}
export function validateMechanismAuthoring(room, patch) {
  for (const item of patch.added ?? []) {
    if (item.role !== 'mechanism' && !item.mechanismCreation) continue;
    if (!isNewMushroom(item)) throw Error('新增机关必须使用已登记蘑菇模板');
    const t = templates.get(item.mechanismCreation.templateId);
    if (!t || item.mechanismCreation.stableId !== 'web-mushroom-' + item.id.slice(4) ||
        item.w !== t.w || item.h !== t.h || item.layer !== 'mechanisms' ||
        item.sprite !== -1 || item.tile !== -1 || item.visible !== true || item.order !== t.order ||
        ![item.x, item.y].every(v => Number.isFinite(v) && Math.abs(v) <= 10000) ||
        Object.keys(item.mechanismCreation).some(k => !['schema', 'templateId', 'stableId'].includes(k)) ||
        Object.keys(item).some(k => !['id', 'role', 'layer', 'x', 'y', 'w', 'h', 'sprite', 'tile',
          'visible', 'order', 'mechanismCreation'].includes(k))) throw Error('蘑菇模板或身份无效，不能覆盖原生行为');
  }
  for (const [id, value] of Object.entries(patch.secretWallEdits ?? {})) {
    const t = room.current.items.find(i => i.id === id);
    if (t?.mechanismBinding?.kind !== 'secret-wall' || (!t.mechanismParts?.length && value?.mode !== 'terrain-camouflage')) {
      throw Error('隐藏墙覆盖区引用未知或空原生墙');
    }
    checkCoverage(value);
  }
}
export function applyMechanismAuthoring(room, patch, items) {
  return items.map(item => {
    if (isNewMushroom(item)) {
      const t = templates.get(item.mechanismCreation.templateId);
      if (!t) throw Error('蘑菇模板不存在');
      return {...structuredClone(t), ...item,
        mechanismBinding: {...structuredClone(t.mechanismBinding), stableId: item.mechanismCreation.stableId,
          provisional: true, preserveIdentity: false, moveOnly: false}};
    }
    const edit = patch.secretWallEdits?.[item.id];
    if (!edit) return item;
    if(edit.mode === 'terrain-camouflage')return camouflage(room, item, edit, items);
    // Nine-slice by whole native tiles: corners stay native-sized; edges repeat.
    const source = room.current.items.find(i => i.id === item.id), parts = [];
    for (let y = 0; y < edit.h; y++) for (let x = 0; x < edit.w; x++) {
      const sx = x === 0 ? 0 : x === edit.w - 1 ? source.w - 1 : 1 + (x - 1) % (source.w - 2);
      const sy = y === 0 ? 0 : y === edit.h - 1 ? source.h - 1 : 1 + (y - 1) % (source.h - 2);
      const p = source.mechanismParts.find(p => Math.abs(p.matrix[4] - sx) < 1e-5 &&
        Math.abs(p.matrix[5] - sy) < 1e-5);
      if (!p) throw Error('该隐藏墙缺少可复用的原生九宫格切片');
      parts.push({...p, matrix: [1, 0, 0, 1, x, y]});
    }
    return {...item, x: item.x + edit.offsetX, y: item.y + edit.offsetY, w: edit.w, h: edit.h,
      mechanismParts: parts, mechanismShapes: [{trigger: true, enabled: true,
        points: [[0, 0], [edit.w, edit.h]]}], secretCoverageEdited: true};
  });
}
export function mechanismAuthoringPlan(room, patch, resolvedItems = null) {
  validateMechanismAuthoring(room, patch);
  const items = resolvedItems ?? applyMechanismAuthoring(room, patch, [
    ...room.current.items.filter(i => !patch.changes[i.id]?.deleted).map(i => ({...i, x: i.x + (patch.changes[i.id]?.dx ?? 0),
      y: i.y + (patch.changes[i.id]?.dy ?? 0)})), ...patch.added]);
  const frame = patch.worldFrame ?? room.frame;
  const world = i => [frame[0] + i.x, frame[1] + frame[3] - i.y];
  return {
    creates: items.filter(isNewMushroom).map(i => {
      const t = templates.get(i.mechanismCreation.templateId), b = t.mechanismBinding, p = world(i);
      return {schema: 'windward-mushroom-create/v1', roomId: room.id,
        stableId: i.mechanismCreation.stableId, editorId: i.id,
        targetScene: room.scene, templateScene: b.sourceScene,
        templateGlobalObjectId: b.globalObjectId, templateGlobalComponentId: b.globalComponentId,
        expectedTemplateSceneSha256: b.sourceSceneSha256, expectedBehaviorSha256: b.sourceBehaviorSha256,
        targetWorldPosition: [p[0] + b.sourceWorldPosition[0] - b.sourceFrame[0] - b.x,
          p[1] + b.sourceWorldPosition[1] - b.sourceFrame[1] - b.sourceFrame[3] + b.y, b.sourceWorldPosition[2]],
        copyBehaviorFromTemplate: true, allocateNewIdentity: true};
    }),
    secretWalls: items.filter(i => i.secretCoverageEdited).map(i => {
      const b = i.mechanismBinding, p = world(i);
      return {schema: 'windward-secret-coverage/v1', roomId: room.id,
        scene: b.sourceScene, expectedSceneSha256: b.sourceSceneSha256,
        globalObjectId: b.globalObjectId, globalComponentId: b.globalComponentId,
        expectedBehaviorSha256: b.sourceBehaviorSha256, preserveIdentity: true, preserveBehavior: true,
        visualOnly: true, triggerOnly: true, worldRect: [p[0], p[1] - i.h, i.w, i.h],
        mode: i.secretCamouflage ? 'terrain-camouflage' : 'native-nine-slice',
        occludesPickups: !!i.secretCamouflage, sortingRole: i.secretCamouflage ? 'ForegroundOcclusion' : null,
        parts: i.mechanismParts.map(p => ({sourceSprite: p.sourceSprite, unityTile: p.unityTile, terrainGroup: p.terrainGroup, terrainVariant: p.terrainVariant, matrix: p.matrix}))};
    }),
  };
}

function camouflage(room, item, edit, items) {
  const rect={x:item.x+edit.offsetX,y:item.y+edit.offsetY,w:edit.w,h:edit.h};
  const occupied=new Set(items.filter(i=>i.role==='terrain'&&i.w===1&&i.h===1).map(i=>`${i.x},${i.y}`));
  for(let y=rect.y;y<rect.y+rect.h;y++)for(let x=rect.x;x<rect.x+rect.w;x++)occupied.add(`${x},${y}`);
  const offsets=[[1,0],[0,-1],[-1,0],[0,1],[1,-1],[-1,-1],[-1,1],[1,1]],parts=[];
  for(let y=rect.y-1;y<=rect.y+rect.h;y++)for(let x=rect.x-1;x<=rect.x+rect.w;x++){
    if(!occupied.has(`${x},${y}`))continue;
    const mask=offsets.reduce((m,[dx,dy],n)=>m|((x+dx<0||y+dy<0||occupied.has(`${x+dx},${y+dy}`))?1<<n:0),0);
    const r=forest29Result(mask,forest29Seed(room.id,x,y),edit.group,{version:2,interior:'quiet',virtualMask:0});
    if(r.terrainUnsupportedMask!==undefined)throw Error('隐藏墙接缝缺少连接图形，请调整覆盖区');
    parts.push({sprite:r.sprite,matrix:[1,0,0,1,x-rect.x,y-rect.y],
      terrainGroup:edit.group,terrainVariant:r.terrainVariant,unityTile:`Assets/Game/Development/Windward/CanonicalArt20261104/SecretCamouflage/${edit.group}/${r.terrainVariant}.asset`});
  }
  return {...item,...rect,order:100000,mechanismParts:parts,secretCoverageEdited:true,secretCamouflage:true,
    mechanismShapes:[{trigger:true,enabled:true,points:[[0,0],[rect.w,rect.h]]}]};
}
