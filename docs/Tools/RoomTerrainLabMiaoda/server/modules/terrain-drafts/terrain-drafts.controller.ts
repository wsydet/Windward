import { Body, Controller, Get, Headers, Param, Post, Put, Res } from '@nestjs/common';
import type { Response } from 'express';
import type { SaveTerrainDraftRequest, SavedTerrainDraft, TerrainAssetBundle, TerrainDraftDocument } from '@shared/api.interface';
import { TerrainDraftsService } from './terrain-drafts.service';

// Explicitly anonymous per product requirement. The platform's CSRF protection
// remains enabled; only unadopted drafts are writable, never the Unity baseline.
@Controller('api/terrain-drafts')
export class TerrainDraftsController {
  constructor(private readonly service: TerrainDraftsService) {}

  @Get('assets')
  assetBundle(): Promise<TerrainAssetBundle> { return this.service.assetBundle(); }

  @Get(':id')
  async read(@Param('id') id: string, @Res({ passthrough: true }) response: Response): Promise<TerrainDraftDocument> {
    const result: Awaited<ReturnType<TerrainDraftsService['read']>> = await this.service.read(id);
    response.set({ ETag: `"${result.version}"`, 'Cache-Control': 'no-store' });
    return result.document;
  }

  @Post()
  create(@Body() input: SaveTerrainDraftRequest, @Res({ passthrough: true }) response: Response): Promise<SavedTerrainDraft> {
    return this.persist(input, response);
  }

  @Put(':id')
  update(@Param('id') id: string, @Headers('if-match') version: string | undefined,
    @Body() input: SaveTerrainDraftRequest, @Res({ passthrough: true }) response: Response): Promise<SavedTerrainDraft> {
    return this.persist(input, response, id, version);
  }

  private async persist(input: SaveTerrainDraftRequest, response: Response,
    id?: string, expectedVersion?: string): Promise<SavedTerrainDraft> {
    const result: Awaited<ReturnType<TerrainDraftsService['save']>> = await this.service.save(input, id, expectedVersion);
    response.set({ ETag: `"${result.version}"`, 'Cache-Control': 'no-store' });
    return { id: result.id, updatedAt: result.updatedAt };
  }
}
