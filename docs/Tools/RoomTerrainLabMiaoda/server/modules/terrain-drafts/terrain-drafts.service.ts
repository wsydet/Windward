import { forest29Assets, forestRockAssets, rocktile2Assets, remainingTerrainAssets, layeredDecorationAssets, canonicalAtlasAssets, mechanismAssets, nativeMechanismAssets, batch20261107Assets } from './forest29-assets';
import { BadRequestException, HttpException, Inject, Injectable, NotFoundException } from '@nestjs/common';
import { DRIZZLE_DATABASE, FileService, type PostgresJsDatabase } from '@lark-apaas/fullstack-nestjs-core';
import { and, eq } from 'drizzle-orm';
import { terrainDrafts } from '@server/database/schema';
import type { SaveTerrainDraftRequest, TerrainAssetBundle, TerrainDraftDocument, TerrainDraftPayload } from '@shared/api.interface';

const UUID_V4 = /^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/;

@Injectable()
export class TerrainDraftsService {
  constructor(
    @Inject(DRIZZLE_DATABASE) private readonly db: PostgresJsDatabase,
    @Inject(FileService) private readonly files: FileService,
  ) {}

  async assetBundle(): Promise<TerrainAssetBundle> {
    if (!batch20261107Assets.path) throw new HttpException('集中关卡素材尚未上传，暂不可发布此版本', 503);
    const batchUrl: string = await this.files.from(batch20261107Assets.bucket)
      .createSignedUrl(batch20261107Assets.path, 3600);
    if (!batchUrl) throw new HttpException('集中关卡素材签名失败', 503);
    const url: string = await this.files.from('bucket_aadk5h642i2bg')
      .createSignedUrl('/1880851530943628.zip', 3600);
    if (!url) throw new HttpException('素材签名失败，请稍后重试', 503);
    if (!forest29Assets.path || !forest29Assets.bucket) throw new HttpException('森林Ⅰ素材尚未上传，暂不可发布此版本', 503);
    const forestUrl: string = await this.files.from(forest29Assets.bucket).createSignedUrl(forest29Assets.path, 3600);
    if (!forestUrl) throw new HttpException('森林Ⅰ素材签名失败', 503);
    const rockUrl: string = await this.files.from(forestRockAssets.bucket).createSignedUrl(forestRockAssets.path, 3600);
    if (!rockUrl) throw new HttpException('森林岩石素材签名失败', 503);
    const earthUrl: string = await this.files.from(rocktile2Assets.bucket).createSignedUrl(rocktile2Assets.path, 3600);
    if (!earthUrl) throw new HttpException('土石素材签名失败', 503);
    const remainingUrl: string = await this.files.from(remainingTerrainAssets.bucket).createSignedUrl(remainingTerrainAssets.path, 3600);
    if (!remainingUrl) throw new HttpException('新增主体素材签名失败', 503);
    const layeredUrl: string = await this.files.from(layeredDecorationAssets.bucket).createSignedUrl(layeredDecorationAssets.path, 3600);
    if (!layeredUrl) throw new HttpException('分层装饰素材签名失败', 503);
    const canonicalUrl: string = await this.files.from(canonicalAtlasAssets.bucket).createSignedUrl(canonicalAtlasAssets.path, 3600);
    if (!canonicalUrl) throw new HttpException('新版图集签名失败', 503);
    const mechanismUrl: string = await this.files.from(mechanismAssets.bucket).createSignedUrl(mechanismAssets.path, 3600);
    if (!mechanismUrl) throw new HttpException('机关素材签名失败', 503);
    const nativeUrl: string = await this.files.from(nativeMechanismAssets.bucket).createSignedUrl(nativeMechanismAssets.path, 3600);
    if (!nativeUrl) throw new HttpException('原生机关素材签名失败', 503);
    return { supplemental: [{ url: batchUrl, sha256: batch20261107Assets.sha256, files: batch20261107Assets.files }, { url: nativeUrl, sha256: nativeMechanismAssets.sha256, files: nativeMechanismAssets.files }, { url: mechanismUrl, sha256: mechanismAssets.sha256, files: mechanismAssets.files }, { url: forestUrl, sha256: forest29Assets.sha256, files: forest29Assets.files }, { url: rockUrl, sha256: forestRockAssets.sha256, files: forestRockAssets.files }, { url: earthUrl, sha256: rocktile2Assets.sha256, files: rocktile2Assets.files }, { url: remainingUrl, sha256: remainingTerrainAssets.sha256, files: remainingTerrainAssets.files }, { url: layeredUrl, sha256: layeredDecorationAssets.sha256, files: layeredDecorationAssets.files }, { url: canonicalUrl, sha256: canonicalAtlasAssets.sha256, files: canonicalAtlasAssets.files }], url, sha256: 'a559fddaebfe020f19ad476c628943565e1ffd8beb5ff4737b89b4978768de76', files: 1896 };
  }

  validatePayload(value: unknown): TerrainDraftPayload {
    if (!value || typeof value !== 'object' || Array.isArray(value)) {
      throw new BadRequestException('缺少关卡草稿');
    }
    const payload: Record<string, unknown> = value as Record<string, unknown>;
    if (payload.schema !== 'windward-terrain-draft/v1' || typeof payload.revision !== 'string'
      || payload.reviewStatus !== 'draft-not-applied-to-unity' || !payload.rooms
      || typeof payload.rooms !== 'object' || Array.isArray(payload.rooms)
      || Object.keys(payload.rooms).length > 100) {
      throw new BadRequestException('不是可保存的未采用关卡草稿');
    }
    if (Buffer.byteLength(JSON.stringify(value), 'utf8') > 16 * 1024 * 1024) {
      throw new HttpException('草稿超过16MB，请导出JSON', 413);
    }
    return payload as TerrainDraftPayload;
  }

  private validateId(id: string): void {
    if (!UUID_V4.test(id)) throw new BadRequestException('草稿链接无效');
  }

  async read(id: string): Promise<{ document: TerrainDraftDocument; version: number }> {
    this.validateId(id);
    const rows: (typeof terrainDrafts.$inferSelect)[] = await this.db.select()
      .from(terrainDrafts).where(eq(terrainDrafts.id, id)).limit(1);
    const row: typeof terrainDrafts.$inferSelect | undefined = rows[0];
    if (!row) throw new NotFoundException('没有找到这份草稿');
    return {
      document: { id: row.id, updatedAt: row.updatedAt.toISOString(),
        baseSnapshot: row.baseSnapshot, payload: this.validatePayload(row.payload) },
      version: row.version,
    };
  }

  async save(input: SaveTerrainDraftRequest, id?: string, expectedVersion?: string): Promise<{
    id: string; updatedAt: string; version: number;
  }> {
    const payload: TerrainDraftPayload = this.validatePayload(input?.payload);
    const baseSnapshot: string | null = typeof input.baseSnapshot === 'string' ? input.baseSnapshot : null;
    const now: Date = new Date();
    if (!id) {
      const created: (typeof terrainDrafts.$inferSelect)[] = await this.db.insert(terrainDrafts)
        .values({ payload, baseSnapshot, updatedAt: now }).returning();
      return { id: created[0].id, updatedAt: created[0].updatedAt.toISOString(), version: created[0].version };
    }
    this.validateId(id);
    if (!expectedVersion || !/^"[1-9][0-9]*"$/.test(expectedVersion)) {
      throw new HttpException('缺少草稿版本，请重新打开链接', 428);
    }
    const version: number = Number(expectedVersion.slice(1, -1));
    const updated: (typeof terrainDrafts.$inferSelect)[] = await this.db.update(terrainDrafts)
      .set({ payload, baseSnapshot, version: version + 1, updatedAt: now })
      .where(and(eq(terrainDrafts.id, id), eq(terrainDrafts.version, version))).returning();
    if (!updated.length) {
      throw new HttpException('这份草稿已在其他页面更新。请导出当前JSON或另存新草稿，避免覆盖。', 412);
    }
    return { id: updated[0].id, updatedAt: updated[0].updatedAt.toISOString(), version: updated[0].version };
  }
}
