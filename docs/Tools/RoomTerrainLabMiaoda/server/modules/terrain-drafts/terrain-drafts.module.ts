import { Module } from '@nestjs/common';
import { TerrainDraftsController } from './terrain-drafts.controller';
import { TerrainDraftsService } from './terrain-drafts.service';

@Module({ controllers: [TerrainDraftsController], providers: [TerrainDraftsService] })
export class TerrainDraftsModule {}
