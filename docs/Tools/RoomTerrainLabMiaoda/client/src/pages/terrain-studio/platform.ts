import axios, { type AxiosResponse } from 'axios';
import { axiosForBackend } from '@lark-apaas/client-toolkit/utils/getAxiosForBackend';
import { resolveAppUrl } from '@lark-apaas/client-toolkit/utils/resolveAppUrl';
import { logger } from '@lark-apaas/client-toolkit/logger';
import type { TerrainAssetBundle } from '@shared/api.interface';
import integrity from './generated/integrity.json';
const dataAsset: string = new URL('./generated/terrain-data.bin', import.meta.url).href;
const dataUrl: string = import.meta.env.PROD
  ? new URL(dataAsset.slice(dataAsset.lastIndexOf('/') + 1), import.meta.url).href : dataAsset;
const files: Record<string, string> = {};
function loading(message: string): void {
  const status: HTMLElement | null = document.getElementById('saved');
  if (status) status.textContent = message;
}
async function loadData(): Promise<void> {
  loading('正在下载关卡数据…');
  const response: Response = await fetch(dataUrl, { signal: AbortSignal.timeout(90000) });
  if (!response.ok || !response.body) throw new Error(`关卡数据下载失败（${response.status}），请刷新重试`);
  const total: number = Number(response.headers.get('Content-Length'));
  const reader: ReadableStreamDefaultReader<Uint8Array> = response.body.getReader();
  const chunks: Uint8Array<ArrayBuffer>[] = []; let received: number = 0;
  while (true) {
    const part: ReadableStreamReadResult<Uint8Array> = await reader.read();
    if (part.done) break;
    chunks.push(new Uint8Array(part.value)); received += part.value.length;
    loading(`正在下载关卡数据 · ${total ? Math.min(100, Math.round(received / total * 100)) + '%' : (received / 1048576).toFixed(1) + ' MB'}`);
  }
  const packed: Uint8Array<ArrayBuffer> = new Uint8Array(received);
  let offset: number = 0;
  for (const chunk of chunks) { packed.set(chunk, offset); offset += chunk.length; }
  const hash: ArrayBuffer = await crypto.subtle.digest('SHA-256', packed);
  const actual: string = Array.from(new Uint8Array(hash)).map((b: number): string => b.toString(16).padStart(2, '0')).join('');
  if (actual !== integrity.sha256) throw new Error('关卡数据包校验失败，请刷新重试');
  loading('正在解压并核对关卡数据…');
  const decoded: string = await new Response(new Blob([packed]).stream().pipeThrough(new DecompressionStream('gzip'))).text();
  const unpacked: Record<string, string> = JSON.parse(decoded);
  if (Object.keys(unpacked).length !== integrity.files || !unpacked['unity-baseline.json']) throw new Error('关卡数据目录不完整');
  for (const [name, raw] of Object.entries(unpacked)) files[`./data/${name}`] = raw;
  unityBaselineRaw = unpacked['unity-baseline.json'];
}

const assets: Map<string, string> = new Map<string, string>();
let assetsReady: Promise<void> | null = null;
let unityBaselineRaw: string | null = null;

function unpackStoredZip(bytes: Uint8Array): void {
  const view: DataView = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  const decoder: TextDecoder = new TextDecoder();
  let offset: number = 0;
  while (offset + 30 <= bytes.length && view.getUint32(offset, true) === 0x04034b50) {
    const method: number = view.getUint16(offset + 8, true);
    const flags: number = view.getUint16(offset + 6, true);
    const length: number = view.getUint32(offset + 18, true);
    const nameLength: number = view.getUint16(offset + 26, true);
    const extraLength: number = view.getUint16(offset + 28, true);
    if (method !== 0 || (flags & 8)) throw new Error('素材包格式不支持');
    const start: number = offset + 30 + nameLength + extraLength;
    if (start + length > bytes.length) throw new Error('素材包下载不完整');
    const name: string = decoder.decode(bytes.subarray(offset + 30, offset + 30 + nameLength));
    assets.set(name, URL.createObjectURL(new Blob([bytes.slice(start, start + length)], { type: 'image/png' })));
    offset = start + length;
  }
}

export function prepareAssets(): Promise<void> {
  if (!assetsReady) assetsReady = (async (): Promise<void> => {
    await loadData();
    loading('正在读取像素素材目录…');
    const response: AxiosResponse<TerrainAssetBundle> = await axiosForBackend({
      url: '/api/terrain-drafts/assets', method: 'GET', timeout: 30000, meta: { autoJumpToLogin: false },
    });
    for (const bundle of [response.data, ...(response.data.supplemental ?? [])]) {
    const before: number = assets.size;
    loading('正在下载像素素材…');
    const download: AxiosResponse<ArrayBuffer> = await axios({
      url: bundle.url, method: 'GET', responseType: 'arraybuffer', timeout: 60000,
    });
    const hash: ArrayBuffer = await crypto.subtle.digest('SHA-256', download.data);
    const actual: string = Array.from(new Uint8Array(hash)).map((b: number) => b.toString(16).padStart(2, '0')).join('');
    if (actual !== bundle.sha256) throw new Error('素材包指纹不匹配，请重新加载');
    unpackStoredZip(new Uint8Array(download.data));
    if (assets.size - before !== bundle.files) throw new Error('素材包数量不完整');
    }
    // Crop native pixels once from the canonical atlases; the PNG atlas remains the art source.
    loading('正在整理原生像素切片…');
    const raw: string | undefined = files['./data/canonical-art.json'];
    if (!raw) throw new Error('缺少新版图集目录');
    interface AtlasSlice { name: string; atlas: string; rectTopLeft: [number, number, number, number] }
    interface AtlasCatalog { sprites: AtlasSlice[] }
    const catalog: AtlasCatalog = JSON.parse(raw);
    const decoded: Map<string, ImageBitmap> = new Map<string, ImageBitmap>();
    const atlasNames: Set<string> = new Set<string>(catalog.sprites.map((slice: AtlasSlice): string => slice.atlas));
    for (const atlas of atlasNames) {
      const url: string | undefined = assets.get(`canonical-atlases/${atlas}.png`);
      if (!url) throw new Error(`缺少图集：${atlas}`);
      decoded.set(atlas, await createImageBitmap(await (await fetch(url)).blob()));
    }
    // Queue all native-sized encodes together: background-tab idle scheduling must
    // not turn 932 serial toBlob callbacks into a long startup chain.
    try { await Promise.all(catalog.sprites.map(async (slice: AtlasSlice): Promise<void> => {
      const bitmap: ImageBitmap | undefined = decoded.get(slice.atlas);
      if (!bitmap) throw new Error(`缺少已解码图集：${slice.atlas}`);
      const [x, y, width, height]: [number, number, number, number] = slice.rectTopLeft;
      const canvas: HTMLCanvasElement = document.createElement('canvas'); canvas.width = width; canvas.height = height;
      const context: CanvasRenderingContext2D | null = canvas.getContext('2d');
      if (!context) throw new Error('无法创建像素预览');
      context.imageSmoothingEnabled = false; context.drawImage(bitmap, x, y, width, height, 0, 0, width, height);
      const blob: Blob = await new Promise<Blob>((resolve: (value: Blob) => void, reject: (reason: Error) => void): void => {
        canvas.toBlob((value: Blob | null): void => { if (value) resolve(value); else reject(new Error('切片预览失败')); }, 'image/png');
      });
      assets.set(`canonical/${slice.name}.png`, URL.createObjectURL(blob));
    })); } finally { for (const bitmap of decoded.values()) bitmap.close(); }
  })();
  return assetsReady;
}

function remapAssets(value: unknown): unknown {
  if (typeof value === 'string') return assets.get(value) ?? value;
  if (Array.isArray(value)) return value.map((item: unknown) => remapAssets(item));
  if (value && typeof value === 'object') return Object.fromEntries(
    Object.entries(value).map(([key, item]: [string, unknown]) => [key, remapAssets(item)]),
  );
  return value;
}

export function platformJson(name: string): unknown {
  const raw: string | null | undefined = name === 'unity-baseline.json' ? unityBaselineRaw : files[`./data/${name}`];
  if (!raw) throw new Error(`缺少发布数据：${name}`);
  return remapAssets(JSON.parse(raw));
}

interface PlatformError { error?: { message?: string } }
export async function platformFetch(path: string, init: RequestInit = {}): Promise<Response> {
  const headers: Headers = new Headers(init.headers);
  const response: AxiosResponse<unknown> = await axiosForBackend({
    url: path.replace('/api/drafts', '/api/terrain-drafts'), method: init.method ?? 'GET',
    data: typeof init.body === 'string' ? JSON.parse(init.body) : undefined,
    headers: Object.fromEntries(headers.entries()), validateStatus: (): boolean => true,
    meta: { autoJumpToLogin: false },
  });
  const data: unknown = response.status >= 400
    ? { error: (response.data as PlatformError)?.error?.message ?? '云端操作失败，请导出JSON保留编辑' }
    : response.data;
  return new Response(JSON.stringify(data), { status: response.status,
    headers: { 'Content-Type': 'application/json', ETag: String(response.headers.etag ?? '') } });
}

export function draftUrl(id: string): string {
  return resolveAppUrl(`/?draft=${encodeURIComponent(id)}${window.location.hash}`);
}
export function logError(error: unknown): void { logger.error('关卡工作台载入失败', error); }
